Imports System.IO
Imports System.Net
Imports System.Drawing
Imports System.Windows.Forms.DataVisualization.Charting
Imports StOcK_PiCk.pay_class
Imports System.Net.WebRequestMethods
Imports System.Windows.Forms.VisualStyles.VisualStyleElement

Public Class Form1

    Dim fib = 0
    Dim action As Integer
    Dim log As Integer

    Private Sub LOGINOUTToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles LOGOUTToolStripMenuItem.Click
        grim = 1
        Me.Hide()
        login.Show()

    End Sub
    Private Sub USERNSMEToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles USERNSMEToolStripMenuItem.Click
        If username = "" Then
            MsgBox("PLEASE LOGIN  ")

        Else
            MsgBox("USERNAME: " & username)
        End If
    End Sub

    Private Sub PASSWORDToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles PASSWORDToolStripMenuItem.Click
        If password = "" Then
            MsgBox("PLEASE LOGIN  ")
        Else
            MsgBox("PASSWORD: " & password)
        End If
    End Sub
    Private Sub CREDITToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles CREDITToolStripMenuItem.Click
        If username = "" Or password = "" Then
            MsgBox("PLEASE LOGIN  ")
        Else
            MsgBox("CREDIT" & credit)
        End If
    End Sub
    Private Sub ToolStripMenuItem2_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem2.Click
        Process.Start("http://www.stockpick.com/results?&query=Investment%20Advice&afdToken=ChMItc2thuLO_gIVKmtsBh1S6A3fEmYBJ3TYYazQNLaoVsyTb8Rj9ZV6IZ6R7j5VoqGFum1JzFrNBBxgG3oQewzZrOd5GD0FENMfwgf_4RqjQFXZo7TL9GxUypZhFA3XiMXY6ATojAqoHUM0mDJMYJGpQhuOUSx4KyMz6gw&nm=190&is=398x480&nx=122&ny=37&clkt=118")
    End Sub

    Private Sub LEARToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles LEARToolStripMenuItem.Click
        Process.Start("http://www.stockpick.com/results?&query=Stocks%20and%20Bonds&afdToken=ChMItc2thuLO_gIVKmtsBh1S6A3fEmYBJ3TYYVCKuHPZ9QnVg-6esHefZg8pAy_YmDqVznEhiro_wv7ePlSCTxgiY1U0jQFNXuhaCIzA1wL0ZRX5KavEYcJjFnTUoWUHuddoc1kCWysUgEDxsM9QhAqbjoQdQpt9LZDV3AM&nm=254&is=398x480&nx=148&ny=5&clkt=103")
    End Sub

    Private Sub OURBROKERSToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles OURBROKERSToolStripMenuItem.Click
        Process.Start("http://www.stockpick.com/results?&query=Stock%20Brokers&afdToken=ChMItc2thuLO_gIVKmtsBh1S6A3fEmcBJ3TYYRIdNbVISRE1DH4i1vhPXqz_la6ejCva-pHdJLxipW_fQ0dNEQrsIOVYbgRIA-n5RCKysgrOCIMySWV_C7QKwRUqMcN_p_WY-OAtdZuJvZxDwobSon9uO3JbjgngfNYOMNOD&nm=246&nx=104&ny=21&is=398x480&clkt=103")
    End Sub
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click






        Static clicked As Boolean = False
                If log <> 1 Then
                    login.Show()
                    Me.Hide()
                    log = 1
                End If

                'when buttons clikced at even times'
                If clicked Then
                    MsgBox("ERROR 456:Data is Already Loaded", MsgBoxStyle.Critical, "StOcK_PiCk ")

        Else
            'when button is clicked at odd times '

            'chandlestick chart and company logo photo "
            PictureBox2.Load("C:\Users\SWARAJ PAWAR\source\repos\StOcK_PiCk\pictur\hdfc.png")
                    PictureBox1.Load("C:\Users\SWARAJ PAWAR\source\repos\StOcK_PiCk\pictur\hdfc logo.png")

                    ' chart details of month september '
                    Me.Chart1.Series("VOLUME").Points.AddXY("SEPT", 400)
                    Me.Chart1.Series("PRICE").Points.AddXY("SEPT", 1450)

                    ' chart details of month octomber '
                    Me.Chart1.Series("VOLUME").Points.AddXY("OCT", 420)
                    Me.Chart1.Series("PRICE").Points.AddXY("OCT", 1400)

                    ' chart details of month november '
                    Me.Chart1.Series("VOLUME").Points.AddXY("NOV", 480)
                    Me.Chart1.Series("PRICE").Points.AddXY("NOV", 1500)

                    ' chart details of month december  '
                    Me.Chart1.Series("VOLUME").Points.AddXY("DEC", 300)
                    Me.Chart1.Series("PRICE").Points.AddXY("DEC", 1600)

                    ' chart details of month januarary  '
                    Me.Chart1.Series("VOLUME").Points.AddXY("JAN", 300)
                    Me.Chart1.Series("PRICE").Points.AddXY("JAN", 1650)

                    ' chart details of month febrarury  '
                    Me.Chart1.Series("VOLUME").Points.AddXY("FEB", 300)
                    Me.Chart1.Series("PRICE").Points.AddXY("FEB", 1700)

                    ' chart details of month march '
                    Me.Chart1.Series("VOLUME").Points.AddXY("MAR", 430)
                    Me.Chart1.Series("PRICE").Points.AddXY("MAR", 1600)
                    action = 1
                    clicked = True
            'Dim title As New Title : title.Font = New Font("Arial Rounded MT", 20, FontStyle.Bold) : title.Text = "Price/Vol Ratio" : Chart1.Titles.Add(title)

        End If

    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        login.Hide()
        If Not (RadioButton1.Checked) And Not (RadioButton2.Checked) Then
            MsgBox("PLEASE SELECT ORDER TYPE ", MsgBoxStyle.Critical, "StOcK_PiCk")
        ElseIf RadioButton1.Checked And Not (RadioButton2.Checked) Then


            Do Until fib <> 0
                Quant = Microsoft.VisualBasic.InputBox("ENTER  QUANTITY TO BUY", "StOcK_PiCk", "ENTER HERE", 500, 100)
                fib = 1
                If Not IsNumeric(Quant) Then
                    MsgBox("INVALID QUANTITY ! PLEASE ENTER A NUMBER ", MsgBoxStyle.Critical, "StOcK_PiCk")
                    fib = 2
                End If
            Loop
            If fib <> 2 Then
                Order_type = "BUY"
                stock = "HDFC B"
                Me.Hide()
                Form2.Show()
            End If
        ElseIf Not (RadioButton1.Checked) And RadioButton2.Checked Then
            fib = 0
            Do Until fib <> 0
                Quant = Microsoft.VisualBasic.InputBox("ENTER  QUANTITY TO SALE", "StOcK_PiCk", "ENTER HERE", 500, 100)
                fib = 1
                If Not IsNumeric(Quant) Then
                    MsgBox("INVALID QUANTITY ! PLEASE ENTER A NUMBER ", MsgBoxStyle.Critical, "StOcK_PiCk")
                    fib = 2
                End If
            Loop
            If fib <> 2 Then
                Order_type = "SALE"
                stock = "HDFC B"
                Me.Hide()
                Form2.Show()
            End If
        End If


    End Sub



    Private Sub LinkLabel1_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles LinkLabel1.LinkClicked
        Process.Start("https://www.hdfcbank.com/personal/about-us/overview/who-we-are")

    End Sub

    Private Sub RadioButton1_CheckedChanged(sender As Object, e As EventArgs) Handles RadioButton1.CheckedChanged
        If action <> 1 And action4 <> 1 And action3 <> 1 And action2 <> 1 And action6 <> 1 And action5 <> 1 Then
            MsgBox("ERROR 457:DATA IS NOT AVAILABLE", MsgBoxStyle.OkOnly, "StOcK_PiCk ")
        End If
    End Sub

    Private Sub RadioButton2_CheckedChanged(sender As Object, e As EventArgs) Handles RadioButton2.CheckedChanged
        If action <> 1 And action4 <> 1 And action3 <> 1 And action2 <> 1 And action6 <> 1 And action5 <> 1 Then
            MsgBox("ERROR 457:DATA IS NOT AVAILABLE", MsgBoxStyle.OkOnly, "StOcK_PiCk ")
        End If
    End Sub






    'AXIS BANK'
    Dim action2 As Integer
    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Static clicked1 As Boolean = False
        If log <> 1 Then
            login.Show()
            Me.Hide()
            log = 1
        End If
        'when buttons clikced at even time'
        If clicked1 Then

            MsgBox("ERROR 456:Data is Already Loaded", MsgBoxStyle.Critical, "StOcK_PiCk ")

        Else
            'when button is clicked at odd time'

            'chandlestick chart and company logo photo "
            PictureBox3.Load("C:\Users\SWARAJ PAWAR\source\repos\StOcK_PiCk\pictur\axis.png")
            PictureBox12.Load("C:\Users\SWARAJ PAWAR\source\repos\StOcK_PiCk\pictur\axis logo.png")

            ' chart details of month september '
            Me.Chart2.Series("VOLUME").Points.AddXY("SEPT", 500)
            Me.Chart2.Series("PRICE").Points.AddXY("SEPT", 1550)

            ' chart details of month octomber '
            Me.Chart2.Series("VOLUME").Points.AddXY("OCT", 450)
            Me.Chart2.Series("PRICE").Points.AddXY("OCT", 1450)

            ' chart details of month november '
            Me.Chart2.Series("VOLUME").Points.AddXY("NOV", 550)
            Me.Chart2.Series("PRICE").Points.AddXY("NOV", 1550)

            ' chart details of month december  '
            Me.Chart2.Series("VOLUME").Points.AddXY("DEC", 340)
            Me.Chart2.Series("PRICE").Points.AddXY("DEC", 1600)

            ' chart details of month januarary  '
            Me.Chart2.Series("VOLUME").Points.AddXY("JAN", 380)
            Me.Chart2.Series("PRICE").Points.AddXY("JAN", 1600)

            ' chart details of month febrarury  '
            Me.Chart2.Series("VOLUME").Points.AddXY("FEB", 420)
            Me.Chart2.Series("PRICE").Points.AddXY("FEB", 1650)

            ' chart details of month march '
            Me.Chart2.Series("VOLUME").Points.AddXY("MAR", 460)
            Me.Chart2.Series("PRICE").Points.AddXY("MAR", 1650)
            action2 = 1
            clicked1 = True
            'Dim title As New Title : title.Font = New Font("Arial Rounded MT", 20, FontStyle.Bold) : title.Text = "Price/Vol Ratio" : Chart1.Titles.Add(title)
        End If
    End Sub

    Private Sub Button20_Click(sender As Object, e As EventArgs) Handles Button20.Click
        If Not (RadioButton3.Checked) And Not (RadioButton18.Checked) Then
            MsgBox("PLEASE SELECT ORDER TYPE ", MsgBoxStyle.Critical, "StOcK_PiCk")
        ElseIf RadioButton3.Checked And Not (RadioButton18.Checked) Then
            fib = 0
            Do Until fib <> 0
                Quant = Microsoft.VisualBasic.InputBox("ENTER  QUANTITY TO BUY", "StOcK_PiCk", "ENTER HERE", 500, 100)
                fib = 1
                If Not IsNumeric(Quant) Then
                    MsgBox("INVALID QUANTITY ! PLEASE ENTER A NUMBER ", MsgBoxStyle.Critical, "StOcK_PiCk")
                    fib = 2
                End If
            Loop
            If fib <> 2 Then
                Order_type = "BUY"
                stock = "AXIS B"
                Me.Hide()
                Form2.Show()
            End If
        ElseIf Not (RadioButton3.Checked) And RadioButton18.Checked Then
            fib = 0
            Do Until fib <> 0
                Quant = Microsoft.VisualBasic.InputBox("ENTER  QUANTITY TO SALE", "StOcK_PiCk", "ENTER HERE", 500, 100)
                fib = 1
                If Not IsNumeric(Quant) Then
                    MsgBox("INVALID QUANTITY ! PLEASE ENTER A NUMBER ", MsgBoxStyle.Critical, "StOcK_PiCk")
                    fib = 2
                End If
            Loop
            If fib <> 2 Then
                Order_type = "SALE"
                stock = "AXIS B"
                Me.Hide()
                Form2.Show()
            End If
        End If

    End Sub

    Private Sub LinkLabel2_LinkClicked_1(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles LinkLabel2.LinkClicked
        Process.Start("https://www.axisbank.com/about-us")
    End Sub

    Private Sub RadioButton3_CheckedChanged(sender As Object, e As EventArgs) Handles RadioButton1.CheckedChanged
        If action2 <> 1 And action <> 1 And action4 <> 1 And action3 <> 1 And action6 <> 1 And action5 <> 1 Then
            MsgBox("ERROR 467:DATA IS NOT AVAILABLE", MsgBoxStyle.OkOnly, "StOcK_PiCk ")
        End If
    End Sub

    Private Sub RadioButton18_CheckedChanged(sender As Object, e As EventArgs) Handles RadioButton2.CheckedChanged
        If action2 <> 1 And action <> 1 And action4 <> 1 And action3 <> 1 And action6 <> 1 And action5 <> 1 Then
            MsgBox("ERROR 467:DATA IS NOT AVAILABLE", MsgBoxStyle.OkOnly, "StOcK_PiCk ")
        End If
    End Sub










    'SBI BANK' 
    Dim action3 As Integer
    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Static clicked2 As Boolean = False
        If log <> 1 Then
            login.Show()
            Me.Hide()
            log = 1
        End If
        'when buttons clikced at even time'
        If clicked2 Then

            MsgBox("ERROR 456:Data is Already Loaded", MsgBoxStyle.Critical, "StOcK_PiCk ")

        Else
            'when button is clicked at odd time'

            'chandlestick chart and company logo photo "
            PictureBox13.Load("C:\Users\SWARAJ PAWAR\source\repos\StOcK_PiCk\pictur\sbi.png")
            PictureBox4.Load("C:\Users\SWARAJ PAWAR\source\repos\StOcK_PiCk\pictur\sbi logo.png")

            ' chart details of month september '
            Me.Chart3.Series("VOLUME").Points.AddXY("SEPT", 700)
            Me.Chart3.Series("PRICE").Points.AddXY("SEPT", 500)

            ' chart details of month octomber '
            Me.Chart3.Series("VOLUME").Points.AddXY("OCT", 500)
            Me.Chart3.Series("PRICE").Points.AddXY("OCT", 550)

            ' chart details of month november '
            Me.Chart3.Series("VOLUME").Points.AddXY("NOV", 900)
            Me.Chart3.Series("PRICE").Points.AddXY("NOV", 650)

            ' chart details of month december  '
            Me.Chart3.Series("VOLUME").Points.AddXY("DEC", 650)
            Me.Chart3.Series("PRICE").Points.AddXY("DEC", 600)

            ' chart details of month januarary  '
            Me.Chart3.Series("VOLUME").Points.AddXY("JAN", 550)
            Me.Chart3.Series("PRICE").Points.AddXY("JAN", 570)

            ' chart details of month febrarury  '
            Me.Chart3.Series("VOLUME").Points.AddXY("FEB", 700)
            Me.Chart3.Series("PRICE").Points.AddXY("FEB", 480)

            ' chart details of month march '
            Me.Chart3.Series("VOLUME").Points.AddXY("MAR", 630)
            Me.Chart3.Series("PRICE").Points.AddXY("MAR", 575)
            action3 = 1
            clicked2 = True
            'Dim title As New Title : title.Font = New Font("Arial Rounded MT", 20, FontStyle.Bold) : title.Text = "Price/Vol Ratio" : Chart1.Titles.Add(title)
        End If

    End Sub

    Private Sub Button19_Click(sender As Object, e As EventArgs) Handles Button19.Click
        If Not (RadioButton19.Checked) And Not (RadioButton20.Checked) Then
            MsgBox("PLEASE SELECT ORDER TYPE ", MsgBoxStyle.Critical, "StOcK_PiCk")
        ElseIf RadioButton19.Checked And Not (RadioButton20.Checked) Then
            fib = 0
            Do Until fib <> 0
                Quant = Microsoft.VisualBasic.InputBox("ENTER  QUANTITY TO BUY", "StOcK_PiCk", "ENTER HERE", 500, 100)
                fib = 1
                If Not IsNumeric(Quant) Then
                    MsgBox("INVALID QUANTITY ! PLEASE ENTER A NUMBER ", MsgBoxStyle.Critical, "StOcK_PiCk")
                    fib = 2
                End If
            Loop

            If fib <> 2 Then
                Order_type = "BUY"
                stock = "SBI B"
                Me.Hide()
                Form2.Show()
            End If
        ElseIf Not (RadioButton19.Checked) And RadioButton20.Checked Then
            fib = 0
            Do Until fib <> 0
                Quant = Microsoft.VisualBasic.InputBox("ENTER  QUANTITY TO SALE", "StOcK_PiCk", "ENTER HERE", 500, 100)
                fib = 1
                If Not IsNumeric(Quant) Then
                    MsgBox("INVALID QUANTITY ! PLEASE ENTER A NUMBER ", MsgBoxStyle.Critical, "StOcK_PiCk")
                    fib = 2
                End If
            Loop
            If fib <> 2 Then
                Order_type = "SALE"
                stock = "SBI B"
                Me.Hide()
                Form2.Show()
            End If
        End If
    End Sub
    Private Sub RadioButton19_CheckedChanged(sender As Object, e As EventArgs) Handles RadioButton19.CheckedChanged
        If action2 <> 1 And action <> 1 And action3 <> 1 And action4 <> 1 And action6 <> 1 And action5 <> 1 Then
            MsgBox("ERROR 467:DATA IS NOT AVAILABLE", MsgBoxStyle.OkOnly, "StOcK_PiCk ")
        End If
    End Sub
    Private Sub RadioButton20_CheckedChanged(sender As Object, e As EventArgs) Handles RadioButton20.CheckedChanged
        If action2 <> 1 And action <> 1 And action3 <> 1 And action4 <> 1 And action6 <> 1 And action5 <> 1 Then
            MsgBox("ERROR 467:DATA IS NOT AVAILABLE", MsgBoxStyle.OkOnly, "StOcK_PiCk ")
        End If
    End Sub
    Private Sub LinkLabel3_LinkClicked_1(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles LinkLabel3.LinkClicked
        Process.Start("https://sbi.co.in/web/about-us/about-us")
    End Sub




    'ICICI BANK 
    Dim action4 As Integer
    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        Static clicked2 As Boolean = False
        If log <> 1 Then
            login.Show()
            Me.Hide()
            log = 1
        End If
        If clicked2 Then

            MsgBox("ERROR 456:Data is Already Loaded", MsgBoxStyle.Critical, "StOcK_PiCk ")

        Else
            'when button is clicked at odd time'

            'chandlestick chart and company logo photo "
            PictureBox5.Load("C:\Users\SWARAJ PAWAR\source\repos\StOcK_PiCk\pictur\icici.png")
            PictureBox14.Load("C:\Users\SWARAJ PAWAR\source\repos\StOcK_PiCk\pictur\icic logo.png")

            ' chart details of month september '
            Me.Chart4.Series("VOLUME").Points.AddXY("SEPT", 500)
            Me.Chart4.Series("PRICE").Points.AddXY("SEPT", 860)

            ' chart details of month octomber '
            Me.Chart4.Series("VOLUME").Points.AddXY("OCT", 700)
            Me.Chart4.Series("PRICE").Points.AddXY("OCT", 890)

            ' chart details of month november '
            Me.Chart4.Series("VOLUME").Points.AddXY("NOV", 780)
            Me.Chart4.Series("PRICE").Points.AddXY("NOV", 920)

            ' chart details of month december  '
            Me.Chart4.Series("VOLUME").Points.AddXY("DEC", 720)
            Me.Chart4.Series("PRICE").Points.AddXY("DEC", 930)

            ' chart details of month januarary  '
            Me.Chart4.Series("VOLUME").Points.AddXY("JAN", 850)
            Me.Chart4.Series("PRICE").Points.AddXY("JAN", 840)

            ' chart details of month febrarury  '
            Me.Chart4.Series("VOLUME").Points.AddXY("FEB", 800)
            Me.Chart4.Series("PRICE").Points.AddXY("FEB", 770)

            ' chart details of month march '
            Me.Chart4.Series("VOLUME").Points.AddXY("MAR", 770)
            Me.Chart4.Series("PRICE").Points.AddXY("MAR", 835)
            action4 = 1
            clicked2 = True
            'Dim title As New Title : title.Font = New Font("Arial Rounded MT", 20, FontStyle.Bold) : title.Text = "Price/Vol Ratio" : Chart1.Titles.Add(title)
        End If
    End Sub
    Private Sub Button18_Click(sender As Object, e As EventArgs) Handles Button18.Click

        If Not (RadioButton10.Checked) And Not (RadioButton17.Checked) Then
            MsgBox("PLEASE SELECT ORDER TYPE ", MsgBoxStyle.Critical, "StOcK_PiCk")
        ElseIf RadioButton10.Checked And Not (RadioButton17.Checked) Then
            fib = 0
            Do Until fib <> 0
                Quant = Microsoft.VisualBasic.InputBox("ENTER  QUANTITY TO BUY", "StOcK_PiCk", "ENTER HERE", 500, 100)
                fib = 1
                If Not IsNumeric(Quant) Then
                    MsgBox("INVALID QUANTITY ! PLEASE ENTER A NUMBER ", MsgBoxStyle.Critical, "StOcK_PiCk")
                    fib = 2
                End If
            Loop
            If fib <> 2 Then
                Order_type = "BUY"
                stock = "ICICI B"
                Me.Hide()
                Form2.Show()
            End If
        ElseIf Not (RadioButton10.Checked) And RadioButton17.Checked Then
            fib = 0
            Do Until fib <> 0
                Quant = Microsoft.VisualBasic.InputBox("ENTER  QUANTITY TO SALE", "StOcK_PiCk", "ENTER HERE", 500, 100)
                fib = 1
                If Not IsNumeric(Quant) Then
                    MsgBox("INVALID QUANTITY ! PLEASE ENTER A NUMBER ", MsgBoxStyle.Critical, "StOcK_PiCk")
                    fib = 2
                End If
            Loop
            If fib <> 2 Then
                Order_type = "SALE"
                stock = "ICICI B"
                Me.Hide()
                Form2.Show()
            End If
        End If

    End Sub
    Private Sub RadioButton10_CheckedChanged(sender As Object, e As EventArgs) Handles RadioButton10.CheckedChanged
        If action2 <> 1 And action <> 1 And action3 <> 1 And action4 <> 1 And action6 <> 1 And action5 <> 1 Then
            MsgBox("ERROR 467:DATA IS NOT AVAILABLE", MsgBoxStyle.OkOnly, "StOcK_PiCk ")
        End If
    End Sub
    Private Sub RadioButton17_CheckedChanged(sender As Object, e As EventArgs) Handles RadioButton17.CheckedChanged
        If action2 <> 1 And action <> 1 And action3 <> 1 And action4 <> 1 And action6 <> 1 And action5 <> 1 Then
            MsgBox("ERROR 467:DATA IS NOT AVAILABLE", MsgBoxStyle.OkOnly, "StOcK_PiCk ")
        End If
    End Sub
    Private Sub LinkLabel4_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles LinkLabel4.LinkClicked
        Process.Start("https://www.icicibank.com/about-us")
    End Sub










    'CANARA BANK'
    Dim action5 As Integer
    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        Static clicked3 As Boolean = False
        If log <> 1 Then
            login.Show()
            Me.Hide()
            log = 1
        End If
        If clicked3 Then

            MsgBox("ERROR 456:Data is Already Loaded", MsgBoxStyle.Critical, "StOcK_PiCk ")

        Else
            'when button is clicked at odd time'

            'chandlestick chart and company logo photo "
            PictureBox6.Load("C:\Users\SWARAJ PAWAR\source\repos\StOcK_PiCk\pictur\canara.png")
            PictureBox15.Load("C:\Users\SWARAJ PAWAR\source\repos\StOcK_PiCk\pictur\canara logo.png")

            ' chart details of month september '
            Me.Chart5.Series("VOLUME").Points.AddXY("SEPT", 400)
            Me.Chart5.Series("PRICE").Points.AddXY("SEPT", 240)

            ' chart details of month octomber '
            Me.Chart5.Series("VOLUME").Points.AddXY("OCT", 500)
            Me.Chart5.Series("PRICE").Points.AddXY("OCT", 210)

            ' chart details of month november '
            Me.Chart5.Series("VOLUME").Points.AddXY("NOV", 600)
            Me.Chart5.Series("PRICE").Points.AddXY("NOV", 300)

            ' chart details of month december  '
            Me.Chart5.Series("VOLUME").Points.AddXY("DEC", 640)
            Me.Chart5.Series("PRICE").Points.AddXY("DEC", 320)

            ' chart details of month januarary  '
            Me.Chart5.Series("VOLUME").Points.AddXY("JAN", 600)
            Me.Chart5.Series("PRICE").Points.AddXY("JAN", 330)

            ' chart details of month febrarury  '
            Me.Chart5.Series("VOLUME").Points.AddXY("FEB", 660)
            Me.Chart5.Series("PRICE").Points.AddXY("FEB", 260)

            ' chart details of month march '
            Me.Chart5.Series("VOLUME").Points.AddXY("MAR", 450)
            Me.Chart5.Series("PRICE").Points.AddXY("MAR", 280)
            action5 = 1
            clicked3 = True
            'Dim title As New Title : title.Font = New Font("Arial Rounded MT", 20, FontStyle.Bold) : title.Text = "Price/Vol Ratio" : Chart1.Titles.Add(title)
        End If
    End Sub
    Private Sub Button16_Click(sender As Object, e As EventArgs) Handles Button16.Click
        If Not (RadioButton9.Checked) And Not (RadioButton15.Checked) Then
            MsgBox("PLEASE SELECT ORDER TYPE ", MsgBoxStyle.Critical, "StOcK_PiCk")
        ElseIf RadioButton9.Checked And Not (RadioButton15.Checked) Then
            fib = 0
            Do Until fib <> 0
                Quant = Microsoft.VisualBasic.InputBox("ENTER  QUANTITY TO BUY", "StOcK_PiCk", "ENTER HERE", 500, 100)
                fib = 1
                If Not IsNumeric(Quant) Then
                    MsgBox("INVALID QUANTITY ! PLEASE ENTER A NUMBER ", MsgBoxStyle.Critical, "StOcK_PiCk")
                    fib = 2
                End If
            Loop
            If fib <> 2 Then
                Order_type = "BUY"
                stock = "CANARA B"
                Me.Hide()
                Form2.Show()
            End If
        ElseIf Not (RadioButton9.Checked) And RadioButton15.Checked Then
            fib = 0
            Do Until fib <> 0
                Quant = Microsoft.VisualBasic.InputBox("ENTER  QUANTITY TO SALE", "StOcK_PiCk", "ENTER HERE", 500, 100)
                fib = 1
                If Not IsNumeric(Quant) Then
                    MsgBox("INVALID QUANTITY ! PLEASE ENTER A NUMBER ", MsgBoxStyle.Critical, "StOcK_PiCk")
                    fib = 2
                End If
            Loop
            If fib <> 2 Then
                Order_type = "SALE"
                stock = "CANARA B"
                Me.Hide()
                Form2.Show()
            End If
        End If
    End Sub
    Private Sub RadioButton9_CheckedChanged(sender As Object, e As EventArgs) Handles RadioButton9.CheckedChanged
        If action2 <> 1 And action <> 1 And action3 <> 1 And action4 <> 1 And action6 <> 1 And action5 <> 1 Then
            MsgBox("ERROR 467:DATA IS NOT AVAILABLE", MsgBoxStyle.OkOnly, "StOcK_PiCk ")
        End If
    End Sub
    Private Sub RadioButton15_CheckedChanged(sender As Object, e As EventArgs) Handles RadioButton15.CheckedChanged
        If action2 <> 1 And action <> 1 And action3 <> 1 And action4 <> 1 And action6 <> 1 And action5 <> 1 Then
            MsgBox("ERROR 467:DATA IS NOT AVAILABLE", MsgBoxStyle.OkOnly, "StOcK_PiCk ")
        End If
    End Sub
    Private Sub LinkLabel5_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles LinkLabel5.LinkClicked
        Process.Start("https://canarabank.com/About-Us.aspx#:~:text=Widely%20known%20for%20customer%20centricity,hundred%20years%20of%20its%20existence")

    End Sub


    'PNB BANK'
    Dim action6 As Integer
    Private Sub Button7_Click(sender As Object, e As EventArgs) Handles Button7.Click
        Static clicked4 As Boolean = False
        If log <> 1 Then
            login.Show()
            Me.Hide()
            log = 1
        End If

        If clicked4 Then

            MsgBox("ERROR 456:Data is Already Loaded", MsgBoxStyle.Critical, "StOcK_PiCk ")

        Else
            'when button is clicked at odd time'

            'chandlestick chart and company logo photo "
            PictureBox7.Load("C:\Users\SWARAJ PAWAR\source\repos\StOcK_PiCk\pictur\pnb.png")
            PictureBox16.Load("C:\Users\SWARAJ PAWAR\source\repos\StOcK_PiCk\pictur\pnb logo.png")

            ' chart details of month september '
            Me.Chart6.Series("VOLUME").Points.AddXY("SEPT", 380)
            Me.Chart6.Series("PRICE").Points.AddXY("SEPT", 36)

            ' chart details of month octomber '
            Me.Chart6.Series("VOLUME").Points.AddXY("OCT", 450)
            Me.Chart6.Series("PRICE").Points.AddXY("OCT", 35)

            ' chart details of month november '
            Me.Chart6.Series("VOLUME").Points.AddXY("NOV", 480)
            Me.Chart6.Series("PRICE").Points.AddXY("NOV", 44)

            ' chart details of month december  '
            Me.Chart6.Series("VOLUME").Points.AddXY("DEC", 570)
            Me.Chart6.Series("PRICE").Points.AddXY("DEC", 48)

            ' chart details of month januarary  '
            Me.Chart6.Series("VOLUME").Points.AddXY("JAN", 600)
            Me.Chart6.Series("PRICE").Points.AddXY("JAN", 56)

            ' chart details of month febrarury  '
            Me.Chart6.Series("VOLUME").Points.AddXY("FEB", 550)
            Me.Chart6.Series("PRICE").Points.AddXY("FEB", 52)

            ' chart details of month march '
            Me.Chart6.Series("VOLUME").Points.AddXY("MAR", 500)
            Me.Chart6.Series("PRICE").Points.AddXY("MAR", 48)
            action6 = 1
            clicked4 = True
            'Dim title As New Title : title.Font = New Font("Arial Rounded MT", 20, FontStyle.Bold) : title.Text = "Price/Vol Ratio" : Chart1.Titles.Add(title)
        End If
    End Sub

    Private Sub Button17_Click(sender As Object, e As EventArgs) Handles Button17.Click
        If Not (RadioButton8.Checked) And Not (RadioButton16.Checked) Then
            MsgBox("PLEASE SELECT ORDER TYPE ", MsgBoxStyle.Critical, "StOcK_PiCk")
        ElseIf RadioButton8.Checked And Not (RadioButton16.Checked) Then
            fib = 0
            Do Until fib <> 0
                Quant = Microsoft.VisualBasic.InputBox("ENTER  QUANTITY TO BUY", "StOcK_PiCk", "ENTER HERE", 500, 100)
                fib = 1
                If Not IsNumeric(Quant) Then
                    MsgBox("INVALID QUANTITY ! PLEASE ENTER A NUMBER ", MsgBoxStyle.Critical, "StOcK_PiCk")
                    fib = 2
                End If
            Loop
            If fib <> 2 Then
                Order_type = "BUY"
                stock = "PNB B"
                Me.Hide()
                Form2.Show()
            End If
        ElseIf Not (RadioButton8.Checked) And RadioButton16.Checked Then
            fib = 0
            Do Until fib <> 0
                Quant = Microsoft.VisualBasic.InputBox("ENTER  QUANTITY TO SALE", "StOcK_PiCk", "ENTER HERE", 500, 100)
                fib = 1
                If Not IsNumeric(Quant) Then
                    MsgBox("INVALID QUANTITY ! PLEASE ENTER A NUMBER ", MsgBoxStyle.Critical, "StOcK_PiCk")
                    fib = 2
                End If
            Loop
            If fib <> 2 Then
                Order_type = "SALE"
                stock = "PNB B"
                Me.Hide()
                Form2.Show()
            End If
        End If
    End Sub

    Private Sub RadioButton8_CheckedChanged(sender As Object, e As EventArgs) Handles RadioButton8.CheckedChanged
        If action2 <> 1 And action <> 1 And action3 <> 1 And action4 <> 1 And action5 <> 1 And action6 <> 1 Then
            MsgBox("ERROR 467:DATA IS NOT AVAILABLE", MsgBoxStyle.OkOnly, "StOcK_PiCk ")
        End If
    End Sub


    Private Sub RadioButton16_CheckedChanged(sender As Object, e As EventArgs) Handles RadioButton16.CheckedChanged
        If action2 <> 1 And action <> 1 And action3 <> 1 And action4 <> 1 And action5 <> 1 And action6 <> 1 Then
            MsgBox("ERROR 467:DATA IS NOT AVAILABLE", MsgBoxStyle.OkOnly, "StOcK_PiCk ")
        End If
    End Sub

    Private Sub LinkLabel6_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles LinkLabel6.LinkClicked
        Process.Start("https://www.pnbindia.in/profile.html#:~:text=Punjab%20National%20Bank%20(PNB)%2C,by%20Indians%20with%20Indian%20Capital.")
    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles Me.Load
        credit = 100000
    End Sub
End Class