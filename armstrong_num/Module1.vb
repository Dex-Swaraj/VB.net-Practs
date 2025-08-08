Module Module1

    Sub Main()
        'declaration'
        Dim i, n, num, po, all As Integer
        all = 0

        'i : 1 to 500;
        For i = 1 To 500 Step 1
            n = 0
            num = i
            While num > 0

                n = n + 1
                num = num / 10
            End While

            num = i
            While num > 0
                po = num Mod 10


                all = all + Math.Pow(po, n)

                num = num / 10
            End While

            If i = all Then
                Console.WriteLine(all)
            End If
        Next



    End Sub

End Module
