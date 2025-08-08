Imports System.Diagnostics.Eventing.Reader
Imports System.Runtime.Remoting.Services
Imports System.Security.Cryptography.X509Certificates
Imports StOcK_PiCk.pay_class
Imports System.Text.RegularExpressions


Public Class Form2
    Public clicki As Boolean = False

    Private Sub Form2_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        TextBox1.Text = Quant
        TextBox2.Text = Order_type
        TextBox6.Text = stock
    End Sub


    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click

        Dim a As String = TextBox4.Text
        Dim b As String = TextBox5.Text
        Dim c As String = TextBox3.Text
        If TextBox4.Text = "" Or TextBox3.Text = "" Or TextBox5.Text = "" Then
            MsgBox("ENTER SELECTED FIELD ", MsgBoxStyle.Critical, "StOcK_PaY ")
        ElseIf IsNumeric(a) And IsNumeric(b) And IsNumeric(c) Then
            Dim time As Integer
            time = 60
            PictureBox1.Load("C:\Users\SWARAJ PAWAR\source\repos\StOcK_PiCk\pictur\qr.jpg")
            Label8.Text = time
            Timer1.Start()
            Label8.Visible = True
            clicki = True

        Else
            MsgBox("INVALID QUANTITY ! PLEASE ENTER A NUMBER ", MsgBoxStyle.Critical, "StOcK_PiCk")
        End If
    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        Label8.Text = Label8.Text - 1
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click

        If clicki Then


            Timer1.Stop()
            price = TextBox4.Text
            target = TextBox3.Text
            stop_loss = TextBox5.Text
            Dim Result As DialogResult = MessageBox.Show("CONGRAULTIONS GENERATE E-RECIPT", "StOcK_PaY", MessageBoxButtons.OK)
            dt = DateTimePicker1.Value
            Clicki = False
            If Result = DialogResult.OK Then
                Me.Hide()
                Form4.Show()

            End If

        Else
            MsgBox("ENTER SELECTED FIELD ", MsgBoxStyle.Critical, "StOcK_PaY ")
        End If
    End Sub

    Private Sub Panel1_Paint(sender As Object, e As PaintEventArgs) Handles Panel1.Paint

    End Sub
End Class