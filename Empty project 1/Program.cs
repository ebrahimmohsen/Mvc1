using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Graph.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WebApplication = Microsoft.AspNetCore.Builder.WebApplication;
namespace Empty_project_1
{
    public class Program
    {
        public static void Main(string[] args)
        {
            //(args).Build().Run();
            var WepApplicationBuilder = WebApplication.CreateBuilder();

            #region ConfigureServices
            WepApplicationBuilder.Services.AddControllersWithViews(); 
            #endregion
            var app = WepApplicationBuilder.Build();

            #region Configure
            if (app.Environment.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }

            app.UseRouting();
            app.MapGet("/", async context =>
               {
                   await context.Response.WriteAsync("Hello World!");
               });

            app.MapGet("/hamada", async context =>
            {
                await context.Response.WriteAsync("Hello hamada!");
            });
            //app.UseEndpoints(endpoints =>
            //{
            //    endpoints.MapGet("/", async context =>
            //    {
            //        await context.Response.WriteAsync("Hello World!");
            //    });
            //}); 
            #endregion
            app.Run();

        }
        }

    //public static IHostBuilder CreateHostBuilder(string[] args) =>
    //    Host.CreateDefaultBuilder(args)
    //        .ConfigureWebHostDefaults(webBuilder =>
    //        {
    //            webBuilder.UseStartup<Startup>();
    //        });
}


