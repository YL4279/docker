using server.Models;
using Microsoft.EntityFrameworkCore;

namespace server.DAL
{
    public class ChineseSaleContext: DbContext
    {
        public DbSet<User> Users { get; set; }
        public DbSet<Gift> Gifts { get; set; }
        public DbSet<Ticket> Tickets { get; set; }
        public DbSet<Donor> Donors { get; set; }
        public DbSet<Category> Categories { get; set; }

        public ChineseSaleContext(DbContextOptions<ChineseSaleContext> options):base(options)
        {    
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>()
                .Property(u => u.Role)
                .HasConversion<string>();

            // הגדרת הקשר בין מתנה לקטגוריה
            modelBuilder.Entity<Gift>()
            .HasOne(g => g.Category)
            .WithMany(c => c.Gifts)
            .HasForeignKey(g => g.CategoryId)
            .OnDelete(DeleteBehavior.Restrict); // prevent cascade delete of gifts when category is deleted

            // הגדרת הקשר בין מתנה לתורם
            modelBuilder.Entity<Gift>()
            .HasOne(g => g.Donor)      
            .WithMany(d => d.Donations)  
            .HasForeignKey(g => g.DonorId) 
            .OnDelete(DeleteBehavior.Restrict); 

            // הגדרת הקשר בין כרטיס למשתמש
            modelBuilder.Entity<Ticket>()
                .HasOne(t => t.Buyer)
                .WithMany(u => u.Tickets)
                .HasForeignKey(t => t.BuyerId)
                .OnDelete(DeleteBehavior.Restrict);

            // הגדרת הקשר בין כרטיס למתנה
            modelBuilder.Entity<Ticket>()
                .HasOne(t => t.Gift)
                .WithMany(g => g.Tickets)
                .HasForeignKey(t => t.GiftId)
                .OnDelete(DeleteBehavior.Restrict);

            // הגדרת הקשר בין מתנה למשתמש כמנצח
            modelBuilder.Entity<Gift>()
                .HasOne(g => g.Winner)
                .WithMany()
                .HasForeignKey(g => g.WinnerId)
                .OnDelete(DeleteBehavior.Restrict);

            base.OnModelCreating(modelBuilder);
        }

    }
}
