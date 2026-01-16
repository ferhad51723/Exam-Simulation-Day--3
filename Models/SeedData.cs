using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Bilet_4.DAL;
using System;
using System.Linq;

namespace Bilet_4.Models;

public static class SeedData
{
    public static void Initialize(IServiceProvider serviceProvider)
    {
        using (var context = new AppDbContext(
            serviceProvider.GetRequiredService<
                DbContextOptions<AppDbContext>>()))
        {
            // Look for any movies.
            if (context.TeamMembers.Any())
            {
                return;   // DB has been seeded
            }
            context.TeamMembers.AddRange(
                new TeamMember
                {
                    Name = "Walter",
                    Surname = "White",
                    Job = "Chief Executive Officer",
                    ImageUrl = "assets/img/team/team-1.jpg"
                },
                new TeamMember
                {
                    Name = "Sarah",
                    Surname = "Jhonson",
                    Job = "Product Manager",
                    ImageUrl = "assets/img/team/team-2.jpg"
                }
            );
            context.SaveChanges();
        }
    }
}
