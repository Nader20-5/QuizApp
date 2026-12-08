# F# Quiz Application (PL-3 Project)

A Windows Forms desktop quiz application built in F# (`.NET 8`, `net8.0-windows`). It demonstrates functional programming concepts—discriminated unions, immutable records, maps, pattern matching, and pure state transitions—combined with a multi-screen WinForms UI and built-in self-tests.

---

## Features

- **Two Question Types**: 7 multiple-choice questions and 3 written-answer questions covering F# fundamentals (`QuestionBank.fs`).
- **Immutable Quiz Engine**: State updates return a new `QuizState` record rather than mutating data (`QuizEngine.fs`).
- **Smart Scoring & Grading**:
  - Case-insensitive, whitespace-normalized comparison for written answers (`Scoring.normalize`, `Scoring.checkAnswer`).
  - Live score tracking, percentage calculation, `A`–`F` letter grading (`gradeOf`), and pass/fail check (`isPassed`, 60% threshold).
- **Three-Screen WinForms Flow**:
  1. **Start Screen** (`ResultsForm.createStartForm`): Displays total question count, **Start** button, and **Run self-tests** button.
  2. **Quiz Screen** (`QuizForm.createQuizForm`): Shows question progress (`Question X of Y`), progress bar, live score, dynamic `RadioButton` options or written `TextBox`, and empty-answer validation.
  3. **Results Screen** (`ResultsForm.createResultsForm`): Displays final score, percentage, grade, a color-coded per-question review `ListView` (`Correct` / `Wrong`), **Try again**, and **Close**.
- **Built-in Self-Tests**: 24 unit checks covering `Types`, `QuestionBank`, `Scoring`, and `QuizEngine` (`Tests.fs`), accessible directly from the Start screen or via `dotnet fsi`.

---

## Requirements

- Windows OS
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) (with Windows Forms / `Microsoft.WindowsDesktop.App`)

---

## Build, Run & Test

### Build
```powershell
dotnet build
```

### Run the Desktop App
```powershell
dotnet run
```

### Run Self-Tests from Terminal (F# Interactive)
```powershell
"printfn `"%s`" (QuizApp.Tests.runAll());; #quit;;" | dotnet fsi --load:Types.fs --load:QuestionBank.fs --load:Scoring.fs --load:QuizEngine.fs --load:Tests.fs
```
*(You can also click **Run self-tests** on the Start screen inside the app.)*

---

## Project Structure (F# Compile Order)

F# compiles files strictly top-to-bottom as listed in `QuizApp.fsproj`:

| # | File | Module | Owner | Main Symbols & Responsibilities |
|---|------|--------|-------|-------------------------------|
| 1 | `Types.fs` | `QuizApp.Types` | Member 1 | `Question`, `UserAnswer`, `QuizState`, `AnswerReview`, `QuizResult`; `questionId`, `questionText`, `isWritten`, `optionCount` |
| 2 | `QuestionBank.fs` | `QuizApp.QuestionBank` | Member 2 | `allQuestions` (10 F# questions), `questionMap` (`Map<int, Question>`), `pickRandom` |
| 3 | `Scoring.fs` | `QuizApp.Scoring` | Member 3 | `normalize`, `checkAnswer`, `calculateScore`, `percentage`, `gradeOf`, `isPassed`, `buildResult` |
| 4 | `QuizEngine.fs` | `QuizApp.QuizEngine` | Member 4 | `start`, `currentQuestion`, `isFinished`, `isLastQuestion`, `submitAnswer`, `nextQuestion`, `previousQuestion`, `progress`, `finish` |
| 5 | `QuizForm.fs` | `QuizApp.QuizForm` | Member 5 | `createQuizForm` (question UI, radio/textbox switching, progress bar, answer validation) |
| 6 | `ResultsForm.fs` | `QuizApp.ResultsForm` | Member 6 | `createStartForm`, `createResultsForm` (start window + color-coded `ListView` results review) |
| 7 | `Tests.fs` | `QuizApp.Tests` | Member 7 | `runAllResults`, `runAll` (24 unit checks across core modules) |
| 8 | `Program.fs` | `QuizApp.Program` | Member 7 | `runApp`, `main` (`[<EntryPoint>] [<STAThread>]`, connects Start → Quiz → Results → Retry loop) |

---

## Application Flow

```text
Start Screen (ResultsForm.createStartForm)
   ├── "Run self-tests" ──▶ MessageBox with Tests.runAll ()
   └── "Start" (DialogResult.OK)
          │
          ▼
Quiz Screen (QuizForm.createQuizForm)
   └── Answer all questions via QuizEngine ──▶ onFinish (QuizResult)
          │
          ▼
Results Screen (ResultsForm.createResultsForm)
   ├── "Try again" (DialogResult.Retry) ──▶ Restart runApp ()
   └── "Close" (DialogResult.Cancel) ──▶ Exit
```

---

## Git Workflow

```bash
git clone <repo-url>
git checkout -b feature/<your-part>
git add <your files>
git commit -m "Short clear message"
git pull origin main --rebase
git push origin feature/<your-part>
# then open a Pull Request -> Member 7 reviews -> merge
```

Rules: small frequent commits, never push directly to `main`, all work pushed at least 5 days before the discussion.
