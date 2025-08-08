Public Class Form1
    Dim i As Integer

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click

        Dim add, ne As Integer
        add = 0
        ne = 0
        For i = 0 To 10 Step 1
            If ComboBox1.SelectedIndex > 1 Then
                Dim obj As Object
                obj = ComboBox1.SelectedItem
                add = add + obj
                ne = ne + 1

            End If
        Next
        Label1.Text = add / ne
    End Sub

End Class
