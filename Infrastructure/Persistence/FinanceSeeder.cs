using System.Text;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace BrilliantSystem.Infrastructure.Persistence;

/// <summary>
/// Seeds the finance master data (Banks, BankAccounts, Customers, Suppliers)
/// from the same embedded CHART workbook export that drives the Chart of
/// Accounts. Mapping rules:
///
///   Â· Acc. NO 211 groups  -> one Bank per distinct "Detailed Account" name,
///     with each Sub-Item becoming a BankAccount under the bank's ledger node.
///   Â· Acc. NO 311 rows    -> Customers; the receivable leaf becomes the
///     customer's TR account, while WIP (511) and Advance Payments (312)
///     children are linked when present or created on the fly.
///   Â· Acc. NO 112 rows    -> Suppliers.
///
/// Every table is only seeded while it is still empty, so re-running is safe.
/// </summary>
public static class FinanceSeeder
{
    public static async Task SeedAsync(AppDbContext dbContext, CancellationToken cancellationToken = default)
    {
        await SeedBanksAsync(dbContext, cancellationToken);
        await SeedCustomersAsync(dbContext, cancellationToken);
        await SeedSuppliersAsync(dbContext, cancellationToken);
    }

    private static async Task SeedBanksAsync(AppDbContext dbContext, CancellationToken ct)
    {
        if (await dbContext.Banks.AnyAsync(ct))
        {
            return;
        }

        var accounts = await dbContext.Accounts.AsNoTracking().ToListAsync(ct);
        var level3 = accounts.Where(a => a.Level == 3).ToDictionary(a => (a.Code, a.Name));
        var leavesByParent = accounts
            .Where(a => a.Level == 4 && a.PearntAccountId is not null)
            .GroupBy(a => a.PearntAccountId!.Value)
            .ToDictionary(g => g.Key, g => g.ToList());

        foreach (var group in ChartOfAccountsSeeder.ReadChart()
                     .Where(r => r.AccNo.Trim() == "211")
                     .GroupBy(r => r.Detailed.Trim()))
        {
            var bankName = group.Key;

            // The chart seeder names split bank nodes after their Detailed name.
            if (!level3.TryGetValue((211, bankName), out var ledger))
            {
                continue;
            }

            var bank = new Bank { Name = bankName, AccountId = ledger.Id };
            await dbContext.Banks.AddAsync(bank, ct);

            foreach (var row in group)
            {
                var itemName = string.IsNullOrEmpty(row.SubItem) ? bankName : row.SubItem.Trim();
                var leaf = leavesByParent.TryGetValue(ledger.Id, out var children)
                    ? children.FirstOrDefault(c => c.Name == itemName)
                    : null;

                if (leaf is null)
                {
                    continue;
                }

                await dbContext.BankAccounts.AddAsync(new BankAccount
                {
                    Name = itemName,
                    Balance = 0m,
                    BankId = bank.Id,
                    AccountId = leaf.Id,
                }, ct);
            }
        }

        await dbContext.SaveChangesAsync(ct);
    }

    private static async Task SeedCustomersAsync(AppDbContext dbContext, CancellationToken ct)
    {
        if (await dbContext.Set<Customer>().AnyAsync(ct))
        {
            return;
        }

        var accounts = await dbContext.Accounts.ToListAsync(ct);

        var trNode = accounts.FirstOrDefault(a => a.Code == 311 && a.Level == 3);
        var wipNode = accounts.FirstOrDefault(a => a.Code == 511 && a.Level == 3);
        var advanceNode = accounts.FirstOrDefault(a => a.Code == 312 && a.Level == 3);

        if (trNode is null)
        {
            return;
        }

        var usedEmails = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var index = 0;

        foreach (var row in ChartOfAccountsSeeder.ReadChart().Where(r => r.AccNo.Trim() == "311"))
        {
            index++;
            var customerName = row.SubItem.Trim();
            if (string.IsNullOrEmpty(customerName))
            {
                continue;
            }

            // The receivable leaf seeded from this very row is the TR account.
            var tr = accounts.FirstOrDefault(a =>
                a.PearntAccountId == trNode.Id &&
                a.Name == customerName &&
                int.Parse(row.SubItemNo) == a.Code)
                ?? accounts.FirstOrDefault(a => a.PearntAccountId == trNode.Id && a.Name == customerName);

            var wip = wipNode is null ? null : await FindOrCreateChildAsync(dbContext, accounts, wipNode, customerName, AccountType.Assets, ct);
            var advance = advanceNode is null ? null : await FindOrCreateChildAsync(dbContext, accounts, advanceNode, customerName, AccountType.Liabilities, ct);

            var email = UniqueEmail("c", index, customerName, usedEmails);

            await dbContext.Set<Customer>().AddAsync(new Customer
            {
                Name = customerName,
                Email = email,
                PhoneNumber = string.Empty,
                Address = string.Empty,
                TRAccountId = tr?.Id ?? Guid.Empty,
                WIPAccountId = wip?.Id ?? Guid.Empty,
                AdvancePaymentAccountId = advance?.Id ?? Guid.Empty,
            }, ct);
        }

        await dbContext.SaveChangesAsync(ct);
    }

    private static async Task SeedSuppliersAsync(AppDbContext dbContext, CancellationToken ct)
    {
        if (await dbContext.Set<Supplier>().AnyAsync(ct))
        {
            return;
        }

        var usedEmails = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var index = 0;

        foreach (var row in ChartOfAccountsSeeder.ReadChart().Where(r => r.AccNo.Trim() == "112"))
        {
            index++;
            var supplierName = row.SubItem.Trim();
            if (string.IsNullOrEmpty(supplierName))
            {
                continue;
            }

            await dbContext.Set<Supplier>().AddAsync(new Supplier
            {
                Name = supplierName,
                Email = UniqueEmail("s", index, supplierName, usedEmails),
                PhoneNumber = string.Empty,
                Amount = 0m,
            }, ct);
        }

        await dbContext.SaveChangesAsync(ct);
    }

    /// Finds a child of <paramref name="parent"/> by name or creates and tracks it
    /// using the workbook's next-code convention.
    private static async Task<Account> FindOrCreateChildAsync(
        AppDbContext dbContext, List<Account> accounts, Account parent, string name, AccountType type, CancellationToken ct)
    {
        var existing = accounts.FirstOrDefault(a => a.PearntAccountId == parent.Id && a.Name == name);
        if (existing is not null)
        {
            return existing;
        }

        var nextCode = accounts
            .Where(a => a.PearntAccountId == parent.Id)
            .Select(a => a.Code)
            .DefaultIfEmpty(0)
            .Max() + 10 * (parent.Level + 1);

        var child = new Account
        {
            Name = name,
            Code = nextCode,
            Level = parent.Level + 1,
            IsLeaf = true,
            Type = type,
            PearntAccountId = parent.Id,
        };

        parent.IsLeaf = false;
        dbContext.Accounts.Add(child);
        await dbContext.SaveChangesAsync(ct);
        accounts.Add(child);
        return child;
    }

    private static string UniqueEmail(string prefix, int index, string name, HashSet<string> used)
    {
        var slug = new string(name
            .Where(char.IsAsciiLetterOrDigit)
            .Take(18)
            .ToArray());

        var email = $"{prefix}{index}.{(slug.Length > 0 ? slug.ToLowerInvariant() : "seed")}@chart.local";
        while (!used.Add(email))
        {
            email = $"{prefix}{index}.{Random.Shared.Next(1000, 9999)}@chart.local";
        }

        return email;
    }
}
