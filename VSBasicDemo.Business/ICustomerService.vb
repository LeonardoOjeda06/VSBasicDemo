Imports VSBasicDemo.Entities

Public Interface ICustomerService
    Function GetAll() As List(Of Customer)
    Function GetById(Id As Integer) As Customer
    Sub Create(entity As Customer)
    Function Update(entity As Customer) As Customer
    Sub Delete(Id As Integer)

End Interface
