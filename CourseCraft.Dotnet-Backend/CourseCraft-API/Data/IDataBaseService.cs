public interface IDataBaseService
{
    public Task<DBResult<string>> SaveLessonsPlan(NewLesson[] NewLessons);
}