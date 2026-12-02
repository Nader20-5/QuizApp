module QuizApp.QuestionBank

open QuizApp.Types


let allQuestions : Question list = [

    MultipleChoice(1, "Which KeyWord defines an Immutable Value in F#?",
    ["let";"var";"mutable";"dim"] , 0)

    MultipleChoice(2, "Which operator is the pipe-forward operator?",
    ["<|" ;"|>" ; ">>=" ; "::"] , 1)

    MultipleChoice(3, "What does List.map do?",
    ["Filters a list " ; "Applies a function to every element";"Sorts a list" ; "Reverses a list"], 1)

    MultipleChoice(4, "Which type represents 'a value that may be missing' in F#?",
    ["Null"; "Maybe"; "Option"; "Nullable"] , 2)

    MultipleChoice(5, "Which F# feature lets you test a value against several shapes?",
    ["Pattern matching"; "Inheritance"; "Reflection"; "Interfaces"] , 0)

    MultipleChoice(6, "Which collection type stores key/value pairs immutably?",
    ["Array"; "Map"; "Stack"; "Queue"] , 1)

    MultipleChoice(7, "What does a discriminated union represent?",
    ["A loop"; "A choice between named cases"; "A file"; "A thread"] , 1)

    Written(8, "Which keyword makes a variable changeable in F#?",
    ["mutable"])

    Written(9, "What is the name of the .NET functional language used in this project?",
    ["F#"; "fsharp"; "f sharp"])

    Written(10, "Which function keeps only the elements that satisfy a condition? (List.___)",
    ["filter"; "List.filter"])   
]

let questionMap : Map<int , Question> = 
    allQuestions
    |> List.map (fun q -> questionId q , q)
    |> Map.ofList

let pickRandom (n: int) : Question list =
    if n <= 0 then
        []
    else
        let rng = System.Random()
        allQuestions
        |> List.sortBy (fun _ -> rng.Next())
        |> List.truncate n