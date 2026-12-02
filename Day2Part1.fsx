open System.IO

let input = File.ReadAllLines "Day2.txt" |> Array.head 
let instructions = input.ToCharArray() |> Array.map string

let waypoints = ["r"; "o"; "y"; "g"; "b"; "v"]

let indexOf i = List.findIndex (fun x -> x = i) waypoints

let mapAllIndexes = instructions |> Array.map indexOf

let pairwise = Array.pairwise mapAllIndexes

let distanceTravelled = fun acc (prev, cur) ->
  if cur > prev then
    cur - prev + acc
  else
    waypoints.Length - prev + cur + acc

let initial =
  let firstChar = instructions[0]
  if firstChar = waypoints[0] then waypoints.Length else indexOf firstChar

let res = (initial, pairwise) ||> Array.fold distanceTravelled

printfn "%A" res
