using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using TaskManagement.DbContexts;
using System.Text;

namespace TaskManagement
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            builder.Services.AddOpenApi();

            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            // Token Configuration
            builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                var key = Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!); // Define the secret key
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = false, // The Source Where The Token Is Issued
                    ValidateAudience = false, // The Users Whom Can Use This Token
                    ValidateIssuerSigningKey = true, // Make Sure That The Token Is Using My Secret Key
                    IssuerSigningKey = new SymmetricSecurityKey(key), // Generate The Token Using Our Key
                };
            });

            // Container : Create New Object From DbContext : Dependency Injection
            builder.Services.AddDbContext<TaskManagementContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("TaskManagementContext"))
            );

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();

                app.UseSwagger();
                app.UseSwaggerUI();
            }
            // Middlewares
            app.UseHttpsRedirection();

            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}
