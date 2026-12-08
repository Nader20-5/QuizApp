module QuizApp.Program

open System
open System.Windows.Forms
open QuizApp.Types
open QuizApp.QuestionBank
open QuizApp.QuizForm
open QuizApp.ResultsForm
open QuizApp.Tests

/// Connects Start screen -> Quiz screen -> Results screen (with Retry loop).
let rec runApp () =
    let questions = allQuestions
    let startDecision =
        using (createStartForm (List.length questions) runAll) (fun form -> form.ShowDialog())

    if startDecision = DialogResult.OK then
        let mutable quizResult : QuizResult option = None
        using (createQuizForm questions (fun res -> quizResult <- Some res)) (fun form -> form.ShowDialog() |> ignore)

        match quizResult with
        | Some result ->
            let nextDecision =
                using (createResultsForm result) (fun form -> form.ShowDialog())
            if nextDecision = DialogResult.Retry then
                runApp ()
        | None -> ()

[<EntryPoint>]
[<STAThread>]
let main _ =
    Application.EnableVisualStyles()
    Application.SetCompatibleTextRenderingDefault(false)
    runApp ()
    0
