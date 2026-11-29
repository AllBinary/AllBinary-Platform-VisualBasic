' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

Namespace AllBinary

    Public Class FontDebugBase
        Public f_SET_FONT As String
        Public Shared f_instanceBase As FontDebugBase

        Shared Sub New()
            FontDebugBase.f_instanceBase = New FontDebugBase()
        End Sub

        Public Sub New()
            Me.jfields_FontDebugBase()
        End Sub

        Private Sub jfields_FontDebugBase()
            Me.f_SET_FONT = "setFont"
        End Sub
    

        Public Shared Overloads Function getInstance() As FontDebugBase
        Return FontDebugBase.f_instanceBase
        End Function
    

        Public Overridable Overloads Sub debugMetrics(ByVal currentFont As Font, ByVal convertedTextSize As Single, ByVal displayMetrics As Object, ByVal stringBuffer As StringMaker)
        End Sub
    

        Public Overridable Overloads Sub debugDpi(ByVal densityDpi As Integer, ByVal stringBuffer As StringMaker)
        End Sub
    

        Public Overridable Overloads Sub debugDimension(ByVal currentFont As Font, ByVal convertedTextSize As Single, ByVal longestDimensionTotalPixels As Integer, ByVal stringBuffer As StringMaker)
        End Sub
    End Class

End Namespace

