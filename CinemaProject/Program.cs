using CinemaProject.BLL.Services;
using CinemaProject.BLL.Services.Interfaces;
using CinemaProject.DAL;
using CinemaProject.DAL.Entities;
using CinemaProject.DAL.Repositories;
using CinemaProject.DAL.Repositories.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace CinemaProject.WEB
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            // builder.Services.AddIdentityApiEndpoints<IdentityUser>()
            // .AddEntityFrameworkStores<CinemaProjectDbContext>();
            // Add services to the container.
            builder.Services.AddControllersWithViews();

            builder.Services.AddDbContext<CinemaProjectDbContext>(options =>
     options.UseSqlServer(builder.Configuration.GetConnectionString("CinemaProjectDbConnection")));

            builder.Services.AddScoped<IUserRepository, UserRepository>();
            builder.Services.AddScoped<IUserService, UserService>();
            builder.Services.AddScoped<IPersonRepository, PersonRepository>();
            builder.Services.AddScoped<IPersonService, PersonService>();
            builder.Services.AddScoped<ICommentRepository, CommentRepository>();
            builder.Services.AddScoped<IMovieRepository, MovieRepository>();
            builder.Services.AddScoped<IMovieService, MovieService>();
            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
            builder.Services.AddScoped<IEmailSender, EmailSenderAsync>();
            builder.Services.AddScoped<ICountryService, CountryService>();
            builder.Services.AddScoped<ICountryRepository, CountryRepository>();
            builder.Services.AddScoped<IGenreService, GenreService>();
            builder.Services.AddScoped<IGenreRepository, GenreRepository>();
            builder.Services.AddScoped<IAwardService, AwardService>();
            builder.Services.AddScoped<IAwardRepository, AwardRepository>();


            builder.Services.AddScoped<IImageFileService, ImageFileService>();
            builder.Services.AddIdentity<User, IdentityRole>(opt =>
            {
                opt.Password.RequireNonAlphanumeric = false;
                opt.Password.RequiredLength = 8;
                opt.Password.RequireLowercase = false;
                opt.Password.RequireUppercase = false;
                opt.User.RequireUniqueEmail = true;
                opt.SignIn.RequireConfirmedAccount = false;
                opt.SignIn.RequireConfirmedEmail = false;
                opt.SignIn.RequireConfirmedPhoneNumber = false;
                opt.Tokens.EmailConfirmationTokenProvider = "Default";

            }).AddEntityFrameworkStores<CinemaProjectDbContext>().AddDefaultTokenProviders();



            builder.Services.AddAuthorization();
            var app = builder.Build();
            //app.MapIdentityApi<IdentityUser>();//minimalApi


            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();

            app.UseAuthentication();
            app.UseAuthorization();

            app.MapStaticAssets();
            //app.MapControllerRoute(
            //    name: "default",
            //    pattern: "{controller=User}/{action=SignIn}/{id?}")
            //    .WithStaticAssets();
            app.MapControllerRoute(
            name: "Admin",
             pattern: "{area:exists}/{controller=User}/{action=SignIn}/{id?}");
            app.Run();
        }
    }
}
