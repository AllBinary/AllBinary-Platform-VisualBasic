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

    Public Class AllBinaryVisualDebugVibration
        Inherits AllBinaryVibrationME
        Implements UpdateMyFontInterface
        Public f_displayInfoSingleton As DisplayInfoSingleton
        Public f_timeDelayHelper As TimeDelayHelper
        Public f_VIBRATING As String
        Public f_myFontProcessor As MyFontProcessor
        Public f_anchor As Integer
        Public f_width As Integer

        Public Sub New()
            Me.jfields_AllBinaryVisualDebugVibration()
        End Sub

        Private Sub jfields_AllBinaryVisualDebugVibration()
            Me.f_displayInfoSingleton = DisplayInfoSingleton.getInstance()
            Me.f_timeDelayHelper = New TimeDelayHelper(JInteger.f_MAX_VALUE)
            Me.f_VIBRATING = "Vibrating"
            Me.f_myFontProcessor = New UpdateMyFontProcessor(Me)
            Me.f_anchor = Anchor.f_TOP_LEFT
        End Sub
    

        Public Overridable Overloads Sub updateMeasurement(ByVal graphics_ As Graphics)
        Dim font_ As Font = graphics_.getFont()
        Me.f_width = font_.stringWidth(Me.f_VIBRATING)
        Me.f_myFontProcessor = MyFontProcessor.getInstance()
        End Sub
    

        Public Overloads Overrides Sub vibrate(ByVal duration As Integer, ByVal type As Integer, ByVal volume As Integer)
        Me.f_timeDelayHelper.f_delay = duration
        End Sub
    

        Public Overridable Overloads Sub paint(ByVal graphics_ As Graphics)
        If Me.f_timeDelayHelper.isTimeTNT() Then
            Me.f_timeDelayHelper.f_delay = JInteger.f_MAX_VALUE
            Me.f_myFontProcessor.process(graphics_)
            graphics_.drawString(Me.f_VIBRATING, Me.f_displayInfoSingleton.getLastHalfWidth() - (Me.f_width >> 1), 0, Me.f_anchor)
        End If
        End Sub

        Private Sub jimpl_UpdateMyFontInterface_updateMeasurement_1(ByVal jp0 As Graphics) Implements UpdateMyFontInterface.updateMeasurement
            Me.updateMeasurement(jp0)
        End Sub
    End Class

End Namespace

