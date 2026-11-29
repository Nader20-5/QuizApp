# F# Quiz Application (PL-3 Project)

Windows Forms quiz app written in F#: multiple-choice + written questions, score tracking, results review, self-tests.

## Run
Requires Windows + .NET 8 SDK.
```
dotnet run
```

## Files (compile order) and owners
| # | File | Owner | Role |
|---|------|-------|------|
| 1 | Types.fs | Member 1 | Data models (DU + records) |
| 2 | QuestionBank.fs | Member 2 | Questions + correct answers |
| 3 | Scoring.fs | Member 3 | checkAnswer, calculateScore, grade, result |
| 4 | QuizEngine.fs | Member 4 | Immutable quiz state transitions |
| 5 | QuizForm.fs | Member 5 | Question screen (WinForms) |
| 6 | ResultsForm.fs | Member 6 | Start + results screens (WinForms) |
| 7 | Tests.fs / Program.fs | Member 7 | Tests + integration + GitHub reviewer |

## Git workflow
```
git clone <repo-url>
git checkout -b feature/<your-part>
git add <your files>
git commit -m "Short clear message"
git pull origin main --rebase
git push origin feature/<your-part>
# then open a Pull Request -> Member 7 reviews -> merge
```
Rules: small frequent commits, never push directly to main, all work pushed at least 5 days before the discussion.
