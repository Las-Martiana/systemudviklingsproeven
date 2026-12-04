using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Globalization;
using System.Security.Claims;
using systemudvikling.Components;
using systemudvikling.Models;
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
            builder.Services.AddCascadingAuthenticationState();
            builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
                .AddCookie(ConfigureAuthenticationCookie);
            builder.Services.AddAuthorization();


            #region Database
            string? connectionString = DotEnv.ReadMySqlConnectionString();
            builder.Services.AddSingleton(new DbConnectionFactory(connectionString));
            #endregion

            #region Repositories og Services
            builder.Services.AddScoped<IUserRepository, UserRepository>();
            builder.Services.AddScoped<IUserService, UserService>();
            builder.Services.AddScoped<IIngredientRepository, IngredientRepository>();
            builder.Services.AddScoped<IIngredientService, IngredientService>();
            builder.Services.AddScoped<IProductRepo, ProductRepo>();
            builder.Services.AddScoped<IProductService, ProductService>();

            #endregion

            var app = builder.Build();

            #region Endpoints
            app.MapPost("/api/account/login", async delegate (HttpContext context, IAntiforgery antiforgery, IUserService userService)
            {
                try
                {
                    await antiforgery.ValidateRequestAsync(context);
                }
                catch (AntiforgeryValidationException)
                {
                    return Results.BadRequest("Formularen er udløbet. Genindlæs login-siden og prøv igen.");
                }

                IFormCollection form = await context.Request.ReadFormAsync();
                string username = form["username"].ToString();
                string password = form["password"].ToString();
                User? user = await userService.ValidateCredentials(username, password);
                if (user is null)
                {
                    return Results.LocalRedirect("/login?error=invalid");
                }

                List<Claim> claims = new List<Claim>();
                claims.Add(new Claim(ClaimTypes.NameIdentifier, user.Id.ToString(CultureInfo.InvariantCulture)));
                claims.Add(new Claim(ClaimTypes.Name, user.Username));

                if (!string.IsNullOrWhiteSpace(user.RoleName))
                {
                    claims.Add(new Claim(ClaimTypes.Role, user.RoleName));
                }

                ClaimsIdentity identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                ClaimsPrincipal principal = new ClaimsPrincipal(identity);
                AuthenticationProperties properties = new AuthenticationProperties();
                properties.IsPersistent = false;

                await context.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal, properties);
                return Results.LocalRedirect("/");
            }).AllowAnonymous();

            app.MapPost("/api/account/logout", async delegate (HttpContext context, IAntiforgery antiforgery)
            {
                try
                {
                    await antiforgery.ValidateRequestAsync(context);
                }
                catch (AntiforgeryValidationException)
                {
                    return Results.BadRequest("Formularen er udløbet. Genindlæs siden og prøv igen.");
                }

                await context.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
                return Results.Redirect("/login");
            });
            #endregion

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
            app.UseHttpsRedirection();
            app.UseAuthentication();
            app.UseAuthorization();

            app.UseAntiforgery();

            app.MapStaticAssets();
            app.MapRazorComponents<App>()
                .AddInteractiveServerRenderMode();

            app.Run();
        }

        private static void ConfigureAuthenticationCookie(CookieAuthenticationOptions options)
        {
            options.LoginPath = "/login";
            options.Cookie.HttpOnly = true;
        }
    }
	public class Program
	{
		public static void Main(string[] args)
		{
			var builder = WebApplication.CreateBuilder(args);


			// Add services to the container.
			builder.Services.AddRazorComponents()
				.AddInteractiveServerComponents();
			builder.Services.AddCascadingAuthenticationState();
			builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
				.AddCookie(ConfigureAuthenticationCookie);
			builder.Services.AddAuthorization();


			#region Database
			string? connectionString = DotEnv.ReadMySqlConnectionString();
			builder.Services.AddSingleton(new DbConnectionFactory(connectionString));
			#endregion

			#region Repositories og Services
			builder.Services.AddScoped<IUserRepository, UserRepository>();
			builder.Services.AddScoped<IUserService, UserService>();
			builder.Services.AddScoped<IOrderRepository, OrderRepository>();
			builder.Services.AddScoped<IOrderService, OrderService>();
			builder.Services.AddScoped<IIngredientRepository, IngredientRepository>();
			builder.Services.AddScoped<IIngredientService, IngredientService>();

			#endregion

			var app = builder.Build();

			#region Endpoints
			app.MapPost("/api/account/login", async delegate (HttpContext context, IAntiforgery antiforgery, IUserService userService)
			{
				try
				{
					await antiforgery.ValidateRequestAsync(context);
				}
				catch (AntiforgeryValidationException)
				{
					return Results.BadRequest("Formularen er udløbet. Genindlæs login-siden og prøv igen.");
				}

				IFormCollection form = await context.Request.ReadFormAsync();
				string username = form["username"].ToString();
				string password = form["password"].ToString();
				User? user = await userService.ValidateCredentials(username, password);
				if (user is null)
				{
					return Results.LocalRedirect("/login?error=invalid");
				}

				List<Claim> claims = new List<Claim>();
				claims.Add(new Claim(ClaimTypes.NameIdentifier, user.Id.ToString(CultureInfo.InvariantCulture)));
				claims.Add(new Claim(ClaimTypes.Name, user.Username));

				if (!string.IsNullOrWhiteSpace(user.RoleName))
				{
					claims.Add(new Claim(ClaimTypes.Role, user.RoleName));
				}

				ClaimsIdentity identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
				ClaimsPrincipal principal = new ClaimsPrincipal(identity);
				AuthenticationProperties properties = new AuthenticationProperties();
				properties.IsPersistent = false;

				await context.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal, properties);
				return Results.LocalRedirect("/");
			}).AllowAnonymous();

			app.MapPost("/api/account/logout", async delegate (HttpContext context, IAntiforgery antiforgery)
			{
				try
				{
					await antiforgery.ValidateRequestAsync(context);
				}
				catch (AntiforgeryValidationException)
				{
					return Results.BadRequest("Formularen er udløbet. Genindlæs siden og prøv igen.");
				}

				await context.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
				return Results.Redirect("/login");
			});
			#endregion

			// Configure the HTTP request pipeline.
			if (!app.Environment.IsDevelopment())
			{
				app.UseExceptionHandler("/Error");
				// The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
				app.UseHsts();
			}

			app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
			app.UseHttpsRedirection();
			app.UseAuthentication();
			app.UseAuthorization();

			app.UseAntiforgery();

			app.MapStaticAssets();
			app.MapRazorComponents<App>()
				.AddInteractiveServerRenderMode();

			app.Run();
		}

		private static void ConfigureAuthenticationCookie(CookieAuthenticationOptions options)
		{
			options.LoginPath = "/login";
			options.Cookie.HttpOnly = true;
		}
	}
}
