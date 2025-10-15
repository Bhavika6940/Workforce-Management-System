#region using Directives
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Microsoft.AspNetCore.Mvc.DataAnnotations;
using System.Text;
using System.Security.Claims;
using System.Reflection;
using Serilog;
using JobPortal.API.Middleware;
using JobPortal.API.Common;
using JobPortal.Infrastructure.Data;
using JobPortal.Infrastructure.Repositories;
using JobPortal.Infrastructure.Services;
using JobPortal.Infrastructure.Settings;
using JobPortal.Application.Interfaces.Auth;
using JobPortal.Application.Interfaces.Shared;
using JobPortal.Application.Interfaces.Users;
using JobPortal.Application.Interfaces.Jobs;
using JobPortal.Application.Interfaces.Applicants;
using JobPortal.Application.Mappings;
using JobPortal.Application.DTOs.Auth;
using JobPortal.Application.Services;
using JobPortal.Application.Interfaces.MasterCodes;
using JobPortal.Application.Interfaces.ApplicantEvaluations;
using JobPortal.Application.Interfaces.InterviewSchedules;
using JobPortal.Application.Interfaces.InterviewRounds;
using JobPortal.Application.Interfaces.Reports;
using JobPortal.Application.Interfaces.Resumes;
using JobPortal.Application.Interfaces.CoverLetters;
using JobPortal.Application.Interfaces.Roles;
using JobPortal.Application.Interfaces.Menus;
using JobPortal.Domain.Constants;
using JobPortal.Application.Interfaces.Dashboard;
using JobPortal.Application.Providers;
using System.Security;
using JobPortal.Application.Interfaces.Permissions;
using JobPortal.Application.Interfaces.Educations;
#endregion

var builder = WebApplication.CreateBuilder(args);

//Configure services 
ConfigureJwt(builder);
ConfigureLogging(builder);
ConfigureCors(builder);
ConfigureFileAndEmailSettings(builder);

#region Configure services
builder.Services.AddDbContext<AppDBContext>(options =>
     options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")
));

//External Services Injection
builder.Services.AddSingleton<IXmlLocalizationProvider, XmlLocalizationProvider>();
builder.Services.AddSingleton<IValidationAttributeAdapterProvider, CustomValidationAttributeAdapterProvider>();
builder.Services.AddScoped<IJwtTokenGenerator, JwtTokenGenerator>();
builder.Services.AddScoped<IPasswordHasher, BCryptPasswordHasher>();
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<IExcelExporter, ExcelExporter>();
builder.Services.AddScoped<IUserContextService, UserContextService>();
builder.Services.AddScoped<IFileStorageService, LocalFileStorageService>();
builder.Services.AddScoped<ICacheService, CacheService>();
builder.Services.AddScoped<IEmailService, EmailService>();

//Repositories Injection
builder.Services.AddScoped<IMasterCodeRepository, MasterCodeRepository>();
builder.Services.AddScoped<IAuthRepository, AuthRepository>();
builder.Services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();
builder.Services.AddScoped<IPasswordResetTokenRepository, PasswordResetTokenRepository>();
builder.Services.AddScoped<IRoleRepository, RoleRepository>();
builder.Services.AddScoped<IPermissionRepository, PermissionRepository>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IJobRepository, JobRepository>();
builder.Services.AddScoped<IApplicantRepository, ApplicantRepository>();
builder.Services.AddScoped<IEducationRepository, EducationRepository>();
builder.Services.AddScoped<IResumeRepository, ResumeRepository>();
builder.Services.AddScoped<ICoverLetterRepository, CoverLetterRepository>();
builder.Services.AddScoped<IApplicantEvaluationRepository, ApplicantEvaluationRepository>();
builder.Services.AddScoped<IInterviewScheduleRepository, InterviewScheduleRepository>();
builder.Services.AddScoped<IInterviewRoundRepository, InterviewRoundRepository>();
builder.Services.AddScoped<IReportRepository, ReportRepository>();
builder.Services.AddScoped<IMenuRepository, MenuRepository>();
builder.Services.AddScoped<IAdminDashboardRepository, AdminDashboardRepository>();
builder.Services.AddScoped<IHRManagerDashboardRepository, HRManagerDashboardRepository>();
builder.Services.AddScoped<IHiringManagerDashboardRepository, HiringMangerDashboardRepository>();
builder.Services.AddScoped<IInterviewerDashboardRepository, InterviewerDashboardRepository>();

