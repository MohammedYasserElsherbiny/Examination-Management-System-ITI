# Examination Management System

Console-based Examination Management System implemented in C# (.NET 10).

## Overview

This project models a small exam platform featuring:

- Multiple question types (`TrueFalseQuestion`, `ChooseOneQuestion`, `ChooseAllQuestion`).
- Practice and Final exam types (`PracticeExam`, `FinalExam`).
- Simple student notification using events (`ExamStartedHandler`, `ExamEventArgs`).
- Automatic exam correction and score calculation.
- File logging of questions via `QuestionList` (append mode).
- A small generic `Repository<T>` that uses an internal `T[]` and supports `Add`, `Remove`, `Sort`, `GetAll`.

The implementation follows an object-oriented design with inheritance, polymorphism, interfaces, and basic I/O.

## Requirements

- .NET 10 SDK
- C# 14 language version

## Project structure (key folders / files)

- `Program.cs` — application entrypoint and demo scenario
- `AnswerModel/Answer.cs`, `AnswerModel/AnswerList.cs`
- `QuestionModel/Question.cs`, `QuestionModel/QuestionList.cs`, question subtypes
- `ExamModel/Exam.cs`, `ExamModel/PracticeExam.cs`, `ExamModel/FinalExam.cs`, `ExamModel/ExamMode.cs`
- `SubjectModel/Subject.cs`
- `StudentModel/Student.cs`
- `EventInfrastructure/ExamStartedHandler.cs`, `EventInfrastructure/ExamEventArgs.cs`
- `Repository.cs` — generic repository using arrays

## Build and run

1. From the repository root run:

   `dotnet build "Examination Management System/Examination Management System.csproj"`

2. Run the app:

   `dotnet run --project "Examination Management System/Examination Management System.csproj"`

3. Follow the console prompt to select exam type (enter `1` for Practice or `2` for Final).

On exam selection the program will:

- Create/append question logs in files used by `QuestionList` (the demo creates `QsP.txt` for Practice and `QsF.txt` for Final).
- Notify enrolled students when the exam starts (console messages).
- Display the exam questions and simulated student answers, then finish and print results.

## Notes and known TODOs

- The assignment required replacing `List<T>` with arrays (`T[]`) across the domain; currently some collections still use `List<T>` (this is a non-trivial, repo-wide change).
- Student answers in the demo are simulated. You can replace the simulated answers with interactive input in `Program.cs`.
- Additional enhancements: persist exam results to file, implement countdown timer, add unit tests, and provide a UML diagram.

## Design decisions

- `Exam` raises an `ExamStarted` event; `Subject.NotifyStudents` subscribes enrolled students to that event so they are notified when an exam starts.
- `QuestionList` logs each added question to a file passed via its constructor.
- `AnswerList` and `Repository<T>` use internal arrays/lists but keep a simple API (`Add`, indexer, `GetById`, `Sort`).

## Images

The repository includes a `res` folder for supporting images used in the README and documentation. Place three images in the `res` folder and they will render here. Recommended filenames (adjust if your files differ):

- `res/diagram.png` — UML class diagram
- `res/screenshot.png` — sample console output / screenshot
- `res/logged_questions.png` — example of the logged question file

If the images are present in `res/` they will display below:

![UML Diagram](https://github.com/MohammedYasserElsherbiny/Examination-Management-System-ITI/blob/master/res/Screenshot%202026-03-07%20023342.png)

![Sample Output](https://github.com/MohammedYasserElsherbiny/Examination-Management-System-ITI/blob/master/res/Screenshot%202026-03-07%20023810.png)

![Logged Questions](https://github.com/MohammedYasserElsherbiny/Examination-Management-System-ITI/blob/master/res/Screenshot%202026-03-07%20023823.png)

## Contributing

Contributions are welcome. Please open issues or pull requests for any bug fixes or feature improvements.
