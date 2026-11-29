' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

Namespace AllBinary

    Public Class ABTextItem
        Inherits CustomCustomItem
        Implements ABCustomItemInterface
    

        Public Sub New(ByVal label As String, ByVal layout As Integer, ByVal altText As String, ByVal backgroundBasicColor As BasicColor, ByVal foregroundBasicColor As BasicColor)
            MyBase.New(label, backgroundBasicColor, foregroundBasicColor)
        
        End Sub
    

        Public Overloads Overrides Sub keyPressed(ByVal keyCode As Integer)
        End Sub
    

        Public Overloads Overrides Sub paintUnselected(ByVal graphics As Graphics, ByVal x As Integer, ByVal y As Integer)
        End Sub
    

        Public Overloads Overrides Function getLabelStringComponent() As ABStringComponent
        Return ABStringComponent.f_NULL_STRING_COMPONENT
        End Function
    

        Public Overloads Overrides Function getMinimumWidth() As Integer
        Return MyBase.getMinimumWidth()
        End Function
    

        Public Overloads Overrides Function getMinimumHeight() As Integer
        Return MyBase.getMinimumHeight()
        End Function
    

        Public Overloads Overrides Function getLabel() As String
        Return MyBase.getLabel()
        End Function
    

        Public Overloads Overrides Sub paintXY(ByVal graphics As Graphics, ByVal x As Integer, ByVal y As Integer)
        MyBase.paintXY(graphics, x, y)
        End Sub

        Private Function jimpl_ABCustomItemInterface_getMinimumWidth_1() As Integer Implements ABCustomItemInterface.getMinimumWidth
            Return Me.getMinimumWidth()
        End Function

        Private Function jimpl_ABCustomItemInterface_getMinimumHeight_2() As Integer Implements ABCustomItemInterface.getMinimumHeight
            Return Me.getMinimumHeight()
        End Function

        Private Function jimpl_ABCustomItemInterface_getLabel_3() As String Implements ABCustomItemInterface.getLabel
            Return Me.getLabel()
        End Function

        Private Sub jimpl_ABCustomItemInterface_paintXY_4(ByVal jp0 As Graphics, ByVal jp1 As Integer, ByVal jp2 As Integer) Implements ABCustomItemInterface.paintXY
            Me.paintXY(jp0, jp1, jp2)
        End Sub

        Private Sub jimpl_ABCustomItemInterface_paintUnselected_5(ByVal jp0 As Graphics, ByVal jp1 As Integer, ByVal jp2 As Integer) Implements ABCustomItemInterface.paintUnselected
            Me.paintUnselected(jp0, jp1, jp2)
        End Sub

        Private Sub jimpl_CustomItemInterface_setOwner_1(ByVal jp0 As Screen) Implements CustomItemInterface.setOwner
            Me.setOwner(jp0)
        End Sub

        Private Function jimpl_CustomItemInterface_getMinimumWidth_2() As Integer Implements CustomItemInterface.getMinimumWidth
            Return Me.getMinimumWidth()
        End Function

        Private Function jimpl_CustomItemInterface_getMinimumHeight_3() As Integer Implements CustomItemInterface.getMinimumHeight
            Return Me.getMinimumHeight()
        End Function

        Private Function jimpl_CustomItemInterface_getLabel_4() As String Implements CustomItemInterface.getLabel
            Return Me.getLabel()
        End Function

        Private Sub jimpl_CustomItemInterface_paintXY_5(ByVal jp0 As Graphics, ByVal jp1 As Integer, ByVal jp2 As Integer) Implements CustomItemInterface.paintXY
            Me.paintXY(jp0, jp1, jp2)
        End Sub

        Private Sub jimpl_CustomItemInterface_paintUnselected_6(ByVal jp0 As Graphics, ByVal jp1 As Integer, ByVal jp2 As Integer) Implements CustomItemInterface.paintUnselected
            Me.paintUnselected(jp0, jp1, jp2)
        End Sub
    End Class

End Namespace

