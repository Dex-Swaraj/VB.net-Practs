Imports System.ComponentModel

Module Module1

    Sub Main()
        Dim arr() As Integer = {1, 2, 3, 4, 5, 6, 7, 8, 9, 10}
        Dim i As Integer
        Console.WriteLine("ODD NUMBER FROM 1 TO 10")

        For Each i In arr
            If (i Mod 2 <> 0) Then
                Console.WriteLine(i)
            End If


        Next
        Console.ReadKey()
    End Sub

End Module
