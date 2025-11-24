using SyncloClient.Application.Interfaces;
using SyncloClient.Application.Mappings;
using SyncloClient.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace SyncloClient.Application;

public static class ServiceCollectionExtension
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<IAttendanceService, AttendanceService>();
        services.AddAutoMapper(typeof(ApplicationMappingProfile));

        return services;
    }
}
