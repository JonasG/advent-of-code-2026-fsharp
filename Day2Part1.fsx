open System.IO

let input = File.ReadAllLines "Day2.txt" |> Array.head 

let waypoints = ["r"; "o"; "y"; "g"; "b"; "v"]

let instructions = input.ToCharArray() |> Array.map string

let mapIndex i = List.findIndex (fun x -> x = i) waypoints

let mapAllIndexes = instructions |> Array.map mapIndex

let pairwise = Array.pairwise mapAllIndexes

let distanceTravelled = fun acc (prev, cur) ->
  if cur > prev then
    cur - prev + acc
  else
    waypoints.Length - prev + cur + acc

let initial =
  let firstChar = instructions[0]
  if firstChar = "r" then 6 else List.findIndex (fun y -> y = firstChar) waypoints

let res = (initial, pairwise) ||> Array.fold distanceTravelled

printfn "%A" mapAllIndexes
printfn "%A" pairwise
printfn "%A" res
