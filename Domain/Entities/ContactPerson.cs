using Microsoft.EntityFrameworkCore;

namespace BrilliantSystem.Domain.Entities
{
    [Owned]
    public class ContactPerson
    {
        public string? Name { get; set; }
        public string? Title { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Email { get; set; }
    }
}