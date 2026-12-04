' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

Namespace AllBinary

    Public Class ABTextFieldItem
        Inherits ABTextItem
        Public f_font As Font
    

        Public Sub New(ByVal canvas_ As Canvas, ByVal visitor_ As Visitor, ByVal label As String, ByVal value As String, ByVal maxSize As Integer, ByVal layout_ As Integer, ByVal altText As String, ByVal font_ As Font, ByVal backgroundBasicColor As BasicColor, ByVal foregroundBasicColor As BasicColor)
            MyBase.New(label, layout_, altText, backgroundBasicColor, foregroundBasicColor)
        
        Me.f_font = font_
        End Sub
    

        Public Overloads Overrides Function getLabel() As String
        Return StringUtil.getInstance().f_EMPTY_STRING
        End Function
    

        Public Overloads Overrides Sub setLabel(ByVal label As String)
        End Sub
    

        Public Overridable Overloads Function getString() As String
        Return StringUtil.getInstance().f_EMPTY_STRING
        End Function
    

        Public Overridable Overloads Sub setString(ByVal string_ As String)
        End Sub
    

        Public Overridable Overloads Sub setFocus(ByVal state As Boolean)
        End Sub
    

        Public Overridable Overloads Function getFontHeight() As Integer
        Return Me.f_font.getHeight()
        End Function
    

        Public Overridable Overloads Sub setBackgroundBasicColorP(ByVal basicColor_ As BasicColor)
        End Sub
    

        Public Overridable Overloads Sub setForegroundBasicColorP(ByVal basicColor_ As BasicColor)
        End Sub
    End Class

End Namespace

