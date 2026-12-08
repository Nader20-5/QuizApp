module QuizApp.Tests

open System
open QuizApp.Types
open QuizApp.QuestionBank
open QuizApp.Scoring
open QuizApp.QuizEngine

let private check (name: string) (condition: bool) : string * bool =
    (if condition then "PASS: " + name else "FAIL: " + name), condition

/// Runs all unit checks across Types, QuestionBank, Scoring, and QuizEngine.
let runAllResults () : (string * bool) list =
    let mcq = MultipleChoice (1, "Sample MCQ", [ "a"; "b"; "c" ], 1)
    let wr = Written (2, "Sample Written", [ "immutable"; "immutability" ])
    let questions = [ mcq; wr ]
    let allCorrect = Map.ofList [ 1, Choice 1; 2, TextAnswer "  IMMUTABLE  " ]
    let allWrong = Map.ofList [ 1, Choice 0; 2, TextAnswer "mutable" ]
    let ids = allQuestions |> List.map questionId

    [ // --- Types ---
      check "Types: questionId reads MultipleChoice & Written"
          (questionId mcq = 1 && questionId wr = 2)
      check "Types: questionText reads MultipleChoice & Written"
          (questionText mcq = "Sample MCQ" && questionText wr = "Sample Written")
      check "Types: isWritten distinguishes question kinds"
          (not (isWritten mcq) && isWritten wr)
      check "Types: optionCount returns count for MCQ and 0 for Written"
          (optionCount mcq = 3 && optionCount wr = 0)

      // --- QuestionBank ---
      check "QuestionBank: has at least 10 questions"
          (List.length allQuestions >= 10)
      check "QuestionBank: question IDs are unique"
          (List.length ids = List.length (List.distinct ids))
      check "QuestionBank: questionMap indexes every question"
          (Map.count questionMap = List.length allQuestions
           && allQuestions |> List.forall (fun q -> Map.tryFind (questionId q) questionMap = Some q))
      check "QuestionBank: has both MultipleChoice and Written questions"
          (allQuestions |> List.exists (not << isWritten)
           && allQuestions |> List.exists isWritten)
      check "QuestionBank: every question has valid options or accepted answers"
          (allQuestions |> List.forall (function
              | MultipleChoice (_, _, opts, c) -> not (List.isEmpty opts) && c >= 0 && c < List.length opts
              | Written (_, _, acc) -> not (List.isEmpty acc)))
      check "QuestionBank: pickRandom respects requested count"
          (List.isEmpty (pickRandom 0)
           && List.isEmpty (pickRandom -3)
           && List.length (pickRandom 4) = 4)

      // --- Scoring ---
      check "Scoring: normalize trims, lowercases, and collapses spaces"
          (normalize "  F#   Quiz  " = "f# quiz" && normalize "   " = "")
      check "Scoring: checkAnswer matches correct MCQ choice"
          (checkAnswer mcq (Choice 1) && not (checkAnswer mcq (Choice 0)))
      check "Scoring: checkAnswer matches written ignoring case & extra spaces"
          (checkAnswer wr (TextAnswer "  IMMUTABLE   ")
           && checkAnswer wr (TextAnswer "Immutability")
           && not (checkAnswer wr (TextAnswer "mutable")))
      check "Scoring: checkAnswer rejects mismatched answer kind"
          (not (checkAnswer mcq (TextAnswer "b")) && not (checkAnswer wr (Choice 0)))
      check "Scoring: calculateScore counts only correct answers"
          (let sCorrect = { start questions with Answers = allCorrect }
           let sWrong = { start questions with Answers = allWrong }
           let sEmpty = start questions
           calculateScore sCorrect = 2 && calculateScore sWrong = 0 && calculateScore sEmpty = 0)
      check "Scoring: percentage handles normal and zero totals"
          (percentage 1 4 = 25.0 && percentage 3 0 = 0.0)
      check "Scoring: gradeOf maps boundaries A..F"
          (gradeOf 90.0 = "A" && gradeOf 80.0 = "B" && gradeOf 70.0 = "C"
           && gradeOf 60.0 = "D" && gradeOf 59.9 = "F")
      check "Scoring: isPassed uses 60% threshold"
          (isPassed 60.0 && not (isPassed 59.9))
      check "Scoring: buildResult populates summary and reviews"
          (let res = buildResult { start questions with Answers = Map.ofList [ (1, Choice 1) ] }
           res.Score = 1
           && res.TotalQuestions = 2
           && res.Percentage = 50.0
           && res.Grade = "F"
           && List.length res.Reviews = 2
           && res.Reviews.[0].IsCorrect
           && not res.Reviews.[1].IsCorrect
           && res.Reviews.[1].UserAnswerText = "Not answered")

      // --- QuizEngine ---
      check "QuizEngine: start initializes index 0, empty answers, score 0"
          (let s = start questions
           s.CurrentIndex = 0 && Map.isEmpty s.Answers && s.Score = 0)
      check "QuizEngine: submitAnswer updates score without mutating old state"
          (let s0 = start questions
           let s1 = submitAnswer (Choice 1) s0
           s0.Score = 0 && Map.isEmpty s0.Answers && s1.Score = 1)
      check "QuizEngine: nextQuestion and previousQuestion clamp within bounds"
          (let s0 = start questions
           let sEnd = s0 |> nextQuestion |> nextQuestion |> nextQuestion
           let sBack = s0 |> previousQuestion
           isFinished sEnd && sEnd.CurrentIndex = 2 && sBack.CurrentIndex = 0)
      check "QuizEngine: isLastQuestion and progress track position accurately"
          (let s0 = start questions
           let s1 = nextQuestion s0
           progress s0 = (1, 2)
           && not (isLastQuestion s0)
           && progress s1 = (2, 2)
           && isLastQuestion s1
           && progress (start []) = (0, 0)
           && not (isLastQuestion (start [])))
      check "QuizEngine: finish returns final QuizResult"
          (let finalState =
               start questions
               |> submitAnswer (Choice 1)
               |> nextQuestion
               |> submitAnswer (TextAnswer "immutable")
           let res = finish finalState
           res.Score = 2 && res.Percentage = 100.0 && res.Grade = "A") ]

/// Runs all self-tests and formats a summary string for ResultsForm.createStartForm.
let runAll () : string =
    let results = runAllResults ()
    let passed = results |> List.filter snd |> List.length
    let total = List.length results
    let header = sprintf "Passed %d / %d self-tests" passed total
    let lines = results |> List.map fst
    String.Join(Environment.NewLine, header :: "" :: lines)
