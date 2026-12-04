module DictApp.StorageService

open System
open System.IO
open System.Text.Json
open DictApp.Models
open DictApp.Core


let saveDictionary (filePath: string) (dict: WordMap) : Result<unit, string> =
    try
        let words =
            dict
            |> Map.toList
            |> List.map snd
            |> List.map (fun word ->
                {| Term = word.Term
                   Definition = word.Definition |})

        let options = JsonSerializerOptions(WriteIndented = true)

        let json = JsonSerializer.Serialize(words, options)

        let directory = Path.GetDirectoryName(filePath)

        if not (String.IsNullOrWhiteSpace directory) then
            Directory.CreateDirectory(directory) |> ignore

        File.WriteAllText(filePath, json)

        Ok ()
    with ex ->
        Error ex.Message


let loadDictionary (filePath: string) : Result<WordMap, string> =
    try
        if not (File.Exists filePath) then
            Ok emptyDictionary
        else
            let json = File.ReadAllText(filePath)

            if String.IsNullOrWhiteSpace json then
                Ok emptyDictionary
            else
                use document = JsonDocument.Parse(json)

                let words =
                    document.RootElement.EnumerateArray()
                    |> Seq.map (fun element ->
                        let term = element.GetProperty("Term").GetString()
                        let definition = element.GetProperty("Definition").GetString()

                        if String.IsNullOrWhiteSpace term ||
                           String.IsNullOrWhiteSpace definition then
                            failwith "Invalid word data in JSON file."

                        {
                            Term = term.Trim()
                            Definition = definition.Trim()
                        })
                    |> Seq.toList

                let dictionary =
                    words
                    |> List.map (fun word -> (normalize word.Term, word))
                    |> Map.ofList

                Ok dictionary

    with ex ->
        Error ex.Message
