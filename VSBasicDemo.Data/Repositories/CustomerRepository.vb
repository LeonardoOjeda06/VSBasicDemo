Imports Microsoft.Data.SqlClient
Imports VSBasicDemo.Entities


Public Class CustomerRepository
    Implements ICustomerRepository

    Private ReadOnly _connectionString As DataAccess

    Public Sub New(connectionString As DataAccess)
        _connectionString = connectionString
    End Sub


    Public Sub Create(entity As Customer) Implements ICustomerRepository.Create
        Using connectionDb = _connectionString.GetConnection()
            connectionDb.Open()

            Dim query As String = "INSERT INTO Customer (Name, Email, CellPhone) VALUES (@Name, @Email, @CellPhone)"

            Using command As New SqlCommand(query, connectionDb)

                command.Parameters.AddWithValue("@Name", entity.Name)
                command.Parameters.AddWithValue("@Email", entity.Email)
                command.Parameters.AddWithValue("@CellPhone", entity.CellPhone)

                ' Define que se ejecuta un comando SQL que no devuelve filas de datos
                command.ExecuteNonQuery()

            End Using

        End Using
    End Sub

    Public Sub Update(entity As Customer) Implements ICustomerRepository.Update
        Using connectionDb = _connectionString.GetConnection()
            connectionDb.Open()

            Dim query As String = "UPDATE Customer SET Name = @Name, Email = @Email, CellPhone = @CellPhone WHERE Id = @Id"

            Using command As New SqlCommand(query, connectionDb)

                command.Parameters.AddWithValue("@Id", entity.Id)
                command.Parameters.AddWithValue("@Name", entity.Name)
                command.Parameters.AddWithValue("@Email", entity.Email)
                command.Parameters.AddWithValue("@CellPhone", entity.CellPhone)

                ' Define que se ejecuta un comando SQL que no devuelve filas de datos
                command.ExecuteNonQuery()

            End Using

        End Using
    End Sub

    Public Sub Delete(id As Integer) Implements ICustomerRepository.Delete
        Using connectionDb = _connectionString.GetConnection()
            connectionDb.Open()

            Dim query As String = "DELETE FROM Customer WHERE Id = @Id"

            Using command As New SqlCommand(query, connectionDb)

                command.Parameters.AddWithValue("@Id", id)

                ' Define que se ejecuta un comando SQL que no devuelve filas de datos
                command.ExecuteNonQuery()
            End Using

        End Using
    End Sub

    Public Function GetAll() As List(Of Customer) Implements ICustomerRepository.GetAll

        Dim customerList As New List(Of Customer)

        Using connectionDb = _connectionString.GetConnection()
            connectionDb.Open()

            Dim query As String = "SELECT * FROM Customer"

            Using command As New SqlCommand(query, connectionDb)

                ' Define que se ejecuta un comando SQL que devuelve filas de datos
                Using response = command.ExecuteReader()

                    While response.Read()

                        customerList.Add(
                            New Customer With {
                                .Id = response.GetInt32(0),
                                .Name = response.GetString(1),
                                .Email = response.GetString(2),
                                .CellPhone = response.GetString(3)
                            }
                        )

                    End While
                End Using

            End Using

        End Using

        Return customerList

    End Function

    Public Function GetbyId(Id As Integer) As Customer Implements ICustomerRepository.GetbyId

        ' Nothing = null en VB.NET
        Dim customer As Customer = Nothing

        Using connectionDb = _connectionString.GetConnection()
            connectionDb.Open()

            Dim query As String = "SELECT FROM Customer WHERE Id = @Id"

            Using command As New SqlCommand(query, connectionDb)
                command.Parameters.AddWithValue("@Id", Id)

                Using response = command.ExecuteReader()

                    customer = New Customer With {
                        .Id = response.GetInt32(0),
                        .Name = response.GetString(1),
                        .Email = response.GetString(2),
                        .CellPhone = response.GetString(3)
                    }

                End Using

            End Using

        End Using

        Return customer

    End Function
End Class
