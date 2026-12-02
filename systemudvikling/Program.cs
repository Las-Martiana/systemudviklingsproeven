using systemudvikling.Components;
using systemudvikling.Repositories;
using systemudvikling.Services;
using systemudvikling.Tools;
using systemudvikling.Tools.game_match_api.tools;

namespace systemudvikling
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);


            // Add services to the container.
            builder.Services.AddRazorComponents()
                .AddInteractiveServerComponents();


            #region Database
            string? connectionString = DotEnv.ReadMySqlConnectionString();
            builder.Services.AddSingleton(new DbConnectionFactory(connectionString));
            #endregion

            #region Repositories og Services
            builder.Services.AddScoped<IUserRepository, UserRepository>();
            builder.Services.AddScoped<IUserService, UserService>();
			builder.Services.AddScoped<IIngredientRepository, IngredientRepository>();
			builder.Services.AddScoped<IIngredientService, IngredientService>();

			#endregion

			var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
            app.UseHttpsRedirection();

            app.UseAntiforgery();

            app.MapStaticAssets();
            app.MapRazorComponents<App>()
                .AddInteractiveServerRenderMode();

            app.Run();
            // Hej hej
        }
    }
}
