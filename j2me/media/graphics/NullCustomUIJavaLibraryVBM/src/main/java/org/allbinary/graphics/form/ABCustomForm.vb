' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

Namespace AllBinary

    Public Class ABCustomForm
        Inherits CustomScreen
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings

        Private Sub jfields_ABCustomForm()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
        End Sub
    

        Public Sub New(ByVal title As String, ByVal items As ABCustomItem(), ByVal backgroundBasicColor As BasicColor, ByVal foregroundBasicColor As BasicColor)
            Me.jfields_ABCustomForm()
        End Sub
    

        Public Overridable Overloads Function getAllitems() As ABCustomItem()
        Return New ABCustomItem((0) - 1) {}
        End Function
    

        Public Overridable Overloads Function size() As Integer
        Return 0
        End Function
    

        Public Overridable Overloads Sub setSelectedIndex(ByVal index As Integer)
        End Sub
    

        Public Overridable Overloads Function getSelectedIndex() As Integer
        Return 0
        End Function
    

        Public Overridable Overloads Sub deleteAll()
        End Sub
    

        Public Overridable Overloads Sub delete(ByVal itemNum As Integer)
        End Sub
    

        Public Overridable Overloads Function append(ByVal item As ABCustomItem) As Integer
        Return -1
        End Function
    

        Public Overridable Overloads Sub insert(ByVal itemNum As Integer, ByVal item As ABCustomItem)
        End Sub
    

        Public Overridable Overloads Sub [set](ByVal itemNum As Integer, ByVal item As ABCustomItem)
        End Sub
    

        Public Overridable Overloads Function [get](ByVal itemNum As Integer) As ABCustomItem
        Return ABCustomItem.getNullInstance()
        End Function
    

        Public Overridable Overloads Function getWidth() As Integer
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Sub paint(ByVal graphics_ As Graphics)
        End Sub
    

        Public Overridable Overloads Function getTitle() As String
        Return StringUtil.getInstance().f_EMPTY_STRING
        End Function
    End Class

End Namespace

