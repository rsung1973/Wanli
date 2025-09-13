using CommonLib.Core.Utility;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using WebHome.Controllers.Filters;
using WebHome.Properties;

namespace WebHome
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            //builder.Services.AddControllersWithViews()
            //    .AddRazorRuntimeCompilation();

            builder.Services.AddMemoryCache();

            // 註冊 CORS
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowMyClient", policy =>
                {
                    policy.WithOrigins(AppSettings.Default.AllowCORS) // 允許的來源
                          .AllowAnyHeader()                  // 允許所有 headers
                          .AllowAnyMethod();                 // 允許 GET, POST, PUT, DELETE
                });

                // 如果要允許全部來源 (僅限測試用，不建議正式環境)
                //options.AddPolicy("AllowAll", policy =>
                //{
                //    policy.AllowAnyOrigin()
                //          .AllowAnyHeader()
                //          .AllowAnyMethod();
                //});
            });

            builder.Services.AddSession(options =>
            {
                options.IdleTimeout = TimeSpan.FromMinutes(30);
                options.Cookie.HttpOnly = true;
                options.Cookie.IsEssential = true;
            });

            builder.Services.AddMvc(config =>
            {
                config.Filters.Add(new ExceptionFilter());
            }).ConfigureApiBehaviorOptions(options =>
            {
                options.SuppressMapClientErrors = true;
                options.SuppressModelStateInvalidFilter = true;
            })
            .AddRazorRuntimeCompilation();

            // 加上這行↓↓
            builder.Services.AddSingleton<IActionContextAccessor, ActionContextAccessor>();

            builder.Logging
                .AddConsole()
                .AddProvider(new FileLoggerProvider())
                .AddDebug();

            builder.Services.AddControllers().AddJsonOptions(options =>
            {
                options.JsonSerializerOptions.PropertyNamingPolicy = null; // JsonNamingPolicy.CamelCase;
            });

            // Register EF Core DbContext
            var connectionString = AppSettings.Default.ConnectionString; //builder.Configuration.GetConnectionString("WanliCamp");
            builder.Services.AddDbContext<WebHome.Models.DataEntity.ApplicationDbContext>(options =>
                options.UseSqlServer(connectionString)
                .LogTo((sql) =>
                {
                    Console.WriteLine(sql);
                }));

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            else
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseCors("AllowMyClient");

            //app.UseHttpsRedirection();
            app.UseRouting();

            app.UseAuthentication();
            app.UseAuthorization();//Controller、Action才能加上 [Authorize] 屬性
            app.UseSession();

            app.Use(next =>
                context =>
                {
                    context.Request.EnableBuffering();
                    return next(context);
                });

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.UseStaticFiles();

            app.Run();
        }
    }
}
