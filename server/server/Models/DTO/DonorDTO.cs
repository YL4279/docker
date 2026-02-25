using System.ComponentModel.DataAnnotations;

namespace server.Models.DTO
{
    public class DonorDTO
    {
        public int Id { get; set; }
        public string? IdentityNumber { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }


        [Required(ErrorMessage = "אימייל הוא שדה חובה")]
        [EmailAddress(ErrorMessage = "פורמט אימייל לא תקין")]
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public string? Address { get; set; }
        public IEnumerable<DonorGiftDTO> Donations { get; set; } = new List<DonorGiftDTO>();
    }
}
