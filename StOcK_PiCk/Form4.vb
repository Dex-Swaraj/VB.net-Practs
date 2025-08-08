Imports StOcK_PiCk.pay_class

Public Class Form4




    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click

        'Label27.Text = username
        Label13.Text = username
        Label16.Text = stock
        Label17.Text = Quant
        Label19.Text = Order_type
        Label20.Text = price
        Label23.Text = target
        Label24.Text = stop_loss
        Label25.Text = price * Quant & " rupee"
        Label26.Text = dt
    End Sub

    Private Sub Form4_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
End Class