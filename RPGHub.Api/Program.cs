
using RPGHub.Application;
using RPGHub.Application.Logic;
using RPGHub.Common;
using RPGHub.Common.Config;
using RPGHub.Common.Logic;
using RPGHub.Infrastructure;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using StackExchange.Redis;
using System.Text;
using System.Security.Cryptography;


namespace RPGHub.Api
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            string? tokenKey = builder.Configuration["Tokens:Key"];
            if (string.IsNullOrWhiteSpace(tokenKey) || Encoding.ASCII.GetByteCount(tokenKey) < 32)
            {
                if (!builder.Environment.IsDevelopment())
                {
                    throw new InvalidOperationException("Tokens:Key debe contener al menos 32 bytes para HS256.");
                }

                // La clave temporal cambia al reiniciar la API de desarrollo.
                builder.Configuration["Tokens:Key"] = Convert.ToBase64String(RandomNumberGenerator.GetBytes(32));
            }

            ApiConfiguration.SetConfig(builder.Configuration);
            string connStr = ApiConfiguration.GetConnectionStringConfiguration("Conn");

            builder.Services.AddDbContext<SqlContext>(options => options.UseSqlServer(connStr).UseLazyLoadingProxies());

            bool cacheEnabled = builder.Configuration.GetValue<bool?>("Cache:Enabled")
                ?? !builder.Environment.IsDevelopment();
            string? redisConnection = builder.Configuration.GetConnectionString("RedisConnection");
            if (cacheEnabled && string.IsNullOrWhiteSpace(redisConnection))
            {
                throw new InvalidOperationException("Falta ConnectionStrings:RedisConnection.");
            }

            using ConnectionMultiplexer? multiplexer = cacheEnabled
                ? ConnectionMultiplexer.Connect(redisConnection!)
                : null;
            if (multiplexer != null)
            {
                CacheManager.Init(multiplexer);
            }

            // Add Security
            var key = Encoding.ASCII.GetBytes(ApiConfiguration.GetConfig("Tokens:Key"));
            builder.Services.AddAuthentication(x =>
            {
                x.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                x.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(x =>
            {
                x.RequireHttpsMetadata = false;
                x.SaveToken = true;
                x.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(key),
                    ValidateIssuer = false,
                    ValidateAudience = false
                };
            });



            builder.Services.AddScoped<ISqlContext, SqlContext>();
            builder.Services.AddScoped<IStuffLogic, StuffLogic>();
            builder.Services.AddScoped<ILogicProxy, LogicProxy>();
            builder.Services.AddHttpContextAccessor();


            // Add services to the container.
            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new() { Title = "RPGHub API", Version = "v1" });

                // Configuración para JWT
                c.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
                {
                    Description = "JWT Authorization header using the Bearer scheme. Example: \"Bearer {token}\"",
                    Name = "Authorization",
                    In = Microsoft.OpenApi.Models.ParameterLocation.Header,
                    Type = Microsoft.OpenApi.Models.SecuritySchemeType.Http,
                    Scheme = "bearer",
                    BearerFormat = "JWT"
                });

                c.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
                {
                    {
                        new Microsoft.OpenApi.Models.OpenApiSecurityScheme
                        {
                            Reference = new Microsoft.OpenApi.Models.OpenApiReference
                            {
                                Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                                Id = "Bearer"
                            }
                        },
                        new string[] {}
                    }
                });
            });

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();
            
            app.UseCors(x => x.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());

            app.UseAuthentication();
            app.UseAuthorization();


            app.MapControllers();

            app.Run();


        }
    }
}
