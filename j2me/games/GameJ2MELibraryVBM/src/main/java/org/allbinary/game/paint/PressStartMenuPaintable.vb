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

    Public Class PressStartMenuPaintable
        Inherits Paintable
        Implements UpdateMyFontInterface
        Public f_displayInfo As DisplayInfoSingleton
        Public f_PRESS_START As String
        Public f_KEY_START As String
        Public f_MENU_START As String
        Public f_myFontProcessor As MyFontProcessor
        Public f_startString As String
        Public f_timeDelayHelper As TimeDelayHelper
        Public f_flash As Boolean
        Public f_anchor As Integer
        Public f_beginWidth As Integer
        Public f_line As Integer

        Private Sub jfields_PressStartMenuPaintable()
            Me.f_displayInfo = DisplayInfoSingleton.getInstance()
            Me.f_PRESS_START = "Press Screen To Start"
            Me.f_KEY_START = "Press or Click F2 To Begin"
            Me.f_MENU_START = "Press Start From The Menu To Begin"
            Me.f_myFontProcessor = New UpdateMyFontProcessor(Me)
            Me.f_startString = StringUtil.getInstance().f_EMPTY_STRING
            Me.f_timeDelayHelper = New TimeDelayHelper(1100)
            Me.f_anchor = Anchor.f_TOP_LEFT
        End Sub
    

        Public Sub New()
            Me.jfields_PressStartMenuPaintable()
        If TouchScreenFactory.getInstance().isTouch() Then
            Me.f_startString = Me.f_PRESS_START
        ElseIf AppletUtil.isAppletLoader(Me) Then
            Me.f_startString = Me.f_KEY_START
        Else
            Me.f_startString = Me.f_MENU_START
        End If
        End Sub
    

        Public Overridable Overloads Sub updateMeasurement(ByVal graphics_ As Graphics)
        Dim font_ As Font = graphics_.getFont()
        Me.f_beginWidth = (graphics_.getFont().stringWidth(Me.f_startString) >> 1)
        Me.f_line = (4 * MyFontProcessor.defaultCharWidth(font_)) + (font_.getHeight() >> 1)
        Me.f_myFontProcessor = MyFontProcessor.getInstance()
        End Sub
    

        Public Overloads Overrides Sub paint(ByVal graphics_ As Graphics)
        If Me.f_timeDelayHelper.isTimeTNT() Then
            If Me.isFlash() Then
                Me.setFlash(False)
            Else
                Me.setFlash(True)
            End If
        End If
        If Me.isFlash() Then
            Me.f_myFontProcessor.process(graphics_)
            graphics_.drawString(Me.f_startString, Me.f_displayInfo.getLastHalfWidth() - Me.f_beginWidth, Me.f_displayInfo.getLastHeight() - Me.f_line, Me.f_anchor)
        End If
        End Sub
    

        Public Overloads Sub setFlash(ByVal flash As Boolean)
        Me.f_flash = flash
        End Sub
    

        Public Overloads Function isFlash() As Boolean
        Return Me.f_flash
        End Function

        Private Sub jimpl_UpdateMyFontInterface_updateMeasurement_1(ByVal jp0 As Graphics) Implements UpdateMyFontInterface.updateMeasurement
            Me.updateMeasurement(jp0)
        End Sub
    End Class

End Namespace

