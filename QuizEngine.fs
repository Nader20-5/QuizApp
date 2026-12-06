module QuizApp.QuizEngine

open QuizApp.Types
open QuizApp.Scoring

/// Creates the initial immutable QuizState for a given list of questions.
let start (questions: Question list) : QuizState =
    { Questions = questions
      CurrentIndex = 0
      Answers = Map.empty
      Score = 0 }

/// Safely returns the current Question as an Option (None if finished or empty).
let currentQuestion (state: QuizState) : Question option =
    List.tryItem state.CurrentIndex state.Questions

/// Returns true when all questions have been passed.
let isFinished (state: QuizState) : bool =
    state.CurrentIndex >= List.length state.Questions

/// Returns true when the user is currently on the last question.
let isLastQuestion (state: QuizState) : bool =
    let total = List.length state.Questions
    total > 0 && state.CurrentIndex = total - 1

/// Records the user's answer for the current question and recalculates the score.
/// Returns a brand-new QuizState without mutating the old one.
let submitAnswer (answer: UserAnswer) (state: QuizState) : QuizState =
    match currentQuestion state with
    | Some q ->
        let updatedAnswers = Map.add (questionId q) answer state.Answers
        let stateWithAnswer = { state with Answers = updatedAnswers }
        let updatedScore = calculateScore stateWithAnswer
        { stateWithAnswer with Score = updatedScore }
    | None ->
        state

/// Moves safely to the next question without crashing past the last question.
let nextQuestion (state: QuizState) : QuizState =
    let total = List.length state.Questions
    let nextIndex = min (state.CurrentIndex + 1) total
    { state with CurrentIndex = nextIndex }

/// Optional: Moves safely back to the previous question (never goes below 0).
let previousQuestion (state: QuizState) : QuizState =
    let prevIndex = max (state.CurrentIndex - 1) 0
    { state with CurrentIndex = prevIndex }

/// Returns (currentQuestionNumber, totalQuestions) for display (e.g., 1 of 10).
let progress (state: QuizState) : int * int =
    let total = List.length state.Questions
    if total = 0 then
        (0, 0)
    else
        let currentNumber = min (state.CurrentIndex + 1) total
        (currentNumber, total)

/// Builds the final QuizResult using Scoring.buildResult.
let finish (state: QuizState) : QuizResult =
    buildResult state
