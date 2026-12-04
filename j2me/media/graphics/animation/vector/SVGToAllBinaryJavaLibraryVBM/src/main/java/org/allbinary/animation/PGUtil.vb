' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

Namespace AllBinary

    Public Class PGUtil
        Public Shared f_instance As PGUtil

        Shared Sub New()
            PGUtil.f_instance = New PGUtil()
        End Sub

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance() As PGUtil
        Return PGUtil.f_instance
        End Function
    

        Public Overridable Overloads Sub flattenCubicBezier(ByVal x0 As Integer, ByVal y0 As Integer, ByVal x1 As Integer, ByVal y1 As Integer, ByVal x2 As Integer, ByVal y2 As Integer, ByVal x3 As Integer, ByVal y3 As Integer, ByVal outX As Integer(), ByVal outY As Integer(), ByVal count As Integer(), ByVal maxPoints As Integer)
        Dim fixedPoint_ As FixedPoint = FixedPoint.getInstance()
        Dim steps As Integer = 10
        If True Then
        Dim i As Integer = 1
        Do While i <= steps
            Dim t As Integer = fixedPoint_.div(fixedPoint_.toFixed(CDbl(i)), fixedPoint_.toFixed(steps))
            Dim mt As Integer = fixedPoint_.f_ONE - t
            Dim mt3 As Integer = fixedPoint_.mul(fixedPoint_.mul(mt, mt), mt)
            Dim mt2t3 As Integer = 3 * fixedPoint_.mul(fixedPoint_.mul(mt, mt), t)
            Dim mtt23 As Integer = 3 * fixedPoint_.mul(fixedPoint_.mul(mt, t), t)
            Dim t3 As Integer = fixedPoint_.mul(fixedPoint_.mul(t, t), t)
            Dim x As Integer = ((fixedPoint_.mul(mt3, x0) + fixedPoint_.mul(mt2t3, x1)) + fixedPoint_.mul(mtt23, x2)) + fixedPoint_.mul(t3, x3)
            Dim y As Integer = ((fixedPoint_.mul(mt3, y0) + fixedPoint_.mul(mt2t3, y1)) + fixedPoint_.mul(mtt23, y2)) + fixedPoint_.mul(t3, y3)
            If count(0) < maxPoints Then
                outX(count(0)) = x
                outY(count(0)) = y
                count(0) += 1
            End If
        jcontinue1:
            i += 1
        Loop
        End If
        jbreak1:
        End Sub
    End Class

End Namespace

