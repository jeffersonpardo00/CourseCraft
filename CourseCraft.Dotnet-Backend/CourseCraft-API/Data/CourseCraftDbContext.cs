using Microsoft.EntityFrameworkCore;

public class CourseCraftDbContext : DbContext
{
    public CourseCraftDbContext(DbContextOptions<CourseCraftDbContext> options)
        : base(options)
    {
    }

    public DbSet<LanguageEntity> Languages => Set<LanguageEntity>();
    public DbSet<LearningLevelEntity> LearningLevels => Set<LearningLevelEntity>();
    public DbSet<StudentEntity> Students => Set<StudentEntity>();
    public DbSet<SubjectEntity> Subjects => Set<SubjectEntity>();
    public DbSet<LessonStatusEntity> LessonStatuses => Set<LessonStatusEntity>();
    public DbSet<LessonEntity> Lessons => Set<LessonEntity>();
    public DbSet<ContentTypeEntity> ContentTypes => Set<ContentTypeEntity>();
    public DbSet<LessonContentEntity> LessonContents => Set<LessonContentEntity>();
    public DbSet<NoteEntity> Notes => Set<NoteEntity>();
    public DbSet<InterestEntity> Interests => Set<InterestEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<LanguageEntity>(entity =>
        {
            entity.ToTable("Language");
            entity.HasKey(x => x.LanguageId);
            entity.Property(x => x.Code).HasMaxLength(10).IsRequired();
            entity.Property(x => x.Name).HasMaxLength(100).IsRequired();
            entity.HasIndex(x => x.Code).IsUnique();
        });

        modelBuilder.Entity<LearningLevelEntity>(entity =>
        {
            entity.ToTable("LearningLevel");
            entity.HasKey(x => x.LearningLevelId);
            entity.Property(x => x.Name).HasMaxLength(100).IsRequired();
            entity.Property(x => x.Description).HasColumnType("TEXT").IsRequired();
            entity.HasIndex(x => x.Name).IsUnique();
        });

