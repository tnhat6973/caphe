Imports System.Windows.Forms

Public Class LoginForm
    Inherits Form

    Private txtUser As TextBox
    Private txtPass As TextBox
    Private btnLogin As Button
    Private btnCancel As Button

    Public Sub New()
        InitializeComponent()
    End Sub

    Private Sub InitializeComponent()
        Me.Text = "Đăng nhập - Quản lí hóa đơn cà phê"
        Me.FormBorderStyle = FormBorderStyle.FixedSingle
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.MaximizeBox = False
        Me.ClientSize = New Drawing.Size(360, 180)

        Dim lbl1 = New Label() With {.Text = "Tên đăng nhập:", .Location = New Drawing.Point(20, 20), .AutoSize = True}
        txtUser = New TextBox() With {.Location = New Drawing.Point(120, 18), .Width = 200}
        Dim lbl2 = New Label() With {.Text = "Mật khẩu:", .Location = New Drawing.Point(20, 60), .AutoSize = True}
        txtPass = New TextBox() With {.Location = New Drawing.Point(120, 58), .Width = 200, .UseSystemPasswordChar = True}

        btnLogin = New Button() With {.Text = "Đăng nhập", .Location = New Drawing.Point(120, 100), .Width = 95}
        btnCancel = New Button() With {.Text = "Hủy", .Location = New Drawing.Point(225, 100), .Width = 95}

        AddHandler btnLogin.Click, AddressOf BtnLogin_Click
        AddHandler btnCancel.Click, AddressOf BtnCancel_Click

        Me.Controls.AddRange(New Control() {lbl1, txtUser, lbl2, txtPass, btnLogin, btnCancel})
    End Sub

    Private Sub BtnLogin_Click(sender As Object, e As EventArgs)
        Dim u = txtUser.Text.Trim()
        Dim p = txtPass.Text.Trim()
        If String.IsNullOrEmpty(u) OrElse String.IsNullOrEmpty(p) Then
            MessageBox.Show("Vui lòng nhập tên đăng nhập và mật khẩu.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            If Auth.ValidateLogin(u, p) Then
                Me.DialogResult = DialogResult.OK
                Me.Close()
            Else
                MessageBox.Show("Tên đăng nhập hoặc mật khẩu không đúng.", "Thất bại", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        Catch ex As Exception
            MessageBox.Show("Lỗi kết nối cơ sở dữ liệu: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub BtnCancel_Click(sender As Object, e As EventArgs)
        Me.DialogResult = DialogResult.Cancel
        Me.Close()
    End Sub
End Class
