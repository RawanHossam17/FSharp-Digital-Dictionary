
module DictApp.Services.SearchService

open DictApp.Core
open DictApp.Models

let searchExact (query: string) (dict: WordMap) : Word option =
    if System.String.IsNullOrWhiteSpace query then
        None
    else
        tryFind query dict

let searchPartial (keyword: string) (dict: WordMap) : Word list =
    if System.String.IsNullOrWhiteSpace keyword then
        []
    else
        let normalizedKeyword = normalize keyword

        allWords dict
        |> List.filter (fun word ->
            normalize word.Term
            |> fun term -> term.Contains(normalizedKeyword)
            ||
            (normalize word.Definition).Contains(normalizedKeyword)
        )

let search (query: string) (dict: WordMap) : Word list =
    if System.String.IsNullOrWhiteSpace query then
        allWords dict
    else
        searchPartial query dict
