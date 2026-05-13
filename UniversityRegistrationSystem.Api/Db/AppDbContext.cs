using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using UniversityRegistrationSystem.Api.Entities;

namespace UniversityRegistrationSystem.Api.Db;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Student> Students { get; set; }

    public DbSet<Registration> Registrations { get; set; }
}
