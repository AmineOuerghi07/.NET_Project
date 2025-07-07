using Application;
using Application.Abstractions;
using Domain.Repositories;
using FirebaseAdmin;
using Google.Apis.Auth.OAuth2;
using Infrastracture;
using Infrastracture.Authentication;
using Infrastracture.Notification;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using Okta.AspNetCore;
using Persistence.Context;
using Serilog;
using SpaceOptima_API_Manufactor.Common.Errors;
using SpaceOptima_API_Manufactor.Common.Mapping;
using SpaceOptima_API_Manufactor.Constants;
using SpaceOptima_API_Manufactor.OptionsSetup;



WebApplicationBuilder builder = WebApplication.CreateBuilder(args);


string firebaseCredentialPath = "firebase-credentials.json";

if (FirebaseApp.DefaultInstance == null)
{
    FirebaseApp.Create(new AppOptions()
    {
        Credential = GoogleCredential.FromFile(firebaseCredentialPath)
    });
}


// Add services to the container.
builder.Services.AddControllers();

// Database Setup
builder.Services.AddDbContext<ApplicationDbContext>(options =>
options.UseSqlServer(builder.Configuration.GetConnectionString(ConstantStrings.Connection)));

// Injecting the other layers

builder.Services.AddAppilication().
                 AddInfrastracture();

//builder.Services.AddSignalR();

// Services Setup
builder.Services.AddTransient<IUnitOfWork, UnitOfWork>();
builder.Host.UseSerilog((context, configuration) =>
configuration.ReadFrom.Configuration(context.Configuration));

builder.Services.AddScoped<IJwtProvider, JwtProvider>();
builder.Services.AddScoped<IMfaProvider, MfaProvider>();
builder.Services.AddMappings();

builder.Services.AddSingleton<ProblemDetailsFactory, SpaceOptimaProblemDefaultFactory>();
builder.Services.AddSingleton<IOktaProvider, OktaProvider>();

builder.Services.AddScoped<INotificationService, FirebaseNotificationService>();


builder.Services.AddDataProtection();


// Swagger Setup

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(swagger =>
{
    //This is to generate the Default UI of Swagger Documentation
    swagger.SwaggerDoc(ConstantStrings.Version_swagger_documentation, new OpenApiInfo
    {
        Version = ConstantStrings.Version_swagger_documentation,
        Title = ConstantStrings.Title,
        Description = ConstantStrings.Description_swagger_documentation
    });
    // To Enable authorization using Swagger (JWT)
    swagger.AddSecurityDefinition(ConstantStrings.Scheme, new OpenApiSecurityScheme()
    {
        Name = ConstantStrings.Authorization_name,
        Type = SecuritySchemeType.ApiKey,
        Scheme = ConstantStrings.Scheme,
        BearerFormat = ConstantStrings.Bearer_format_Authorization,
        In = ParameterLocation.Header,
        Description = ConstantStrings.Description_Authorization,
    });
    swagger.AddSecurityRequirement(new OpenApiSecurityRequirement
                {
                    {
                          new OpenApiSecurityScheme
                            {
                                Reference = new OpenApiReference
                                {
                                    Type = ReferenceType.SecurityScheme,
                                    Id = ConstantStrings.Scheme
                                }
                            },
                            new string[] {}
                    }
                });
});


// Cors Setup

builder.Services.AddCors(options =>
{
    options.AddPolicy(ConstantStrings.CorsPolicy,
        builder => builder.AllowAnyOrigin()
                          .AllowAnyMethod()
                          .AllowAnyHeader()
                          .WithExposedHeaders()
                          .SetPreflightMaxAge(TimeSpan.FromSeconds(1800)));
});


// Okta Setup
builder.Services.Configure<OktaOptions>(builder.Configuration.GetSection(ConstantStrings.OktaBearer));

// JWT Setup
builder.Services.ConfigureOptions<JwtConfiguration>();
builder.Services.ConfigureOptions<JwtbearerConfiguration>();



// MultiAuth Setup
OktaOptions? oktaSettings = builder.Configuration.GetSection(ConstantStrings.OktaBearer).Get<OktaOptions>();

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(ConstantStrings.JwtScheme).
     AddOktaWebApi(ConstantStrings.OktaBearer, new OktaWebApiOptions
     {
         OktaDomain = oktaSettings.OktaDomain,

         AuthorizationServerId = oktaSettings.AuthorizationServerId,
         Audience = oktaSettings.Audience,
     });


builder.Services.AddAuthorization(options =>
{
    AuthorizationPolicy defaultPolicy = new AuthorizationPolicyBuilder(ConstantStrings.JwtScheme, ConstantStrings.OktaBearer).RequireAuthenticatedUser().Build();

    options.DefaultPolicy = defaultPolicy;
});





builder.Host.UseSerilog((context, configuration) => configuration.ReadFrom.Configuration(context.Configuration));

WebApplication app = builder.Build();


// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    app.UseDeveloperExceptionPage();

}


app.UseExceptionHandler(ConstantStrings.ExceptionHandler);
app.UseSerilogRequestLogging();
app.UseHttpsRedirection();

app.UseCors(ConstantStrings.CorsPolicy);

app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

//app.MapHub<NotificationsHub>("notifications");

app.Run();
