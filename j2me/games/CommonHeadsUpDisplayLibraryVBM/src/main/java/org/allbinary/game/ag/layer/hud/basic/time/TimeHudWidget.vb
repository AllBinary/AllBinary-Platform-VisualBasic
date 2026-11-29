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

    Public Class TimeHudWidget
        Inherits BasicHud
        Public f_TIME_STRING As String
        Public f_TIME_CHAR_ARRAY As Char()
        Public f_offset As Integer
        Public f_string As Char()
        Public f_totalDigits As Integer
        Public f_timer As HudTimer

        Private Sub jfields_TimeHudWidget()
            Me.f_TIME_STRING = "Time "
            Me.f_TIME_CHAR_ARRAY = New Char() {"T"c, "i"c, "m"c, "e"c, " "c}
            Me.f_string = PrimitiveLongSingleton.getInstance().f_ZERO
            Me.f_totalDigits = 1
        End Sub
    

        Public Shared Overloads Function getInstance(ByVal location As Integer, ByVal direction As Integer, ByVal basicColor As BasicColor, ByVal timer As HudTimer) As TimeHudWidget
        Return New TimeHudWidget(location, direction, 2, basicColor, timer)
        End Function
    

        Public Sub New(ByVal location As Integer, ByVal direction As Integer, ByVal bufferZone As Integer, ByVal basicColor As BasicColor, ByVal timer As HudTimer)
            MyBase.New(location, direction, bufferZone, basicColor)
            Me.jfields_TimeHudWidget()
        
        Me.f_timer = timer
        Me.[set]()
        Me.f_updateMaxHeight = 14
        End Sub
    

        Public Overloads Overrides Sub updateMeasurement(ByVal graphics As Graphics)
        Dim font As Font = graphics.getFont()
        Me.f_updateMaxWidth = font.getSize() * 5
        Me.f_offset = font.stringWidth(Me.f_TIME_STRING) + MyFontProcessor.defaultStringWidth(font, 3)
        MyBase.updateMeasurement(graphics)
        End Sub
    

        Public Overridable Overloads Sub update()
        Me.f_timer.update()
        Me.[set]()
        End Sub
    

        Public Overloads Sub [set]()
        Me.f_string = Me.f_timer.getTimeChars()
        Me.f_totalDigits = Me.f_timer.getCurrentTotalDigits()
        End Sub
    

        Public Overridable Overloads Function getTimer() As HudTimer
        Return Me.f_timer
        End Function
    

        Public Overridable Overloads Sub paint(ByVal graphics As Graphics)
        MyBase.paintDX(graphics, Me.f_TIME_CHAR_ARRAY, 0, Me.f_TIME_CHAR_ARRAY.Length, Me.f_string, 0, Me.f_totalDigits, Me.f_offset)
        End Sub
    End Class

End Namespace

