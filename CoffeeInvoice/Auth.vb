Imports System.Security.Cryptography
Imports System.Text

Module Auth
    Public Function HashPassword(password As String) As String
        Using sha = SHA256.Create()
            Dim bytes = Encoding.UTF8.GetBytes(password)
            Dim hash = sha.ComputeHash(bytes)
            Dim sb = New StringBuilder()
            For Each b In hash
                sb.Append(b.ToString("x2"))
            Next
            Return sb.ToString()
        End Using
    End Function

    Public Function ValidateLogin(username As String, password As String) As Boolean
        Dim q = "SELECT COUNT(*) FROM Employees WHERE Username = @u AND Password = @p"
        Dim p As New Dictionary(Of String, Object) From { {"@u", username}, {"@p", HashPassword(password)} }
        Dim cnt = DataAccess.ExecuteScalar(Of Integer)(q, p, 0)
        Return cnt > 0
    End Function
End Module
