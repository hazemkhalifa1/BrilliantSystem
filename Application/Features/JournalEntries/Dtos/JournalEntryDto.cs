using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Enums;
using System.Linq.Expressions;

namespace BrilliantSystem.Application.Features.JournalEntries.Dtos
{
    public class JournalEntryDto
    {
        public Guid Id { get; set; }
        public int EntryNumber { get; set; }
        public DateOnly Date { get; set; }
        public string Description { get; set; } = null!;
        public int DocNum { get; set; }
        public JournalEntrySource SourceType { get; set; }
        public Guid? SourceId { get; set; }
        public DateTime? PostedAt { get; set; }
        public string? PostedByUserName { get; set; }
        public IReadOnlyCollection<JournalEntryLineDto> Lines { get; set; } = new List<JournalEntryLineDto>();

        public static Expression<Func<JournalEntry, JournalEntryDto>> ToDto =>
            j => new JournalEntryDto
            {
                Id = j.Id,
                EntryNumber = j.EntryNumber,
                Date = j.Date,
                Description = j.Description,
                DocNum = j.DocNum,
                SourceType = j.SourceType,
                PostedByUserName = j.CreatedByUser.FirstName,
                Lines = j.Lines.Select(l => new JournalEntryLineDto
                {
                    Id = l.Id,
                    AccountId = l.AccountId,
                    AccountName = l.Account.Name,
                    CreditAmount = l.CreditAmount,
                    DebitAmount = l.DebitAmount,
                    Description = l.Description
                }).ToList()
            };
    }
}
