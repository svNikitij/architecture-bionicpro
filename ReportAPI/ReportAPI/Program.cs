using ReportAPI.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.IdentityModel.JsonWebTokens;
using ReportAPI.Helpers;
using ReportAPI.Interfaces;

var builder = WebApplication.CreateSlimBuilder(args);

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAllOrigins",
        configurePolicy =>
        {
            configurePolicy
                .AllowAnyOrigin()
                .AllowAnyHeader()
                .AllowAnyMethod();
        });
});

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = false,
            ValidateAudience = true,
            ValidateLifetime = true,

            ValidAudience = builder.Configuration["Jwt:Audience"]!,
            
            ValidateIssuerSigningKey = false,
                
            SignatureValidator = (token, _) =>
            {
                var jwt = new JsonWebToken(token);
                return jwt;
            }
        };

        var ssoMap = builder.Configuration.GetSection("SSOInfo").GetChildren()
            .ToDictionary(
                x => x["Issuer"]!,
                x => x["SubType"]!
            );

        options.Events = new JwtBearerEvents
        {
            OnTokenValidated = context => AuthHelper.OnTokenValidated(context, ssoMap),
            OnChallenge = AuthHelper.OnChallenge,
            OnAuthenticationFailed = AuthHelper.OnAuthenticationFailed
        };
    });

builder.Services.AddAuthorization();

builder.Services.AddScoped<IReportService, ReportService>();
builder.Services.AddScoped<ReportRepository>(
    _ => new ReportRepository(builder.Configuration["ClickHouse:ConnectionString"]!));

var app = builder.Build();

app.UseCors("AllowAllOrigins");
app.UseAuthentication();
app.UseAuthorization();

var reportApi = app.MapGroup("/reports").RequireAuthorization();

reportApi.MapGet("/", async (HttpContext http, IReportService reportService) =>
{
    AuthHelper.GetClaims(http, out var sub, out var subType);

    if (string.IsNullOrEmpty(sub) || string.IsNullOrEmpty(subType))
        return Results.Unauthorized();

    var data = await reportService.GetReportDataAsync(int.Parse(sub), int.Parse(subType));
    return Results.Ok(data);
});

await app.RunAsync();