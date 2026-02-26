using Microsoft.EntityFrameworkCore;
namespace JobFinder.Entities.Admininstation.Models
{
    [Index(nameof(Name), IsUnique = true)]
    public class DbRole
    {
        public int Id { get; set; } 
        public string Name { get; set; } = default!;
        public string? Description { get; set; } = default!;
    }
}
