using Catalogue.Domain.Interfaces;
using Catalogue.Domain.Interfaces.Repositories;
using Catalogue.Domain.Interfaces.Security;
using Catalogue.Infrastructure.Persistence;
using Catalogue.Infrastructure.Persistence.Context;
using Catalogue.Infrastructure.Persistence.Repositories;
using Catalogue.Infrastructure.Persistence.Repositories.Users;
using Catalogue.Infrastructure.Security;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Catalogue.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql(
                configuration.GetConnectionString("DefaultConnection")
            )
        );

        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<IPasswordHasher, Pbkdf2PasswordHasher>();

        return services;
    }
}