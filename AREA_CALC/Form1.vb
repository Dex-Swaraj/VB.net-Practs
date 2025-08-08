Public Class Form1


    Private Sub TextBox1_TextChanged(sender As Object, e As EventArgs) Handles TextBox1.TextChanged

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click

        MsgBox(Int(TextBox1.Text) * Int(TextBox1.Text) * 3.14, MsgBoxStyle.Information, "AREA OF CIRCLE")

    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        MsgBox(Int(TextBox2.Text) * Int(TextBox4.Text), MsgBoxStyle.Information, "AREA OF RECTANGLE")
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        MsgBox(Int(TextBox3.Text) * Int(TextBox3.Text), MsgBoxStyle.Information, "AREA OF SQUARE")
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        MsgBox(Int(TextBox5.Text) * Int(TextBox7.Text) * 0.5, MsgBoxStyle.Information, "AREA OF RECTANGLE")
    End Sub
End Class
