using SyncloClient.Application;
using SyncloClient.Domain.Interfaces;
using SyncloClient.Infrastructure.Mappings;
using SyncloClient.Infrastructure.Persistence;
using SyncloClient.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace SyncloClient.Infrastructure;

public static class ServiceCollectionExtension
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, string connectionString)
    {
        // Add DbContext
        services.AddDbContext<AttendanceDbContext>(options =>
            options.UseSqlServer(connectionString, sqlOptions =>
            {
                sqlOptions.EnableRetryOnFailure();
            }));

        // Add Repositories
        services.AddScoped<IAttendanceRepository, AttendanceRepository>();

        // Add Application Services
        services.AddApplicationServices();

        // Add AutoMapper
        services.AddAutoMapper(typeof(InfrastructureMappingProfile));

        return services;
    }
}
