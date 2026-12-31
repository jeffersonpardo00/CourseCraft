using System.Data.Common;
using Microsoft.EntityFrameworkCore;

public class DataBaseService : IDataBaseService
{
    private readonly IDataProvider _dataProvider;

    public DataBaseService(IDataProvider dataProvider)
    {
        _dataProvider = dataProvider;
    }

    public async Task<DBResult<string>> SaveLessonsPlan(NewLesson[] NewLessons)
    {
        try
        {
            var result = await _dataProvider.SaveLessonsPlan(NewLessons);
            return DBResult<string>.Success(result);
        }
        catch (DbUpdateException ex)
        {
            var innerMessage = ex.InnerException?.Message ?? ex.Message;
            var err = $"Database update error: {innerMessage}";
            Console.WriteLine(err);
            Console.WriteLine(ex.ToString());
            return DBResult<string>.DBInternalError(err);
        }
        catch (DbException ex)
        {
            var err = $"Database engine error ({ex.ErrorCode}): {ex.Message}";
            Console.WriteLine(err);
            return DBResult<string>.DBInternalError(err);
        }
    }
}