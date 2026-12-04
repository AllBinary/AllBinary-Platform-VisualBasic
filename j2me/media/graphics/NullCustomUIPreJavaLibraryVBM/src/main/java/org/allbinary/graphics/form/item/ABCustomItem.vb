' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

Namespace AllBinary

    Public Class ABCustomItem
        Public Shared f_NULL_CUSTOM_ITEM As Object

        Shared Sub New()
            ABCustomItem.f_NULL_CUSTOM_ITEM = NullUtil.getInstance().f_NULL_OBJECT
        End Sub
    

        Public Shared Overloads Function getNullInstance() As ABCustomItem
        If JR.same(ABCustomItem.f_NULL_CUSTOM_ITEM, NullUtil.getInstance().f_NULL_OBJECT) Then
            ABCustomItem.f_NULL_CUSTOM_ITEM = New ABCustomItem(StringUtil.getInstance().f_EMPTY_STRING, BasicColorFactory.getInstance().f_BLACK, BasicColorFactory.getInstance().f_WHITE)
        End If
        Return CType(ABCustomItem.f_NULL_CUSTOM_ITEM, ABCustomItem)
        End Function
    

        Public Sub New(ByVal label As String, ByVal backgroundBasicColor As BasicColor, ByVal foregroundBasicColor As BasicColor)
        End Sub
    

        Public Overridable Overloads Sub setOwner(ByVal owner As Screen)
        End Sub
    

        Public Overridable Overloads Sub paintXY(ByVal graphics_ As Graphics, ByVal x As Integer, ByVal y As Integer)
        End Sub
    

        Public Overridable Overloads Sub paintUnselected(ByVal graphics_ As Graphics, ByVal x As Integer, ByVal y As Integer)
        End Sub
    

        Public Overridable Overloads Function isFocusable() As Boolean
        Return False
        End Function
    

        Public Overridable Overloads Function getLabel() As String
        Return StringUtil.getInstance().f_EMPTY_STRING
        End Function
    

        Public Overridable Overloads Sub setLabel(ByVal label As String)
        End Sub
    

        Public Overridable Overloads Function getHeight() As Integer
        Return 0
        End Function
    

        Public Overridable Overloads Sub setHeight(ByVal height As Integer)
        End Sub
    

        Public Overridable Overloads Function getValue() As Single
        Return 0.0F
        End Function
    

        Public Overridable Overloads Sub setValue(ByVal value As Single)
        End Sub
    

        Public Overridable Overloads Function getMinimumWidth() As Integer
        Return 0
        End Function
    

        Public Overridable Overloads Function getMinimumHeight() As Integer
        Return 0
        End Function
    

        Public Overridable Overloads Sub preMeasurement(ByVal graphics_ As Graphics)
        End Sub
    End Class

End Namespace

