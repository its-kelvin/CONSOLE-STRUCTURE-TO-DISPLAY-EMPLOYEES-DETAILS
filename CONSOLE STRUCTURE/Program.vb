Module Module1
    ' This defines a "Structure" which is like a custom data type
    Public Structure Employee
        Public Fname As String
        Public address As String
        Public Phone_number As Long
    End Structure

    Sub Main()
        Dim emp1 As Employee

        ' Assigning values to the employee object
        emp1.Fname = "Kevin Karuga"
        emp1.address = "Embu"
        emp1.Phone_number = "0712345678"

        ' Printing the details to the console
        Console.WriteLine("Employee Details:")
        Console.WriteLine()
        Console.WriteLine("Name: " & emp1.Fname)
        Console.WriteLine("Address: " & emp1.address)
        Console.WriteLine("Phone: " & emp1.Phone_number) ' Fixed this line

        ' Keeps the window open so you can read it
        Console.ReadKey()
    End Sub
End Module