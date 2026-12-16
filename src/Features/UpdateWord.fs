module DictApp.Features.UpdateWord

open System
open DictApp.Core

let updateWord (term: string) (newDefinition: string) (dict: WordMap) : Result<WordMap, DictError> =
    if String.IsNullOrWhiteSpace term || String.IsNullOrWhiteSpace newDefinition then
        Error EmptyInput
    else
        match tryFind term dict with
        | None -> Error NotFound
        | Some existingWord ->
            let updatedWord =
                { existingWord with Definition = newDefinition.Trim() }

            let updatedDictionary =
                Map.add (normalize term) updatedWord dict

            Ok updatedDictionary