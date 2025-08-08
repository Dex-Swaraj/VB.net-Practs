Imports System.Windows.Forms.VisualStyles.VisualStyleElement

Public Class form1
    Private Sub ComboBox1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox1.SelectedIndexChanged
        Label2.Text = ComboBox1.SelectedIndex

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        If ComboBox1.SelectedIndex > -1 Then
            Dim obj As Object
            obj = ComboBox1.SelectedItem
            DOCUMENTS.Items.Add(obj)




        End If
    End Sub

    Private Sub DOCUMENTS_SelectedIndexChanged(sender As Object, e As EventArgs) Handles DOCUMENTS.SelectedIndexChanged
        MsgBox("DOCUMENTS", MsgBoxStyle.Information, " GOOGLE_DOC ")
    End Sub






    Private Sub Label1_MouseHover(sender As Object, e As EventArgs) Handles Label1.MouseHover
        MsgBox(ComboBox1.SelectedItem, MsgBoxStyle.Information, " GOOGLE_DOC "
                       )
    End Sub
End Class
