open System.IO

// let input = [57; 57; 55; 57; 76; 78; 57; 45; 43; 78; 43; 76; 43; 78; 57; 45; 57; 76; 43; 43; 76]

let input = File.ReadAllLines "Day1Part1.txt" |> Seq.toList

let result = input
            |> List.map int
            |> List.countBy id
            |> List.sortByDescending (fun (_, occurrences) -> occurrences)
            |> List.take 3
            |> List.map (fun (id, _) -> id)
            |> List.reduce (*)

printfn "Result: %A" result
