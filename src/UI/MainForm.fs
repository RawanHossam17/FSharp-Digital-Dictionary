module DictApp.UI.MainForm

open System
open System.Drawing
open System.IO
open System.Windows.Forms

open DictApp.Models
open DictApp.Core
open DictApp.Features.AddWord
open DictApp.Features.UpdateWord
open DictApp.Features.DeleteWord
open DictApp.Services.SearchService
open DictApp.StorageService

let create () =

    // ==========================================
    // STORAGE
    // ==========================================

    // The exe runs from bin\<config>\net8.0-windows, so go up 3 levels to the project folder
    let filePath =
        Path.GetFullPath(
            Path.Combine(
                AppContext.BaseDirectory,
                "..", "..", "..",
                "data",
                "dictionary.json"
            )
        )

    let mutable dictionary: WordMap =
        match loadDictionary filePath with
        | Ok dict -> dict
        | Error message ->
            MessageBox.Show(
                "Loading error:\n" + message,
                "Dictionary",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            ) |> ignore

            emptyDictionary

    // ==========================================
    // FORM
    // ==========================================

    let form = new Form()
    form.Text <- "Digital Dictionary"
    form.Size <- Size(1050, 720)
    form.MinimumSize <- Size(900, 650)
    form.StartPosition <- FormStartPosition.CenterScreen
    form.BackColor <- Color.FromArgb(245, 247, 250)
    form.Font <- new Font("Segoe UI", 10.0f)

    // ==========================================
    // HEADER
    // ==========================================

    let header = new Panel()
    header.Dock <- DockStyle.Top
    header.Height <- 85
    header.BackColor <- Color.FromArgb(35, 55, 85)

    let title = new Label()
    title.Text <- "DIGITAL DICTIONARY"
    title.ForeColor <- Color.White
    title.Font <- new Font("Segoe UI", 23.0f, FontStyle.Bold)
    title.AutoSize <- true
    title.Location <- Point(30, 3)

    header.Controls.Add(title)

    // ==========================================
    // SEARCH CONTROLS
    // ==========================================

    let searchBox = new TextBox()
    searchBox.Location <- Point(30, 50)
    searchBox.Size <- Size(580, 35)
    searchBox.Font <- new Font("Segoe UI", 12.0f)

    let searchButton = new Button()
    searchButton.Text <- "Search"
    searchButton.Location <- Point(625, 46)
    searchButton.Size <- Size(110, 38)
    searchButton.BackColor <- Color.FromArgb(37, 99, 235)
    searchButton.ForeColor <- Color.White

    let showAllButton = new Button()
    showAllButton.Text <- "Show All"
    showAllButton.Location <- Point(750, 46)
    showAllButton.Size <- Size(110, 38)
    showAllButton.BackColor <- Color.FromArgb(13, 148, 136)
    showAllButton.ForeColor <- Color.White

    // ==========================================
    // WORD LIST
    // ==========================================

    let listLabel = new Label()
    listLabel.Text <- "Dictionary Words"
    listLabel.Font <- new Font("Segoe UI", 13.0f, FontStyle.Bold)
    listLabel.Location <- Point(30, 105)
    listLabel.AutoSize <- true

    let wordList = new ListBox()
    wordList.Location <- Point(30, 140)
    wordList.Size <- Size(320, 400)
    wordList.Font <- new Font("Segoe UI", 11.0f)
    wordList.IntegralHeight <- false

    // ==========================================
    // WORD INPUT
    // ==========================================

    let wordLabel = new Label()
    wordLabel.Text <- "Word"
    wordLabel.Location <- Point(390, 140)
    wordLabel.AutoSize <- true

    let wordBox = new TextBox()
    wordBox.Location <- Point(390, 170)
    wordBox.Size <- Size(470, 35)
    wordBox.Font <- new Font("Segoe UI", 12.0f)

    // ==========================================
    // DEFINITION INPUT
    // ==========================================

    let definitionLabel = new Label()
    definitionLabel.Text <- "Definition"
    definitionLabel.Location <- Point(390, 225)
    definitionLabel.AutoSize <- true

    let definitionBox = new TextBox()
    definitionBox.Location <- Point(390, 255)
    definitionBox.Size <- Size(470, 170)
    definitionBox.Multiline <- true
    definitionBox.ScrollBars <- ScrollBars.Vertical
    definitionBox.Font <- new Font("Segoe UI", 11.0f)

    // ==========================================
    // CRUD BUTTONS
    // ==========================================

    let addButton = new Button()
    addButton.Text <- "Add Word"
    addButton.Location <- Point(390, 455)
    addButton.Size <- Size(110, 42)

    let updateButton = new Button()
    updateButton.Text <- "Update"
    updateButton.Location <- Point(510, 455)
    updateButton.Size <- Size(105, 42)

    let deleteButton = new Button()
    deleteButton.Text <- "Delete"
    deleteButton.Location <- Point(625, 455)
    deleteButton.Size <- Size(105, 42)

    let clearButton = new Button()
    clearButton.Text <- "Clear"
    clearButton.Location <- Point(740, 455)
    clearButton.Size <- Size(105, 42)

    // ==========================================
    // JSON BUTTONS
    // ==========================================

    let saveButton = new Button()
    saveButton.Text <- "Save JSON"
    saveButton.Location <- Point(390, 515)
    saveButton.Size <- Size(140, 42)

    let loadButton = new Button()
    loadButton.Text <- "Load JSON"
    loadButton.Location <- Point(550, 515)
    loadButton.Size <- Size(140, 42)

    // ==========================================
    // STATUS
    // ==========================================

    let statusLabel = new Label()
    statusLabel.Text <- "Welcome to Digital Dictionary"
    statusLabel.Location <- Point(30, 570)
    statusLabel.AutoSize <- true
    statusLabel.ForeColor <- Color.FromArgb(70, 85, 105)

    // ==========================================
    // HELPER FUNCTIONS
    // ==========================================

    let refreshList (words: Word list) =

        wordList.BeginUpdate()
        wordList.Items.Clear()

        words
        |> List.sortBy (fun word -> word.Term)
        |> List.iter (fun word ->
            wordList.Items.Add(word.Term) |> ignore
        )

        wordList.EndUpdate()

    let refreshAll () =
        refreshList (allWords dictionary)

    let clearFields () =
        wordBox.Clear()
        definitionBox.Clear()
        wordList.ClearSelected()

    let saveData () : bool =

        match saveDictionary filePath dictionary with

        | Ok () ->
            MessageBox.Show(
                "Saved to:\n" + filePath
            ) |> ignore

            true

        | Error message ->
            MessageBox.Show(
                "SAVE ERROR:\n" + message
            ) |> ignore

            false

    // ==========================================
    // SEARCH
    // ==========================================

    let performSearch () =

        let query = searchBox.Text.Trim()

        if String.IsNullOrWhiteSpace query then

            refreshAll()
            statusLabel.Text <- "Showing all words."

        else

            let results =
                search query dictionary

            refreshList results

            statusLabel.Text <-
                sprintf "%d matching word(s) found." results.Length

    searchButton.Click.Add(fun _ ->
        performSearch()
    )

    searchBox.KeyDown.Add(fun event ->

        if event.KeyCode = Keys.Enter then
            performSearch()
            event.SuppressKeyPress <- true
    )

    showAllButton.Click.Add(fun _ ->

        searchBox.Clear()
        refreshAll()
        statusLabel.Text <- "Showing all words."
    )

    // ==========================================
    // ADD WORD
    // ==========================================

    addButton.Click.Add(fun _ ->

    MessageBox.Show(
        sprintf "Word: %s\nDefinition: %s"
            wordBox.Text definitionBox.Text
    ) |> ignore

    match addWord wordBox.Text definitionBox.Text dictionary with

    | Error error ->
        MessageBox.Show(errorMessage error) |> ignore

    | Ok newDictionary ->

        dictionary <- newDictionary

        MessageBox.Show(
            sprintf "Dictionary now contains %d words."
                dictionary.Count
        ) |> ignore

        match saveDictionary filePath dictionary with

        | Ok () ->
            MessageBox.Show(
                "Saved to:\n" + filePath
            ) |> ignore

        | Error message ->
            MessageBox.Show(
                "SAVE ERROR:\n" + message
            ) |> ignore

        refreshAll()
    )
    // ==========================================
    // UPDATE WORD
    // ==========================================

    updateButton.Click.Add(fun _ ->

        match updateWord wordBox.Text definitionBox.Text dictionary with

        | Error error ->

            MessageBox.Show(
                errorMessage error,
                "Update Word",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            ) |> ignore

        | Ok newDictionary ->

            let previousDictionary = dictionary
            dictionary <- newDictionary

            if saveData() then

                refreshAll()
                clearFields()
                statusLabel.Text <- "Word updated successfully."

            else
                dictionary <- previousDictionary
                refreshAll()
    )

    // ==========================================
    // DELETE WORD
    // ==========================================

    deleteButton.Click.Add(fun _ ->

        let term = wordBox.Text.Trim()

        if String.IsNullOrWhiteSpace term then

            MessageBox.Show(
                "Please select or enter a word to delete.",
                "Delete Word"
            ) |> ignore

        else

            let answer =
                MessageBox.Show(
                    "Are you sure you want to delete " + term + "?",
                    "Confirm Delete",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                )

            if answer = DialogResult.Yes then

                match deleteWord term dictionary with

                | Error error ->

                    MessageBox.Show(
                        errorMessage error,
                        "Delete Word"
                    ) |> ignore

                | Ok newDictionary ->

                    let previousDictionary = dictionary
                    dictionary <- newDictionary

                    if saveData() then

                        refreshAll()
                        clearFields()
                        statusLabel.Text <- "Word deleted successfully."

                    else
                        dictionary <- previousDictionary
                        refreshAll()
    )

    // ==========================================
    // SELECT WORD AND DISPLAY DEFINITION
    // ==========================================

    wordList.SelectedIndexChanged.Add(fun _ ->

        if wordList.SelectedItem <> null then

            let selectedTerm =
                string wordList.SelectedItem

            match tryFind selectedTerm dictionary with

            | Some word ->

                wordBox.Text <- word.Term
                definitionBox.Text <- word.Definition

                statusLabel.Text <- "Selected: " + word.Term

            | None ->

                wordBox.Clear()
                definitionBox.Clear()
    )

    // ==========================================
    // CLEAR
    // ==========================================

    clearButton.Click.Add(fun _ ->

        clearFields()
        searchBox.Clear()
        refreshAll()

        statusLabel.Text <- "Fields cleared."
    )

    // ==========================================
    // SAVE JSON
    // ==========================================

    saveButton.Click.Add(fun _ ->

        match saveDictionary filePath dictionary with

        | Ok () ->

            MessageBox.Show(
                sprintf
                    "Saved %d word(s) successfully!\n\nLocation:\n%s"
                    dictionary.Count
                    filePath,
                "Save Successful",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            ) |> ignore

            statusLabel.Text <- "JSON saved successfully."

        | Error message ->

            MessageBox.Show(
                "Saving failed:\n" + message,
                "Save Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            ) |> ignore
    )

    // ==========================================
    // LOAD JSON
    // ==========================================

    loadButton.Click.Add(fun _ ->

        use dialog = new OpenFileDialog()
        dialog.Title <- "Choose a dictionary file"
        dialog.Filter <- "JSON files (*.json)|*.json|All files (*.*)|*.*"
        dialog.InitialDirectory <- Path.GetDirectoryName(filePath)

        if dialog.ShowDialog() = DialogResult.OK then

            match loadDictionary dialog.FileName with

            | Ok loadedDictionary ->

                dictionary <- loadedDictionary

                refreshAll()
                clearFields()

                statusLabel.Text <-
                    sprintf "Loaded %d word(s)." dictionary.Count

                MessageBox.Show(
                    sprintf "Loaded %d word(s) successfully!"
                        dictionary.Count,
                    "Load Successful",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                ) |> ignore

            | Error message ->

                MessageBox.Show(
                    "Loading failed:\n" + message,
                    "Load Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                ) |> ignore
    )

    // ==========================================
    // SAVE ON APPLICATION CLOSE
    // ==========================================

    form.FormClosing.Add(fun _ ->

        match saveDictionary filePath dictionary with

        | Ok () -> ()

        | Error message ->

            MessageBox.Show(
                "Could not save dictionary:\n" + message,
                "Save Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            ) |> ignore
    )

    // ==========================================
    // ADD CONTROLS TO FORM
    // ==========================================

    form.Controls.Add(header)

    header.Controls.Add(searchBox)
    header.Controls.Add(searchButton)
    header.Controls.Add(showAllButton)

    form.Controls.Add(listLabel)
    form.Controls.Add(wordList)

    form.Controls.Add(wordLabel)
    form.Controls.Add(wordBox)

    form.Controls.Add(definitionLabel)
    form.Controls.Add(definitionBox)

    form.Controls.Add(addButton)
    form.Controls.Add(updateButton)
    form.Controls.Add(deleteButton)
    form.Controls.Add(clearButton)

    form.Controls.Add(saveButton)
    form.Controls.Add(loadButton)

    form.Controls.Add(statusLabel)

    // ==========================================
    // INITIALIZE
    // ==========================================

    refreshAll()

    statusLabel.Text <-
        sprintf "Dictionary ready. %d word(s) loaded."
            dictionary.Count

    form