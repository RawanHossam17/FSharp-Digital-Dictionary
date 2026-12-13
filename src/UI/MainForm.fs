module DictApp.MainForm

open System
open System.Windows.Forms
open DictApp.Models
open DictApp.Core
open DictApp.Features.AddWord
open DictApp.Services.SearchService
open DictApp.StorageService

let dataFile = "data/dictionary.json"

let createForm () : Form =
    let form =
        new Form(
            Text = "Digital Dictionary",
            Width = 720,
            Height = 470,
            StartPosition = FormStartPosition.CenterScreen
        )

    let store = ref emptyDictionary
    let shown : Word list ref = ref []

    // ---------- Controls ----------
    let lblSearch = new Label(Text = "Search:", Left = 15, Top = 18, AutoSize = true)
    let txtSearch = new TextBox(Left = 70, Top = 15, Width = 300)

    let lstWords = new ListBox(Left = 15, Top = 50, Width = 250, Height = 270)

    let lblTerm = new Label(Text = "Word:", Left = 280, Top = 53, AutoSize = true)
    let txtTerm = new TextBox(Left = 280, Top = 72, Width = 400)

    let lblDef = new Label(Text = "Definition:", Left = 280, Top = 105, AutoSize = true)
    let txtDef =
        new TextBox(
            Left = 280,
            Top = 124,
            Width = 400,
            Height = 196,
            Multiline = true,
            ScrollBars = ScrollBars.Vertical
        )

    let btnAdd = new Button(Text = "Add", Left = 15, Top = 340, Width = 90, Height = 32)
    let btnUpdate = new Button(Text = "Update", Left = 115, Top = 340, Width = 90, Height = 32)
    let btnDelete = new Button(Text = "Delete", Left = 215, Top = 340, Width = 90, Height = 32)
    let btnClear = new Button(Text = "Clear", Left = 315, Top = 340, Width = 90, Height = 32)
    let btnSave = new Button(Text = "Save", Left = 500, Top = 340, Width = 90, Height = 32)
    let btnLoad = new Button(Text = "Load", Left = 600, Top = 340, Width = 90, Height = 32)

    // ---------- Helpers ----------
    let showMsg (m: string) =
        MessageBox.Show(m, "Dictionary") |> ignore

    let refresh () =
        let q = txtSearch.Text.Trim()

        let words =
            if q = "" then allWords store.Value else search q store.Value

        let sorted = words |> List.sortBy (fun (w: Word) -> w.Term.ToLowerInvariant())
        shown.Value <- sorted

        lstWords.Items.Clear()
        for w in sorted do
            lstWords.Items.Add(w.Term) |> ignore

    let clearBoxes () =
        txtTerm.Clear()
        txtDef.Clear()

    // ---------- Events ----------
    txtSearch.TextChanged.Add(fun _ -> refresh ())

    lstWords.SelectedIndexChanged.Add(fun _ ->
        let i = lstWords.SelectedIndex
        if i >= 0 && i < shown.Value.Length then
            let w = shown.Value.[i]
            txtTerm.Text <- w.Term
            txtDef.Text <- w.Definition)

    btnAdd.Click.Add(fun _ ->
        match addWord txtTerm.Text txtDef.Text store.Value with
        | Ok newDict ->
            store.Value <- newDict
            refresh ()
            clearBoxes ()
        | Error e -> showMsg (errorMessage e))

    btnUpdate.Click.Add(fun _ ->
        match createWord txtTerm.Text txtDef.Text with
        | Error e -> showMsg (errorMessage e)
        | Ok word ->
            if exists word.Term store.Value then
                store.Value <- Map.add (normalize word.Term) word store.Value
                refresh ()
            else
                showMsg (errorMessage NotFound))

    btnDelete.Click.Add(fun _ ->
        if String.IsNullOrWhiteSpace txtTerm.Text then
            showMsg "Select a word first."
        elif not (exists txtTerm.Text store.Value) then
            showMsg (errorMessage NotFound)
        else
            let answer =
                MessageBox.Show(
                    "Delete '" + txtTerm.Text.Trim() + "'?",
                    "Confirm",
                    MessageBoxButtons.YesNo
                )

            if answer = DialogResult.Yes then
                store.Value <- Map.remove (normalize txtTerm.Text) store.Value
                refresh ()
                clearBoxes ())

    btnClear.Click.Add(fun _ ->
        txtSearch.Clear()
        clearBoxes ()
        refresh ())

    btnSave.Click.Add(fun _ ->
        match saveDictionary dataFile store.Value with
        | Ok () -> showMsg "Saved."
        | Error m -> showMsg ("Save failed: " + m))

    btnLoad.Click.Add(fun _ ->
        match loadDictionary dataFile with
        | Ok d ->
            store.Value <- d
            refresh ()
        | Error m -> showMsg ("Load failed: " + m))

    form.FormClosing.Add(fun _ -> saveDictionary dataFile store.Value |> ignore)

    // ---------- Layout ----------
    let controls : Control list =
        [ lblSearch; txtSearch; lstWords
          lblTerm; txtTerm; lblDef; txtDef
          btnAdd; btnUpdate; btnDelete; btnClear
          btnSave; btnLoad ]

    for c in controls do
        form.Controls.Add c

    match loadDictionary dataFile with
    | Ok d -> store.Value <- d
    | Error m -> showMsg ("Could not load dictionary: " + m)

    refresh ()
    form