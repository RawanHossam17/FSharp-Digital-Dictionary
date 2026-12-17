
open System
open System.Windows.Forms
open DictApp.UI.MainForm

[<STAThread>]
[<EntryPoint>]
let main argv =

    Application.EnableVisualStyles()
    Application.SetCompatibleTextRenderingDefault(false)

    Application.Run(create())

    0
