module QuizApp.ResultsForm

open System.Drawing
open System.Windows.Forms
open QuizApp.Types

let private mkButton text x y w dlg =
    new Button(Text = text, Location = Point(x, y), Size = Size(w, 34), DialogResult = dlg)

let createStartForm (questionCount: int) (runTests: unit -> string) : Form =
    let f = new Form(Text = "F# Quiz - Start", Size = Size(380, 210), StartPosition = FormStartPosition.CenterScreen)
    let title = new Label(Text = "F# Quiz Application", Font = new Font("Segoe UI", 14.0f, FontStyle.Bold), Location = Point(24, 20), AutoSize = true)
    let count = new Label(Text = $"Questions: {questionCount}", Font = new Font("Segoe UI", 10.0f), Location = Point(24, 58), AutoSize = true)
    let startBtn = mkButton "Start" 24 105 145 DialogResult.OK
    let testBtn = mkButton "Run self-tests" 185 105 155 DialogResult.None
    testBtn.Click.Add(fun _ -> MessageBox.Show(runTests (), "Self-Tests") |> ignore)
    f.AcceptButton <- startBtn
    f.Controls.AddRange [| title :> Control; count :> Control; startBtn :> Control; testBtn :> Control |]
    f

let createResultsForm (result: QuizResult) : Form =
    let f = new Form(Text = "Quiz Results", Size = Size(720, 440), StartPosition = FormStartPosition.CenterScreen)
    let summary =
        new Label(
            Text = $"Score: {result.Score}/{result.TotalQuestions}  ({result.Percentage:F1}%%)  Grade: {result.Grade}",
            Font = new Font("Segoe UI", 12.0f, FontStyle.Bold),
            Location = Point(20, 15),
            AutoSize = true)

    let lv = new ListView(View = View.Details, FullRowSelect = true, GridLines = true, Location = Point(20, 50), Size = Size(665, 290))
    [ "Question", 260; "Your answer", 145; "Correct answer", 145; "Result", 90 ]
    |> List.iter (fun (col, w) -> lv.Columns.Add(col, w) |> ignore)

    result.Reviews
    |> List.iter (fun r ->
        let status = if r.IsCorrect then "Correct" else "Wrong"
        let item = new ListViewItem([| r.QuestionText; r.UserAnswerText; r.CorrectAnswerText; status |])
        item.BackColor <- if r.IsCorrect then Color.LightGreen else Color.LightCoral
        lv.Items.Add(item) |> ignore)

    let retryBtn = mkButton "Try again" 20 355 130 DialogResult.Retry
    let closeBtn = mkButton "Close" 165 355 130 DialogResult.Cancel
    f.CancelButton <- closeBtn
    f.Controls.AddRange [| summary :> Control; lv :> Control; retryBtn :> Control; closeBtn :> Control |]
    f
