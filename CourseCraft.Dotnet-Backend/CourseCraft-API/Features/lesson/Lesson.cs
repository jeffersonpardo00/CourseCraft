public class Lesson
{
    public required int LessonId { get; set; }
    public required int OrderIndex { get; set; }
    public required string Title { get; set; }
    public required string Subject { get; set; }
    public DateTime LastAdjustement { get; set; }
    public required LessonContent Content { get; set; }
    public required int Status { get; set; }
}

public class LessonContent
{
    public required string Explanation { get; set; }
    public required string Strategies { get; set; }
 
}