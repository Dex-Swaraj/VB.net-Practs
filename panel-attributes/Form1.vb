Public Class Form1
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Panel1.BackColor = Color.Coral
    End Sub

    Private Sub Button1_MouseHover(sender As Object, e As EventArgs) Handles Button1.MouseHover
        Panel1.BackColor = Color.Black
    End Sub

    Private Sub Button1_MouseLeave(sender As Object, e As EventArgs) Handles Button1.MouseLeave
        Panel1.BackColor = Color.Yellow
    End Sub

    Private Sub Button1_MouseWheel(sender As Object, e As MouseEventArgs) Handles Button1.MouseWheel
        Panel1.BackColor = Color.Green
    End Sub
End Class
