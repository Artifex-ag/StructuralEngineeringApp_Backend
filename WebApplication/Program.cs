using Application;
using Application.Common.Interfaces;
using Application.CQRS.Commands.Auth;
using Application.Handlers.Auth;
using Application.Handlers.HeatCalc;
using Application.Validators.Auth;
using DataContext.Dapper;
using DataContext.EFCore;
using DnsClient;
using Domain.Entities.Auth;
using Domain.Interfaces;
using Domain.Interfaces.Repositories.Auth;
using Domain.Interfaces.Repositories.HeatCalc;
using FluentValidation;
using Infrastructure.Repositories.ReadRepository.Auth;
using Infrastructure.Repositories.ReadRepository.HeatCalc;
using Infrastructure.Repositories.WriteRepository.Auth;
using Infrastructure.Services;
using Infrastructure.Services.Token;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using System.Net.Http.Headers;
using System.Reflection;
using System.Text;

var builder = Microsoft.AspNetCore.Builder.WebApplication.CreateBuilder(args);

builder.Services.AddControllers()
	.AddJsonOptions(options =>
	{
		// добавляем корректную сериализацию enum в json: вместо чисел сериализовать значения
		options.JsonSerializerOptions.Converters.Add(new System.Text.Json.Serialization.JsonStringEnumConverter());
	});

builder.Services.AddAutoMapper(config =>
{
	config.AddMaps(typeof(Program).Assembly); // WebApplication layer
	config.AddMaps(typeof(AppLayerAssemblyReference).Assembly); // Application layer
});

builder.Services.AddMediatR(config =>
{
	config.RegisterServicesFromAssembly(typeof(AppLayerAssemblyReference).Assembly);
	config.AddOpenBehavior(typeof(ValidationBehavior<,>));
});

#region register ORMs

// first create User Secrets file by command 'dotnet user-secrets init --project WebApplication'
// second add key-value data in User Secrets file by command 'dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=mydb;Username=postgres;Password=secret"'
// finally set connection string value from User Secrets
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
	?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

builder.Services.AddDbContext<AuthDbContext>(options =>
	options.UseNpgsql(connectionString, npgsql => npgsql.MigrationsHistoryTable("__EFMigrationsHistory", "auth")));

builder.Services.AddDbContext<HeatCalcDbContext>(options =>
    options.UseNpgsql(connectionString, npgsql => npgsql.MigrationsHistoryTable("__EFMigrationsHistory", "heat_calc")));

DapperConfiguration.Configure(); // sets the configuration that allow to convert snake_case names t PascalCase for Dapper
#endregion

#region Swagger Configuration
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new()
    {
        Title = "Structural Engineering App API",
        Version = "v1",
        Description = "Knowledge base and online apps for structural engineering purposes"
    });
    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    options.IncludeXmlComments(xmlPath);
	// добавление блока аутентификации в сваггер
	options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
	{
		Name = "Authorization",
		Type = SecuritySchemeType.Http,
		Scheme = "Bearer",
		BearerFormat = "JWT",
		In = ParameterLocation.Header,
		Description = "Вставьте JWT-токен (без слова Bearer)"
	});
	options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
	{
		[new OpenApiSecuritySchemeReference("Bearer", document)] = []
	});
});
#endregion

#region CORS Configuration
builder.Services.AddCors(options =>
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
            .AllowAnyHeader()
            .AllowAnyMethod();
    })
);
#endregion

#region Reposityry Read services
// Authentication & authorization
builder.Services.AddScoped<IRefreshTokenReadRepository, RefreshTokenReadRepository>();
builder.Services.AddScoped<IUserReadRepository, UserReadRepository>();

// Heat calculator
builder.Services.AddScoped<IRegionsReadRepository, RegionsReadRepository>();
builder.Services.AddScoped<ICitiesReadRepository, CitiesReadRepository>();
builder.Services.AddScoped<ICityWeatherDataReadRepository, CityWeatherDataReadRepository>();
builder.Services.AddScoped<IDesignTemperatureDifferenceReadRepository, DesignTemperatureDifferenceReadRepository>();
builder.Services.AddScoped<IDewPointTemperatureReadRepository, DewPointTemperatureReadRepository>();
builder.Services.AddScoped<IBuildingTypeReadRepository, BuildingTypeReadRepository>();
builder.Services.AddScoped<ICoeffAlphaBReadRepository, CoeffAlphaBReadRepository>();
builder.Services.AddScoped<ICoeffAlphaNReadRepository, CoeffAlphaNReadRepository>();
builder.Services.AddScoped<ICoeffNReadRepository, CoeffNReadRepository>();
builder.Services.AddScoped<IMaterialCategoriesReadRepository, MaterialCategoriesReadRepository>();
builder.Services.AddScoped<IMaterialClassesReadRepository, MaterialClassesReadRepository>();
builder.Services.AddScoped<IMaterialSubClassesReadRepository, MaterialSubClassesReadRepository>();
builder.Services.AddScoped<IMaterialsReadRepository, MaterialsReadRepository>();
#endregion

