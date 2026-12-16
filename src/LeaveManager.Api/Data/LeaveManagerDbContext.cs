using Microsoft.EntityFrameworkCore;

namespace LeaveManager.Api.Data;

/// <summary>The application's database. Its schema changes only through EF Core migrations.</summary>
public sealed class LeaveManagerDbContext(DbContextOptions<LeaveManagerDbContext> options) : DbContext(options);
