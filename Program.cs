using DomiCommerce.API.Data;
using Microsoft.EntityFrameworkCore;

namespace DomiCommerce.API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // 1. Configure services (Dependency Injection)
            builder.Services.AddControllers();
            builder.Services.AddDbContext<AppDbContext>(options =>
                options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

            // 2. Build the app
            var app = builder.Build();

            // 3. Configure middleware (HTTP pipeline)
            app.UseHttpsRedirection();
            app.UseAuthorization();
            app.MapControllers();

            // 4. Run the app
            app.Run();
        }
    }
}
