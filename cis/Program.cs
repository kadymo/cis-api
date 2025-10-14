using System.Text;
using System.Text.Json;
using cis.Data;
using cis.Middlewares;
using cis.Repository;
using cis.Services;
using Endpoints;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<AppDbContext>(options => options.UseMySQL(builder
        .Configuration
        .GetConnectionString("MySqlConnection")
));

builder.Services.AddHttpContextAccessor();

builder.Services.AddScoped<TopicService>();
builder.Services.AddScoped<IdeaService>();
builder.Services.AddScoped<VoteService>();

builder.Services.AddScoped<ITopicRepository, TopicRepository>();
builder.Services.AddScoped<IIdeaRepository, IdeaRepository>();
builder.Services.AddScoped<IVoteRepository, VoteRepository>();

builder.Services.AddAuthentication("Bearer")
    .AddJwtBearer(options =>
    {
        var key = builder.Configuration["Jwt:Key"];

        byte[] keyBytes = Encoding.UTF8.GetBytes(key);

        var symmetricKey = new SymmetricSecurityKey(keyBytes);

        options.TokenValidationParameters = new TokenValidationParameters
        {
            IssuerSigningKey = symmetricKey,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],  
            ValidateIssuer = true,
            ValidateAudience = false,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
        };
        
        options.Events = new JwtBearerEvents
        {
            OnChallenge = async context =>
            {
                context.HandleResponse(); 
                
                var problemDetails = new ProblemDetails
                {
                    Title = "Unauthorized",
                    Status = StatusCodes.Status401Unauthorized,
                    Detail = context.AuthenticateFailure?.Message ?? "User not authenticated."
                };

                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                context.Response.ContentType = "application/problem+json";
                await context.Response.WriteAsync(JsonSerializer.Serialize(problemDetails));
            },
            OnForbidden = async context =>
            {

                context.Response.StatusCode = StatusCodes.Status403Forbidden;
                context.Response.ContentType = "application/problem+json";
                var problemDetails = new ProblemDetails
                {
                    Title = "Access Denied",
                    Status = StatusCodes.Status403Forbidden,
                    Detail = "You don't have permission to access this resource with your current credentials."
                };
                await context.Response.WriteAsync(JsonSerializer.Serialize(problemDetails));
            }
        };
    });

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("Admin", policy => policy.RequireRole("roles", "ROLE_ADMIN"));
});


var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.UseMiddleware<CustomAuthorizationExceptionHandler>();

app.MapTopicEndpoints();
app.MapIdeaEndpoints();
app.MapVoteEndpoints();

app.Run();
