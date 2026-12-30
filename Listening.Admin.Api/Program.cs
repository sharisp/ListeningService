using CSRedis;
using Listening.Admin.Api.Middlewares;
using Listening.Infrastructure;
using Listening.Infrastructure.Extensions;
using Listening.Infrastructure.Helper;
using Microsoft.AspNetCore.Authorization;

namespace Listening.Admin.Api
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            builder.Services.AddCommonApiCollection(builder.Configuration);
            // Add services to the container.
            builder.Services.AddInfrastructure(builder.Configuration);
          
            #region ×¢Èëredis
            string redisConnectionString = builder.Configuration["RedisConnection"];
            CSRedisClient cSRedisClient = new CSRedisClient(redisConnectionString);
            RedisHelper.Initialization(cSRedisClient);

            builder.Services.AddScoped<PermissionCheckHelper>();
            #endregion
            var app = builder.Build();
            QueryablePermissionExtensions.Configure(app.Services.GetRequiredService<IHttpContextAccessor>());
            app.UseRouting();
            app.UseCors("AllowAll");
            app.UseMiddleware<CustomerExceptionMiddleware>();
            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {

               // app.Urls.Add($"http://*:5017");
                app.UseSwagger();
                app.UseSwaggerUI();

            }
            /*   else
               {
                   var port = Environment.GetEnvironmentVariable("PORT") ?? "5000";
                   app.Urls.Add($"http://*:{port}");


               }*/

            //  app.UseHttpsRedirection();

            app.UseAuthorization();

            app.MapGet("/", [AllowAnonymous] () => "Hello from Listen Admin!");
            app.MapControllers();

            app.UseMiddleware<CustomPermissionCheckMiddleware>();
            app.UseMiddleware<CustomDataPermissionMiddleware>();
            app.Run();
        }
    }
}
