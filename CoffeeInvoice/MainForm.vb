Imports System.Windows.Forms

Public Class MainForm
    Inherits Form

    Private menu As MenuStrip
    Private miEmployees As ToolStripMenuItem
    Private miCustomers As ToolStripMenuItem
    Private miMenuItems As ToolStripMenuItem
    Private miInvoices As ToolStripMenuItem
    Private miExit As ToolStripMenuItem

    Public Sub New()
        InitializeComponent()
    End Sub

    Private Sub InitializeComponent()
        Me.Text = "Quản lí hóa đơn cà phê - Main"
        Me.IsMdiContainer = True
        Me.WindowState = FormWindowState.Maximized
        menu = New MenuStrip()
        miEmployees = New ToolStripMenuItem("Quản lí nhân viên")
        miCustomers = New ToolStripMenuItem("Quản lí khách hàng")
        miMenuItems = New ToolStripMenuItem("Quản lí món")
        miInvoices = New ToolStripMenuItem("Hóa đơn")
        miExit = New ToolStripMenuItem("Thoát")

        Dim miCreateInv = New ToolStripMenuItem("Tạo hóa đơn mới")
        miInvoices.DropDownItems.Add(miCreateInv)
        miInvoices.DropDownItems.Add(New ToolStripMenuItem("Danh sách hóa đơn", Nothing, Sub() ShowForm(Of InvoiceForm)()))

        menu.Items.AddRange(New ToolStripItem() {miEmployees, miCustomers, miMenuItems, miInvoices, miExit})
        AddHandler miEmployees.Click, Sub() ShowForm(Of EmployeeForm)()
        AddHandler miCustomers.Click, Sub() ShowForm(Of CustomerForm)()
        AddHandler miMenuItems.Click, Sub() ShowForm(Of MenuForm)()
        AddHandler miCreateInv.Click, Sub() ShowForm(Of InvoiceCreateForm)()
        AddHandler miExit.Click, Sub() Me.Close()

        Me.MainMenuStrip = menu
        Me.Controls.Add(menu)
    End Sub

    Private Sub ShowForm(Of T As {Form, New})()
        For Each f As Form In Me.MdiChildren
            If TypeOf f Is T Then
                f.Activate()
                Return
            End If
        Next
        Dim frm As New T()
        frm.MdiParent = Me
        frm.Show()
    End Sub
End Class
