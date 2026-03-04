Imports System.Net.Mail

Public Class ApplicationMain
    Private Sub Btn_Send_Click(sender As Object, e As EventArgs) Handles Btn_Send.Click

        Lbl_MessageError.Visible = False

        If Not ValidateControls() Then
            Lbl_MessageError.Visible = True
        End If

    End Sub

    Private Function ValidateControls() As Boolean

        ErrorProviderName.SetError(Txt_Name, "")
        ErrorProviderEmail.SetError(Txt_Email, "")

        If String.IsNullOrEmpty(Txt_Name.Text) Then
            ErrorProviderName.SetError(Txt_Name, "El nombre es obligatorio")
            Return False
        End If

        If String.IsNullOrEmpty(Txt_Email.Text) Then
            ErrorProviderEmail.SetError(Txt_Email, "El correo es obligatorio")
            Return False
        ElseIf Not EmailIsValid(Txt_Email.Text) Then
            ErrorProviderEmail.SetError(Txt_Email, "El correo debe ser un correo valido")
            Return False
        End If

        Return True

    End Function

    Private Function EmailIsValid(email As String) As Boolean
        Try
            Dim IsValid As New MailAddress(email)
            Return True
        Catch ex As Exception
            Return False
        End Try
    End Function

    Private Sub ApplicationMain_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
End Class