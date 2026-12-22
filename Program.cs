using System.Text;
using Community_Workshop_Booking.Data;
using Community_Workshop_Booking.Models;
using Community_Workshop_Booking.Repositories;
using Community_Workshop_Booking.Repositories.Interfaces;
using Community_Workshop_Booking.Services;
using Community_Workshop_Booking.Services.Interfaces;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;


var builder = WebApplication.CreateBuilder(args);
//regjistrojme CommunityWorkshopContext ne Program
var connstring =  builder.Configuration.GetConnectionString("Connection");

builder.Services.AddDbContext<CommunityWorkshopContext>(options =>
    //e vendosim te sql serveri DBMS qe do perdorim 
    options.UseSqlServer(connstring)
    );

//shtimi i IdentityUser dhe Role ne DI (Dependency Injection)
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options => options.SignIn
    .RequireConfirmedAccount = false )
    .AddEntityFrameworkStores<CommunityWorkshopContext>()
    .AddDefaultTokenProviders();

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
}).AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidIssuer = builder.Configuration["JWT:Issuer"],
        ValidAudience = builder.Configuration["JWT:Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(builder.Configuration["JWT:Key"])
        ),
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
    };
});

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1" , new OpenApiInfo
    {
        Title = "jwtToken",
        Version = "v1"
    });
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        Description = "Vendosni JWT token-in. Swagger shton vetë prefiksin Bearer.",
    });
    c.AddSecurityRequirement(document => new OpenApiSecurityRequirement
    {
        [new OpenApiSecuritySchemeReference("Bearer", document)] = new List<string>()
    });
});


builder.Services.AddAntiforgery();
//implemenotojme Services dhe Repositories
builder.Services.AddScoped<ICategoryRepository , CategoryRepository>();
builder.Services.AddScoped<IRegistrationRepository , RegistrationRepository>();
builder.Services.AddScoped<IVenueRepository , VenueRepository>();
builder.Services.AddScoped<IWorkshopRepository , WorkshopRepository>();

builder.Services.AddScoped<ICategoryService , CategoryService>();
builder.Services.AddScoped<IRegistrationService , RegistrationService>();
builder.Services.AddScoped<IVenueService , VenueService>();
builder.Services.AddScoped<IWorkshopService , WorkshopService>();
builder.Services.AddScoped<AuthorizationService>();

var app = builder.Build();

//shtimi i IdentitySeeder
using (var scope = app.Services.CreateScope())
{
    await IdentitySeeder.SeedRoles(scope.ServiceProvider);
    await IdentitySeeder.SeedAdmin(scope.ServiceProvider);
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseHttpsRedirection();

app.UseAuthentication();

app.UseAuthorization();

app.UseAntiforgery();

app.MapControllers();

app.Run();
