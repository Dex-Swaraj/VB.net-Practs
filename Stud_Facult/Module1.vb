Imports System.Runtime.InteropServices

Public Class faculty
    Dim id As Integer
    Dim name As String
    Sub faculty_1_accept()

        Console.WriteLine("ENTER FACULTY ID :")
        id = Console.ReadLine()
        Console.WriteLine("ENTER NAME :")
        name = Console.ReadLine()
    End Sub

    Sub faculty_1_display()
        Console.WriteLine(" FACULTY ID :" & id)
        Console.WriteLine("ENTER NAME :" & name)
    End Sub
End Class
Public Class student : Inherits faculty
    Dim a As Integer
    Dim Class1 As String
    Sub stud_1_accept()

        Console.WriteLine("ENTER STUD ID :")
        a = Console.ReadLine()
        Console.WriteLine("ENTER CLASS :")
        Class1 = Console.ReadLine()
    End Sub
        Sub stud_1_display()
            Console.WriteLine("STUD ID :" & a)
        Console.WriteLine("CLASS :" & Class1)
    End Sub

    End Class



    Module Module1

    Sub Main()
        Dim s1 As New student()
        Console.WriteLine(" ENTER FACULTY INFORMATION ")
        s1.faculty_1_accept()
        Console.WriteLine("ENTER STUDENT  INFORMATION ")
        s1.stud_1_accept()
        Console.WriteLine(" ")
        Console.WriteLine(" ")
        s1.faculty_1_display()
        s1.stud_1_display()

    End Sub

End Module
