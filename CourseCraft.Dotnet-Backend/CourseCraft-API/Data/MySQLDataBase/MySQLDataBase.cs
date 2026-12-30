public class MySQLDataBase : IDataProvider
{
    private readonly CourseCraftDbContext _dbContext;

    public MySQLDataBase(CourseCraftDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<string> SaveLessonsPlan(LessonResponse[] lessonResponses)
    {
        ArgumentNullException.ThrowIfNull(lessonResponses);

        foreach (var lessonResponse in lessonResponses)
        {
            var lesson = new Lesson
            {
                LessonId = lessonResponse.Id,
                Title = lessonResponse.Title,
                Subject = lessonResponse.Subject,
                LastAdjustement = lessonResponse.LastAdjustement,
                Status = lessonResponse.Status,
                Content = new LessonContent
                {
                    Explanation = lessonResponse.Content.Explanation,
                    Strategies = lessonResponse.Content.Strategies
                }
            };

            _dbContext.Lessons.Update(lesson);
        }

        await _dbContext.SaveChangesAsync();
        return $"Saved {lessonResponses.Length} lessons";
    }
}