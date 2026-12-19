using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using SavingsPortal.Api.Data;
using SavingsPortal.Api.Domain;
using SavingsPortal.Api.Infrastructure;
using SavingsPortal.Api.Services;

var builder = WebApplication.CreateBuilder(args);

// ---- Web ----
builder.Services.AddControllers();
builder.Services.AddOpenApi();

// ---- Database ----
builder.Services.AddDbContext<BankDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("BankDb"),
        // Azure SQL's free database sleeps when idle; retrying gives it time to wake up.
        sql => sql.EnableRetryOnFailure(maxRetryCount: 8, maxRetryDelay: TimeSpan.FromSeconds(15), errorNumbersToAdd: null)));

// ---- Clock: real time plus a demo offset (movable in Development, or with Demo:AllowClockAdvance) ----
var demoClock = new DemoClock();
builder.Services.AddSingleton(demoClock);
builder.Services.AddSingleton<TimeProvider>(demoClock);

// ---- Settings ----
builder.Services.Configure<JwtOptions>(builder.Configuration.GetSection("Jwt"));
builder.Services.Configure<FdOptions>(builder.Configuration.GetSection("FixedDeposit"));
builder.Services.Configure<InterestJobOptions>(builder.Configuration.GetSection("InterestJob"));

// ---- Application services ----
builder.Services.AddSingleton<IPasswordHasher<Customer>, PasswordHasher<Customer>>();
builder.Services.AddSingleton<TokenService>();
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<AccountService>();
builder.Services.AddScoped<FixedDepositService>();
builder.Services.AddScoped<InterestService>();
builder.Services.AddScoped<AdminService>();
builder.Services.AddHostedService<InterestJob>();

// ---- Errors: business-rule errors become 400 { "error": "..." } ----
builder.Services.AddExceptionHandler<DomainExceptionHandler>();
builder.Services.AddProblemDetails();

// ---- Authentication (JWT) ----
var jwt = builder.Configuration.GetSection("Jwt").Get<JwtOptions>()!;

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.MapInboundClaims = false;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidIssuer = jwt.Issuer,
            ValidAudience = jwt.Audience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Key)),
            NameClaimType = "name",
            RoleClaimType = "role"
        };
    });
builder.Services.AddAuthorization();

// ---- CORS: only the React app's origin ----
var allowedOrigins = builder.Configuration.GetSection("Cors:Origins").Get<string[]>() ?? [];

builder.Services.AddCors(options => options.AddDefaultPolicy(policy => policy
    .WithOrigins(allowedOrigins)
    .AllowAnyHeader()
    .AllowAnyMethod()));

var app = builder.Build();

// ---- Demo data: on in Development; a live demo can turn it on with Seed:DemoData ----
if (app.Configuration.GetValue<bool>("Seed:DemoData"))
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<BankDbContext>();
    var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher<Customer>>();
    await DbSeeder.SeedAsync(db, hasher);
}

if (app.Environment.IsDevelopment())
    app.MapOpenApi();

// ---- Request pipeline (order matters) ----
app.UseExceptionHandler();
// On by default. Set Https:Redirect to false only for a host that has no HTTPS certificate.
if (app.Configuration.GetValue("Https:Redirect", true))
    app.UseHttpsRedirection();
app.UseStaticFiles();   // the built React app, when it is published with the API
app.UseCors();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

// An unknown API address is a 404. Any other address opens the React app, if it was published with the API.
app.MapFallback("/api/{**path}", () => Results.NotFound());
if (app.Environment.WebRootFileProvider.GetFileInfo("index.html").Exists)
    app.MapFallbackToFile("index.html");

app.Run();
