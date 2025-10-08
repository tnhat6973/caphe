Imports System.Windows.Forms

Public Class CustomerEditForm
    Inherits Form

    Private txtName As TextBox, txtPhone As TextBox, btnSave As Button, btnCancel As Button
    Private custId As Integer = 0

    Public Sub New(Optional id As Integer = 0)
        custId = id
        InitializeComponent()
        If custId > 0 Then LoadData()
    End Sub

    Private Sub InitializeComponent()
        Me.Text = If(custId = 0, "Thêm khách hàng", "Sửa khách hàng")
        Me.ClientSize = New Drawing.Size(380, 140)
        Me.FormBorderStyle = FormBorderStyle.FixedDialog
        Me.StartPosition = FormStartPosition.CenterParent

        Dim lbl1 = New Label() With {.Text = "Tên:", .Location = New Drawing.Point(10, 20), .AutoSize = True}
        txtName = New TextBox() With {.Location = New Drawing.Point(120, 18), .Width = 240}
        Dim lbl2 = New Label() With {.Text = "Phone:", .Location = New Drawing.Point(10, 60), .AutoSize = True}
        txtPhone = New TextBox() With {.Location = New Drawing.Point(120, 58), .Width = 240}

        btnSave = New Button() With {.Text = "Lưu", .Location = New Drawing.Point(120, 90), .Width = 100}
        btnCancel = New Button() With {.Text = "Hủy", .Location = New Drawing.Point(260, 90), .Width = 100}

        AddHandler btnSave.Click, AddressOf BtnSave_Click
        AddHandler btnCancel.Click, AddressOf BtnCancel_Click

        Me.Controls.AddRange(New Control() {lbl1, txtName, lbl2, txtPhone, btnSave, btnCancel})
    End Sub

    Private Sub LoadData()
        Dim dt = DataAccess.GetDataTable("SELECT Name, Phone FROM Customers WHERE Id = @id", New Dictionary(Of String, Object) From { {"@id", custId} })
        If dt.Rows.Count = 0 Then Return
        txtName.Text = dt.Rows(0)("Name").ToString()
        txtPhone.Text = dt.Rows(0)("Phone").ToString()
    End Sub

    Private Sub BtnSave_Click(sender As Object, e As EventArgs)
        If String.IsNullOrWhiteSpace(txtName.Text) Then
            MessageBox.Show("Tên không được để trống.")
            Return
        End If

        Try
            If custId = 0 Then
                DataAccess.ExecuteNonQuery("INSERT INTO Customers (Name, Phone) VALUES (@n, @p)",
                                          New Dictionary(Of String, Object) From { {"@n", txtName.Text}, {"@p", txtPhone.Text} })
            Else
                DataAccess.ExecuteNonQuery("UPDATE Customers SET Name=@n, Phone=@p WHERE Id=@id",
                                          New Dictionary(Of String, Object) From { {"@n", txtName.Text}, {"@p", txtPhone.Text}, {"@id", custId} })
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
