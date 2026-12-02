# Team Distribution

| Member | Responsibility | Files |
|---|---|---|
| Member 1 | Core structure and data model | `src/Models/Word.fs`, `src/Core/DictionaryCore.fs` |
| Member 2 | Add word | `src/Features/AddWord.fs` |
| Member 3 | Update and delete | `src/Features/UpdateWord.fs`, `src/Features/DeleteWord.fs` |
| Member 4 | Search | `src/Services/SearchService.fs` |
| Member 5 | JSON save/load | `src/Services/StorageService.fs`, `data/dictionary.json` |
| Member 6 | Main GUI | `src/UI/MainForm.fs` |
| Member 7 | Add/Edit dialogs and testing | `src/UI/AddWordForm.fs`, `src/UI/EditWordForm.fs`, `tests/` |

Suggested branches:
- `feature/core-model`
- `feature/add-word`
- `feature/update-delete`
- `feature/search`
- `feature/storage`
- `feature/main-gui`
- `feature/gui-testing`

Agree on the shared data type, Map type, function names, parameters, and return types before parallel implementation.
