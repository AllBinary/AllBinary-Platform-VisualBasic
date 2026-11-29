' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

Namespace AllBinary

    Public Class MathUtil
        Public f_ACCURACY As Integer
        Public Shared f_instance As MathUtil

        Shared Sub New()
            MathUtil.f_instance = New MathUtil()
        End Sub

        Public Sub New()
            Me.jfields_MathUtil()
        End Sub

        Private Sub jfields_MathUtil()
            Me.f_ACCURACY = 100
        End Sub
    

        Public Shared Overloads Function getInstance() As MathUtil
        Return MathUtil.f_instance
        End Function
    

        Public Overridable Overloads Function getTotalDigits(ByVal digits As Integer) As Integer
        Dim total As Integer = 0
        Do While digits > 0
            digits = digits \ 10
            total += 1
        jcontinue1:
        Loop
        jbreak1:
        Return total
        End Function
    

        Public Overridable Overloads Function sqrt(ByVal value As Integer) As Integer
        If value <= 1 Then
            Return value
        End If
        Dim accumulated As Integer = value >> 1
        Dim result As Integer = (accumulated + (value \ accumulated)) >> 1
        Do
            accumulated = result
            result = (accumulated + (value \ accumulated)) >> 1
        jcontinue2:
        Loop While accumulated > result
        jbreak2:
        Return accumulated
        End Function
    

        Public Overridable Overloads Function sqrtd(ByVal x As Integer) As Double
        If x = 0 Then
            Return CDbl(0.0F)
        End If
        If x < 0 Then
            Return CDbl(-1.0F)
        End If
        Dim result As Double = CDbl(x)
        If True Then
        Dim index As Integer = 0
        Do While index < Me.f_ACCURACY
            result = (result + (x / result)) / 2
        jcontinue3:
            index += 1
        Loop
        End If
        jbreak3:
        Return result
        End Function
    

        Public Overridable Overloads Function abs(ByVal value As Integer) As Integer
        Return If((value < 0), -(value), value)
        End Function
    

        Public Overridable Overloads Function abslong(ByVal value As Long) As Long
        Return If((value < 0), -(value), value)
        End Function
    

        Public Overridable Overloads Function min(ByVal value As Integer, ByVal value2 As Integer) As Integer
        Return If((value <= value2), value, value2)
        End Function
    

        Public Overridable Overloads Function max(ByVal value As Integer, ByVal value2 As Integer) As Integer
        Return If((value >= value2), value, value2)
        End Function
    End Class

End Namespace

