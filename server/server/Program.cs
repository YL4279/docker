using AutoMapper;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using server;
using server.BLL;
using server.BLL.Interface;
using server.DAL;
using server.DAL.Interface;
using server.Middleware;
using Serilog;
using System.Text;
using System.Text.Json.Serialization;

// Configure Serilog
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(new ConfigurationBuilder()
        .SetBasePath(Directory.GetCurrentDirectory())
        .AddJsonFile("appsettings.json")
        .Build())
    .CreateLogger();

try
{
    Log.Information("Starting ChineseSale Web API");

    var builder = WebApplication.CreateBuilder(args);

    // Replace default logging with Serilog
    builder.Host.UseSerilog();

    builder.Logging.AddConsole();
    

    builder.Services.AddCors(options =>
    {
        options.AddPolicy("CorsPolicy", policy =>
        {
            policy.WithOrigins(
                    "http://localhost:4200",      // Angular HTTP
                    "https://localhost:4200",     // Angular HTTPS
                    "http://localhost:7263",      // API HTTP
                    "https://localhost:7263",     // API HTTPS (for Swagger)
                    "http://localhost:61863",     
                    "http://localhost:50391",
                    "http://localhost:5000"       // API HTTP fallback
                  )
                  .AllowAnyHeader()
                  .AllowAnyMethod()
                  .AllowCredentials();  // Important for authentication
        });
    });

    var jwtKey = builder.Configuration["Jwt:Key"]
             ?? throw new InvalidOperationException("JWT Key is missing in configuration");
    var jwtIssuer = builder.Configuration["Jwt:Issuer"];
    var jwtAudience = builder.Configuration["Jwt:Audience"];


    builder.Services.AddAuthentication(options =>
    {
        // הגדרה שהשרת משתמש ב-JWT כברירת מחדל לאימות (Authentication)
        options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
        // הגדרה שהשרת משתמש ב-JWT כברירת מחדל לאתגר משתמשים (Challenge)
        options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    })
        .AddJwtBearer(options =>
        {
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                ValidIssuer = jwtIssuer,
                ValidAudience = jwtAudience,
                // הפיכת המפתח הסודי למפתח הצפנה אמיתי  
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
                ClockSkew = TimeSpan.Zero
            };
        });

    var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
    if (string.IsNullOrEmpty(connectionString)) 
        throw new Exception("Connection string 'DefaultConnection' not found.");

    // Add services to the container.

    builder.Services.AddDbContext<ChineseSaleContext>(options =>
        options.UseSqlServer(connectionString));

    // Configure Redis Cache
    var redisConnectionString = builder.Configuration["Redis:ConnectionString"] ?? "localhost:6379";
    builder.Services.AddStackExchangeRedisCache(options =>
    {
        options.Configuration = redisConnectionString;
        options.InstanceName = "ChineseSale_";
    });
    Log.Information($"Redis configured with connection: {redisConnectionString}");

    //user
    builder.Services.AddScoped<IUserDAL, UserDAL>();
    builder.Services.AddScoped<IUserService, UserService>();
    builder.Services.AddScoped<ITokenService, TokenService>();

    //donor
    builder.Services.AddScoped<IDonorDAL, DonorDAL>();
    builder.Services.AddScoped<IDonorService, DonorService>();

    //category
    builder.Services.AddScoped<ICategoryDAL, CategoryDAL>();
    builder.Services.AddScoped<ICategoryService, CategoryService>();

    //gift
    builder.Services.AddScoped<IGiftDAL, GiftDAL>();
    builder.Services.AddScoped<IGiftService, GiftService>();

    //ticket
    builder.Services.AddScoped<ITicketDAL, TicketDAL>();

    //cart (shopping cart service)
    builder.Services.AddScoped<ICartService, CartService>();

    //purchase
    builder.Services.AddScoped<IPurchaseService, PurchaseService>();

    //email
    builder.Services.AddScoped<IEmailService, EmailService>();

    builder.Services.AddLogging();
    // Register AutoMapper using the application's profile assembly only to avoid scanning all AppDomain assemblies
    builder.Services.AddAutoMapper(typeof(ChineseSaleProfile).Assembly);
    builder.Services.AddControllers();
    builder.Services.AddControllers().AddJsonOptions(x =>
        x.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles);
    
   
    builder.Services.AddEndpointsApiExplorer();

    //builder.Services.AddSwaggerGen();


    //  הוספת Swagger עם תמיכה ב-JWT (כפתור מנעול) נח בשביל זמן פיתוח
    builder.Services.AddSwaggerGen(option =>
    {
        option.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
        {
            In = Microsoft.OpenApi.Models.ParameterLocation.Header,
            Description = "Please enter a valid token",
            Name = "Authorization",
            Type = Microsoft.OpenApi.Models.SecuritySchemeType.Http,
            BearerFormat = "JWT",
            Scheme = "Bearer"
        });

        option.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
        {
            {
                new Microsoft.OpenApi.Models.OpenApiSecurityScheme
                {
                    Reference = new Microsoft.OpenApi.Models.OpenApiReference
                    {
                        Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                        Id = "Bearer"
                    }
                },
                new string[] { }
            }
        });
    });

    var app = builder.Build();

    // Configure the HTTP request pipeline.
    if (app.Environment.IsDevelopment())
    {
        app.UseSwagger();
        app.UseSwaggerUI();
    }

    // Enable HTTPS redirection
    app.UseHttpsRedirection();

    // Middleware order is critical:
    // 1. UseRouting (implicit when using MapControllers)
    // 2. UseCors (must be after routing, before auth)
    // 3. UseAuthentication
    // 4. UseAuthorization
    app.UseRouting();
    app.UseCors("CorsPolicy");

    // הוספת Middleware לטיפול באירועים חריגים (Exceptions) בצורה מרכזית ואחידה
    app.UseMiddleware<ExceptionHandlingMiddleware>();

    app.UseAuthentication();
    app.UseAuthorization();

    app.MapControllers();

    // יצירת Scope כדי לקבל גישה ל-DbContext
    using (var scope = app.Services.CreateScope())
    {
        var services = scope.ServiceProvider;
        try
        {
            var context = services.GetRequiredService<ChineseSaleContext>();
            context.Database.EnsureCreated();

            // יצירת משתמש מנהל אם לא קיים
            if (!context.Users.Any(u => u.Role == server.Models.Role.Manager))
            {
                Log.Information("Seeding default manager user...");
                var manager = new server.Models.User
                {
                    FirstName = "Admin",
                    LastName = "Manager",
                    Email = "admin@admin.com",
                    Phone = "0500000000",
                    Role = server.Models.Role.Manager,
                    Password = BCrypt.Net.BCrypt.HashPassword("12345678")
                };
                context.Users.Add(manager);
                context.SaveChanges();
            }
        }
        catch (Exception ex)
        {
            Log.Error(ex, "An error occurred while seeding the database.");
        }
    }

    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Application start-up failed");
    throw;
}
finally
{
    Log.CloseAndFlush();
}
