' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

Namespace AllBinary

    Public Class FixedPoint
        Public f_ONE As Integer
        Public Shared f_instance As FixedPoint

        Shared Sub New()
            FixedPoint.f_instance = New FixedPoint()
        End Sub

        Public Sub New()
            Me.jfields_FixedPoint()
        End Sub

        Private Sub jfields_FixedPoint()
            Me.f_ONE = 1 << 16
        End Sub
    

        Public Shared Overloads Function getInstance() As FixedPoint
        Return FixedPoint.f_instance
        End Function
    

        Public Overridable Overloads Function toFixed(ByVal val As Double) As Integer
        Return JR.d2i((val * 65536.0R))
        End Function
    

        Public Overridable Overloads Function toFixed(ByVal val As Single) As Integer
        Return JR.d2i((val * 65536.0F))
        End Function
    

        Public Overridable Overloads Function mul(ByVal a As Integer, ByVal b As Integer) As Integer
        Return CInt((((CLng(a)) * b) >> 16))
        End Function
    

        Public Overridable Overloads Function div(ByVal a As Integer, ByVal b As Integer) As Integer
        Return CInt((((CLng(a)) << 16) \ b))
        End Function
    

        Public Overridable Overloads Function toInt(ByVal fixed As Integer) As Integer
        Return fixed >> 16
        End Function
    End Class

End Namespace

