using System.Data.Common;
using Microsoft.EntityFrameworkCore;

public class DataBaseService : IDataBaseService
{
    private readonly IDataProvider _dataProvider;

    public DataBaseService(IDataProvider dataProvider)
    {
        _dataProvider = dataProvider;
    }

    public async Task<DBResult<string>> SaveLessonsPlan(LessonResponse[] lessonResponses)
    {
        try
        {
            var result = await _dataProvider.SaveLessonsPlan(lessonResponses);
            return DBResult<string>.Success(result);
        }
        catch (DbUpdateException ex)
        {
            var err = $"Database update error: {ex.Message}";
            Console.WriteLine(err);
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