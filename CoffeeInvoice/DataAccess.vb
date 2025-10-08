Imports System.Data
Imports System.Data.SqlClient

Module DataAccess
    Public Property ConnectionString As String = "Server=(localdb)\MSSQLLocalDB;Integrated Security=true;Initial Catalog=CoffeeDB;"

    Public Function GetDataTable(query As String, Optional params As Dictionary(Of String, Object) = Nothing) As DataTable
        Dim dt As New DataTable()
        Using cn As New SqlConnection(ConnectionString)
            Using cmd As New SqlCommand(query, cn)
                If params IsNot Nothing Then
                    For Each kvp In params
                        cmd.Parameters.AddWithValue(kvp.Key, kvp.Value)
                    Next
                End If
                Using da As New SqlDataAdapter(cmd)
                    da.Fill(dt)
                End Using
            End Using
        End Using
        Return dt
    End Function

    Public Function ExecuteNonQuery(query As String, Optional params As Dictionary(Of String, Object) = Nothing) As Integer
        Using cn As New SqlConnection(ConnectionString)
            cn.Open()
            Using cmd As New SqlCommand(query, cn)
                If params IsNot Nothing Then
                    For Each kvp In params
                        cmd.Parameters.AddWithValue(kvp.Key, kvp.Value)
                    Next
                End If
                Return cmd.ExecuteNonQuery()
            End Using
        End Using
    End Function

    Public Function ExecuteScalar(Of T)(query As String, Optional params As Dictionary(Of String, Object) = Nothing, Optional defaultValue As T = Nothing) As T
        Using cn As New SqlConnection(ConnectionString)
            cn.Open()
            Using cmd As New SqlCommand(query, cn)
                If params IsNot Nothing Then
                    For Each kvp In params
                        cmd.Parameters.AddWithValue(kvp.Key, kvp.Value)
                    Next
                End If
                Dim o = cmd.ExecuteScalar()
                If IsDBNull(o) OrElse o Is Nothing Then
                    Return defaultValue
                Else
                    Return CType(o, T)
                End If
            End Using
        End Using
    End Function
End Module
