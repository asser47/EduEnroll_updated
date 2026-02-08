using Dapper;
using EduEnroll.Application.Interfaces;
using EduEnroll.Application.DTOs;
using EduEnroll.Domain.Entities;
using EduEnroll.Domain.Interfaces;
using EduEnroll.Infrastructure.Data;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace EduEnroll.Infrastructure.Repositories;

public class CourseRepository : ICourseRepository, ICourseQueries
{
    private readonly EduEnrollDbContext _context;
    private readonly string _connectionString;

    public CourseRepository(EduEnrollDbContext context, IConfiguration configuration)
    {
        _context = context;
        _connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string not found.");
    }

    public async Task<Course?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _context.Courses
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
    }

    public async Task<IEnumerable<CourseDto>> GetAllCoursesWithCountAsync(CancellationToken cancellationToken = default)
    {
        const string sql = @"
        SELECT 
            c.Id, 
            c.Title, 
            c.MaxCapacity, 
            c.CurrentEnrollmentCount AS CurrentEnrollment,
            c.StartDate, 
            c.EndDate    
        FROM Courses c
        ORDER BY c.StartDate";

        await using var connection = new SqlConnection(_connectionString);
        return await connection.QueryAsync<CourseDto>(new CommandDefinition(sql, cancellationToken: cancellationToken));
    }
}