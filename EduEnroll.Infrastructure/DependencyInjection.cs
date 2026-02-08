using EduEnroll.Application.Interfaces;
using EduEnroll.Domain.Interfaces;
using EduEnroll.Infrastructure.Data;
using EduEnroll.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace EduEnroll.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<EduEnrollDbContext>(options =>
            options.UseSqlServer(
                configuration.GetConnectionString("DefaultConnection"),
                b => b.MigrationsAssembly(typeof(EduEnrollDbContext).Assembly.FullName)));

        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<CourseRepository>();

        services.AddScoped<ICourseRepository>(sp => sp.GetRequiredService<CourseRepository>());

        services.AddScoped<ICourseQueries>(sp => sp.GetRequiredService<CourseRepository>()); 
        services.AddScoped<IEnrollmentRepository, EnrollmentRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        return services;
    }
}
