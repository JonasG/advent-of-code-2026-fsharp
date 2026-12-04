// open System.IO

type Coordinate = { X: int; Y: int }

let enumerate input =
  seq { 0 .. input.Length - 1 } |> Seq.toList |> List.zip

// printfn "%A" enumerated

let addXIndexes (y, line: string) =
  line.ToCharArray()
  |> Array.map string
  |> Array.toList
  |> enumerate
  |> List.filter (fun (_, x) -> x = "#")
  |> List.map fst
  |> List.map (fun x -> {X=x; Y=y})

let trees input =
  enumerated input
  |> List.map addXIndexes
  |> List.filter (fun l -> List.isEmpty l = false)
  |> List.collect id
  |> Set

let allCornersFromTopLeft topLeftCorner length =
  [
    topLeftCorner;
    {topLeftCorner with Y=topLeftCorner.Y + length};
    {topLeftCorner with X=topLeftCorner.X + length};
    {X=topLeftCorner.X + length; Y=topLeftCorner.Y + length}
  ]

let containsAllCorners corners xs = Seq.forall (fun c -> Set.contains c xs) corners

let solve input =
  printfn "%A" input

solve ["#...#";
  ".....";
  ".....";
  ".....";
  "#...#"]

solve ["#.###";
  ".##.#";
  "##.##";
  ".#.#.";
  ".##.#"]

solve ["#..#";
".##.";
".##.";
"#..#"]

solve [
  "#.#.#";
  ".....";
  "#.#.#";
  ".....";
  "#.#.#"
  ]

solve ["#####";
  "#####";
  "#####";
  "#####";
  "#####"]

// let input = File.ReadAllLines "Day3.txt" |> Seq.toList
