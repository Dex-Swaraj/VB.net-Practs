Imports System.Diagnostics.Eventing.Reader

Public Class Form1
    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles Label1.Click

    End Sub



    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        If Int(TextBox1.Text) = Int(TextBox2.Text) And Int(TextBox3.Text) = Int(TextBox1.Text) Then
            MsgBox("EQ")

        ElseIf Int(TextBox1.Text) = Int(TextBox2.Text) Or Int(TextBox3.Text) = Int(TextBox2.Text) Or Int(TextBox1.Text) = Int(TextBox3.Text) Then
            MsgBox("S")

        Else
            MsgBox("ttt")
        End If
    End Sub
End Class
