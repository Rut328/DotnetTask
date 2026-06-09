using Microsoft.EntityFrameworkCore;
using Backend.Infrastructure;
using Backend.Infrastructure.Services;
using Backend.Core.Hubs; // חשוב להוסיף את ה-using הזה

namespace Backend
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // 1. הגדרת CORS
            builder.Services.AddCors(options => {
                options.AddDefaultPolicy(policy =>
                    policy.AllowAnyOrigin()
                          .AllowAnyMethod()
                          .AllowAnyHeader());
            });

            // 2. רישום שירותים
            builder.Services.AddDbContext<AppDbContext>();
            builder.Services.AddScoped<AuctionService>();
            builder.Services.AddSignalR(); // הוספת תמיכה ב-SignalR

            builder.Services.AddControllers();
            builder.Services.AddOpenApi();
            builder.Services.AddSwaggerGen();

            var app = builder.Build();

            // 4. עדכון ה-Database
            using (var scope = app.Services.CreateScope())
            {
                var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                context.Database.Migrate();
            }

            // 5. הגדרות Middleware
            app.UseSwagger();
            app.UseSwaggerUI();
            app.UseCors();
            app.UseHttpsRedirection();
            app.UseAuthorization();

            app.MapControllers();

            // הגדרת נתיב ה-Hub (כאן האנגולר יתחבר)
            app.MapHub<AuctionHub>("/auctionHub");

            app.Run();
        }
    }
}