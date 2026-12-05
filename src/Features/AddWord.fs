module DictApp.Features.AddWord

open DictApp.Core

let addWord (term: string) (definition: string) (dict: WordMap) =
    if exists term dict then
        Error AlreadyExists
    else
        match createWord term definition with
        | Error error -> Error error
        | Ok word ->
            let key = normalize term
            let newDictionary = Map.add key word dict
            Ok newDictionary