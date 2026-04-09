using Microsoft.EntityFrameworkCore;
using SunwinClone.Data; // nhớ đúng namespace của bạn
using Microsoft.EntityFrameworkCore;
using SunwinClone.Data;

namespace SunwinClone
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // =========================
            // ADD SERVICES
            // =========================
            builder.Services.AddControllersWithViews();

            // 🔥 KẾT NỐI DATABASE
            builder.Services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

            // 🔥 SESSION (GIỮ LOGIN)
            builder.Services.AddSession();

            var app = builder.Build();

            // =========================
            // PIPELINE
            // =========================
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            // 🔥 SESSION PHẢI ĐẶT TRƯỚC Authorization
            app.UseSession();

            app.UseAuthorization();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            app.Run();
            builder.Services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
            builder.Services.AddSession();
            app.UseSession();
        }
    }
}