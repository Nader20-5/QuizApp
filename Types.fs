module QuizApp.Types

// Discriminated Union (DU) instead of a class hierarchy:
// A quiz question is strictly one of two closed variants: MultipleChoice or Written.
// Using a DU enables exhaustive pattern matching (the compiler warns if a case is missed)
// and models immutable domain data cleanly without inheritance or boilerplate constructors.
type Question =
    | MultipleChoice of id: int * text: string * options: string list * correctIndex: int
    | Written of id: int * text: string * acceptedAnswers: string list

// Discriminated Union representing the two ways a user can answer a question.
// Pairs directly with Question in pattern matching inside Scoring.checkAnswer.
type UserAnswer =
    | Choice of int
    | TextAnswer of string

// Immutable Record representing a snapshot of the quiz at any point in time.
// Records group named fields with structural equality and support non-destructive updates
// using `{ state with ... }`, so engine functions never mutate existing state.
// Answers uses an immutable Map<int, UserAnswer> keyed by question id for safe, fast lookup.
type QuizState =
    { Questions: Question list
      CurrentIndex: int
      Answers: Map<int, UserAnswer>
      Score: int }

// Immutable Record storing the per-question review row displayed on the Results screen.
// Keeps Question text, user's answer, expected answer, and correctness grouped together.
type AnswerReview =
    { QuestionText: string
      UserAnswerText: string
      CorrectAnswerText: string
      IsCorrect: bool }

// Immutable Record summarizing the final quiz outcome produced by Scoring.buildResult
// and rendered by ResultsForm.createResultsForm.
type QuizResult =
    { Score: int
      TotalQuestions: int
      Percentage: float
      Grade: string
      Reviews: AnswerReview list }

// --- Pure Helper Functions ---

/// Returns the unique integer id of any Question.
let questionId (q: Question) : int =
    match q with
    | MultipleChoice (id, _, _, _) -> id
    | Written (id, _, _) -> id

/// Returns the prompt text of any Question.
let questionText (q: Question) : string =
    match q with
    | MultipleChoice (_, text, _, _) -> text
    | Written (_, text, _) -> text

/// Returns true when the question is a Written question, false for MultipleChoice.
let isWritten (q: Question) : bool =
    match q with
    | Written _ -> true
    | MultipleChoice _ -> false

/// Returns the number of options for a MultipleChoice question, or 0 for Written.
let optionCount (q: Question) : int =
    match q with
    | MultipleChoice (_, _, options, _) -> List.length options
    | Written _ -> 0
