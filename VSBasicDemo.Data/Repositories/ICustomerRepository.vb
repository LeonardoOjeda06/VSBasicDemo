Imports VSBasicDemo.Entities

Public Interface ICustomerRepository
    Function GetAll() As List(Of Customer)
    Function GetbyId(Id As Integer) As Customer
    Sub Create(entity As Customer)
    Sub Update(entity As Customer)
    Sub Delete(Id As Integer)


    ' NOTA: El repositorio solo se encarga de persistir loos datos en la
    ' base de datos, por eso update no devuelve al entidad, lo correcto es
    ' que si se llega a necesitar se use el metodo GetById. Con el fin de
    ' respetar el principio de responsabilidad unica
End Interface
