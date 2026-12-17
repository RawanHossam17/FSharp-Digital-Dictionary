
module DictApp.StorageService

open System
open System.IO
open System.Text.Json
open DictApp.Models
open DictApp.Core

let saveDictionary (filePath: string) (dict: WordMap) : Result<unit, string> =
    try
        let words: Word list = allWords dict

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
                let words =
                    JsonSerializer.Deserialize<Word list>(json)

                if isNull (box words) then
                    Ok emptyDictionary
                else
                    let dictionary =
                        words
                        |> List.map (fun (word: Word) ->
                            normalize word.Term, word)
                        |> Map.ofList

                    Ok dictionary

    with ex ->
        Error ex.Message
