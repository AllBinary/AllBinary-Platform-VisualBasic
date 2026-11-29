' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

Namespace AllBinary

    Public Class ABCustomGaugeItem
        Inherits ABCustomItem
        Public Shared f_NULL_GAUGE_ITEM As ABCustomGaugeItem

        Shared Sub New()
            ABCustomGaugeItem.f_NULL_GAUGE_ITEM = New ABCustomGaugeItem(StringUtil.getInstance().f_EMPTY_STRING, 1, 0, BasicColorFactory.getInstance().f_BLACK, BasicColorFactory.getInstance().f_WHITE)
        End Sub
    

        Public Sub New(ByVal label As String, ByVal maxValue As Integer, ByVal initialValue As Integer, ByVal backgroundBasicColor As BasicColor, ByVal foregroundBasicColor As BasicColor)
            MyBase.New(label, backgroundBasicColor, foregroundBasicColor)
        
        End Sub
    End Class

End Namespace

