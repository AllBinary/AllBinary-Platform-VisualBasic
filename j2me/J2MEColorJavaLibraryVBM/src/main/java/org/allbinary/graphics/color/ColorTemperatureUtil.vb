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

    Public Class ColorTemperatureUtil
        Public f_basicColorFactory As BasicColorFactory
        Public Shared f_instance As ColorTemperatureUtil

        Shared Sub New()
            ColorTemperatureUtil.f_instance = New ColorTemperatureUtil()
        End Sub

        Public Sub New()
            Me.jfields_ColorTemperatureUtil()
        End Sub

        Private Sub jfields_ColorTemperatureUtil()
            Me.f_basicColorFactory = BasicColorFactory.getInstance()
        End Sub
    

        Public Shared Overloads Function getInstance() As ColorTemperatureUtil
        Return ColorTemperatureUtil.f_instance
        End Function
    

        Public Overridable Overloads Function getBasicColor(ByVal thirdTemp As Integer) As BasicColor
        Dim basicColor_ As BasicColor = Me.f_basicColorFactory.f_RED
        If thirdTemp > 3700 Then
            basicColor_ = Me.f_basicColorFactory.f_PURPLE
        ElseIf thirdTemp > 3200 Then
            basicColor_ = Me.f_basicColorFactory.f_BLUE
        ElseIf thirdTemp > 2700 Then
            basicColor_ = Me.f_basicColorFactory.f_PUCE
        ElseIf thirdTemp > 2200 Then
            basicColor_ = Me.f_basicColorFactory.f_WHITE
        ElseIf thirdTemp > 1700 Then
            basicColor_ = Me.f_basicColorFactory.f_GREEN
        ElseIf thirdTemp > 1200 Then
            basicColor_ = Me.f_basicColorFactory.f_YELLOW
        ElseIf thirdTemp > 700 Then
            basicColor_ = Me.f_basicColorFactory.f_ORANGE
        End If
        Return basicColor_
        End Function
    End Class

End Namespace

