Module Module1
    Public Class basu
        Sub disp()
            Console.WriteLine("baby ko base pasand hai !!")

        End Sub
    End Class

    Class derived
        Inherits basu


        Sub disp(ByVal a As Integer, ByVal b As Integer)
            Console.WriteLine(a)
            Console.WriteLine(b)

            'MyBase.disp()
            'Console.WriteLine("par hum ko derived pasand hai !!s  ")
        End Sub
        Sub swap(ByRef a As Integer, ByRef b As Integer)
            Dim temp As Integer
            temp = a
            a = b
            b = temp

        End Sub
    End Class
    Sub Main()
        Dim c1 As New derived
        Dim a, b As Integer
        a = Console.ReadLine()
        b = Console.ReadLine()
        'c1.accept()
        c1.swap(a, b)
        c1.disp(a, b)

        Console.ReadKey()

    End Sub

End Module
