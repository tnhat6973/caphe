Imports System.Windows.Forms

Public Class EmployeeEditForm
    Inherits Form

    Private txtName As TextBox, txtUser As TextBox, txtPass As TextBox, btnSave As Button, btnCancel As Button
    Private empId As Integer = 0

    Public Sub New(Optional id As Integer = 0)
        empId = id
        InitializeComponent()
        If empId > 0 Then LoadData()
    End Sub

    Private Sub InitializeComponent()
        Me.Text = If(empId = 0, "Thêm nhân viên", "Sửa nhân viên")
        Me.ClientSize = New Drawing.Size(380, 180)
        Me.FormBorderStyle = FormBorderStyle.FixedDialog
        Me.StartPosition = FormStartPosition.CenterParent

        Dim lbl1 = New Label() With {.Text = "Tên:", .Location = New Drawing.Point(10, 20), .AutoSize = True}
        txtName = New TextBox() With {.Location = New Drawing.Point(120, 18), .Width = 240}
        Dim lbl2 = New Label() With {.Text = "Username:", .Location = New Drawing.Point(10, 60), .AutoSize = True}
        txtUser = New TextBox() With {.Location = New Drawing.Point(120, 58), .Width = 240}
        Dim lbl3 = New Label() With {.Text = "Password:", .Location = New Drawing.Point(10, 100), .AutoSize = True}
        txtPass = New TextBox() With {.Location = New Drawing.Point(120, 98), .Width = 240, .UseSystemPasswordChar = True}

        btnSave = New Button() With {.Text = "Lưu", .Location = New Drawing.Point(120, 130), .Width = 100}
        btnCancel = New Button() With {.Text = "Hủy", .Location = New Drawing.Point(260, 130), .Width = 100}

        AddHandler btnSave.Click, AddressOf BtnSave_Click
        AddHandler btnCancel.Click, AddressOf BtnCancel_Click

        Me.Controls.AddRange(New Control() {lbl1, txtName, lbl2, txtUser, lbl3, txtPass, btnSave, btnCancel})
    End Sub

    Private Sub LoadData()
        Dim dt = DataAccess.GetDataTable("SELECT Name, Username FROM Employees WHERE Id = @id", New Dictionary(Of String, Object) From { {"@id", empId} })
        If dt.Rows.Count = 0 Then Return
        txtName.Text = dt.Rows(0)("Name").ToString()
        txtUser.Text = dt.Rows(0)("Username").ToString()
    End Sub

    Private Sub BtnSave_Click(sender As Object, e As EventArgs)
        If String.IsNullOrWhiteSpace(txtName.Text) OrElse String.IsNullOrWhiteSpace(txtUser.Text) Then
            MessageBox.Show("Tên và username không được để trống.")
            Return
        End If

        Try
            If empId = 0 Then
                If String.IsNullOrEmpty(txtPass.Text) Then
                    MessageBox.Show("Password bắt buộc khi tạo nhân viên mới.")
                    Return
                End If
                Dim hashed = Auth.HashPassword(txtPass.Text)
                DataAccess.ExecuteNonQuery("INSERT INTO Employees ([Name], Username, Password) VALUES (@n, @u, @p)",
                                          New Dictionary(Of String, Object) From { {"@n", txtName.Text}, {"@u", txtUser.Text}, {"@p", hashed} })
            Else
                If String.IsNullOrEmpty(txtPass.Text) Then
                    DataAccess.ExecuteNonQuery("UPDATE Employees SET [Name]=@n, Username=@u WHERE Id=@id",
                                              New Dictionary(Of String, Object) From { {"@n", txtName.Text}, {"@u", txtUser.Text}, {"@id", empId} })
                Else
                    Dim hashed = Auth.HashPassword(txtPass.Text)
                    DataAccess.ExecuteNonQuery("UPDATE Employees SET [Name]=@n, Username=@u, Password=@p WHERE Id=@id",
                                              New Dictionary(Of String, Object) From { {"@n", txtName.Text}, {"@u", txtUser.Text}, {"@p", hashed}, {"@id", empId} })
                End If
            End If
            Me.DialogResult = DialogResult.OK
            Me.Close()
        Catch ex As Exception
            MessageBox.Show("Lỗi khi lưu: " & ex.Message)
        End Try
    End Sub

    Private Sub BtnCancel_Click(sender As Object, e As EventArgs)
        Me.DialogResult = DialogResult.Cancel
        Me.Close()
    End Sub
End Class
