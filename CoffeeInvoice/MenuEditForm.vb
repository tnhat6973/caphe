Imports System.Windows.Forms

Public Class MenuEditForm
    Inherits Form

    Private txtName As TextBox, txtPrice As TextBox, btnSave As Button, btnCancel As Button
    Private itemId As Integer = 0

    Public Sub New(Optional id As Integer = 0)
        itemId = id
        InitializeComponent()
        If itemId > 0 Then LoadData()
    End Sub

    Private Sub InitializeComponent()
        Me.Text = If(itemId = 0, "Thêm món", "Sửa món")
        Me.ClientSize = New Drawing.Size(380, 140)
        Me.FormBorderStyle = FormBorderStyle.FixedDialog
        Me.StartPosition = FormStartPosition.CenterParent

        Dim lbl1 = New Label() With {.Text = "Tên:", .Location = New Drawing.Point(10, 20), .AutoSize = True}
        txtName = New TextBox() With {.Location = New Drawing.Point(120, 18), .Width = 240}
        Dim lbl2 = New Label() With {.Text = "Giá:", .Location = New Drawing.Point(10, 60), .AutoSize = True}
        txtPrice = New TextBox() With {.Location = New Drawing.Point(120, 58), .Width = 240}

        btnSave = New Button() With {.Text = "Lưu", .Location = New Drawing.Point(120, 90), .Width = 100}
        btnCancel = New Button() With {.Text = "Hủy", .Location = New Drawing.Point(260, 90), .Width = 100}

        AddHandler btnSave.Click, AddressOf BtnSave_Click
        AddHandler btnCancel.Click, AddressOf BtnCancel_Click

        Me.Controls.AddRange(New Control() {lbl1, txtName, lbl2, txtPrice, btnSave, btnCancel})
    End Sub

    Private Sub LoadData()
        Dim dt = DataAccess.GetDataTable("SELECT Name, Price FROM MenuItems WHERE Id = @id", New Dictionary(Of String, Object) From { {"@id", itemId} })
        If dt.Rows.Count = 0 Then Return
        txtName.Text = dt.Rows(0)("Name").ToString()
        txtPrice.Text = dt.Rows(0)("Price").ToString()
    End Sub

    Private Sub BtnSave_Click(sender As Object, e As EventArgs)
        Dim price As Decimal = 0
        If Not Decimal.TryParse(txtPrice.Text, price) Then
            MessageBox.Show("Giá phải là số hợp lệ.")
            Return
        End If

        Try
            If itemId = 0 Then
                DataAccess.ExecuteNonQuery("INSERT INTO MenuItems (Name, Price) VALUES (@n, @p)",
                                          New Dictionary(Of String, Object) From { {"@n", txtName.Text}, {"@p", price} })
            Else
                DataAccess.ExecuteNonQuery("UPDATE MenuItems SET Name=@n, Price=@p WHERE Id=@id",
                                          New Dictionary(Of String, Object) From { {"@n", txtName.Text}, {"@p", price}, {"@id", itemId} })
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
