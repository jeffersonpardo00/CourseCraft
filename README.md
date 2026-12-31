# CourseCraft
Many people want to help educate children: parents, volunteers, community leaders, migrants, churches, NGOs, tutors without formal training.
But they don’t know:  what to teach, in what order, at what difficulty, or how to adapt to the child’s progress.

*CourseCraft* is the solution.
An AI-assisted curriculum guidance for non-professional educators.

# Session 11

## Completed
- A Mysql local database was created
- The data base was connected using entity framework

## Problems
- I don't know what is the better approach to change the AI provider and database
- New test and modification of existing test are needed are needed.

## Next session
- Complete tests for lessons feature []
- Create a repository pattern to incorporate databases []
- Create a pattern so it is easy to change the AI provider []

# Session 10

## Completed
- The frontend receives a lessons plan from gemini.
- The backend generates an lessonsPlan object correctly.

## Problems
- The Gemini API usually returns a service Unavailable error, A mocked response was needed.
- The data is not persistent, a database integration is needed

## Next session
- Complete tests for lessons feature []
- Create a repository pattern to incorporate databases []
- Create a pattern so it is easy to change the AI provider []
- Connect a local database [*]

# Session 9

## Completed
- A basic service that create a lessons plan was created in the backend
- The frontend is able to send a prompt trough a lessons endpoint

## Problems
- I'm not sure if the student data must travel from the frontend or be pull from DB
- The prompt sent to the AI-API is still an sketch
- Don't forget tests

## Next session
- Send the student object received from the backend to do the AI query [*]
- Create a lesson object created with the AI API reponse [*]
- Send the lesson to the front end [*]

# Session 8

## Completed
- GetAllLessons was connected successfully 
- A basic AI chat integration was made

## Problems
- The AIChat endpoint is not working properly
- The design of what I'll ask the LLM isn't done yet
- Dont forget the test!

## Next session
- Send a hardcoded prompt from the frontend and receive the response [*]
- Make an scketch of how the backend will interact with the AI integration []
- Create a MVP of the backend behavior []

# Session 7

## Completed
- The backend mock endpoint was made 
- A basic front end that receives the API response was created

## Problems
- I named the feature lesson-plan instead of session plan in the front end, I need to rename it
- I have to actually connect back and front
- I don't know what the actual session class properties will be.
- I don't know what data should i send to the AI api

## Next session
- Understand how can I connect my backend to an AI API [*]
- Design what should I send to the AI API []
- Connect my getAllSession to the API [*]

# Session 6

## Completed
- The profile student card design was put in the app
- The card was connected with the API retreaving mock data

## Problems
- I delegate the layout proccess to the AI. I need to study it to make changes
- I need to have a better understanding of the use cases to create the test

## Next session
- Create API endpoints with mock data that allows bring data for the frontend layout of this part of the lesson plan [*]
<img width="415" height="690" alt="image" src="https://github.com/user-attachments/assets/dafceff1-e570-4278-9ee4-a9078c887729" />
- Create one test by function created. Try to do test driven development []
- Generate the user interface with more structured promps [*]

# Session 5

## Completed
- A mockup of the important screens was done
- The frontend angular project was created

## Problems
- There are new ways to render a frontend app:
    - SSR - Server-Side Rendering
    - SSG / Prerendering - Static Site Generation.
  I went for the tradicional app, but I need to undestand the other two ways

## Next session
- Consume the get student by id endpoint [*]
- Create the layout of the student card in the lesson plan page [*]
- Create the neccesary endpoints for retreive mock data to the student card [*]
- Create the test for the classes in the API []
- Connect frontend layout with API [*]

# Session 4

## Completed
- A base test project was done
- The procedure of testing was understood
- GetStudent and createStudent was writen
- Following this [tutorial](https://www.youtube.com/watch?v=R2XpR4goN1s) as base

## Problems
- Knowledge gap in testing with dotnet

## Next session
- Do a scketch of the main three screens of the MVP [*]
- Do a base project for the front [*]
- consume the get student by id endpoint []


# Session 3

## Completed
- A mock GetStudent endpoint was created
- A hardcoded creted student endpoint was made
- I found a test tutorial in dotnet

## Problems
- I'm following the architecture of [this blog](https://medium.com/@nirman123.doshi/minimal-apis-in-net-from-zero-ceremony-to-production-grade-architecture-5f991033a509), Im pretty much just copy pasting, I have a knowledge gap there.
- I need better consistency and dicipline in my sessions

## Next session
- Write a test for getStudent (follow this [tutorial](https://www.youtube.com/watch?v=e9q-ocrt4UI&list=PLOeFnOV9YBa4Q1a7V5jWTGG9RSpKMYTpK) ) [*]
- Write a test for createStudent [*]
- Do a scketch the main three screens of the MVP []
- Understand what an [integration testing](https://www.youtube.com/watch?v=OPEC_7J1LOw&list=PLOeFnOV9YBa4Q1a7V5jWTGG9RSpKMYTpK&index=5) is.

# Session 2

## Completed
- Student model completed
- Project structure choosen

## Problems
- I advance slowly because there are somethings I don't remember or just don't know.
- I think too much of whats the better aproach 

## Next session
- Create a get Student endpoint [*]
- Write a create Student endpoint [*]
- Find how to write test in minimal .NET API [*]
- Write a test for getStudent [ ]
- Do a scketch of what the MVP Would consist []
  
# Session 1

## Completed
- "Hello world!" Minimal Web Application Created
- First commit in new branch
- Review of what .NET was 

## Problems
- I couldn't find the tutorial I was following for the minimal .NET API
- I still cannot understand how .NET MVC works
- Im not sure if studying minimal API would be a good idea because many legacy projects are written using controllers

## Next session
- Create the student model [*]
    {
      Name
      Age
      LearningLevel
      Interests
      Notes
    }
- Find a good file structure and logic [*]
- Create a get Student endpoint [ ]
- Write a create Student endpoint [ ]
- Find how to write test in minimal .NET API [ ]
- Write a test for getStudent [ ]
- Wirte a test for createStudent [ ]
- Study how MVC works // not interested rigth know

# Session 0

## Completed
- Created the gitHub repository
- Named the project
- Create the roadmap for the project

## Problems
- None

## Next session
- Set up the dotnet CLI [*]
- Download postman [*]
- Create .NET project trough command line [*]
- Connect the GitHub repository [*]
- Review what .NET was?? I remember is somthing like a transaltor like JAVA [*]
- Investigate about controllers, routes and dependency injection. what is that?
- recibe a static "Hello world" message in postman [*]
- Determine the version workflow // dont know wht this was
- Remember create test (how?? :o) [ ]
  
  
