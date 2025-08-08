Public Class Form1
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim pt As Integer
        Dim modi As Integer
        Dim pt2 As Integer


        pt = Microsoft.VisualBasic.InputBox("ENTER NUMBER 1", "MESSAGE ENTRY BOX", "ENTER HERE", 200, 500)


        pt2 = Microsoft.VisualBasic.InputBox("ENTER NUMBER 2", "MESSAGE ENTRY BOX", "ENTER HERE", 200, 500)
        modi = pt Mod pt2

        MsgBox(modi, MsgBoxStyle.Information, "MODULUS VALUE")
    End Sub


End Class
