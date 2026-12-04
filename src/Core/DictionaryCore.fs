module DictApp.Core

open System
open DictApp.Models


type WordMap = Map<string, Word>

type DictError =
    | EmptyInput
    | AlreadyExists
    | NotFound

let emptyDictionary: WordMap = Map.empty

let normalize (term: string) = term.Trim().ToLowerInvariant()


let createWord (term: string) (definition: string) : Result<Word, DictError> =
    if String.IsNullOrWhiteSpace term || String.IsNullOrWhiteSpace definition then
        Error EmptyInput
    else
        Ok { Term = term.Trim(); Definition = definition.Trim() }

let exists term (dict: WordMap) = dict.ContainsKey(normalize term)

let tryFind term (dict: WordMap) = dict.TryFind(normalize term)

let allWords (dict: WordMap) = dict |> Map.toList |> List.map snd

let errorMessage error =
    match error with
    | EmptyInput -> "Please enter both the word and its definition."
    | AlreadyExists -> "This word already exists."
    | NotFound -> "This word was not found."