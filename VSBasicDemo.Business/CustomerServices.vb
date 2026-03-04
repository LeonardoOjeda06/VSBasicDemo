Imports VSBasicDemo.Data
Imports VSBasicDemo.Entities

Public Class CustomerServices
    Implements ICustomerService

    Private ReadOnly _repository As ICustomerRepository

    ' Constructor: aquí armamos las dependencias.',
    ' La UI crea el servicio y el servicio crea todo lo demás.',
    ' La UI nunca ve ni DbConnection ni CustomerRepository.',
    Public Sub New()
        Dim connectionDb As New DataAccess()
        _repository = New CustomerRepository(connectionDb)
    End Sub

    Public Function GetAll() As List(Of Customer) Implements ICustomerService.GetAll
        Dim customers = _repository.GetAll()

        If customers Is Nothing Then
            Return New List(Of Customer)()  ' Retorna lista vacía en vez de Nothing
        End If

        Return customers
    End Function

    Public Function GetById(Id As Integer) As Customer Implements ICustomerService.GetById
        If Id <= 0 Then
            Throw New ArgumentOutOfRangeException(NameOf(Id), "El Id debe ser mayor que cero")
        End If

        Dim customer = _repository.GetbyId(Id)

        If customer Is Nothing Then
            Throw New KeyNotFoundException($"No se encontró un cliente con Id {Id}")
        End If

        Return customer
    End Function

    Public Sub Create(entity As Customer) Implements ICustomerService.Create

        ValidateEntity(entity)
        _repository.Create(entity)

    End Sub

    Public Function Update(entity As Customer) As Customer Implements ICustomerService.Update

        ValidateEntity(entity)
        _repository.Update(entity)

        Return _repository.GetbyId(entity.Id)

    End Function

    Public Sub Delete(Id As Integer) Implements ICustomerService.Delete

        If Id <= 0 Then
            Throw New ArgumentException("Id no valido")
        End If

        _repository.Delete(Id)

    End Sub

    Private Sub ValidateEntity(customer As Customer)

        If customer Is Nothing Then
            Throw New ArgumentNullException(NameOf(customer))
        End If

        If (String.IsNullOrEmpty(customer.Name)) Then
            Throw New ArgumentException("El nombre es obligatorio.")
        End If

        If (String.IsNullOrEmpty(customer.Email)) Then
            Throw New ArgumentException("El correo es obligatorio.")
        End If

    End Sub

End Class
