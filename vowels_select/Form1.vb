Imports System.Runtime.CompilerServices

Public Class Form1
    Private Sub Label1_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim cha As Char
        If TextBox1.Text = "" Then
            MsgBox("EMPTY PARAMETERS CAN'T BE PASSED !!", MsgBoxStyle.OkOnly, "ERROR 128")
        ElseIf IsNumeric(TextBox1.text) Then
            MsgBox("PLEASE ENTER A CHARACTER !!", MsgBoxStyle.OkOnly, "ERROR 126")
        Else
            cha = TextBox1.Text
            Select Case (cha)
                Case "a", "A"
                    Label1.text = cha + "is a vowel "
                Case "e", "E"
                    Label1.Text = cha + "is a vowel "
                Case "i", "I"
                    Label1.Text = cha + "is a vowel "
                Case "o", "O"
                    Label1.Text = cha + "is a vowel "
                Case "u", "U"
                    Label1.Text = cha + "is a vowel "
                Case Else
                    Label1.Text = cha + "is  not a vowel "
            End Select
        End If
    End Sub
End Class
