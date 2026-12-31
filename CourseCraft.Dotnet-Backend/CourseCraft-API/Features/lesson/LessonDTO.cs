public record LessonResponse
(
    int LessonId,
    int OrderIndex,
    string Title,
    string Subject,
    DateTime LastAdjustement,
    LessonContent Content,
    int Status
);

public record NewLesson
(
    int OrderIndex,
    string Title,
    string Subject,
    LessonContent Content
);