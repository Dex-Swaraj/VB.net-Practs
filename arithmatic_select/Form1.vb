Imports System.Reflection.Emit
Imports System.Windows.Forms.VisualStyles.VisualStyleElement

Public Class Form1


    Private Sub TextBox1_TextChanged(sender As Object, e As EventArgs) Handles TextBox1.TextChanged

    End Sub

    Private Sub Button1_Click_1(sender As Object, e As EventArgs) Handles Button1.Click
        Dim flag, flag1, flag3 As Integer
        flag = 0
        flag1 = 0
        flag3 = 0
        If TextBox1.Text = "" Or TextBox2.Text = "" Or TextBox3.Text = "" Then
            MsgBox("EMPTY PARAMETERS CAN'T BE PASSED !!", MsgBoxStyle.OkOnly, "ERROR 128")

        Else
            If IsNumeric(TextBox1.Text) Then
                flag = 1
            End If
            If IsNumeric(TextBox2.Text) Then
                flag1 = 1
            End If
            If IsNumeric(TextBox3.Text) Then
                flag3 = 1
            End If


            If flag1 = 0 Or flag3 = 0 Then
                MsgBox("INVALID PARAMTER FOR ARITHMATIC OPERATION ", MsgBoxStyle.Critical, "ERROR 567")
            ElseIf flag = 0 Then
                MsgBox("INVALID PARAMTER FOR CHOICE", MsgBoxStyle.Critical, "ERROR 567")
            Else
                Dim cha As Integer
                cha = TextBox1.Text

                Select Case (cha)
                    Case 1
                        Label1.Text = Int(TextBox2.Text) + Int(TextBox3.Text)
                    Case 2
                        Label1.Text = Int(TextBox2.Text) - Int(TextBox3.Text)
                    Case 3
                        Label1.Text = Int(TextBox2.Text) * Int(TextBox3.Text)
                    Case 4
                        Label1.Text = Int(TextBox2.Text) / Int(TextBox3.Text)

                    Case Else
                        MsgBox("ENTER A VALID CHOICE !!", MsgBoxStyle.OkOnly, "ERROR 127")
                End Select
            End If
        End If
    End Sub
End Class
