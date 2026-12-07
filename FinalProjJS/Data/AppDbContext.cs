using Microsoft.EntityFrameworkCore;
using FinalProjJS.Models;

namespace FinalProjJS.Data
{
     public class  AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
        {
        public DbSet<Breakfast> BreakfastFoods => Set<Breakfast>();
        public DbSet<Student> Students => Set<Student>();
        }
    }
