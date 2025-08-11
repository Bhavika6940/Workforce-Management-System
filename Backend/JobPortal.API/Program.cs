#region using Directives
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Serilog;
using JobPortal.API.Middleware;
using JobPortal.Infrastructure.Data;
using JobPortal.Infrastructure.Repositories;
using JobPortal.Infrastructure.Services;
using JobPortal.Application.Interfaces.Auth;
using JobPortal.Application.Interfaces.Shared;
using JobPortal.Application.Interfaces.Users;
using JobPortal.Application.Interfaces.Jobs;
using JobPortal.Application.Interfaces.Applicants;
using JobPortal.Application.Mappings;
using JobPortal.Application.DTOs.Auth;
using JobPortal.Application.Services;
using Microsoft.AspNetCore.Mvc.DataAnnotations;
using JobPortal.API.Common;
using JobPortal.Infrastructure.Settings;
using JobPortal.Application.Interfaces.MasterCodes;
using JobPortal.Application.Interfaces.ApplicantEvaluations;
using JobPortal.Application.Interfaces.InterviewSchedules;
using JobPortal.Application.Interfaces.InterviewRounds;
using JobPortal.Application.Interfaces.Reports;
using JobPortal.Application.Interfaces.Resumes;
using JobPortal.Application.Interfaces.CoverLetters;
using JobPortal.Application.Interfaces.Roles;
#endregion

var builder = WebApplication.CreateBuilder(args);

//Configure services 
ConfigureJwt(builder);
ConfigureLogging(builder);
ConfigureCors(builder);
ConfigureFileSettings(builder);

#region Configure services
builder.Services.AddDbContext<AppDBContext>(options =>
     options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")
));

//Services and repositories injection
builder.Services.AddSingleton<IXmlLocalizationProvider, XmlLocalizationProvider>();
builder.Services.AddSingleton<IValidationAttributeAdapterProvider, CustomValidationAttributeAdapterProvider>();
builder.Services.AddScoped<IJwtTokenGenerator, JwtTokenGenerator>();
builder.Services.AddScoped<IPasswordHasher, BCryptPasswordHasher>();
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<IExcelExporter, ExcelExporter>();
builder.Services.AddScoped<IUserContextService, UserContextService>();
builder.Services.AddScoped<IFileStorageService, LocalFileStorageService>();
builder.Services.AddScoped<ICacheService, CacheService>();

builder.Services.AddScoped<IMasterCodeRepository, MasterCodeRepository>();
builder.Services.AddScoped<IAuthRepository, AuthRepository>();
builder.Services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();
builder.Services.AddScoped<IRoleRepository, RoleRepository>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IJobRepository, JobRepository>();
builder.Services.AddScoped<IApplicantRepository, ApplicantRepository>();
builder.Services.AddScoped<IResumeRepository, ResumeRepository>();
builder.Services.AddScoped<ICoverLetterRepository, CoverLetterRepository>();
builder.Services.AddScoped<IApplicantEvaluationRepository, ApplicantEvaluationRepository>();
builder.Services.AddScoped<IInterviewScheduleRepository, InterviewScheduleRepository>();
builder.Services.AddScoped<IInterviewRoundRepository, InterviewRoundRepository>();
builder.Services.AddScoped<IReportRepository, ReportRepository>();

builder.Services.AddScoped<IMasterCodeService, MasterCodeService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IRoleService, RoleService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IJobService, JobService>();
builder.Services.AddScoped<IApplicantService, ApplicantService>();
builder.Services.AddScoped<IResumeService, ResumeService>();
builder.Services.AddScoped<ICoverLetterService, CoverLetterService>();
builder.Services.AddScoped<IApplicantEvaluationService, ApplicantEvaluationService>();
builder.Services.AddScoped<IInterviewScheduleService, InterviewScheduleService>();
builder.Services.AddScoped<IReportService, ReportService>();

builder.Services.AddHttpContextAccessor();
builder.Services.AddAutoMapper(typeof(AutoMapperProfile).Assembly);
builder.Services.AddControllers().AddDataAnnotationsLocalization();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddMemoryCache();

var app = builder.Build();

ApplyMigrationOnStartup(app);
#endregion

#region Middleware pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    app.UseDeveloperExceptionPage();
}

app.UseRouting();
app.UseHttpsRedirection();
app.UseMiddleware<ExceptionHandlingMiddleware>();
app.UseMiddleware<RequestLoggingMiddleware>();

app.UseAuthentication();
app.UseMiddleware<PermissionMiddleware>();
app.UseAuthorization();
app.UseSerilogRequestLogging();
app.UseCors("_allowSpecificOrigins");

app.MapControllers();

app.Run();

#endregion

/// Created a separate method to Configure the JWT token 
/// Pass the builder object from the main part.
void ConfigureJwt(WebApplicationBuilder builder)
{
    var jwt = builder.Configuration.GetSection("Jwt");
    builder.Services.Configure<JwtSettings>(jwt);
    var jwtSettings = jwt.Get<JwtSettings>();

    builder.Services.AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
        options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    })
    .AddJwtBearer(options =>
    {
        if(jwtSettings != null)
        {
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                ValidIssuer = jwtSettings.Issuer,
                ValidAudience = jwtSettings.Audience,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.Key)),
                ClockSkew = TimeSpan.Zero
            };
        }
        else
        {
            throw new InvalidOperationException("Jwt Settings are not configured properly.");
        }
    });

    builder.Services.AddAuthorization();
}

/// Created a separate method to Configure Logging
/// Pass the builder object from the main part.
void ConfigureLogging(WebApplicationBuilder builder)
{
    Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .Enrich.FromLogContext()
    .CreateLogger();
    builder.Host.UseSerilog();
}

/// Created a separate method to Configure Cors
/// Pass the builder object from the main part.
void ConfigureCors(WebApplicationBuilder builder)
{
    builder.Services.AddCors(options =>
    {
        options.AddPolicy("_allowSpecificOrigins", policy =>
        {
            policy.WithOrigins("https://localhost:4200") //for frontend
                   .AllowAnyHeader()
                   .AllowAnyMethod();
        });
    });
}

/// Created a separate method to Configure file settings
/// Pass the builder object from the main part.
void ConfigureFileSettings(WebApplicationBuilder builder)
{
    builder.Services.Configure<FileStorageSettings>(
        builder.Configuration.GetSection("FileStorageSettings"));
}

/// Created a separate method to migrate or create database
/// Pass the Application object from the main part.
void ApplyMigrationOnStartup(WebApplication app)
{
    using (var scope = app.Services.CreateScope())
    {
        var db = scope.ServiceProvider.GetRequiredService<AppDBContext>();
        db.Database.Migrate();
    }
}