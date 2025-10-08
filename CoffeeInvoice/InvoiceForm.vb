Imports System.Windows.Forms

Public Class InvoiceForm
    Inherits Form

    Private dgv As DataGridView
    Private btnRefresh As Button

    Public Sub New()
        InitializeComponent()
    End Sub

    Private Sub InitializeComponent()
        Me.Text = "Danh sách hóa đơn"
        Me.Width = 900
        Me.Height = 600

        dgv = New DataGridView() With {.Dock = DockStyle.Top, .Height = 520, .ReadOnly = True, .SelectionMode = DataGridViewSelectionMode.FullRowSelect, .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill}
        btnRefresh = New Button() With {.Text = "Làm mới", .Left = 20, .Top = 540}

        AddHandler btnRefresh.Click, AddressOf BtnRefresh_Click

        Me.Controls.AddRange(New Control() {dgv, btnRefresh})

        LoadData()
    End Sub

    Private Sub LoadData()
        Try
            dgv.DataSource = DataAccess.GetDataTable("SELECT i.Id, i.InvoiceDate, c.Name AS Customer, e.Name AS Employee, i.Total FROM Invoices i LEFT JOIN Customers c ON i.CustomerId=c.Id LEFT JOIN Employees e ON i.EmployeeId=e.Id ORDER BY i.Id DESC")
        Catch ex As Exception
            MessageBox.Show("Lỗi khi tải hóa đơn: " & ex.Message)
        End Try
    End Sub

    Private Sub BtnRefresh_Click(sender As Object, e As EventArgs)
        LoadData()
    End Sub
End Class
