using System.Text;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace BrilliantSystem.Infrastructure.Persistence;

/// <summary>
/// Seeds the Chart of Accounts hierarchy from an embedded CSV export of the
/// CHART workbook. The workbook is organised as four levels:
///
///   1. Main Account      (Acc. NO3)  e.g. Assets, Liabilities, ...
///   2. Sub-Account       (Acc. NO2)  e.g. Current assets
///   3. Detailed Account  (Acc. NO)   e.g. Trade Receivables
///   4. Sub-Items         (Sub-Item No) the leaf accounts
///
/// A level-3 group containing a single row is treated as a leaf account
/// itself (no redundant child is created). Codes are preserved from the
/// source workbook so they stay consistent with the printed chart.
/// </summary>
public static class ChartOfAccountsSeeder
{
    private const string ResourceName = "BrilliantSystem.Infrastructure.SeedData.Chart.csv";

    internal sealed record ChartRow(
        string SubItemNo, string SubItem, string AccNo, string Detailed,
        string AccNo2, string SubAccount, string AccNo3, string MainAccount);

    public static async Task SeedAsync(AppDbContext dbContext, CancellationToken cancellationToken = default)
    {
        if (await dbContext.Accounts.AnyAsync(cancellationToken))
        {
            return;
        }

        var rows = ReadChart();
        if (rows.Count == 0)
        {
            return;
        }

        var accounts = new List<Account>();

        foreach (var main in rows.GroupBy(r => (Key: r.AccNo3, Name: r.MainAccount.Trim())))
        {
            var type = MapType(main.Key.Name);
            var mainAccount = NewAccount(main.Key.Name, int.Parse(main.Key.Key), 1, type);
            accounts.Add(mainAccount);

            foreach (var sub in main.GroupBy(r => (Key: r.AccNo2, Name: r.SubAccount.Trim())))
            {
                var subAccount = NewAccount(sub.Key.Name, int.Parse(sub.Key.Key), 2, type, mainAccount.Id);
                accounts.Add(subAccount);

                foreach (var detail in sub.GroupBy(r => r.AccNo))
                {
                    var detailRows = detail.ToList();
                    var baseName = DetailGroupName(detailRows);

                    // Bank groups (Acc. NO 211) hold several distinct banks that
                    // share the same printed code. Each bank becomes its own
                    // level-3 account so Bank / BankAccount records can hang off it.
                    if (detail.Key.Trim() == "211")
                    {
                        foreach (var bankGroup in detailRows.GroupBy(r => r.Detailed.Trim()))
                        {
                            var bankNode = NewAccount(bankGroup.Key, int.Parse(detail.Key), 3, type, subAccount.Id);
                            accounts.Add(bankNode);

                            foreach (var row in bankGroup)
                            {
                                accounts.Add(NewAccount(
                                    string.IsNullOrEmpty(row.SubItem) ? row.Detailed.Trim() : row.SubItem.Trim(),
                                    int.Parse(row.SubItemNo),
                                    4,
                                    type,
                                    bankNode.Id,
                                    isLeaf: true));
                            }
                        }

                        continue;
                    }

                    if (detailRows.Count == 1)
                    {
                        accounts.Add(NewAccount(baseName, int.Parse(detail.Key), 3, type, subAccount.Id, isLeaf: true));
                        continue;
                    }

                    var detailAccount = NewAccount(baseName, int.Parse(detail.Key), 3, type, subAccount.Id);
                    accounts.Add(detailAccount);

                    foreach (var row in detailRows)
                    {
                        accounts.Add(NewAccount(
                            LeafName(row, detailRows),
                            int.Parse(row.SubItemNo),
                            4,
                            type,
                            detailAccount.Id,
                            isLeaf: true));
                    }
                }
            }
        }

        await dbContext.Accounts.AddRangeAsync(accounts, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    private static Account NewAccount(
        string name, int code, int level, AccountType type,
        Guid? parentId = null, bool isLeaf = false)
        => new()
        {
            Name = name,
            Code = code,
            Level = level,
            Type = type,
            PearntAccountId = parentId,
            IsLeaf = isLeaf,
        };

    private static AccountType MapType(string mainAccountName)
        => mainAccountName switch
        {
            "Assets" => AccountType.Assets,
            "Liabilities" => AccountType.Liabilities,
            "Equity" => AccountType.Equity,
            "Revenue" => AccountType.Revenue,
            "Expenses" => AccountType.Expenses,
            _ => throw new InvalidOperationException($"Unknown main account: {mainAccountName}"),
        };

    /// <summary>
    /// Computes the level-3 node name for a group of rows that share the same
    /// Acc. NO. When every row carries the same Detailed name that name is
    /// used as-is, otherwise the common base (the text before " (" that is
    /// shared by all rows) is preferred.
    /// </summary>
    private static string DetailGroupName(List<ChartRow> rows)
    {
        var names = rows.Select(r => r.Detailed.Trim()).Distinct().ToList();
        if (names.Count == 1)
        {
            return names[0];
        }

        var baseNames = names.Select(StripParenthetical).Distinct().ToList();
        return baseNames.Count == 1 ? baseNames[0] : names[0];
    }

    private static string StripParenthetical(string name)
    {
        var open = name.LastIndexOf(" (", StringComparison.Ordinal);
        return open > 0 ? name[..open].Trim() : name;
    }

    /// <summary>
    /// Leaf name for a row that lives under a level-3 group. If the Detailed
    /// name already carries the sub-item (e.g. "Cash On Hand (EGP)") it is used
    /// as-is. In groups where the Detailed name repeats across rows (banks,
    /// receivable customers) it is combined with the Sub-Item to keep every
    /// leaf distinguishable.
    /// </summary>
    private static string LeafName(ChartRow row, List<ChartRow> siblings)
    {
        var detailed = row.Detailed.Trim();
        var subItem = row.SubItem.Trim();

        var uniqueDetails = siblings.Select(r => r.Detailed.Trim()).Distinct().Count();
        if (uniqueDetails == 1)
        {
            return string.IsNullOrEmpty(subItem) ? detailed : subItem;
        }

        if (string.IsNullOrEmpty(subItem))
        {
            return detailed;
        }

        return detailed.Contains($"({subItem})", StringComparison.OrdinalIgnoreCase)
            ? detailed
            : $"{detailed} ({subItem})";
    }

    internal static List<ChartRow> ReadChart()
    {
        var assembly = typeof(ChartOfAccountsSeeder).Assembly;
        using var stream = assembly.GetManifestResourceStream(ResourceName);
        if (stream is null)
        {
            return new List<ChartRow>();
        }

        using var reader = new StreamReader(stream, Encoding.UTF8);
        var rows = new List<ChartRow>();

        string? header = reader.ReadLine();
        if (header is null)
        {
            return rows;
        }

        string? line;
        while ((line = reader.ReadLine()) is not null)
        {
            if (string.IsNullOrWhiteSpace(line))
            {
                continue;
            }

            var fields = ParseLine(line);
            if (fields.Count < 8)
            {
                continue;
            }

            rows.Add(new ChartRow(
                fields[0].Trim(), fields[1].Trim(), fields[2].Trim(), fields[3].Trim(),
                fields[4].Trim(), fields[5].Trim(), fields[6].Trim(), fields[7].Trim()));
        }

        return rows;
    }

    private static List<string> ParseLine(string line)
    {
        var fields = new List<string>();
        var current = new StringBuilder();
        var inQuotes = false;

        for (var i = 0; i < line.Length; i++)
        {
            var c = line[i];
            if (inQuotes)
            {
                if (c == '"')
                {
                    if (i + 1 < line.Length && line[i + 1] == '"')
                    {
                        current.Append('"');
                        i++;
                    }
                    else
                    {
                        inQuotes = false;
                    }
                }
                else
                {
                    current.Append(c);
                }
            }
            else if (c == '"')
            {
                inQuotes = true;
            }
            else if (c == ',')
            {
                fields.Add(current.ToString());
                current.Clear();
            }
            else
            {
                current.Append(c);
            }
        }

        fields.Add(current.ToString());
        return fields;
    }
}