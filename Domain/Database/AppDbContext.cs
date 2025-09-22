using Domain.Entities.Sports;
using Domain.Entities.Users;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Domain.Database;

public class AppDbContext : IdentityDbContext<User, Role, int>
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlServer(
                "Data Source=87.248.150.247,33456;Initial Catalog=Woodchecker;User ID=sa;Password=mDp32-Ta$y6*e4;Trust Server Certificate=True");
        }
    }

    #region DbSets

    public DbSet<WorkoutGroup> WorkoutGroups { get; set; } 
    public DbSet<WorkoutTag> WorkoutTags { get; set; } 
    public DbSet<Tag> Tags { get; set; } 

    public DbSet<Category> Categories { get; set; } 

    public DbSet<MuscleGroup> MuscleGroups { get; set; } 
    public DbSet<Muscle> Muscles { get; set; } 

    public DbSet<Media> Media { get; set; } 

    public DbSet<FocusArea> FocusAreas { get; set; } 

    public DbSet<Experience> Experiences { get; set; } 
    public DbSet<ExType> ExTypes { get; set; } 
    public DbSet<ExMuscle> ExMuscles { get; set; } 
    public DbSet<ExFocus> ExFocuses { get; set; } 

    public DbSet<ExerciseType> ExerciseTypes { get; set; } 
    public DbSet<ExerciseEquipment> ExerciseEquipments { get; set; } 
    public DbSet<Equipment> Equipment { get; set; } 

    #endregion

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        foreach (var relationship in modelBuilder.Model.GetEntityTypes().SelectMany(e => e.GetForeignKeys()))
        {
            relationship.DeleteBehavior = DeleteBehavior.Restrict;
        }
    }
}