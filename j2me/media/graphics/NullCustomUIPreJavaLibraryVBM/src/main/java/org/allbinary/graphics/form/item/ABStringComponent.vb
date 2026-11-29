' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

Namespace AllBinary

    Public Class ABStringComponent
        Public Shared f_NULL_STRING_COMPONENT As ABStringComponent

        Shared Sub New()
            ABStringComponent.f_NULL_STRING_COMPONENT = New ABStringComponent(BasicColorFactory.getInstance().f_BLACK, BasicColorFactory.getInstance().f_WHITE)
        End Sub
    

        Public Overridable Overloads Function getBackgroundBasicColor() As BasicColor
        Return BasicColorFactory.getInstance().f_WHITE
        End Function
    

        Public Sub New(ByVal backgroundBasicColor As BasicColor, ByVal foregroundBasicColor As BasicColor)
        End Sub
    

        Public Overridable Overloads Function getForegroundBasicColor() As BasicColor
        Return BasicColorFactory.getInstance().f_WHITE
        End Function
    

        Public Overridable Overloads Sub setForegroundBasicColor(ByVal foregroundBasicColor As BasicColor)
        End Sub
    End Class

End Namespace

