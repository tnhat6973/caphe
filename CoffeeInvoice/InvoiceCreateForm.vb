Imports System.Windows.Forms
Imports System.Data

Public Class InvoiceCreateForm
    Inherits Form

    Private cmbCustomer As ComboBox, cmbEmployee As ComboBox
    Private lstMenu As ListBox, nudQty As NumericUpDown, btnAdd As Button
    Private dgvCart As DataGridView, btnRemove As Button, lblTotal As Label, btnSave As Button, btnCancel As Button

    Public Sub New()
        InitializeComponent()
        LoadLookups()
    End Sub

    Private Sub InitializeComponent()
        Me.Text = "Tạo hóa đơn mới"
        Me.Width = 900
        Me.Height = 620
        Me.StartPosition = FormStartPosition.CenterParent

        Dim lblC = New Label() With {.Text = "Khách hàng:", .Location = New Drawing.Point(10, 10), .AutoSize = True}
        cmbCustomer = New ComboBox() With {.Location = New Drawing.Point(100, 8), .Width = 300, .DropDownStyle = ComboBoxStyle.DropDownList}

        Dim lblE = New Label() With {.Text = "Nhân viên:", .Location = New Drawing.Point(420, 10), .AutoSize = True}
        cmbEmployee = New ComboBox() With {.Location = New Drawing.Point(490, 8), .Width = 300, .DropDownStyle = ComboBoxStyle.DropDownList}

        lstMenu = New ListBox() With {.Location = New Drawing.Point(10, 40), .Width = 380, .Height = 420}
        nudQty = New NumericUpDown() With {.Location = New Drawing.Point(400, 80), .Width = 80, .Minimum = 1, .Value = 1}
        btnAdd = New Button() With {.Text = "Thêm vào giỏ", .Location = New Drawing.Point(400, 120), .Width = 120}

        dgvCart = New DataGridView() With {.Location = New Drawing.Point(520, 40), .Width = 360, .Height = 420, .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, .ReadOnly = True, .SelectionMode = DataGridViewSelectionMode.FullRowSelect}
        btnRemove = New Button() With {.Text = "Xóa mục", .Location = New Drawing.Point(520, 470), .Width = 100}
        lblTotal = New Label() With {.Text = "Tổng: 0.00", .Location = New Drawing.Point(640, 470), .AutoSize = True}

        btnSave = New Button() With {.Text = "Lưu hóa đơn", .Location = New Drawing.Point(520, 510), .Width = 120}
        btnCancel = New Button() With {.Text = "Hủy", .Location = New Drawing.Point(660, 510), .Width = 120}

        AddHandler btnAdd.Click, AddressOf BtnAdd_Click
        AddHandler btnRemove.Click, AddressOf BtnRemove_Click
        AddHandler btnSave.Click, AddressOf BtnSave_Click
        AddHandler btnCancel.Click, AddressOf BtnCancel_Click

        Me.Controls.AddRange(New Control() {lblC, cmbCustomer, lblE, cmbEmployee, lstMenu, nudQty, btnAdd, dgvCart, btnRemove, lblTotal, btnSave, btnCancel})
    End Sub

    Private Sub LoadLookups()
        Dim dtC = DataAccess.GetDataTable("SELECT Id, Name FROM Customers ORDER BY Name")
        cmbCustomer.DisplayMember = "Name"
        cmbCustomer.ValueMember = "Id"
        cmbCustomer.DataSource = dtC

        Dim dtE = DataAccess.GetDataTable("SELECT Id, Name FROM Employees ORDER BY Name")
        cmbEmployee.DisplayMember = "Name"
        cmbEmployee.ValueMember = "Id"
        cmbEmployee.DataSource = dtE

        Dim dtM = DataAccess.GetDataTable("SELECT Id, Name, Price FROM MenuItems ORDER BY Name")
        lstMenu.Items.Clear()
        For Each r As DataRow In dtM.Rows
            lstMenu.Items.Add(New ListItemC(Convert.ToInt32(r("Id")), r("Name").ToString(), Convert.ToDecimal(r("Price"))))
        Next

        ' Setup cart grid
        Dim dt As New DataTable()
        dt.Columns.Add("MenuItemId", GetType(Integer))
        dt.Columns.Add("Name", GetType(String))
        dt.Columns.Add("Qty", GetType(Integer))
        dt.Columns.Add("Price", GetType(Decimal))
        dt.Columns.Add("Subtotal", GetType(Decimal))
        dgvCart.DataSource = dt
    End Sub

    Private Sub BtnAdd_Click(sender As Object, e As EventArgs)
        If lstMenu.SelectedItem Is Nothing Then
            MessageBox.Show("Chọn món trước.")
            Return
        End If
        Dim it As ListItemC = CType(lstMenu.SelectedItem, ListItemC)
        Dim qty = Convert.ToInt32(nudQty.Value)
        Dim dt As DataTable = CType(dgvCart.DataSource, DataTable)
        ' check if exists -> increase qty
        For Each r As DataRow In dt.Rows
            If Convert.ToInt32(r("MenuItemId")) = it.Id Then
                r("Qty") = Convert.ToInt32(r("Qty")) + qty
                r("Subtotal") = Convert.ToDecimal(r("Qty")) * Convert.ToDecimal(r("Price"))
                UpdateTotal()
                Return
            End If
        Next
        Dim nr = dt.NewRow()
        nr("MenuItemId") = it.Id
        nr("Name") = it.Name
        nr("Qty") = qty
        nr("Price") = it.Price
        nr("Subtotal") = qty * it.Price
        dt.Rows.Add(nr)
        UpdateTotal()
    End Sub

    Private Sub BtnRemove_Click(sender As Object, e As EventArgs)
        If dgvCart.SelectedRows.Count = 0 Then Return
        Dim idx = dgvCart.SelectedRows(0).Index
        Dim dt As DataTable = CType(dgvCart.DataSource, DataTable)
        dt.Rows.RemoveAt(idx)
        UpdateTotal()
    End Sub

    Private Sub UpdateTotal()
        Dim dt As DataTable = CType(dgvCart.DataSource, DataTable)
        Dim tot As Decimal = 0
        For Each r As DataRow In dt.Rows
            tot += Convert.ToDecimal(r("Subtotal"))
        Next
        lblTotal.Text = "Tổng: " & tot.ToString("N2")
    End Sub

    Private Sub BtnSave_Click(sender As Object, e As EventArgs)
        If cmbCustomer.Items.Count = 0 Or cmbEmployee.Items.Count = 0 Then
            MessageBox.Show("Cần có ít nhất 1 khách hàng và 1 nhân viên trong hệ thống.")
            Return
        End If
        Dim dt As DataTable = CType(dgvCart.DataSource, DataTable)
        If dt.Rows.Count = 0 Then
            MessageBox.Show("Giỏ hàng trống.")
            Return
        End If

        Try
            Dim custId = Convert.ToInt32(cmbCustomer.SelectedValue)
            Dim empId = Convert.ToInt32(cmbEmployee.SelectedValue)
            Dim tot As Decimal = 0
            For Each r As DataRow In dt.Rows
                tot += Convert.ToDecimal(r("Subtotal"))
            Next
            ' Insert invoice and items using parameterized queries
            Dim insertInv = "INSERT INTO Invoices (InvoiceDate, CustomerId, EmployeeId, Total) VALUES (GETDATE(), @c, @e, @t); SELECT SCOPE_IDENTITY();"
            Dim invIdObj = DataAccess.ExecuteScalar(Of Object)(insertInv, New Dictionary(Of String, Object) From { {"@c", custId}, {"@e", empId}, {"@t", tot} })
            Dim invId = Convert.ToInt32(invIdObj)
            For Each r As DataRow In dt.Rows
                DataAccess.ExecuteNonQuery("INSERT INTO InvoiceItems (InvoiceId, MenuItemId, Quantity, SubTotal) VALUES (@inv, @m, @q, @s)",
                                          New Dictionary(Of String, Object) From { {"@inv", invId}, {"@m", Convert.ToInt32(r("MenuItemId"))}, {"@q", Convert.ToInt32(r("Qty"))}, {"@s", Convert.ToDecimal(r("Subtotal"))} })
            Next
            MessageBox.Show("Tạo hóa đơn thành công. Tổng: " & tot.ToString("N2"))
            Me.Close()
        Catch ex As Exception
            MessageBox.Show("Lỗi khi lưu hóa đơn: " & ex.Message)
        End Try
    End Sub

    Private Sub BtnCancel_Click(sender As Object, e As EventArgs)
        Me.Close()
    End Sub
End Class

' Helper list item class to hold menu item info
Public Class ListItemC
    Public Property Id As Integer
    Public Property Name As String
    Public Property Price As Decimal

    Public Sub New(i As Integer, n As String, p As Decimal)
        Id = i : Name = n : Price = p
    End Sub

    Public Overrides Function ToString() As String
        Return $"{Name} - {Price.ToString("N2")}"
    End Function
End Class
