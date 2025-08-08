Imports System.Diagnostics.Eventing.Reader

Public Class Form1


    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click


        Dim a As Integer
            Dim b As Integer
            Dim c As Integer
            Dim d As Integer
            Dim f As Integer
            Dim sum As Integer

            If CheckBox1.Checked Then
                a = 1
            End If
            If CheckBox2.Checked Then
                b = 1
            End If
            If CheckBox3.Checked Then
                c = 1
            End If
            If CheckBox4.Checked Then
                d = 1
            End If
            If CheckBox5.Checked Then
                f = 1
            End If
            sum = a + b + c + d + f
            If a <> 0 Or b <> 0 Or c <> 0 Or d <> 0 Or f <> 0 Then
                MsgBox("no.of course selected: " & sum, MsgBoxStyle.Information, "TOTAL COURSE")
            Else
                MsgBox("plese selecet coure", MsgBoxStyle.Critical, "ERROR")
            End If

    End Sub
End Class
