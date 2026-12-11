module DictApp.Services.SearchService

open DictApp.Core
open DictApp.Models

// Search for an exact word (case-insensitive).
let searchExact (query: string) (dict: WordMap) : Word option =
    if System.String.IsNullOrWhiteSpace query then
        None
    else
        tryFind query dict

// Search for a keyword in both the word and its definition.
let searchPartial (keyword: string) (dict: WordMap) : Word list =
    if System.String.IsNullOrWhiteSpace keyword then
        []
    else
        let normalizedKeyword = normalize keyword

        allWords dict
        |> List.filter (fun word ->
            (normalize word.Term).Contains(normalizedKeyword)
            || (normalize word.Definition).Contains(normalizedKeyword))

// General search: exact word first, otherwise partial search.
let search (query: string) (dict: WordMap) : Word list =
    match searchExact query dict with
    | Some word -> [word]
    | None -> searchPartial query dict