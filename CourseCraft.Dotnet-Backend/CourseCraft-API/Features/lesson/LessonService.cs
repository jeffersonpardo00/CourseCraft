using System.Text.Json;

public class LessonService : ILessonService
{
    private IDataBaseService _dataBaseService;
    public LessonService(IDataBaseService dataBaseService)
    {
        _dataBaseService = dataBaseService;
    }

    public async Task<Result<LessonResponse[]>> CreateLessonsPlan (
        StudentAIRequest student,
        IChatAIService chatAIService
    )
    {
        var result = await chatAIService.GenerateLessonsPlan(student);
        string Explanation = "";
        string Strategies = "";


        if(result.Value != null)
        {
            using (JsonDocument doc = JsonDocument.Parse(result.Value))
            {
                JsonElement root = doc.RootElement;
                Explanation = root.GetProperty("Explanation").GetString()??"";
                Strategies = root.GetProperty("Strategies").GetString()??"";
                Console.WriteLine($"Explanation: {Explanation}, Strategies: {Strategies}");
            }
        }
        
        if (result.IsSuccess)
        {
            var mockLessons = new[]
                {
                    new NewLesson(
                        1,
                        "Class 1",
                        "Math",
                        new LessonContent
                        {
                            Explanation = Explanation,
                            Strategies = Strategies
                        }
                    )
                };
            
            var DBResult = await _dataBaseService.SaveLessonsPlan(mockLessons);

            if (!DBResult.IsSuccess)
            {
                return Result<LessonResponse[]>.Internal("Unable to save the generated lesson plan.");
            }

             var mockResult = new[]
                {
                    new LessonResponse(
                        1,
                        1,
                        "Class 1",
                        "Math",
                        new DateTime(2023, 1, 1),
                        new LessonContent
                        {
                            Explanation = "Explanation example",
                            Strategies = "Explanation example"
                        },
                        0
                    )
                };

            return Result<LessonResponse[]>.Success(mockResult);
        }
        else if (result.Error != null)
        {
            return Result<LessonResponse[]>.SetError(result.Error);
        }
        else
        {
            return Result<LessonResponse[]>.Internal();
        }
    }

    public async Task<Result<LessonResponse[]>> GetAllLessons(
        IChatAIService chatAIService
    ) {
            var mockLessons = new[]
                {
                    new LessonResponse(
                        1,
                        1,
                        "Class 1",
                        "Math",
                        new DateTime(2023, 1, 1),
                        new LessonContent
                        {
                            Explanation = "Explanation example",
                            Strategies = "Explanation example"
                        },
                        0
                    )
                };

            return Result<LessonResponse[]>.Success(mockLessons);
    }

    
}