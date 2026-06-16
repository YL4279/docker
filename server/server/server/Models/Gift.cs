using server.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace server.Models
{
    public class Gift
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "שדה חובה")]
        [MaxLength(50, ErrorMessage = "שם לא יכול להיות יותר מ-50 תווים")]
        [MinLength(2, ErrorMessage = "שם המתנה חייב להכיל לפחות 2 תווים")]
        public string? Name { get; set; }



        [Required(ErrorMessage = "שדה חובה")]
        [StringLength(500, ErrorMessage = "התיאור ארוך מדי")]
        public string? Description { get; set; }


        [Required(ErrorMessage = "חובה להוסיף תמונה למתנה")]
        public string? Image { get; set; }


        [Required(ErrorMessage = "חובה לשייך תורם למתנה")]
        public int DonorId { get; set; }
        [ForeignKey("DonorId")]
        public Donor? Donor { get; set; }


        [Required(ErrorMessage = "חובה להזין את שווי המתנה")]
        [Range(1, 1000000, ErrorMessage = "שווי המתנה חייב להיות מספר חיובי")]
        public int Price { get; set; } ///??????????


        [Required(ErrorMessage = "חובה להזין מחיר לכרטיס הגרלה")]
        [Range(1, 100, ErrorMessage = "₪ מחיר כרטיס חייב להיות בין 1 ל-100 ")]
        public int TicketPrice { get; set; }



        [Required(ErrorMessage = "חובה לבחור קטגוריה")]
        public int CategoryId { get; set; }

        [ForeignKey("CategoryId")]
        public Category? Category { get; set; }


        public ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();

        public int? WinnerId { get; set; }
        [ForeignKey("WinnerId")]
        public User? Winner { get; set; }


        [NotMapped]
        public int TicketsCount => Tickets?.Count() ?? 0;
    }
}




