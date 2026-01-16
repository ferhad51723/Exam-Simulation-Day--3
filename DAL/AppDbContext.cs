using Bilet_4.Models;
using Microsoft.EntityFrameworkCore;

namespace Bilet_4.DAL;
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }
    public DbSet<TeamMember> TeamMembers { get; set; }
}
