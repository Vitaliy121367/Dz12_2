using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Dz12
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Настройка строки подключения к базе данных
            builder.Services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

            // Добавление Identity с настройками
            builder.Services.AddDefaultIdentity<IdentityUser>(options =>
            {
                options.SignIn.RequireConfirmedAccount = true; // Требовать подтверждения аккаунта
                // Дополнительные настройки Identity можно добавить здесь
                options.Password.RequireDigit = true;
                options.Password.RequiredLength = 6;
                options.Password.RequireLowercase = true;
                options.Password.RequireNonAlphanumeric = true;
                options.Password.RequireUppercase = true;
            })
            .AddEntityFrameworkStores<ApplicationDbContext>() // Использовать ApplicationDbContext для хранения данных Identity
            .AddDefaultTokenProviders(); // Добавление провайдеров токенов по умолчанию

            // Настройка MVC
            builder.Services.AddControllersWithViews();

            // Добавление поддержки сессий и куки
            builder.Services.AddSession(options =>
            {
                options.IdleTimeout = TimeSpan.FromMinutes(20); // Время жизни сессии
                options.Cookie.HttpOnly = true; // Защита от JavaScript
                options.Cookie.IsEssential = true; // Обязательные куки
            });

            var app = builder.Build();

            // Настройка промежуточного ПО
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }
            else
            {
                app.UseDeveloperExceptionPage(); // Для разработки
            }

            app.UseHttpsRedirection(); // Перенаправление на HTTPS
            app.UseStaticFiles(); // Статические файлы
            app.UseRouting(); // Настройка маршрутизации

            // Включение сессий
            app.UseSession();

            // Включение аутентификации и авторизации
            app.UseAuthentication();
            app.UseAuthorization();

            // Настройка маршрутов
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=NewsArticles}/{action=Index}/{id?}");

            // Подключение Razor Pages для Identity
            app.MapRazorPages();

            app.Run();
        }



    }
}
