using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Hosting;
using IC.WebAPI.Middleware;
using Serilog;

namespace IC.WebAPI.StartupExtensions
{
    public static class ConfigureApplicationsExtensions
    {
        public static void ConfigureApplications(this WebApplication app)
        {
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
            }

            app.UseMiddleware<ExceptionHandlingMiddleware>();

            app.UseHsts();
            app.UseHttpsRedirection();

            app.UseCors("AllowFrontend");

            app.UseSerilogRequestLogging();

            app.UseAuthentication();

            // After authentication so the claims are available, before authorization so audit writes and
            // permission checks share one resolved identity.
            app.UseMiddleware<CurrentUserMiddleware>();

            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}

