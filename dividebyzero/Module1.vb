Imports System.Data.SqlTypes

Module Module1

    Sub Main()

        Try
            Dim divended, divisor As Integer
            divended = Console.ReadLine()
            divisor = Console.ReadLine
            Dim result As Integer = Divide(divended, divisor)
            Console.WriteLine(result)

        Catch ex As DivideByZeroException
            Console.WriteLine("INVALID DIVISOR ")
            Console.WriteLine(ex.Message
                              )
        End Try
        Console.ReadLine()
        Console.ReadKey()

    End Sub
    Function Divide(ByRef dividend As Integer, ByRef divisor As Integer) As Double
        Dim i As Double
        If (divisor = 0) Then
            Throw New DivideByZeroException

        End If
        i = CType(dividend / divisor, Double
            )
        Divide = i


    End Function


End Module
