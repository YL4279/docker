using System.ComponentModel.DataAnnotations;

namespace server.Models
{
    public class Donor
    {
        [Key]
        public int Id { get; set; }


        [Required]
        [StringLength(9)]
        [RegularExpression(@"^\d{9}$", ErrorMessage = "תעודת זהות חייבת להכיל 9 ספרות")]
        public string? IdentityNumber { get; set; }


        [Required(ErrorMessage = "שדה חובה")]
        [MaxLength(50, ErrorMessage = "שם פרטי לא יכול להכיל יותר מ-50 תווים")]
        public string? FirstName { get; set; }


        [Required(ErrorMessage = "שדה חובה")]
        [MaxLength(50, ErrorMessage = "שם משפחה לא יכול להכיל יותר מ-50 תווים")]
        public string? LastName { get; set; }


        [Required(ErrorMessage = "שדה חובה")]
        [EmailAddress(ErrorMessage = "כתובת אימייל לא תקינה")]
        public string? Email { get; set; }


        [Required(ErrorMessage = "שדה חובה")]
        [Phone(ErrorMessage = "מספר טלפון לא תקין")]
        public string? Phone { get; set; }


        [Required]
        public string? Address { get; set; }


        public ICollection<Gift> Donations { get; set; } = new List<Gift>();
        


    }
}
