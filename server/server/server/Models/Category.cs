using System.ComponentModel.DataAnnotations;

namespace server.Models
{
    public class Category
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "שם הקטגוריה הוא שדה חובה")]
        [MaxLength(30)]
        public string? Name { get; set; }

        // קשר הפוך - רשימת המתנות השייכות לקטגוריה זו
        public ICollection<Gift> Gifts { get; set; } = new List<Gift>();
    }
}
