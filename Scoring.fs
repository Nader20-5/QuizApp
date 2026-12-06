module QuizApp.Scoring

open System
open QuizApp.Types

/// Normalizes text for case-insensitive, whitespace-tolerant comparison.
let normalize (text: string) : string =
    if String.IsNullOrWhiteSpace(text) then
        ""
    else
        text.Trim().ToLowerInvariant().Split([| ' '; '\t'; '\n'; '\r' |], StringSplitOptions.RemoveEmptyEntries)
        |> String.concat " "

/// Checks whether a given UserAnswer is correct for a given Question
/// using pattern matching on the (question, answer) pair.
let checkAnswer (question: Question) (answer: UserAnswer) : bool =
    match question, answer with
    | MultipleChoice (_, _, _, correctIndex), Choice selectedIndex ->
        selectedIndex = correctIndex
    | Written (_, _, acceptedAnswers), TextAnswer userText ->
        let cleanedInput = normalize userText
        acceptedAnswers
        |> List.exists (fun accepted -> normalize accepted = cleanedInput)
    | _ ->
        false

/// Calculates the total number of correctly answered questions in the current QuizState.
let calculateScore (state: QuizState) : int =
    state.Questions
    |> List.filter (fun q ->
        match Map.tryFind (questionId q) state.Answers with
        | Some userAns -> checkAnswer q userAns
        | None -> false)
    |> List.length

/// Calculates the score percentage (0.0 to 100.0).
let percentage (score: int) (totalQuestions: int) : float =
    if totalQuestions <= 0 then
        0.0
    else
        (float score / float totalQuestions) * 100.0

/// Converts a percentage into a letter grade.
let gradeOf (pct: float) : string =
    if pct >= 90.0 then "A"
    elif pct >= 80.0 then "B"
    elif pct >= 70.0 then "C"
    elif pct >= 60.0 then "D"
    else "F"

/// Optional helper: returns true if the user passed the quiz (60% or higher).
let isPassed (pct: float) : bool =
    pct >= 60.0

/// Formats a UserAnswer into readable text for the review screen.
let private formatUserAnswer (question: Question) (answerOpt: UserAnswer option) : string =
    match question, answerOpt with
    | MultipleChoice (_, _, options, _), Some (Choice idx) ->
        options
        |> List.tryItem idx
        |> Option.defaultValue "Invalid choice"
    | Written _, Some (TextAnswer txt) ->
        if String.IsNullOrWhiteSpace(txt) then "(Empty)" else txt.Trim()
    | _, None ->
        "Not answered"
    | _ ->
        "Invalid answer type"

/// Formats the expected correct answer of a Question into readable text.
let private formatCorrectAnswer (question: Question) : string =
    match question with
    | MultipleChoice (_, _, options, correctIndex) ->
        options
        |> List.tryItem correctIndex
        |> Option.defaultValue "Unknown"
    | Written (_, _, acceptedAnswers) ->
        acceptedAnswers
        |> List.tryHead
        |> Option.defaultValue "Unknown"

/// Builds the final QuizResult record containing score, percentage, grade,
/// and a per-question AnswerReview list for display on the Results screen.
let buildResult (state: QuizState) : QuizResult =
    let finalScore = calculateScore state
    let total = List.length state.Questions
    let pct = Math.Round(percentage finalScore total, 1)
    let grade = gradeOf pct

    let reviews =
        state.Questions
        |> List.map (fun q ->
            let userAnsOpt = Map.tryFind (questionId q) state.Answers
            let isCorrect =
                match userAnsOpt with
                | Some ans -> checkAnswer q ans
                | None -> false

            { QuestionText = questionText q
              UserAnswerText = formatUserAnswer q userAnsOpt
              CorrectAnswerText = formatCorrectAnswer q
              IsCorrect = isCorrect })

    { Score = finalScore
      TotalQuestions = total
      Percentage = pct
      Grade = grade
      Reviews = reviews }