#region Repository Write services

// Authentication & authorization
builder.Services.AddScoped<IRefreshTokenWriteRepository, RefreshTokenWriteRepository>();

#endregion

#region Application layer services

// Authentication & authorization
builder.Services.AddScoped<LoginHandler>();
builder.Services.AddScoped<RegisterHandler>();
builder.Services.AddScoped<RefreshTokenHandler>();

// Validators
builder.Services.AddScoped<IValidator<RegisterCommand>, RegisterValidator>();
builder.Services.AddScoped<IValidator<LoginCommand>, LoginValidator>();

// Heat calculator
builder.Services.AddScoped<GetBasicSettingsHandler>();
builder.Services.AddScoped<GetCityWeatherDataHandler>();
builder.Services.AddScoped<GetDesignTemperatureDifferenceHandler>();
#endregion

#region Infrastructure layer services
builder.Services.AddScoped<IJwtGenerator, JwtGenerator>();
//builder.Services.AddScoped(typeof(IUnitOfWork<>), typeof(UnitOfWork<>));
builder.Services.AddScoped<IUnitOfWork<IAuthDbContext>>(sp =>
	new UnitOfWork<IAuthDbContext>(sp.GetRequiredService<AuthDbContext>()));

builder.Services.AddScoped<IUnitOfWork<IHeatCalcDbContext>>(sp =>
	new UnitOfWork<IHeatCalcDbContext>(sp.GetRequiredService<HeatCalcDbContext>()));
// register validation services
builder.Services.AddSingleton<ILookupClient>(new LookupClient());
builder.Services.AddScoped<IMailRouteChecker, DnsMailRouteChecker>();

builder.Services.AddHttpClient<IEmailVerifier, QualisendVerifier>(client =>
{
	client.BaseAddress = new Uri("https://app.qualisend.com/api/v1/");
	client.Timeout = TimeSpan.FromSeconds(10);
	client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(
		"Bearer", builder.Configuration["Qualisend:ApiKey"]);
});

#endregion

#region Authentication & Authorisation stuff

// Configure Identity
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
	// Password settings
	options.Password.RequireDigit = false;
	options.Password.RequireLowercase = false;
	options.Password.RequireUppercase = false;
	options.Password.RequireNonAlphanumeric = false;
	options.Password.RequiredLength = 15;
	// Lockout settings
	options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
	options.Lockout.MaxFailedAccessAttempts = 5;
	// User settings
	options.User.RequireUniqueEmail = true;
})
.AddEntityFrameworkStores<AuthDbContext>()
.AddDefaultTokenProviders();

// Configure JWT authentication
builder.Services.AddAuthentication(options =>
{
	options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
	options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
	options.TokenValidationParameters = new TokenValidationParameters
	{
		// указывает, будет ли валидироваться издатель при валидации токена
		ValidateIssuer = true,
		// будет ли валидироваться потребитель токена
		ValidateAudience = true,
		// будет ли валидироваться время существования
		ValidateLifetime = true,
		// валидация ключа безопасности
		ValidateIssuerSigningKey = true,
		// запас жизни токена: по умолчанию 5 минут, мы ставим 0
		ClockSkew = TimeSpan.Zero,
		// строка, представляющая издателя
		ValidIssuer = builder.Configuration["Jwt:Issuer"],
		// установка потребителя токена
		ValidAudience = builder.Configuration["Jwt:Audience"],
		// установка ключа безопасности
		IssuerSigningKey = new SymmetricSecurityKey(
			Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]
			?? throw new InvalidOperationException("Jwt:Key not found")))
	};
});


#endregion

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment()) { }

// Seeding roles for authorization purposes
await app.Services.SeedRolesAndAdminAsync();

app.UseSwagger();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "v1");
    options.RoutePrefix = "swagger";
});

app.UseCors();

app.UseHttpsRedirection();

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();
