public class LanguageEntity
{
    public int LanguageId { get; set; }
    public required string Code { get; set; }
    public required string Name { get; set; }
    public ICollection<StudentEntity> Students { get; set; } = [];
}

public class LearningLevelEntity
{
    public int LearningLevelId { get; set; }
    public required string Name { get; set; }
    public required string Description { get; set; }
    public ICollection<StudentEntity> Students { get; set; } = [];
}

public class StudentEntity
{
    public int StudentId { get; set; }
    public required string FirstName { get; set; }
    public string? MiddleName { get; set; }
    public required string LastName { get; set; }
    public string? LastName2 { get; set; }
    public string? Email { get; set; }
    public DateTime BirthDate { get; set; }
    public int LearningLevelId { get; set; }
    public int LanguageId { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime LastAdjustment { get; set; }
    public LearningLevelEntity LearningLevel { get; set; } = null!;
    public LanguageEntity Language { get; set; } = null!;
    public ICollection<NoteEntity> Notes { get; set; } = [];
    public ICollection<InterestEntity> Interests { get; set; } = [];
}

public class SubjectEntity
{
    public int SubjectId { get; set; }
    public required string Name { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime LastAdjustment { get; set; }
    public ICollection<LessonEntity> Lessons { get; set; } = [];
}

public class LessonStatusEntity
{
    public int LessonStatusId { get; set; }
    public required string Name { get; set; }
    public required string Description { get; set; }
    public ICollection<LessonEntity> Lessons { get; set; } = [];
}

public class LessonEntity
{
    public int LessonId { get; set; }
    public int OrderIndex { get; set; }
    public int SubjectId { get; set; }
    public int LessonStatusId { get; set; }
    public required string Title { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime LastAdjustment { get; set; }
    public SubjectEntity Subject { get; set; } = null!;
    public LessonStatusEntity LessonStatus { get; set; } = null!;
    public ICollection<LessonContentEntity> LessonContents { get; set; } = [];
}

public class ContentTypeEntity
{
    public int ContentTypeId { get; set; }
    public required string Title { get; set; }
    public ICollection<LessonContentEntity> LessonContents { get; set; } = [];
}

public class LessonContentEntity
{
    public int LessonContentId { get; set; }
    public int LessonId { get; set; }
    public required string Content { get; set; }
    public int? ContentTypeId { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime LastAdjustment { get; set; }
    public LessonEntity Lesson { get; set; } = null!;
    public ContentTypeEntity? ContentType { get; set; }
}

public class NoteEntity
{
    public int NoteId { get; set; }
    public int StudentId { get; set; }
    public string? Title { get; set; }
    public required string Content { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime LastAdjustment { get; set; }
    public StudentEntity Student { get; set; } = null!;
}

public class InterestEntity
{
    public int InterestId { get; set; }
    public int StudentId { get; set; }
    public required string Title { get; set; }
    public string? Description { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime LastAdjustment { get; set; }
    public StudentEntity Student { get; set; } = null!;
}
