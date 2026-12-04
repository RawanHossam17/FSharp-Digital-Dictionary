open System
open System.Windows.Forms

[<EntryPoint; STAThread>]
let main _ =
    Application.EnableVisualStyles()
    Application.Run(new Form(Text = "Dictionary"))
    0