module QuizApp.QuizForm

open System.Drawing
open System.Windows.Forms
open QuizApp.Types
open QuizApp.QuizEngine

/// Creates the question window. onFinish receives the final result when all
/// questions have been answered; the engine state remains immutable.
let createQuizForm (questions: Question list) (onFinish: QuizResult -> unit) : Form =
    let form =
        new Form(
            Text = "F# Quiz",
            StartPosition = FormStartPosition.CenterScreen,
            Size = Size(740, 620),
            ClientSize = Size(720, 580),
            MinimumSize = Size(720, 580),
            BackColor = Color.FromArgb(245, 247, 250),
            Font = new Font("Segoe UI", 10.0f),
            FormBorderStyle = FormBorderStyle.FixedSingle,
            MaximizeBox = false)

    let mutable quizState = start questions

    let header =
        new Panel(Dock = DockStyle.Top, Height = 82, BackColor = Color.FromArgb(31, 55, 85))
    let heading =
        new Label(
            Text = "Knowledge Quiz",
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 19.0f, FontStyle.Bold),
            Location = Point(28, 12),
            AutoSize = true)
    let progressLabel =
        new Label(
            Text = "",
            ForeColor = Color.FromArgb(225, 233, 242),
            Font = new Font("Segoe UI", 10.0f),
            Location = Point(31, 49),
            AutoSize = true)
    header.Controls.AddRange [| heading :> Control; progressLabel :> Control |]

    let content =
        new Panel(Dock = DockStyle.Fill, Padding = Padding(30, 24, 30, 16))
    let questionLabel =
        new Label(
            Text = "",
            Location = Point(30, 24),
            Size = Size(660, 82),
            Font = new Font("Segoe UI", 14.0f, FontStyle.Bold),
            ForeColor = Color.FromArgb(35, 45, 60),
            AutoSize = false)
    let answerPanel =
        new Panel(
            Location = Point(30, 125),
            Size = Size(660, 220),
            BackColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle,
            Padding = Padding(18))
    let scoreLabel =
        new Label(
            Text = "Current score: 0",
            Location = Point(30, 365),
            AutoSize = true,
            ForeColor = Color.FromArgb(65, 80, 100),
            Font = new Font("Segoe UI", 10.0f, FontStyle.Bold))
    let progressBar =
        new ProgressBar(
            Location = Point(30, 395),
            Size = Size(660, 12),
            Minimum = 0,
            Maximum = max 1 questions.Length,
            Style = ProgressBarStyle.Continuous)

    let nextButton =
        new Button(
            Text = "Next",
            Location = Point(540, 430),
            Size = Size(150, 42),
            BackColor = Color.FromArgb(35, 105, 170),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 10.0f, FontStyle.Bold),
            Cursor = Cursors.Hand)
    nextButton.FlatAppearance.BorderSize <- 0

    let mutable selectedRadioButtons: RadioButton list = []
    let mutable writtenBox: TextBox option = None

    let showQuestion () =
        answerPanel.Controls.Clear()
        selectedRadioButtons <- []
        writtenBox <- None

        match currentQuestion quizState with
        | None -> ()
        | Some question ->
            questionLabel.Text <- questionText question
            let number, total = progress quizState
            progressLabel.Text <- sprintf "Question %d of %d" number total
            scoreLabel.Text <- sprintf "Current score: %d" quizState.Score
            progressBar.Value <- min progressBar.Maximum (max progressBar.Minimum number)
            nextButton.Text <- if isLastQuestion quizState then "Finish quiz" else "Next"

            match question with
            | MultipleChoice (_, _, options, _) ->
                let radios =
                    options
                    |> List.mapi (fun index optionText ->
                        let radio =
                            new RadioButton(
                                Text = optionText,
                                Location = Point(20, 18 + index * 43),
                                Size = Size(600, 34),
                                Font = new Font("Segoe UI", 11.0f),
                                AutoSize = false,
                                Tag = box index)
                        answerPanel.Controls.Add(radio)
                        radio)
                selectedRadioButtons <- radios
            | Written _ ->
                let hint =
                    new Label(
                        Text = "Type your answer below:",
                        Location = Point(20, 25),
                        AutoSize = true,
                        ForeColor = Color.FromArgb(75, 85, 100))
                let textbox =
                    new TextBox(
                        Location = Point(20, 62),
                        Size = Size(590, 36),
                        Font = new Font("Segoe UI", 12.0f),
                        BorderStyle = BorderStyle.FixedSingle)
                answerPanel.Controls.AddRange [| hint :> Control; textbox :> Control |]
                writtenBox <- Some textbox

    let tryReadAnswer () : UserAnswer option =
        match currentQuestion quizState with
        | Some (MultipleChoice _) ->
            selectedRadioButtons
            |> List.tryFind (fun radio -> radio.Checked)
            |> Option.bind (fun radio ->
                match radio.Tag with
                | :? int as index -> Some (Choice index)
                | _ -> None)
        | Some (Written _) ->
            match writtenBox with
            | Some textbox when not (System.String.IsNullOrWhiteSpace(textbox.Text)) ->
                Some (TextAnswer(textbox.Text.Trim()))
            | _ -> None
        | None -> None

    nextButton.Click.Add(fun _ ->
        match tryReadAnswer () with
        | None ->
            MessageBox.Show(
                form,
                "Please select an option or enter an answer before continuing.",
                "Answer required",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning)
            |> ignore
        | Some answer ->
            quizState <- submitAnswer answer quizState
            if isLastQuestion quizState then
                let result = finish quizState
                onFinish result
                form.Close()
            else
                quizState <- nextQuestion quizState
                showQuestion ())

    content.Controls.AddRange
        [| questionLabel :> Control
           answerPanel :> Control
           scoreLabel :> Control
           progressBar :> Control
           nextButton :> Control |]
    form.Controls.Add(content)
    form.Controls.Add(header)
    form.AcceptButton <- nextButton

    if List.isEmpty questions then
        questionLabel.Text <- "There are no questions available."
        progressLabel.Text <- "0 questions"
        nextButton.Enabled <- false
        scoreLabel.Text <- "Current score: 0"
    else
        showQuestion ()

    form
