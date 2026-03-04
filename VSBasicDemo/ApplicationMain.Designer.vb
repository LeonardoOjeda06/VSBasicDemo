<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class ApplicationMain
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub
    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        components = New ComponentModel.Container()
        lbl_Name = New Label()
        Lbl_Email = New Label()
        Btn_Send = New Button()
        Lbl_CellPhone = New Label()
        Txt_Name = New TextBox()
        Txt_Email = New TextBox()
        Txt_CellPhone = New TextBox()
        lbl_NameIsValid = New Label()
        Lbl_EmailIsValid = New Label()
        ErrorProviderName = New ErrorProvider(components)
        ErrorProviderEmail = New ErrorProvider(components)
        Lbl_MessageError = New Label()
        Label1 = New Label()
        CType(ErrorProviderName, ComponentModel.ISupportInitialize).BeginInit()
        CType(ErrorProviderEmail, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' lbl_Name
        ' 
        lbl_Name.AutoSize = True
        lbl_Name.Font = New Font("Geist", 9.75F)
        lbl_Name.Location = New Point(149, 161)
        lbl_Name.Name = "lbl_Name"
        lbl_Name.Size = New Size(58, 16)
        lbl_Name.TabIndex = 0
        lbl_Name.Text = "Nombre:"
        ' 
        ' Lbl_Email
        ' 
        Lbl_Email.AutoSize = True
        Lbl_Email.CausesValidation = False
        Lbl_Email.Font = New Font("Geist", 9.75F)
        Lbl_Email.Location = New Point(164, 191)
        Lbl_Email.Name = "Lbl_Email"
        Lbl_Email.Size = New Size(43, 16)
        Lbl_Email.TabIndex = 1
        Lbl_Email.Text = "Email:"
        ' 
        ' Btn_Send
        ' 
        Btn_Send.BackColor = SystemColors.ControlDarkDark
        Btn_Send.FlatAppearance.BorderSize = 0
        Btn_Send.FlatStyle = FlatStyle.Popup
        Btn_Send.Font = New Font("Geist Medium", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Btn_Send.ForeColor = SystemColors.ButtonFace
        Btn_Send.Location = New Point(218, 319)
        Btn_Send.Name = "Btn_Send"
        Btn_Send.Size = New Size(134, 32)
        Btn_Send.TabIndex = 2
        Btn_Send.Text = "Enviar"
        Btn_Send.UseVisualStyleBackColor = False
        ' 
        ' Lbl_CellPhone
        ' 
        Lbl_CellPhone.AutoSize = True
        Lbl_CellPhone.Font = New Font("Geist", 9.75F)
        Lbl_CellPhone.Location = New Point(147, 223)
        Lbl_CellPhone.Name = "Lbl_CellPhone"
        Lbl_CellPhone.Size = New Size(60, 16)
        Lbl_CellPhone.TabIndex = 3
        Lbl_CellPhone.Text = "Telefono:"
        ' 
        ' Txt_Name
        ' 
        Txt_Name.BorderStyle = BorderStyle.None
        Txt_Name.Font = New Font("Geist", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Txt_Name.Location = New Point(218, 161)
        Txt_Name.Name = "Txt_Name"
        Txt_Name.PlaceholderText = "Ingresa tu nombre"
        Txt_Name.Size = New Size(177, 17)
        Txt_Name.TabIndex = 4
        Txt_Name.Tag = ""
        ' 
        ' Txt_Email
        ' 
        Txt_Email.BorderStyle = BorderStyle.None
        Txt_Email.Font = New Font("Geist", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Txt_Email.Location = New Point(218, 191)
        Txt_Email.Name = "Txt_Email"
        Txt_Email.PlaceholderText = "Ingresa tu correo"
        Txt_Email.Size = New Size(177, 17)
        Txt_Email.TabIndex = 5
        Txt_Email.Tag = ""
        ' 
        ' Txt_CellPhone
        ' 
        Txt_CellPhone.BorderStyle = BorderStyle.None
        Txt_CellPhone.Font = New Font("Geist", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Txt_CellPhone.Location = New Point(218, 222)
        Txt_CellPhone.Name = "Txt_CellPhone"
        Txt_CellPhone.PlaceholderText = "Ingresa tu numero telefónico"
        Txt_CellPhone.Size = New Size(177, 17)
        Txt_CellPhone.TabIndex = 6
        Txt_CellPhone.Tag = ""
        ' 
        ' lbl_NameIsValid
        ' 
        lbl_NameIsValid.Location = New Point(0, 0)
        lbl_NameIsValid.Name = "lbl_NameIsValid"
        lbl_NameIsValid.Size = New Size(100, 23)
        lbl_NameIsValid.TabIndex = 1
        ' 
        ' Lbl_EmailIsValid
        ' 
        Lbl_EmailIsValid.Location = New Point(0, 0)
        Lbl_EmailIsValid.Name = "Lbl_EmailIsValid"
        Lbl_EmailIsValid.Size = New Size(100, 23)
        Lbl_EmailIsValid.TabIndex = 0
        ' 
        ' ErrorProviderName
        ' 
        ErrorProviderName.ContainerControl = Me
        ' 
        ' ErrorProviderEmail
        ' 
        ErrorProviderEmail.ContainerControl = Me
        ' 
        ' Lbl_MessageError
        ' 
        Lbl_MessageError.AutoSize = True
        Lbl_MessageError.BackColor = Color.Transparent
        Lbl_MessageError.Font = New Font("Geist Medium", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Lbl_MessageError.ForeColor = Color.DarkRed
        Lbl_MessageError.Location = New Point(76, 270)
        Lbl_MessageError.Name = "Lbl_MessageError"
        Lbl_MessageError.Size = New Size(422, 16)
        Lbl_MessageError.TabIndex = 7
        Lbl_MessageError.Text = "Error en el formulario verifica que los datos sean correctos"
        Lbl_MessageError.TextAlign = ContentAlignment.MiddleCenter
        Lbl_MessageError.Visible = False
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Geist SemiBold", 17.9999981F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(76, 89)
        Label1.Name = "Label1"
        Label1.Size = New Size(110, 30)
        Label1.TabIndex = 8
        Label1.Text = "Registro"
        ' 
        ' ApplicationMain
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(600, 500)
        Controls.Add(Label1)
        Controls.Add(Lbl_MessageError)
        Controls.Add(Lbl_EmailIsValid)
        Controls.Add(lbl_NameIsValid)
        Controls.Add(Txt_CellPhone)
        Controls.Add(Txt_Email)
        Controls.Add(Txt_Name)
        Controls.Add(Lbl_CellPhone)
        Controls.Add(Btn_Send)
        Controls.Add(Lbl_Email)
        Controls.Add(lbl_Name)
        Name = "ApplicationMain"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Gestion de clientes"
        CType(ErrorProviderName, ComponentModel.ISupportInitialize).EndInit()
        CType(ErrorProviderEmail, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()

    End Sub

    Friend WithEvents lbl_Name As Label
    Friend WithEvents Lbl_Email As Label
    Friend WithEvents Btn_Send As Button
    Friend WithEvents Lbl_CellPhone As Label
    Friend WithEvents Txt_Name As TextBox
    Friend WithEvents Txt_Email As TextBox
    Friend WithEvents Txt_CellPhone As TextBox
    Friend WithEvents lbl_NameIsValid As Label
    Friend WithEvents Lbl_EmailIsValid As Label
    Friend WithEvents ErrorProviderName As ErrorProvider
    Friend WithEvents ErrorProviderEmail As ErrorProvider
    Friend WithEvents Lbl_MessageError As Label
    Friend WithEvents Label1 As Label

End Class
