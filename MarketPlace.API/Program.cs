using MarketPlace.Application.Interfaces;
using MarketPlace.Application.Services;
using MarketPlace.Domain.Entities;
using MarketPlace.Domain.Interfaces;
using MarketPlace.Infrastructure.Models;
using MarketPlace.Infrastructure.Repositories;
using MarketPlace.Infrastructure.Repositories.MarketPlace.Infrastructure.Repositories;
using MarketPlace.Infrastructure.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Security.Claims;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

builder.Configuration["WebRootPath"] = builder.Environment.WebRootPath;

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


builder.Services.Configure<JwtOptions>(builder.Configuration.GetSection("JwtConfig"));
builder.Services.Configure<EmailSettings>(builder.Configuration.GetSection("EmailSettings"));

builder.Services.AddDbContext<MarketPlaceDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
});

// ✅ Identity أولاً
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    options.Password.RequireDigit = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequiredLength = 6;
})
.AddEntityFrameworkStores<MarketPlaceDbContext>()
.AddDefaultTokenProviders();

// ✅ Authentication بعد Identity
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.RequireHttpsMetadata = false;
    options.SaveToken = true;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidIssuer = builder.Configuration["JwtConfig:Issuer"],
        ValidAudience = builder.Configuration["JwtConfig:Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["JwtConfig:Key"]!)),
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ClockSkew = TimeSpan.Zero,
        RoleClaimType = ClaimTypes.Role
    };

    // ✅ ضيف support للـ SignalR
    options.Events = new JwtBearerEvents
    {
        OnMessageReceived = context =>
        {
            var accessToken = context.Request.Query["access_token"];
            var path = context.HttpContext.Request.Path;

            if (!string.IsNullOrEmpty(accessToken) && path.StartsWithSegments("/chathub"))
            {
                context.Token = accessToken;
            }

            return Task.CompletedTask;
        },
        OnChallenge = async context =>
        {
            context.HandleResponse();
            context.Response.StatusCode = 401;
            context.Response.ContentType = "application/json; charset=utf-8";
            await context.Response.WriteAsync(
                System.Text.Json.JsonSerializer.Serialize(new { success = false, message = "ليس مسموح لك" })
            );
        },
        OnForbidden = async context =>
        {
            context.Response.StatusCode = 403;
            context.Response.ContentType = "application/json; charset=utf-8";
            await context.Response.WriteAsync(
                System.Text.Json.JsonSerializer.Serialize(new { success = false, message = "ليس لديك صلاحية" })
            );
        }
    };
});

builder.Services.AddAuthorization();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular", policy =>
    {
        policy.SetIsOriginAllowed(origin => true) // ✅ يسمح بأي origin
            .AllowAnyMethod()
            .AllowAnyHeader()
            .AllowCredentials(); // ✅ للـ SignalR
    });
});

// Services
builder.Services.AddScoped<IAuth, AuthRepo>();
builder.Services.AddScoped<IJwtService, JwtService>();
builder.Services.AddScoped<IEmailService, EmailService>();
builder.Services.AddScoped<ICategory, CategoryRepo>();
builder.Services.AddScoped<IProduct, ProductRepo>();
builder.Services.AddScoped<IBrand, BrandRepo>();
builder.Services.AddScoped<IReview, ReviewRepo>();
builder.Services.AddScoped<ICart, CartRepo>();
builder.Services.AddScoped<IWishlist, WishlistRepo>();
builder.Services.AddScoped<IOrder, OrderRepo>();
builder.Services.AddScoped<IProfile, ProfileRepo>();
builder.Services.AddScoped<IVendorDashboard, VendorDashboardRepo>();
builder.Services.AddScoped<IPromoCode, PromoCodeRepo>();
builder.Services.AddScoped<IAdminReport, AdminReportRepo>();
builder.Services.AddScoped<IStripeService, StripeService>();
builder.Services.AddScoped<IComplaintService, ComplaintService>();
//builder.Services.AddScoped<IChatService, ChatServicekc>();
builder.Services.AddScoped<IBotService, BotService>();
builder.Services.AddScoped<IChat, ChatRepo>();
builder.Services.AddScoped<IShipping, ShippingRepo>();
builder.Services.AddScoped<IGovernorate, GovernorateRepo>();
builder.Services.AddScoped<IUserAddress, UserAddressRepo>();
builder.Services.AddScoped<IBarcodeService, BarcodeService>();
builder.Services.AddScoped<IWarehouse, WarehouseRepo>();
builder.Services.AddScoped<IHomeRepository, HomeRepository>();
builder.Services.AddScoped<IHomeService, HomeService>();
builder.Services.AddScoped<IBanner, BannerRepo>();
builder.Services.AddScoped<IReturnService, ReturnRepo>();

// SignalR
builder.Services.AddSignalR();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowAngular");
app.UseDefaultFiles();
app.UseStaticFiles();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.MapHub<ChatHub>("/chathub");
app.MapFallbackToFile("index.html");
app.Run();