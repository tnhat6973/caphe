Imports System
Imports System.Windows.Forms

Module Program
    <STAThread()>
    Sub Main()
        Application.SetHighDpiMode(Windows.Forms.HighDpiMode.SystemAware)
        Application.EnableVisualStyles()
        Application.SetCompatibleTextRenderingDefault(False)

        Dim login = New LoginForm()
        If login.ShowDialog() = DialogResult.OK Then
            Application.Run(New MainForm())
        End If
    End Sub
End Module
