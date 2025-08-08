Imports System.Diagnostics.Eventing.Reader
Imports System.Net.Security
Imports System.Text.RegularExpressions

Module Module1

    Sub Main()
        Dim reges As New Regex("^[0-9]{10}$")
        Dim mob As New Long

        Console.WriteLine("ENTER YOUR MOBILE NUMBER")
        mob = Console.ReadLine()
        If reges.IsMatch(mob) Then
            Console.WriteLine("valid number")
        Else
            Console.WriteLine("Invalid number ")

        End If



        Dim rege As New Regex("^[A-Za-z0-9._%+-]{10}+@[A-Za-z0-9.-]{5}+\.[A-Za-z]{}$")
        Console.WriteLine("ENTER YOUR EMAIL")
        Dim str As String
        str = Console.ReadLine()
        If reges.IsMatch(str) Then
            Console.WriteLine("valid mail")
        Else
            Console.WriteLine("Invalid mail ")

        End If
        Console.ReadKey()



    End Sub

End Module
