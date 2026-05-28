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
        cmdEjecutar = New Button()
        txtIngreso = New TextBox()
        lblMostrar = New Label()
        lblMostrar2 = New Label()
        txtIngreso2 = New TextBox()
        SuspendLayout()
        ' 
        ' cmdEjecutar
        ' 
        cmdEjecutar.Location = New Point(142, 132)
        cmdEjecutar.Name = "cmdEjecutar"
        cmdEjecutar.Size = New Size(204, 136)
        cmdEjecutar.TabIndex = 1
        cmdEjecutar.Text = "CmdEjecutar"
        cmdEjecutar.UseVisualStyleBackColor = True
        ' 
        ' txtIngreso
        ' 
        txtIngreso.Location = New Point(76, 4)
        txtIngreso.Name = "txtIngreso"
        txtIngreso.Size = New Size(331, 23)
        txtIngreso.TabIndex = 0
        txtIngreso.Text = "Ingreso"
        ' 
        ' lblMostrar
        ' 
        lblMostrar.AutoSize = True
        lblMostrar.Location = New Point(170, 59)
        lblMostrar.Name = "lblMostrar"
        lblMostrar.Size = New Size(41, 15)
        lblMostrar.TabIndex = 2
        lblMostrar.Text = "Mayor"
        ' 
        ' lblMostrar2
        ' 
        lblMostrar2.AutoSize = True
        lblMostrar2.Location = New Point(168, 89)
        lblMostrar2.Name = "lblMostrar2"
        lblMostrar2.Size = New Size(42, 15)
        lblMostrar2.TabIndex = 3
        lblMostrar2.Text = "Menor"
        ' 
        ' txtIngreso2
        ' 
        txtIngreso2.Location = New Point(76, 33)
        txtIngreso2.Name = "txtIngreso2"
        txtIngreso2.Size = New Size(331, 23)
        txtIngreso2.TabIndex = 4
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(txtIngreso2)
        Controls.Add(lblMostrar2)
        Controls.Add(lblMostrar)
        Controls.Add(cmdEjecutar)
        Controls.Add(txtIngreso)
        Name = "Form1"
        Text = "Form1"
        ResumeLayout(False)
        PerformLayout()
    End Sub
    Friend WithEvents cmdEjecutar As Button
    Friend WithEvents txtIngreso As TextBox
    Friend WithEvents lblMostrar As Label
    Friend WithEvents lblMostrar2 As Label
    Friend WithEvents txtIngreso2 As TextBox

End Class
