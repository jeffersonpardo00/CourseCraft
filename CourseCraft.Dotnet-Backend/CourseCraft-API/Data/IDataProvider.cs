public interface IDataProvider
{
    public Task<string> SaveLessonsPlan(NewLesson[] NewLessons);
}