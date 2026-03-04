Imports Microsoft.Data.SqlClient

Public Class DataAccess
    Private ReadOnly _connectionString As String = "Server=localhost;Database=VSBasicDemo;Trusted_Connection=True;TrustServerCertificate=True"


    ' GetConnection: crea y retorna un objeto SqlConnection listo para usar.
    ' El método que llama a GetConnection es responsable de abrirla y cerrarla.
    Public Function GetConnection() As SqlConnection
        Return New SqlConnection(_connectionString)
    End Function

End Class
