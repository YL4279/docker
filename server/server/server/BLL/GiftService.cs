using AutoMapper;
using server.BLL.Interface;
using server.DAL.Interface;
using server.Models;
using server.Models.DTO;
using server.Exceptions;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System.Drawing;

namespace server.BLL
{
    public class GiftService : IGiftService
    {
        private readonly IGiftDAL _giftDAL;
        private readonly IMapper _mapper;
        private readonly ITicketDAL _ticketDAL;
        private readonly IEmailService _emailService;
        private readonly ILogger<GiftService> _logger;
        
        public GiftService(IGiftDAL giftDAL, IMapper mapper, ITicketDAL ticketDAL,IEmailService emailService, ILogger<GiftService> logger)
        {
            _giftDAL = giftDAL;
            _mapper = mapper;
            _ticketDAL = ticketDAL;
            _emailService = emailService;
            _logger = logger;
            
            // Set EPPlus license context (required for EPPlus 5.0+)
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
        }
        
        public async Task<List<GiftDTO>> GetAdmin(string? name = null, string? donorName = null, int? purchaseCount = null, string? sortBy=null)
        {
            // שליפת הנתונים מה-DAL
            var gifts = await _giftDAL.GetAdmin(name, donorName, purchaseCount,sortBy);

            return _mapper.Map<List<GiftDTO>>(gifts);
        }
        
        public async Task<List<GiftDTO>> GetAll(string? category = null, int? ticketPrice = null)
        {
            // שליפת הנתונים מה-DAL
            var gifts = await _giftDAL.GetAll(category, ticketPrice);
            return _mapper.Map<List<GiftDTO>>(gifts);
        }
        public async Task<GiftDTO?> GetById(int id)
        {
            var gift = await _giftDAL.GetById(id);
            if(gift == null)
                throw new NotFoundException($"מתנה עם מזהה {id} לא נמצאה.");

            return _mapper.Map<GiftDTO>(gift);
        }
        public async Task<int> Post(GiftDTO giftDto)
        {

           if(giftDto == null)
                throw new ArgumentNullException(nameof(giftDto));

           var gift = _mapper.Map<Gift>(giftDto);
           return await _giftDAL.Post(gift);
        }
        public async Task<GiftDTO?> Put(int id, GiftDTO giftDto)
        {
            var existingGift = await _giftDAL.GetById(id);
            if (existingGift == null)
            {
                throw new NotFoundException($"לא ניתן לעדכן, מתנה {id} לא נמצאה.");
            }

            var giftToUpdate = _mapper.Map<Gift>(giftDto);
            giftToUpdate.Id = id; // וידוא שה-ID נשמר

            var updatedGift = await _giftDAL.Put(giftToUpdate);
            return _mapper.Map<GiftDTO>(updatedGift);
        }

        public async Task Delete(int id)
        {
            // 1. בדיקה האם המתנה קיימת
            var gift = await _giftDAL.GetById(id);
            if (gift == null)
            {
                throw new NotFoundException($"מתנה {id} לא נמצאה.");
            }

            // 2. בדיקה עסקית: האם היו רכישות למתנה זו?
            // לפי הדרישה: "א"א למחוק מתנה לאחר רכישה"
            bool hasPurchases = await _giftDAL.HasPurches(id);
            if (hasPurchases)
            {
                throw new BusinessException("לא ניתן למחוק מתנה שכבר נרכשו עבורה כרטיסים.");
            }

            // 3. ביצוע המחיקה
            await _giftDAL.Delete(id);
        }

        public async Task<GiftDTO> PerformRaffle(int giftId)
        {
            var gift = await _giftDAL.GetById(giftId);
            if (gift == null)
                throw new NotFoundException("המתנה לא נמצאה במערכת");

            if (gift.WinnerId != null)
                throw new BusinessException("ההגרלה למתנה זו כבר התקיימה!");

            var tickets = await _ticketDAL.GetLottoTickets(giftId);

            if (tickets == null || !tickets.Any())
                throw new BusinessException("לא נרכשו כרטיסים למתנה זו, לא ניתן לבצע הגרלה.");


            int totalTickets = tickets.Sum(t => t.Quantity);

            Random rand = new Random();
            int winningTicketNumber = rand.Next(1, totalTickets + 1);

            int currentCount = 0;
            User? winner = null;

            foreach (var ticket in tickets)
            {
                currentCount += ticket.Quantity;
                if (currentCount >= winningTicketNumber)
                {
                    winner = ticket.Buyer; 
                    break;
                }
            }

            if (winner == null) throw new InternalServerException("שגיאה בחישוב הזוכה");

            await _giftDAL.UpdateWinner(giftId, winner.Id);

            if (gift.Winner != null && !string.IsNullOrEmpty(gift.Winner.Email))
            {
                string subject = "מזל טוב! זכית במכירה הסינית! 🎉";
                string body = $@"
                    <div style='direction: rtl; text-align: right; font-family: Arial;'>
                        <h1>שלום {winner.FirstName},</h1>
                        <p style='font-size: 18px;'>שמחים להודיע לך שזכית בהגרלה על המתנה:</p>
                        <h2 style='color: blue;'>🎁 {gift.Name} 🎁</h2>
                        <p>המתנה ממתינה לך במשרדי הארגון.</p>
                        <br>
                        <p>בברכה,<br>צוות המכירה הסינית</p>
                    </div>";
                try
                {
                    await _emailService.SendEmail(gift.Winner.Email, subject, body);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, $"Failed to send email to winner: {gift.Winner.Email} for gift: {gift.Name}");
                }
            }

