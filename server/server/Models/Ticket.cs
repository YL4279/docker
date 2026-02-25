using server.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace server.Models
{
    public class Ticket
    {
        public int Id { get; set; }


        [Required(ErrorMessage = "חובה לבחור מתנה עבור הכרטיס")]
        public int GiftId { get; set; }
        [ForeignKey("GiftId")]
        public Gift? Gift { get; set; }

        [Required(ErrorMessage = "חובה לקשר את הרכישה למשתמש")]
        public int BuyerId { get; set; }
        [ForeignKey("BuyerId")]
        public User? Buyer { get; set; }


        [Required]
        [Range(1, 100)]
        public int Quantity { get; set; } = 1;

        
        public bool IsPurchased { get; set; } = false;

        [DataType(DataType.DateTime)]
        public DateTime? PurchaseDate { get; set; }
    }

    }
