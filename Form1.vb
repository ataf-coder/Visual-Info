Public Class Form1
    Dim Variable As Integer
    Dim Variable2 As Integer
    Private Sub cmdEjecutar_Click(sender As Object, e As EventArgs) Handles cmdEjecutar.Click
        Variable = txtIngreso.Text
        Variable2 = txtIngreso2.Text
        If Variable > Variable2 Then
            lblMostrar.Text = Variable & " Mayor"
            lblMostrar2.Text = Variable2 & " Menor"
        Else
            lblMostrar.Text = Variable2 & " Mayor"
            lblMostrar2.Text = Variable & " Menor"
        End If
    End Sub
End Class