            var updatedGift = await _giftDAL.GetById(giftId);
            return _mapper.Map<GiftDTO>(updatedGift);
        }
        

        // יצירת דוח זוכים בפורמט Excel
        public async Task<byte[]> GenerateReport()
        {
            // 1. שליפת הנתונים
            var gifts = await _giftDAL.GetAll();

            using (var package = new ExcelPackage())
            {
                var worksheet = package.Workbook.Worksheets.Add("דוח זוכים");

                // RTL support
                worksheet.View.RightToLeft = true;

                // הגדרת כותרת ראשית
                worksheet.Cells["A1:F1"].Merge = true;
                worksheet.Cells["A1"].Value = $"דוח מסכם - מכירה סינית - {DateTime.Now:dd/MM/yyyy HH:mm}";
                worksheet.Cells["A1"].Style.Font.Size = 16;
                worksheet.Cells["A1"].Style.Font.Bold = true;
                worksheet.Cells["A1"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                worksheet.Cells["A1"].Style.Fill.PatternType = ExcelFillStyle.Solid;
                worksheet.Cells["A1"].Style.Fill.BackgroundColor.SetColor(Color.LightBlue);

                // כותרות עמודות
                worksheet.Cells["A3"].Value = "שם המתנה";
                worksheet.Cells["B3"].Value = "זוכה";
                worksheet.Cells["C3"].Value = "טלפון";
                worksheet.Cells["D3"].Value = "כמות כרטיסים";
                worksheet.Cells["E3"].Value = "הכנסות (₪)";
                worksheet.Cells["F3"].Value = "סטטוס";

                // עיצוב כותרות
                using (var range = worksheet.Cells["A3:F3"])
                {
                    range.Style.Font.Bold = true;
                    range.Style.Fill.PatternType = ExcelFillStyle.Solid;
                    range.Style.Fill.BackgroundColor.SetColor(Color.LightGray);
                    range.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    range.Style.Border.BorderAround(ExcelBorderStyle.Thin);
                }

                // מילוי נתונים
                int row = 4;
                decimal totalIncome = 0;

                foreach (var gift in gifts)
                {
                    var ticketsSold = gift.Tickets.Where(t => t.IsPurchased).Sum(t => t.Quantity);
                    var income = ticketsSold * gift.TicketPrice;
                    totalIncome += income;

                    worksheet.Cells[row, 1].Value = gift.Name;
                    
                    if (gift.Winner != null)
                    {
                        worksheet.Cells[row, 2].Value = $"{gift.Winner.FirstName} {gift.Winner.LastName}";
                        worksheet.Cells[row, 3].Value = gift.Winner.Phone;
                        worksheet.Cells[row, 6].Value = "בוצעה הגרלה ✓";
                        worksheet.Cells[row, 6].Style.Font.Color.SetColor(Color.Green);
                    }
                    else
                    {
                        worksheet.Cells[row, 2].Value = "טרם בוצעה הגרלה";
                        worksheet.Cells[row, 3].Value = "-";
                        worksheet.Cells[row, 6].Value = "ממתין להגרלה";
                        worksheet.Cells[row, 6].Style.Font.Color.SetColor(Color.Orange);
                    }

                    worksheet.Cells[row, 4].Value = ticketsSold;
                    worksheet.Cells[row, 5].Value = income;
                    worksheet.Cells[row, 5].Style.Numberformat.Format = "#,##0 ₪";

                    // גבולות לשורה
                    worksheet.Cells[row, 1, row, 6].Style.Border.BorderAround(ExcelBorderStyle.Thin);

                    row++;
                }

                // סיכום סופי
                row++; // שורה ריקה
                worksheet.Cells[row, 1].Value = "סה\"כ הכנסות כלליות:";
                worksheet.Cells[row, 1].Style.Font.Bold = true;
                worksheet.Cells[row, 2].Value = totalIncome;
                worksheet.Cells[row, 2].Style.Numberformat.Format = "#,##0 ₪";
                worksheet.Cells[row, 2].Style.Font.Bold = true;
                worksheet.Cells[row, 2].Style.Fill.PatternType = ExcelFillStyle.Solid;
                worksheet.Cells[row, 2].Style.Fill.BackgroundColor.SetColor(Color.Yellow);

                // התאמת רוחב עמודות
                worksheet.Column(1).Width = 25; // שם המתנה
                worksheet.Column(2).Width = 20; // זוכה
                worksheet.Column(3).Width = 15; // טלפון
                worksheet.Column(4).Width = 15; // כמות כרטיסים
                worksheet.Column(5).Width = 15; // הכנסות
                worksheet.Column(6).Width = 20; // סטטוס

                // החזרת הקובץ כ-byte array
                return package.GetAsByteArray();
            }
        }
    }
}
