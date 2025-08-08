Public Class Form1
    Private Sub Timer1_Tick(sender As Object, e As EventArgs)
        If Label1.Visible Then
            Label1.Visible = False
            Label2.Visible = True
            Label3.Visible = False
        End If
        If Label2.Visible Then
            Label1.Visible = False
            Label2.Visible = False
            Label3.Visible = True
        End If
        If Label3.Visible Then
            Label1.Visible = True
            Label2.Visible = False
            Label3.Visible = False
        End If
    End Sub
End Class
