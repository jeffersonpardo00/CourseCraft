using Microsoft.EntityFrameworkCore;

public class MySQLDataBase : IDataProvider
{
    private readonly CourseCraftDbContext _dbContext;

    public MySQLDataBase(CourseCraftDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<string> SaveLessonsPlan(NewLesson[] newLessons)
    {
        ArgumentNullException.ThrowIfNull(newLessons);

        foreach (var newLesson in newLessons)
        {
            var subject = await _dbContext.Subjects
                .SingleOrDefaultAsync(x => x.Name == newLesson.Subject);

            if (subject is null)
            {
                subject = new SubjectEntity { Name = newLesson.Subject };
                _dbContext.Subjects.Add(subject);
            }

            var explanationType = await _dbContext.ContentTypes
                .SingleOrDefaultAsync(x => x.Title == "Explanation");
            if (explanationType is null)
            {
                explanationType = new ContentTypeEntity { Title = "Explanation" };
                _dbContext.ContentTypes.Add(explanationType);
            }

            var strategiesType = await _dbContext.ContentTypes
                .SingleOrDefaultAsync(x => x.Title == "Strategies");
            if (strategiesType is null)
            {
                strategiesType = new ContentTypeEntity { Title = "Strategies" };
                _dbContext.ContentTypes.Add(strategiesType);
            }

            LessonEntity lesson;
            
                lesson = new LessonEntity
                {
                    Subject = subject,
                    Title = newLesson.Title
                };
                _dbContext.Lessons.Add(lesson);
            
           
                _dbContext.LessonContents.Add(new LessonContentEntity
                {
                    Lesson = lesson,
                    ContentType = explanationType,
                    Content = newLesson.Content.Explanation
                });
          
                _dbContext.LessonContents.Add(new LessonContentEntity
                {
                    Lesson = lesson,
                    ContentType = strategiesType,
                    Content = newLesson.Content.Strategies
                });
          
        }

        await _dbContext.SaveChangesAsync();
        return $"Saved {newLessons.Length} lessons";
    }
}