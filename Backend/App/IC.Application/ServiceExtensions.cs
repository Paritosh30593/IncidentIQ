using IC.Application.ServiceContracts.Permission;
using IC.Application.ServiceContracts.Test;
using IC.Application.ServiceContracts.User;
using IC.Application.Services.Permission;
using IC.Application.Services.Test;
using IC.Application.Services.User;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;

namespace IC.Application
{
    public static class ServiceExtensions
    {
        public static void ConfigureApplicationServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddScoped<ITestService, TestService>();
            services.AddScoped<IUserService, UserService>();

            services.AddMemoryCache();
            services.AddScoped<IPermissionService, PermissionService>();
        }
    }
}
