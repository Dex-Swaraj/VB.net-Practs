Public Class Form1
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        If ComboBox1.SelectedIndex > -1 Then

            ListBox1.Items.Add(ComboBox1.SelectedItem)
            label1.text = ComboBox1.SelectedItem
            Panel1.BackColor = Color.Red


        End If
    End Sub

    Private Sub ListBox1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ListBox1.SelectedIndexChanged
        MsgBox("hii")
    End Sub
End Class
