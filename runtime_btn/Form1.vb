Imports System.Windows.Forms.VisualStyles.VisualStyleElement.Button

Public Class Form1
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button2.Click

        Dim butt As New Button
        butt.Name = "btn"
        butt.Location = New Point(53, 39)
        butt.Size = New Size(90, 39)

        butt.Text = "CLICK ME"
        Me.Controls.Add(butt)
        AddHandler butt.Click, AddressOf butt_click

    End Sub
    Private Sub butt_click()
        MsgBox("RUNTIME BUTTON SUCESSFULLY IMPLEMENTED", MsgBoxStyle.Information)


    End Sub

End Class
