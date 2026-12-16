module DictApp.Features.DeleteWord

open System
open DictApp.Core

let deleteWord (term: string) (dict: WordMap) : Result<WordMap, DictError> =
    if String.IsNullOrWhiteSpace term then
        Error EmptyInput
    elif not (exists term dict) then
        Error NotFound
    else
        let updatedDictionary =
            Map.remove (normalize term) dict

        Ok updatedDictionary