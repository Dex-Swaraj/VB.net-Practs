Public Class Form1
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        If RadioButton1.Checked Then
            PictureBox1.Load("C:\Users\SWARAJ PAWAR\Pictures\Saved Pictures\lightbulb-g95ccf289f_1920.jpg")
        ElseIf RadioButton2.Checked Then
            PictureBox1.Load("C:\Users\SWARAJ PAWAR\Pictures\Saved Pictures\alessandro-bianchi-_kdTyfnUFAc-unsplash.jpg")

        End If
    End Sub
End Class
