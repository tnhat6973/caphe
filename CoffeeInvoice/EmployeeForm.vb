Imports System.Windows.Forms
Imports System.Data

Public Class EmployeeForm
    Inherits Form

    Private dgv As DataGridView
    Private btnAdd As Button, btnEdit As Button, btnDelete As Button, btnRefresh As Button

    Public Sub New()
        InitializeComponent()
    End Sub

    Private Sub InitializeComponent()
        Me.Text = "Quản lí nhân viên"
        Me.Width = 800
        Me.Height = 500

        dgv = New DataGridView() With {.Dock = DockStyle.Top, .Height = 360, .ReadOnly = True, .SelectionMode = DataGridViewSelectionMode.FullRowSelect, .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill}
        btnAdd = New Button() With {.Text = "Thêm", .Left = 20, .Top = 370}
        btnEdit = New Button() With {.Text = "Sửa", .Left = 110, .Top = 370}
        btnDelete = New Button() With {.Text = "Xóa", .Left = 200, .Top = 370}
        btnRefresh = New Button() With {.Text = "Làm mới", .Left = 290, .Top = 370}

        AddHandler btnAdd.Click, AddressOf BtnAdd_Click
        AddHandler btnEdit.Click, AddressOf BtnEdit_Click
        AddHandler btnDelete.Click, AddressOf BtnDelete_Click
        AddHandler btnRefresh.Click, AddressOf BtnRefresh_Click

        Me.Controls.AddRange(New Control() {dgv, btnAdd, btnEdit, btnDelete, btnRefresh})

        LoadData()
    End Sub

    Private Sub LoadData()
        Try
            dgv.DataSource = DataAccess.GetDataTable("SELECT Id, Name, Username FROM Employees ORDER BY Id")
        Catch ex As Exception
            MessageBox.Show("Lỗi khi tải dữ liệu: " & ex.Message)
        End Try
    End Sub

    Private Sub BtnRefresh_Click(sender As Object, e As EventArgs)
        LoadData()
    End Sub

    Private Sub BtnAdd_Click(sender As Object, e As EventArgs)
        Using f As New EmployeeEditForm()
            If f.ShowDialog() = DialogResult.OK Then
                LoadData()
            End If
        End Using
    End Sub

    Private Sub BtnEdit_Click(sender As Object, e As EventArgs)
        If dgv.SelectedRows.Count = 0 Then Return
        Dim id = Convert.ToInt32(dgv.SelectedRows(0).Cells("Id").Value)
        Using f As New EmployeeEditForm(id)
            If f.ShowDialog() = DialogResult.OK Then
                LoadData()
            End If
        End Using
    End Sub

    Private Sub BtnDelete_Click(sender As Object, e As EventArgs)
        If dgv.SelectedRows.Count = 0 Then Return
        Dim id = dgv.SelectedRows(0).Cells("Id").Value
        If MessageBox.Show("Xác nhận xóa nhân viên?", "Xóa", MessageBoxButtons.YesNo) <> DialogResult.Yes Then Return
        Try
            DataAccess.ExecuteNonQuery("DELETE FROM Employees WHERE Id = @id", New Dictionary(Of String, Object) From { {"@id", id} })
            LoadData()
        Catch ex As Exception
            MessageBox.Show("Lỗi xóa: " & ex.Message)
        End Try
    End Sub
End Class
