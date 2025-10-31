using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc.Razor;
using Microsoft.EntityFrameworkCore;
using System.Globalization;
using ThreeTier.BLL.Common;
using ThreeTier.BLL.Service.Abstraction;
using ThreeTier.BLL.Service.Impelementation;
using ThreeTier.DAL.Common;
using ThreeTier.DAL.Database;
using ThreeTier.DAL.Repo.Abstraction;
using ThreeTier.DAL.Repo.Impelementation;
using ThreeTier.PL.Language;

namespace ThreeTier.PL
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews()
                .AddViewLocalization(LanguageViewLocationExpanderFormat.Suffix)
                .AddDataAnnotationsLocalization(options =>
                {
                    options.DataAnnotationLocalizerProvider = (type, factory) =>
                    factory.Create(typeof(SharedResource));
                   });
            // Enhancement ConnectionString
            var connectionString = builder.Configuration.GetConnectionString("defaultConnection");

            builder.Services.AddDbContext<ThreeTierDbContext>(options =>
            options.UseSqlServer(connectionString));
            //Dependancy Injection
            //builder.Services.AddScoped<IEmployeeRepo, EmployeeRepo>();
            //builder.Services.AddScoped<IEmployeeService, EmployeeService>();
            builder.Services.AddBusinessInDAL();
            builder.Services.AddBusinessInBLL();


            var app = builder.Build();
            var supportedCultures = new[] {
                      new CultureInfo("ar-EG"),
                      new CultureInfo("en-US"),
                };

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();
            
            app.UseAuthorization();
            app.UseRequestLocalization(new RequestLocalizationOptions
            {
                DefaultRequestCulture = new RequestCulture("en-US"),
                SupportedCultures = supportedCultures,
                SupportedUICultures = supportedCultures,
                RequestCultureProviders = new List<IRequestCultureProvider>
                {
                new QueryStringRequestCultureProvider(),
                new CookieRequestCultureProvider()
                }
            });

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Employee}/{action=GetAllEmployees}/{id?}");

            app.Run();
        }
    }
}
