
using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities.IdentityModule;
using E_Commerce.Persistence.Data.DataSeed;
using E_Commerce.Persistence.Data.DbContexts;
using E_Commerce.Persistence.IdentityData.DataSeed;
using E_Commerce.Persistence.IdentityData.DbContexts;
using E_Commerce.Persistence.Repositories;
using E_Commerce.Services;
using E_Commerce.Services.Mapping;
using E_Commerce.Services_Abstraction;
using E_Commerce.Web.CustomMiddleWares;
using E_Commerce.Web.Extensions;
using E_Commerce.Web.Factories;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using StackExchange.Redis;
using System.Text;
using System.Threading.Tasks;
namespace E_Commerce.Web;

public class Program
{
    public static async Task Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        #region Add services to the container.

        
       builder.Services.AddControllers();

        builder.Services 
        .AddControllers()
        .AddApplicationPart(typeof(E_Commerce.Presentation.Controllers.ProductsController).Assembly);

        // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen();

        builder.Services.AddDbContext<StoreDbContext>(options =>
        {
            options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
        });
        builder.Services.AddKeyedScoped<IDataInitializer, DataInitializer>("Default");
        builder.Services.AddKeyedScoped<IDataInitializer, IdentityDataInitializer>("Identity");

        builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
        builder.Services.AddScoped<IProductServices, ProductServices>();
        builder.Services.AddAutoMapper(typeof(ProductProfile).Assembly);
        builder.Services.AddSingleton<IConnectionMultiplexer>(sp =>
        {
            return ConnectionMultiplexer.Connect(builder.Configuration.GetConnectionString("RedisConnection")!);

        });

        builder.Services.AddScoped<IBasketRepository, BasketRepository>();
        builder.Services.AddScoped<IBasketServices, BasketServices>();
        builder.Services.AddScoped<ICacheRepository, CacheRepository>();
        builder.Services.AddScoped<ICacheServices, CacheServices>();
        builder.Services.Configure<ApiBehaviorOptions>(opt =>
        {
            opt.InvalidModelStateResponseFactory = ApiResponseFactory.ApiValidationResponse;
           
        });

        builder.Services.AddDbContext<StoreIdentityDbContext>(opt =>
        {
            opt.UseSqlServer(builder.Configuration.GetConnectionString("IdentityConnection"));
        });

        builder.Services.AddIdentityCore<ApplicationUser>()
            .AddRoles<IdentityRole>()
            .AddEntityFrameworkStores<StoreIdentityDbContext>();
        builder.Services.AddScoped<IAuthenticationServices, AuthenticationServices>();

        builder.Services.AddAuthentication(opt =>
        {
            opt.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            opt.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        }).AddJwtBearer(opt =>
        {
            opt.SaveToken = true;
            opt.TokenValidationParameters = new TokenValidationParameters()
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidIssuer = builder.Configuration["JWTOptions:issuer"],
                ValidAudience = builder.Configuration["JWTOptions:audience"],
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["JWTOptions:SecretKey"]))
            };
        });
        builder.Services.AddScoped<IOrderServices, OrderServices>();
        builder.Services.AddScoped<IEmailService, EmailService>();

        builder.Services.AddAuthentication(opt =>
        {
            opt.DefaultAuthenticateScheme = GoogleDefaults.AuthenticationScheme;
            opt.DefaultChallengeScheme = GoogleDefaults.AuthenticationScheme;
        }).AddGoogle(o =>
        {
            o.ClientId = builder.Configuration["Authentication:Google:ClientId"];
            o.ClientSecret = builder.Configuration["Authentication:Google:ClientSecret"];
        });

        builder.Services.AddCors(opthions =>
        {
            opthions.AddPolicy("AllowAll", opt =>
            {
                opt.AllowAnyOrigin();
                opt.AllowAnyHeader();
                opt.AllowAnyMethod();
            });
        });
   
        #endregion

        var app = builder.Build();

        #region Data Seeding
        await app.MigrateDatabaseAsync();
        await app.MigrateIdentityDatabaseAsync();
         await app.SeedDatabaseAsync();
         await app.SeedIdentityDatabaseAsync();
        #endregion


        #region Configure the HTTP request pipeline.


        app.UseMiddleware<ExeptionHandlerMiddleWare>();


        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        app.UseHttpsRedirection();
        app.UseStaticFiles();
        app.UseAuthentication();
        app.UseCors("AllowAll");
        app.UseAuthorization();


        app.MapControllers();

        #endregion


       await app.RunAsync();
    }
}
