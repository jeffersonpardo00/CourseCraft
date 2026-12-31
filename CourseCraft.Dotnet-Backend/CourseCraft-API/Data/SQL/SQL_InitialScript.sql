
-- =========================================
-- 1. CREATE DATABASE
-- =========================================

CREATE DATABASE IF NOT EXISTS CourseCraftDB
CHARACTER SET utf8mb4
COLLATE utf8mb4_unicode_ci;

USE CourseCraftDB;

-- =========================================
-- 2. LANGUAGE
-- =========================================

CREATE TABLE IF NOT EXISTS Language (
    LanguageId INT NOT NULL AUTO_INCREMENT,
    Code VARCHAR(10) NOT NULL,
    Name VARCHAR(100) NOT NULL,

    PRIMARY KEY (LanguageId),
    UNIQUE (Code)
) ENGINE = InnoDB;


-- =========================================
-- 3. LEARNING LEVEL
-- =========================================

CREATE TABLE IF NOT EXISTS LearningLevel (
    LearningLevelId INT NOT NULL AUTO_INCREMENT,
    Name VARCHAR(100) NOT NULL,
    Description TEXT NOT NULL,

    PRIMARY KEY (LearningLevelId),
    UNIQUE (Name)
) ENGINE = InnoDB;

-- =========================================
-- 4. STUDENT
-- =========================================

CREATE TABLE IF NOT EXISTS Student (
    StudentId INT NOT NULL AUTO_INCREMENT,
    FirstName VARCHAR(100) NOT NULL,
    MiddleName VARCHAR(100),
    LastName VARCHAR(100) NOT NULL,
    LastName2 VARCHAR(100),
    Email VARCHAR(255),
    BirthDate DATE NOT NULL,
    LearningLevelId INT NOT NULL,
    LanguageId INT NOT NULL,
    CreatedAt TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    LastAdjustment TIMESTAMP DEFAULT CURRENT_TIMESTAMP,

    PRIMARY KEY (StudentId),

    CONSTRAINT fk_Student_Language
        FOREIGN KEY (LanguageId)
        REFERENCES Language(LanguageId)
        ON DELETE RESTRICT,
	
    CONSTRAINT fk_Student_LearningLevel
        FOREIGN KEY (LearningLevelId)
        REFERENCES LearningLevel(LearningLevelId)
        ON DELETE RESTRICT
) ENGINE = InnoDB;


-- =========================================
-- 4. SUBJECT
-- =========================================

CREATE TABLE IF NOT EXISTS Subject (
    SubjectId INT NOT NULL AUTO_INCREMENT,
    Name VARCHAR(255) NOT NULL,
    CreatedAt TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    LastAdjustment TIMESTAMP DEFAULT CURRENT_TIMESTAMP,

    PRIMARY KEY (SubjectId)
) ENGINE = InnoDB;


-- =========================================
-- 4. STATUS
-- =========================================

CREATE TABLE IF NOT EXISTS LessonStatus (
    LessonStatusId INT NOT NULL AUTO_INCREMENT,
    Name VARCHAR(100) NOT NULL,
    Description TEXT NOT NULL,

    PRIMARY KEY (LessonStatusId),
    UNIQUE (Name)
) ENGINE = InnoDB;

-- =========================================
-- 5. LESSON
-- =========================================

CREATE TABLE IF NOT EXISTS Lesson (
    LessonId INT NOT NULL AUTO_INCREMENT,
    orderIndex INT NOT NULL,
    SubjectId INT NOT NULL,
    Title VARCHAR(255) NOT NULL,
    LessonStatusId INT DEFAULT 0 NOT NULL,
    CreatedAt TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    LastAdjustment TIMESTAMP DEFAULT CURRENT_TIMESTAMP,

    PRIMARY KEY (LessonId),

    CONSTRAINT fk_Lesson_Subject
        FOREIGN KEY (SubjectId)
        REFERENCES Subject(SubjectId)
        ON DELETE CASCADE,
        
	CONSTRAINT fk_Lesson_status
        FOREIGN KEY (LessonStatusId)
        REFERENCES LessonStatus(LessonStatusId)
        ON DELETE CASCADE
    
) ENGINE = InnoDB;

