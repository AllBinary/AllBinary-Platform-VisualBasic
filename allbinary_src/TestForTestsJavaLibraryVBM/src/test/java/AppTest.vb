' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

Namespace AllBinary

    Public Class AppTest

        Public Sub New()
        End Sub
    

        Public Overridable Overloads Sub testAddition()
        Assertions.assertEquals(2, 1 + 1)
        End Sub
    

        Public Overridable Overloads Sub testStringEquality()
        Dim expected As String = "Hello World!"
        Dim actual As String = "Hello World!"
        Assertions.assertEquals(expected, actual)
        End Sub
    

        Public Overridable Overloads Sub testBooleanAssertions()
        Assertions.assertTrue(True)
        Assertions.assertFalse(False)
        End Sub
    End Class

End Namespace

