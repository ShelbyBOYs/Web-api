using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Web_api.Services;

namespace Web_api
{
    public class Program
    {
        public static void Main(string[] args)
        {
            // 1. Створюємо "будівельник" додатку
            var builder = WebApplication.CreateBuilder(args);
            // 2. Реєструємо сервіси (що буде використовувати додаток)
            builder.Services.AddControllers();// підключає контролери

            builder.Services.AddEndpointsApiExplorer();// для Swagger
            builder.Services.AddSwaggerGen();// для Swagger
            builder.Services.AddSingleton<ImovieService, MovieService>();

            // 3. Створюємо додатокІ
            var app = builder.Build();
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger(); // включає Swagger  // генерує JSON опис API
                app.UseSwaggerUI(); // UI для Swagger // показує UI в браузері
            }
            // 5. Middleware (конвеєр обробки запитів)
            app.UseHttpsRedirection(); // перенаправлення на HTTPS

            app.MapControllers(); // підключає маршрути для контролерів

            app.Run(); 
        }
    }
}