-- =========================================
-- 6. CONTENT TYPE
-- =========================================

CREATE TABLE IF NOT EXISTS ContentType (
    ContentTypeId INT NOT NULL AUTO_INCREMENT,
    Title VARCHAR(255) NOT NULL,

    PRIMARY KEY (ContentTypeId),
    UNIQUE (Title)
) ENGINE = InnoDB;

-- =========================================
-- 7. LESSON CONTENT
-- =========================================

CREATE TABLE IF NOT EXISTS LessonContent (
    LessonContentId INT NOT NULL AUTO_INCREMENT,
    LessonId INT NOT NULL,
    Content MEDIUMTEXT NOT NULL,
    ContentTypeId INT,
    CreatedAt TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    LastAdjustment TIMESTAMP DEFAULT CURRENT_TIMESTAMP,

    PRIMARY KEY (LessonContentId),

    CONSTRAINT fk_LessonContent_Lesson
        FOREIGN KEY (LessonId)
        REFERENCES Lesson(LessonId)
        ON DELETE CASCADE,

    CONSTRAINT fk_LessonContent_ContentType
        FOREIGN KEY (ContentTypeId)
        REFERENCES ContentType(ContentTypeId)
        ON DELETE RESTRICT
) ENGINE = InnoDB;


-- =========================================
-- 8. NOTE
-- =========================================

CREATE TABLE IF NOT EXISTS Note (
    NoteId INT NOT NULL AUTO_INCREMENT,
    StudentId INT NOT NULL,
    Title VARCHAR(255),
    Content MEDIUMTEXT NOT NULL,
    CreatedAt TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    LastAdjustment TIMESTAMP DEFAULT CURRENT_TIMESTAMP,

    PRIMARY KEY (NoteId),

    CONSTRAINT fk_Note_Student
        FOREIGN KEY (StudentId)
        REFERENCES Student(StudentId)
        ON DELETE CASCADE
) ENGINE = InnoDB;


-- =========================================
-- 9. INTEREST
-- =========================================

CREATE TABLE IF NOT EXISTS Interest (
    InterestId INT NOT NULL AUTO_INCREMENT,
    StudentId INT NOT NULL,
    Title VARCHAR(255) NOT NULL,
    Description TEXT,
    CreatedAt TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    LastAdjustment TIMESTAMP DEFAULT CURRENT_TIMESTAMP,

    PRIMARY KEY (InterestId),

    CONSTRAINT fk_Interest_Student
        FOREIGN KEY (StudentId)
        REFERENCES Student(StudentId)
        ON DELETE CASCADE
) ENGINE = InnoDB;


-- =========================================
-- 10. INSERT DEFAULT LANGUAGES
-- =========================================

INSERT IGNORE INTO Language (Code, Name)
VALUES
    ('en', 'English'),
    ('es', 'Spanish'),
    ('zh-TW', 'Traditional Chinese'),
    ('zh-CN', 'Simplified Chinese'),
    ('ja', 'Japanese'),
    ('fr', 'French');

-- =========================================
-- 11. INSERT DEFAULT LESSON STATUS
-- =========================================

INSERT IGNORE INTO LessonStatus (Name, Description)
VALUES
    ('Created', 'Default stauts'),
    ('Adjusted', 'Lesson has been modified'),
    ('Completed', 'The lesson has been delivered and feedback has been provided.');

-- =========================================
-- 12. INSERT DEFAULT CONTENT TYPES
-- =========================================

INSERT IGNORE INTO ContentType (Title)
VALUES
    ('Explanation'),
    ('Strategies');


-- =========================================
-- 13. INSERT DEFAULT SUBJECT
-- =========================================

INSERT INTO Subject (Name)
values ('maths');

-- Maths is inserted when assigned to a student.
-- See example below.

-- =========================================
-- 14. INSERT DEFAULT LEARNING LEVEL
-- =========================================
 INSERT INTO LearningLevel (Name, Description)
 VALUES ( '1', 'PRIMARY - FIRST');

-- =========================================
-- 15. VERIFY TABLES AND REFERENCE DATA
-- =========================================

SHOW TABLES;

SELECT * FROM Language;

SELECT * FROM ContentType;

SELECT * FROM Subject;

SELECT * FROM LearningLevel;
