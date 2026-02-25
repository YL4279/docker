using AutoMapper;
using server.Models;
using server.Models.DTO;

namespace server
{
    public class ChineseSaleProfile : Profile
    {
        public ChineseSaleProfile()
        {

            // =========================
            // 1. User Mappings
            // =========================
            CreateMap<UserDTO, User>()
                .ForMember(dest => dest.Password, opt => opt.Ignore()) // אנו מצפינים סיסמה ידנית, לא מעתיקים ישירות
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.Role, opt => opt.Ignore())
                .ForMember(dest => dest.Tickets, opt => opt.Ignore());

            CreateMap<User, UserDTO>()
                .ForMember(dest => dest.Password, opt => opt.Ignore()); // לא מחזירים סיסמה לקליינט

            CreateMap<User, AuthUserDTO>();


            // =========================
            // 2. Gift Mappings
            // =========================

            // יצירת מתנה (מהקליינט לשרת)
            CreateMap<GiftDTO, Gift>()
                .ForMember(dest => dest.Category, opt => opt.Ignore())
                .ForMember(dest => dest.Donor, opt => opt.Ignore())
                // רשימות ואובייקטים שאין להם ייצוג ב-DTO בעת היצירה
                .ForMember(dest => dest.Tickets, opt => opt.Ignore())
                .ForMember(dest => dest.Winner, opt => opt.Ignore())
                .ForMember(dest => dest.WinnerId, opt => opt.Ignore());

            // שליפת מתנה (מהשרת לקליינט)
            CreateMap<Gift, GiftDTO>()
                // לוקחים את השם מתוך האובייקט הפנימי ושמים אותו בשדה שטוח ב-DTO
                .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category.Name))
                .ForMember(dest => dest.DonorName, opt => opt.MapFrom(src => src.Donor.FirstName + " " + src.Donor.LastName))
                .ForMember(dest => dest.WinnerName, opt => opt.MapFrom(src => src.Winner != null ? src.Winner.FirstName : null))
                .ForMember(dest => dest.ParticipantsCount, opt => opt.MapFrom(src => src.Tickets.Where(t => t.IsPurchased).Sum(t => t.Quantity)));


            // =========================
            // 3. Cart/Ticket Mappings
            // =========================

            // הוספה לסל (AddToCartDTO -> Ticket)
            CreateMap<AddToCartDTO, Ticket>()
                // מיפוי ה-ID שמגיע מה-DTO לשדה ה-Foreign Key ב-DB       
                .ForMember(dest => dest.GiftId, opt => opt.MapFrom(src => src.GiftId))
                // שדות שלא מגיעים מה-DTO
                .ForMember(dest => dest.BuyerId, opt => opt.Ignore())
                .ForMember(dest => dest.Id, opt => opt.Ignore())           // נוצר ב-DB
                .ForMember(dest => dest.Gift, opt => opt.Ignore())         // נטען ע"י EF לפי ה-ID
                .ForMember(dest => dest.Buyer, opt => opt.Ignore())        // נטען ע"י EF לפי ה-ID
                .ForMember(dest => dest.IsPurchased, opt => opt.Ignore())  // דיפולט false
                .ForMember(dest => dest.PurchaseDate, opt => opt.Ignore());// יקרה בעתיד

            // שליפת הסל (Ticket -> CartItemDTO)
            CreateMap<Ticket, CartItemDTO>()
                .ForMember(dest => dest.GiftName, opt => opt.MapFrom(src => src.Gift.Name))
                .ForMember(dest => dest.GiftImage, opt => opt.MapFrom(src => src.Gift.Image))
                .ForMember(dest => dest.PricePerTicket, opt => opt.MapFrom(src => src.Gift.TicketPrice))
                .ForMember(dest => dest.TotalPrice, opt => opt.MapFrom(src => src.Quantity * src.Gift.TicketPrice));


            // =========================
            // 4. Purchase Mappings (לניהול רכישות)
            // =========================
            CreateMap<Ticket, PurchaseDTO>()
                .ForMember(dest => dest.GiftName, opt => opt.MapFrom(src => src.Gift.Name))
                .ForMember(dest => dest.GiftImage, opt => opt.MapFrom(src => src.Gift.Image))
                .ForMember(dest => dest.BuyerName, opt => opt.MapFrom(src => src.Buyer.FirstName + " " + src.Buyer.LastName))
                .ForMember(dest => dest.BuyerEmail, opt => opt.MapFrom(src => src.Buyer.Email))
                .ForMember(dest => dest.BuyerPhone, opt => opt.MapFrom(src => src.Buyer.Phone))
                .ForMember(dest => dest.PricePerTicket, opt => opt.MapFrom(src => src.Gift.TicketPrice))
                .ForMember(dest => dest.TotalPrice, opt => opt.MapFrom(src => src.Quantity * src.Gift.TicketPrice));

            // =========================
            // 5. Category & Donor Mappings
            // =========================
            CreateMap<CategoryDTO, Category>()
                .ForMember(dest => dest.Gifts, opt => opt.Ignore()); // ב-DTO אין רשימת מתנות
            CreateMap<Category, CategoryDTO>();

            CreateMap<DonorDTO, Donor>()
                 .ForMember(dest => dest.Donations, opt => opt.Ignore());
            CreateMap<Donor, DonorDTO>();

            CreateMap<Gift, DonorGiftDTO>();
        }
    }
}