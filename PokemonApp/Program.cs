using Kontent.Ai.Delivery.Configuration;
using Kontent.Ai.Delivery.Extensions;
using MudBlazor.Services;
using PokemonApp.Components;

namespace PokemonApp
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddRazorComponents()
                .AddInteractiveServerComponents();
            builder.Services.AddRazorPages();
            builder.Services.AddMudServices();
            
            builder.Services.AddDeliveryClient((IDeliveryOptionsBuilder kbuilder) =>
                kbuilder
                    .WithEnvironmentId(builder.Configuration["EnvironmentId"])
                    .UseProductionApi(builder.Configuration["AccessKey"]).Build());

                   var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();

            app.UseStaticFiles();
 
            app.UseRouting();
            app.UseAntiforgery();
            app.MapRazorPages();
            app.MapRazorComponents<App>()
                .AddInteractiveServerRenderMode();
        
            app.Run();
            
            
        }
    }
}
