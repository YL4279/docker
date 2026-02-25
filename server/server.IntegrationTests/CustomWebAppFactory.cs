using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using server;
using server.DAL;
using System.Linq;
using server.Models;

namespace server.IntegrationTests
{
    public class CustomWebAppFactory : WebApplicationFactory<Program>
    {
        private readonly SqliteConnection _connection;

        public CustomWebAppFactory()
        {
            _connection = new SqliteConnection("DataSource=:memory:");
            _connection.Open();
        }

        protected override void ConfigureWebHost(Microsoft.AspNetCore.Hosting.IWebHostBuilder builder)
        {
            builder.ConfigureServices(services =>
            {
                // Remove existing DbContext registration
                var descriptor = services.SingleOrDefault(d => d.ServiceType == typeof(DbContextOptions<ChineseSaleContext>));
                if (descriptor != null) services.Remove(descriptor);

                // Remove any AutoMapper registrations added by Program to avoid scanning unrelated assemblies
                var autoMapperDescriptors = services.Where(d =>
                    (d.ServiceType != null && d.ServiceType.Namespace != null && d.ServiceType.Namespace.StartsWith("AutoMapper")) ||
                    (d.ImplementationType != null && d.ImplementationType.Namespace != null && d.ImplementationType.Namespace.StartsWith("AutoMapper"))
                ).ToList();

                foreach (var d in autoMapperDescriptors)
                {
                    services.Remove(d);
                }

                services.AddDbContext<ChineseSaleContext>(options =>
                {
                    options.UseSqlite(_connection);
                });

                // Register AutoMapper explicitly for the server assembly only (avoid AppDomain scanning)
                services.AddAutoMapper(typeof(server.ChineseSaleProfile).Assembly);

                // Build the service provider and ensure DB is created
                var sp = services.BuildServiceProvider();
                using (var scope = sp.CreateScope())
                {
                    var db = scope.ServiceProvider.GetRequiredService<ChineseSaleContext>();
                    db.Database.EnsureCreated();

                    // Seed admin if missing
                    if (!db.Users.Any(u => u.Role == server.Models.Role.Manager))
                    {
                        db.Users.Add(new server.Models.User
                        {
                            FirstName = "Admin",
                            LastName = "Manager",
                            Email = "admin@admin.com",
                            Phone = "0500000000",
                            Role = server.Models.Role.Manager,
                            Password = BCrypt.Net.BCrypt.HashPassword("12345678")
                        });
                        try { db.SaveChanges(); } catch { /* ignore seeding errors */ }
                    }

                    // Seed a default category to avoid FK issues when creating gifts in tests
                    if (!db.Categories.Any())
                    {
                        db.Categories.Add(new Category
                        {
                            Name = "General"
                        });
                        try { db.SaveChanges(); } catch { /* ignore seeding errors */ }
                    }

                    // Seed a default donor to avoid needing to POST donor in tests
                    if (!db.Donors.Any())
                    {
                        db.Donors.Add(new Donor
                        {
                            FirstName = "Seed",
                            LastName = "Donor",
                            Email = "seed.donor@example.com",
                            Phone = "0501111222",
                            IdentityNumber = "000000000",
                            Address = "Test Address"
                        });
                        try { db.SaveChanges(); } catch { /* ignore seeding errors */ }
                    }
                }
            });
        }

        protected override void Dispose(bool disposing)
        {
            base.Dispose(disposing);
            try
            {
                _connection?.Close();
                _connection?.Dispose();
            }
            catch { }
        }

        // Helper to return the seeded donor id
        public int GetSeededDonorId()
        {
            using var scope = Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<ChineseSaleContext>();
            var donor = db.Donors.FirstOrDefault();
            return donor?.Id ?? 0;
        }

        // Ensure a donor exists, create if missing, and return its id
        public int EnsureSeededDonor()
        {
            using var scope = Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<ChineseSaleContext>();
            var donor = db.Donors.FirstOrDefault();
            if (donor != null) return donor.Id;

            var newDonor = new Donor
            {
                FirstName = "Seed",
                LastName = "Donor",
                Email = $"seed.donor.{Guid.NewGuid()}@example.com",
                Phone = "0501111222",
                IdentityNumber = Guid.NewGuid().ToString().Replace("-", "").Substring(0,9),
                Address = "Test Address"
            };
            db.Donors.Add(newDonor);
            try
            {
                db.SaveChanges();
            }
            catch
            {
                // If save fails, try to fetch existing donor
                donor = db.Donors.FirstOrDefault();
                if (donor != null) return donor.Id;
                throw;
            }
            return newDonor.Id;
        }
    }
}
