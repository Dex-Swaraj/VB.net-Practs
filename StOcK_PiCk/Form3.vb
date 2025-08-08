Imports System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel
Imports StOcK_PiCk.pay_class

Public Class login
    Dim pass As String

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        pass = TextBox2.Text

        If TextBox2.UseSystemPasswordChar = True Then
            TextBox2.UseSystemPasswordChar = False
        Else
            TextBox2.UseSystemPasswordChar = True
        End If
        If TextBox1.Text = "ADMIN" And TextBox2.Text = "b5321" Then
            MsgBox("LOGIN SUCCESSFUL !!", MsgBoxStyle.Information, "StOcK_PiCk")
            username = "ADMIN"
            password = "b5321"

            Form1.Show()
        ElseIf TextBox1.Text = "ADMIN2" And TextBox2.Text = "zzzv" Then
            MsgBox("LOGIN SUCCESSFUL !!", MsgBoxStyle.Information, "StOcK_PiCk")
            username = "ADMIN2"
            password = "zzzv"
            Form1.Show()
        ElseIf TextBox1.Text = "ADMIN3" And TextBox2.Text = "bgtc" Then
            MsgBox("LOGIN SUCCESSFUL !!", MsgBoxStyle.Information, "StOcK_PiCk")
            username = "ADMIN3"
            password = "bgtc"
            Form1.Show()
        Else
            MsgBox("LOGIN UNSUCCESSFUL !!", MsgBoxStyle.Critical, "StOcK_PiCk")

        End If


    End Sub

    Private Sub Form3_Activated(sender As Object, e As EventArgs) Handles Me.Activated
        TextBox1.Text = ""
        TextBox2.Text = ""
    End Sub
End Class