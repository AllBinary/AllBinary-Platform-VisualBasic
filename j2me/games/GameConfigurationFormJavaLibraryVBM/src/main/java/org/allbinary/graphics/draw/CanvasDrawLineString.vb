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

    Public Class CanvasDrawLineString
        Implements UpdateMyFontInterface
        Public f_drawStringUtil As DrawStringUtil
        Public f_myFontProcessor As MyFontProcessor
        Public f_x As Integer
        Public f_y As Integer
        Public f_fontHeight As Integer
        Public Shared f_NULL_CANVAS_DRAW_LINE_STRING As CanvasDrawLineString

        Shared Sub New()
            CanvasDrawLineString.f_NULL_CANVAS_DRAW_LINE_STRING = New CanvasDrawLineString(0, 0)
        End Sub

        Private Sub jfields_CanvasDrawLineString()
            Me.f_drawStringUtil = DrawStringUtil.getInstance()
            Me.f_myFontProcessor = New UpdateMyFontProcessor(Me)
            Me.f_fontHeight = 0
        End Sub
    

        Public Sub New(ByVal x As Integer, ByVal y As Integer)
            Me.jfields_CanvasDrawLineString()
        Me.f_x = x
        Me.f_y = y
        End Sub
    

        Public Overridable Overloads Sub updateMeasurement(ByVal graphics_ As Graphics)
        Dim font_ As Font = graphics_.getFont()
        Me.f_fontHeight = font_.getHeight()
        Me.f_myFontProcessor = MyFontProcessor.getInstance()
        End Sub
    

        Public Overridable Overloads Sub paint(ByVal graphics_ As Graphics, ByVal string_ As String, ByVal line As Integer)
        Me.f_myFontProcessor.process(graphics_)
        Me.f_drawStringUtil.drawCenterString(graphics_, string_, 0, JString.length(string_), Me.f_x, Me.f_y + (line * Me.f_fontHeight))
        End Sub

        Private Sub jimpl_UpdateMyFontInterface_updateMeasurement_1(ByVal jp0 As Graphics) Implements UpdateMyFontInterface.updateMeasurement
            Me.updateMeasurement(jp0)
        End Sub
    End Class

End Namespace

