using Microsoft.EntityFrameworkCore;

public class CourseCraftDbContext : DbContext
{
    public CourseCraftDbContext(DbContextOptions<CourseCraftDbContext> options)
        : base(options)
    {
    }

    public DbSet<Lesson> Lessons => Set<Lesson>();
    public DbSet<Student> Students => Set<Student>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Lesson>(entity =>
        {
            entity.HasKey(x => x.LessonId);
            entity.Property(x => x.Title).IsRequired();
            entity.Property(x => x.Subject).IsRequired();
            entity.Property(x => x.Status).IsRequired();

            entity.OwnsOne(x => x.Content, content =>
            {
                content.Property(c => c.Explanation).HasColumnName("Explanation");
                content.Property(c => c.Strategies).HasColumnName("Strategies");
            });
        });

        modelBuilder.Entity<Student>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.FirstName).IsRequired();
            entity.Property(x => x.LastName).IsRequired();
            entity.Property(x => x.Email).IsRequired();
            entity.Property(x => x.BirthDate).IsRequired();

            entity.Ignore(x => x.Interests);
            entity.Ignore(x => x.Notes);
        });
    }
}
