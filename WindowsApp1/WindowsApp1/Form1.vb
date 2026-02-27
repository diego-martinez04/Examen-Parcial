Public Class Form1
    Private Sub TextBox1_TextChanged(sender As Object, e As EventArgs) Handles Materia1.TextChanged

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Calcular.Click
        Dim Num1, Num2 As Double
        Dim Promedio As Double

        Num1 = Val(Materia1.Text)
        Num2 = Val(Materia2.Text)

        Promedio = (Num1 + Num2) / 2

        Resultado.Text = Promedio.ToString


    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
End Class
