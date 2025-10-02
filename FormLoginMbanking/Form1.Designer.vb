<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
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

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        NomorRekening = New Label()
        Label1 = New Label()
        norek = New TextBox()
        pin = New TextBox()
        title = New Label()
        Label2 = New Label()
        btnLogin = New Button()
        SuspendLayout()
        ' 
        ' NomorRekening
        ' 
        NomorRekening.AutoSize = True
        NomorRekening.Font = New Font("Franklin Gothic Medium", 12F, FontStyle.Bold)
        NomorRekening.Location = New Point(254, 144)
        NomorRekening.Name = "NomorRekening"
        NomorRekening.Size = New Size(171, 25)
        NomorRekening.TabIndex = 0
        NomorRekening.Text = "Nomor Rekening"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Franklin Gothic Medium", 12F, FontStyle.Bold)
        Label1.Location = New Point(254, 210)
        Label1.Name = "Label1"
        Label1.Size = New Size(45, 25)
        Label1.TabIndex = 1
        Label1.Text = "PIN"
        ' 
        ' norek
        ' 
        norek.Location = New Point(254, 172)
        norek.Name = "norek"
        norek.Size = New Size(224, 27)
        norek.TabIndex = 2
        ' 
        ' pin
        ' 
        pin.Location = New Point(254, 238)
        pin.Name = "pin"
        pin.PasswordChar = "●"c
        pin.Size = New Size(224, 27)
        pin.TabIndex = 3
        ' 
        ' title
        ' 
        title.AutoSize = True
        title.Font = New Font("Franklin Gothic Medium", 24F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        title.Location = New Point(261, 9)
        title.Name = "title"
        title.Size = New Size(213, 47)
        title.TabIndex = 4
        title.Text = "M-Banking"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Franklin Gothic Medium", 14F, FontStyle.Bold)
        Label2.Location = New Point(265, 56)
        Label2.Name = "Label2"
        Label2.Size = New Size(209, 30)
        Label2.TabIndex = 5
        Label2.Text = "Maulana Banking"
        ' 
        ' btnLogin
        ' 
        btnLogin.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnLogin.ForeColor = Color.SteelBlue
        btnLogin.Location = New Point(416, 271)
        btnLogin.Name = "btnLogin"
        btnLogin.Size = New Size(62, 40)
        btnLogin.TabIndex = 6
        btnLogin.Text = "Login"
        btnLogin.UseVisualStyleBackColor = True
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.SkyBlue
        ClientSize = New Size(800, 450)
        Controls.Add(btnLogin)
        Controls.Add(Label2)
        Controls.Add(title)
        Controls.Add(pin)
        Controls.Add(norek)
        Controls.Add(Label1)
        Controls.Add(NomorRekening)
        ForeColor = SystemColors.ButtonHighlight
        FormBorderStyle = FormBorderStyle.FixedSingle
        Name = "Form1"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Maulana Banking"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents NomorRekening As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents norek As TextBox
    Friend WithEvents pin As TextBox
    Friend WithEvents title As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents btnLogin As Button

End Class