//Database Operation Services Injection
builder.Services.AddScoped<IMasterCodeService, MasterCodeService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IRoleService, RoleService>();
builder.Services.AddScoped<IPermissionService, PermissionService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IJobService, JobService>();
builder.Services.AddScoped<IApplicantService, ApplicantService>();
builder.Services.AddScoped<IEducationService, EducationService>();
builder.Services.AddScoped<IResumeService, ResumeService>();
builder.Services.AddScoped<ICoverLetterService, CoverLetterService>();
builder.Services.AddScoped<IApplicantEvaluationService, ApplicantEvaluationService>();
builder.Services.AddScoped<IInterviewScheduleService, InterviewScheduleService>();
builder.Services.AddScoped<IReportService, ReportService>();
builder.Services.AddScoped<IMenuService, MenuService>();
builder.Services.AddScoped<IDashboardService, DashboardService>();

//Providers Injection
builder.Services.AddScoped<IDashboardProvider, AdminDashboardProvider>();
builder.Services.AddScoped<IDashboardProvider, HRManagerDashboardProvider>();
builder.Services.AddScoped<IDashboardProvider, HiringManagerDashboardProvider>();
builder.Services.AddScoped<IDashboardProvider, InterviewerDashboardProvider>();

//Configuration Services Injection
builder.Services.AddHttpContextAccessor();
builder.Services.AddAutoMapper(typeof(AutoMapperProfile).Assembly);
builder.Services.AddControllers().AddDataAnnotationsLocalization();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen( c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Job Portal API",
        Version = "v1",
        Description = "API documentation for Job Portal Application."
    });

    //Add XML comments
    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    c.IncludeXmlComments(xmlPath);
});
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
app.UseCors("allowSpecificOrigins");
app.UseHttpsRedirection();
app.UseMiddleware<ExceptionHandlingMiddleware>();
app.UseMiddleware<RequestLoggingMiddleware>();
app.UseStaticFiles();
app.UseAuthentication();
app.UseMiddleware<PermissionMiddleware>();
app.UseAuthorization();
app.UseSerilogRequestLogging();

app.MapControllers();

app.Run();

#endregion

// Created a separate method to Configure the JWT token 
// Pass the builder object from the main part.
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
                ClockSkew = TimeSpan.Zero,
                RoleClaimType = ClaimTypes.Role,
                NameClaimType = ClaimTypes.Name
            };
        }
        else
        {
            throw new InvalidOperationException("Jwt Settings are not configured properly.");
        }
    });

    builder.Services.AddAuthorization(options =>
    {
        options.AddPolicy(Policies.AdminPolicy, policy => policy.RequireRole(RoleConstant.Admin));
        options.AddPolicy(Policies.HRPolicy, policy => policy.RequireRole(RoleConstant.HRManager));
        options.AddPolicy(Policies.HiringPolicy, policy => policy.RequireRole(RoleConstant.HiringManager));
        options.AddPolicy(Policies.AdminOrHRPolicy, policy => policy.RequireRole(RoleConstant.Admin, RoleConstant.HRManager));
    });
}

// Created a separate method to Configure Logging
// Pass the builder object from the main part.
void ConfigureLogging(WebApplicationBuilder builder)
{
    Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .Enrich.FromLogContext()
    .CreateLogger();
    builder.Host.UseSerilog();
}

// Created a separate method to Configure Cors
// Pass the builder object from the main part.
void ConfigureCors(WebApplicationBuilder builder)
{
    var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>();

    builder.Services.AddCors(options =>
    {
        options.AddPolicy("allowSpecificOrigins", policy =>
        {
            policy.WithOrigins(allowedOrigins) //for frontend
                    .WithExposedHeaders("Content-Disposition")
                   .AllowAnyHeader()
                   .AllowAnyMethod();

        });
    });
}

// Created a separate method to Configure file settings
// Pass the builder object from the main part.
void ConfigureFileAndEmailSettings(WebApplicationBuilder builder)
{
    builder.Services.Configure<FileStorageSettings>(
        builder.Configuration.GetSection("FileStorageSettings"));

    builder.Services.Configure<EmailSettings>(
        builder.Configuration.GetSection("Email"));
}

// Created a separate method to migrate or create database
// Pass the Application object from the main part.
void ApplyMigrationOnStartup(WebApplication app)
{
    using (var scope = app.Services.CreateScope())
    {
        var db = scope.ServiceProvider.GetRequiredService<AppDBContext>();
        db.Database.Migrate();
    }
}