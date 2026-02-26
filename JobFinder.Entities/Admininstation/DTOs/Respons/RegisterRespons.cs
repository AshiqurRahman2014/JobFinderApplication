
namespace JobFinder.Entities.Admininstation.DTOs.Respons
{
    public class RegisterRespons
    {
        public int Id { get; set; }
        public int RoleId { get; set; }
        public string? DisplayName { get; set; }
        public string UserName { get; set; } = default!;
        public string Email { get; set; } = default!;
    }
}
