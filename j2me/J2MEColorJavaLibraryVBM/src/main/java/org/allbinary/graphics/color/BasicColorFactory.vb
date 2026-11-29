' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

'
' AllBinary Open License Version 1
' Copyright (c) 2011 AllBinary
' 
' By agreeing to this license you and any business entity you represent are
' legally bound to the AllBinary Open License Version 1 legal agreement.
' 
' You may obtain the AllBinary Open License Version 1 legal agreement from
' AllBinary or the root directory of AllBinary's AllBinary Platform repository.
' 
' Created By: Travis Berthelot
'  
Namespace AllBinary

    Public Class BasicColorFactory
        Public f_NULL_COLOR As BasicColor
        Public f_TAN As BasicColor
        Public f_SKIN_PINK As BasicColor
        Public f_RED As BasicColor
        Public f_LIGHT_RED As BasicColor
        Public f_DARK_GREEN As BasicColor
        Public f_GREEN As BasicColor
        Public f_LIGHT_GREEN As BasicColor
        Public f_PURPLE As BasicColor
        Public f_BLUE As BasicColor
        Public f_LIGHT_BLUE As BasicColor
        Public f_VERY_LIGHT_BLUE As BasicColor
        Public f_PUCE As BasicColor
        Public f_AQUA As BasicColor
        Public f_YELLOW As BasicColor
        Public f_PINK As BasicColor
        Public f_BLACK As BasicColor
        Public f_GREY As BasicColor
        Public f_LIGHT_GREY As BasicColor
        Public f_DARK_GREY As BasicColor
        Public f_ORANGE As BasicColor
        Public f_BROWN As BasicColor
        Public f_WHITE As BasicColor
        Public f_TRANSPARENT_COLOR As BasicColor
        Public f_TRANSPARENT_GREY As BasicColor
        Public f_TRANSPARENT_BLACK As BasicColor
        Public f_TRANSPARENT_RED As BasicColor
        Public f_CLEAR_COLOR As BasicColor
        Public f_BORDER_COLOR As BasicColor
        Public Shared f_instance As BasicColorFactory

        Shared Sub New()
            BasicColorFactory.f_instance = New BasicColorFactory()
        End Sub

        Public Sub New()
            Me.jfields_BasicColorFactory()
        End Sub

        Private Sub jfields_BasicColorFactory()
            Me.f_NULL_COLOR = Me.createInstanceARGB(255, 255, 255, 255, "null color")
            Me.f_TAN = Me.createInstance(&HE9D8B5)
            Me.f_SKIN_PINK = Me.createInstance(&HFDCECE)
            Me.f_RED = Me.createInstanceAN(BasicColorUtil.getInstance().f_ALPHA, &HFF0000, "red")
            Me.f_LIGHT_RED = Me.createInstanceAN(BasicColorUtil.getInstance().f_ALPHA, &HFFA0A0, "light red")
            Me.f_DARK_GREEN = Me.createInstance(&H00FF00)
            Me.f_GREEN = Me.createInstanceAN(BasicColorUtil.getInstance().f_ALPHA, &H00DD00, "green")
            Me.f_LIGHT_GREEN = Me.createInstance(&H007700)
            Me.f_PURPLE = Me.createInstanceAN(BasicColorUtil.getInstance().f_ALPHA, &H400040, "purple")
            Me.f_BLUE = Me.createInstanceAN(BasicColorUtil.getInstance().f_ALPHA, &H0000FF, "blue")
            Me.f_LIGHT_BLUE = Me.createInstance(&H00aaff)
            Me.f_VERY_LIGHT_BLUE = Me.createInstance(&H000033)
            Me.f_PUCE = Me.createInstance(&HFF00AA)
            Me.f_AQUA = Me.createInstance(&H00FFFF)
            Me.f_YELLOW = Me.createInstanceAN(BasicColorUtil.getInstance().f_ALPHA, &HFFFF00, "yellow")
            Me.f_PINK = Me.createInstance(&HFF00FF)
            Me.f_BLACK = Me.createInstanceAN(BasicColorUtil.getInstance().f_ALPHA, &H000000, "black")
            Me.f_GREY = Me.createInstanceAN(BasicColorUtil.getInstance().f_ALPHA, &HAAAAAA, "grey")
            Me.f_LIGHT_GREY = Me.createInstance(&HC0C0C0)
            Me.f_DARK_GREY = Me.createInstance(&H404040)
            Me.f_ORANGE = Me.createInstance(&He07718)
            Me.f_BROWN = Me.createInstance(&H956B00)
            Me.f_WHITE = Me.createInstance(&HFFFFFF)
            Me.f_TRANSPARENT_COLOR = Me.createInstanceAN(&H00000000, &H000000, StringUtil.getInstance().f_EMPTY_STRING)
            Me.f_TRANSPARENT_GREY = Me.createInstanceAN(&H52000000, &HECECEC, StringUtil.getInstance().f_EMPTY_STRING)
            Me.f_TRANSPARENT_BLACK = Me.createInstanceAN(&H52000000, &H000000, StringUtil.getInstance().f_EMPTY_STRING)
            Me.f_TRANSPARENT_RED = Me.createInstanceAN(&H52000000, &HFF0000, StringUtil.getInstance().f_EMPTY_STRING)
            Me.f_CLEAR_COLOR = Me.f_BLACK
            Me.f_BORDER_COLOR = Me.f_WHITE
        End Sub
    

        Public Shared Overloads Function getInstance() As BasicColorFactory
        Return BasicColorFactory.f_instance
        End Function
    

        Public Overridable Overloads Function createInstance(ByVal value As Integer) As BasicColor
        Return New BasicColor(BasicColorUtil.getInstance().f_ALPHA, value, StringUtil.getInstance().f_EMPTY_STRING)
        End Function
    

        Public Overridable Overloads Function createInstanceA(ByVal alphaValue As Integer, ByVal value As Integer) As BasicColor
        Return New BasicColor(alphaValue, value, StringUtil.getInstance().f_EMPTY_STRING)
        End Function
    

        Public Overridable Overloads Function createInstanceAN(ByVal alphaValue As Integer, ByVal value As Integer, ByVal name As String) As BasicColor
        Return New BasicColor(alphaValue, value, name)
        End Function
    

        Public Overridable Overloads Function createInstanceARGB(ByVal alphaValue As Integer, ByVal r As Integer, ByVal g As Integer, ByVal b As Integer, ByVal name As String) As BasicColor
        Dim ALPHA_MASK As Integer = &HFF000000
        Return New BasicColor(alphaValue, ((((alphaValue << 24) And ALPHA_MASK) + ((r << 16) And &H00FF0000)) + ((g << 8) And &H0000FF00)) + (b And &H000000FF), StringUtil.getInstance().f_EMPTY_STRING)
        End Function
    End Class

End Namespace