        modelBuilder.Entity<StudentEntity>(entity =>
        {
            entity.ToTable("Student");
            entity.HasKey(x => x.StudentId);
            entity.Property(x => x.FirstName).HasMaxLength(100).IsRequired();
            entity.Property(x => x.MiddleName).HasMaxLength(100);
            entity.Property(x => x.LastName).HasMaxLength(100).IsRequired();
            entity.Property(x => x.LastName2).HasMaxLength(100);
            entity.Property(x => x.Email).HasMaxLength(255);
            entity.Property(x => x.BirthDate).HasColumnType("DATE").IsRequired();
            entity.Property(x => x.CreatedAt).HasColumnType("TIMESTAMP").HasDefaultValueSql("CURRENT_TIMESTAMP").ValueGeneratedOnAdd();
            entity.Property(x => x.LastAdjustment).HasColumnType("TIMESTAMP").HasDefaultValueSql("CURRENT_TIMESTAMP").ValueGeneratedOnAdd();

            entity.HasOne(x => x.Language)
                .WithMany(x => x.Students)
                .HasForeignKey(x => x.LanguageId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(x => x.LearningLevel)
                .WithMany(x => x.Students)
                .HasForeignKey(x => x.LearningLevelId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<SubjectEntity>(entity =>
        {
            entity.ToTable("Subject");
            entity.HasKey(x => x.SubjectId);
            entity.Property(x => x.Name).HasMaxLength(255).IsRequired();
            entity.Property(x => x.CreatedAt).HasColumnType("TIMESTAMP").HasDefaultValueSql("CURRENT_TIMESTAMP").ValueGeneratedOnAdd();
            entity.Property(x => x.LastAdjustment).HasColumnType("TIMESTAMP").HasDefaultValueSql("CURRENT_TIMESTAMP").ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<LessonStatusEntity>(entity =>
        {
            entity.ToTable("LessonStatus");
            entity.HasKey(x => x.LessonStatusId);
            entity.Property(x => x.Name).HasMaxLength(100).IsRequired();
            entity.Property(x => x.Description).HasColumnType("TEXT").IsRequired();
            entity.HasIndex(x => x.Name).IsUnique();
        });

        modelBuilder.Entity<LessonEntity>(entity =>
        {
            entity.ToTable("Lesson");
            entity.HasKey(x => x.LessonId);
            entity.Property(x => x.OrderIndex).HasColumnName("orderIndex").IsRequired();
            entity.Property(x => x.Title).HasMaxLength(255).IsRequired();
            entity.Property(x => x.CreatedAt).HasColumnType("TIMESTAMP").HasDefaultValueSql("CURRENT_TIMESTAMP").ValueGeneratedOnAdd();
            entity.Property(x => x.LastAdjustment).HasColumnType("TIMESTAMP").HasDefaultValueSql("CURRENT_TIMESTAMP").ValueGeneratedOnAdd();

            entity.HasOne(x => x.Subject)
                .WithMany(x => x.Lessons)
                .HasForeignKey(x => x.SubjectId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(x => x.LessonStatus)
                .WithMany(x => x.Lessons)
                .HasForeignKey(x => x.LessonStatusId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<ContentTypeEntity>(entity =>
        {
            entity.ToTable("ContentType");
            entity.HasKey(x => x.ContentTypeId);
            entity.Property(x => x.Title).HasMaxLength(255).IsRequired();
            entity.HasIndex(x => x.Title).IsUnique();
        });

        modelBuilder.Entity<LessonContentEntity>(entity =>
        {
            entity.ToTable("LessonContent");
            entity.HasKey(x => x.LessonContentId);
            entity.Property(x => x.Content).HasColumnType("MEDIUMTEXT").IsRequired();
            entity.Property(x => x.CreatedAt).HasColumnType("TIMESTAMP").HasDefaultValueSql("CURRENT_TIMESTAMP").ValueGeneratedOnAdd();
            entity.Property(x => x.LastAdjustment).HasColumnType("TIMESTAMP").HasDefaultValueSql("CURRENT_TIMESTAMP").ValueGeneratedOnAdd();

            entity.HasOne(x => x.Lesson)
                .WithMany(x => x.LessonContents)
                .HasForeignKey(x => x.LessonId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(x => x.ContentType)
                .WithMany(x => x.LessonContents)
                .HasForeignKey(x => x.ContentTypeId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<NoteEntity>(entity =>
        {
            entity.ToTable("Note");
            entity.HasKey(x => x.NoteId);
            entity.Property(x => x.Title).HasMaxLength(255);
            entity.Property(x => x.Content).HasColumnType("MEDIUMTEXT").IsRequired();
            entity.Property(x => x.CreatedAt).HasColumnType("TIMESTAMP").HasDefaultValueSql("CURRENT_TIMESTAMP").ValueGeneratedOnAdd();
            entity.Property(x => x.LastAdjustment).HasColumnType("TIMESTAMP").HasDefaultValueSql("CURRENT_TIMESTAMP").ValueGeneratedOnAdd();

            entity.HasOne(x => x.Student)
                .WithMany(x => x.Notes)
                .HasForeignKey(x => x.StudentId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<InterestEntity>(entity =>
        {
            entity.ToTable("Interest");
            entity.HasKey(x => x.InterestId);
            entity.Property(x => x.Title).HasMaxLength(255).IsRequired();
            entity.Property(x => x.Description).HasColumnType("TEXT");
            entity.Property(x => x.CreatedAt).HasColumnType("TIMESTAMP").HasDefaultValueSql("CURRENT_TIMESTAMP").ValueGeneratedOnAdd();
            entity.Property(x => x.LastAdjustment).HasColumnType("TIMESTAMP").HasDefaultValueSql("CURRENT_TIMESTAMP").ValueGeneratedOnAdd();

            entity.HasOne(x => x.Student)
                .WithMany(x => x.Interests)
                .HasForeignKey(x => x.StudentId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
