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

    Public Class HudTimer
        Public f_startTime As Long
        Public f_hundredthTime As Long
        Public f_maxTime As Long
        Public f_modifier As Long
        Public f_hundrethsString As Char()
        Public f_totalDigits As Integer
        Public f_primitiveLongUtil As PrimitiveLongUtil
        Public f_MAX As Char()
        Public f_gameTickTimeDelayHelper As GameTickTimeDelayHelper

        Private Sub jfields_HudTimer()
            Me.f_startTime = -1
            Me.f_hundrethsString = PrimitiveLongSingleton.getInstance().f_ZERO
            Me.f_totalDigits = 1
            Me.f_MAX = New Char() {"L"c, "O"c, "L"c}
            Me.f_gameTickTimeDelayHelper = GameTickTimeDelayHelperFactory.getInstance()
        End Sub
    

        Public Sub New(ByVal maxTime As Integer)
            Me.jfields_HudTimer()
        Me.f_primitiveLongUtil = PrimitiveLongUtil.createPowerOfTen(maxTime)
        Me.f_maxTime = CLng(maxTime)
        End Sub
    

        Public Overridable Overloads Sub start()
        Me.f_hundredthTime = 0
        Me.f_startTime = Me.f_gameTickTimeDelayHelper.f_startTime
        End Sub
    

        Public Overridable Overloads Function [get]() As Long
        Return Me.f_hundredthTime
        End Function
    

        Public Overridable Overloads Sub update()
        Dim lastLowerTime As Long = Me.f_hundredthTime
        Dim currentTime As Long = ((Me.f_modifier + Me.f_gameTickTimeDelayHelper.f_startTime) - Me.f_startTime)
        If currentTime < 0 Then
            currentTime = 0
        End If
        Me.f_hundredthTime = currentTime \ 100
        If Me.f_hundredthTime >= Me.f_maxTime Then
            If Me.f_startTime > 0 Then
                Me.f_hundrethsString = Me.f_MAX
            End If
        ElseIf lastLowerTime <> Me.f_hundredthTime Then
            Me.f_hundrethsString = Me.f_primitiveLongUtil.getCharArray(CInt(Me.f_hundredthTime))
            Me.f_totalDigits = Me.f_primitiveLongUtil.getCurrentTotalDigits()
        End If
        End Sub
    

        Public Overridable Overloads Sub reduce(ByVal value As Integer)
        Me.f_modifier = Me.f_modifier - value
        End Sub
    

        Public Overridable Overloads Sub add(ByVal value As Integer)
        Me.f_modifier = Me.f_modifier + value
        End Sub
    

        Public Overridable Overloads Function getTimeChars() As Char()
        Return Me.f_hundrethsString
        End Function
    

        Public Overridable Overloads Function getCurrentTotalDigits() As Integer
        Return Me.f_totalDigits
        End Function
    End Class

End Namespace

