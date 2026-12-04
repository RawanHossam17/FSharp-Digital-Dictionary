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
