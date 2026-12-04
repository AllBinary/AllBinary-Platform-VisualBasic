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

    Public Class TimeDelayHelper
        Public f_startTime As Long
        Public f_elapsedTimeAtPause As Long
        Public f_delay As Integer

        Private Sub jfields_TimeDelayHelper()
            Me.f_startTime = -1
            Me.f_elapsedTimeAtPause = JLong.f_MIN_VALUE
        End Sub
    

        Public Sub New(ByVal delay As Integer)
            Me.jfields_TimeDelayHelper()
        Me.f_delay = delay
        Me.setStartTimeTNT()
        End Sub
    

        Public Overridable Overloads Function isTimeTNT() As Boolean
        Dim currentTime As Long = JSystem.currentTimeMillis()
        If (currentTime - Me.f_startTime) > Me.f_delay Then
            Me.f_startTime = currentTime
            Return True
        End If
        Return False
        End Function
    

        Public Overridable Overloads Function isTimeSinceTNT(ByVal delay As Integer) As Boolean
        Dim currentTime As Long = JSystem.currentTimeMillis()
        If (currentTime - Me.f_startTime) > delay Then
            Me.f_startTime = currentTime
            Return True
        End If
        Return False
        End Function
    

        Public Overridable Overloads Function isTime(ByVal currentTime As Long) As Boolean
        If (currentTime - Me.f_startTime) > Me.f_delay Then
            Me.f_startTime = currentTime
            Return True
        End If
        Return False
        End Function
    

        Public Overridable Overloads Function isTimeWithoutReset(ByVal currentTime As Long) As Boolean
        If (currentTime - Me.f_startTime) > Me.f_delay Then
            Return True
        End If
        Return False
        End Function
    

        Public Overridable Overloads Function isTimeSince(ByVal delay As Integer, ByVal currentTime As Long) As Boolean
        If (currentTime - Me.f_startTime) > Me.f_delay Then
            Me.f_startTime = currentTime
            Return True
        End If
        Return False
        End Function
    

        Public Overridable Overloads Function getElapsedTNT() As Long
        Return JSystem.currentTimeMillis() - Me.f_startTime
        End Function
    

        Public Overridable Overloads Function getElapsed(ByVal currentTime As Long) As Long
        Return currentTime - Me.f_startTime
        End Function
    

        Public Overridable Overloads Function isElapsed(ByVal currentTime As Long, ByVal time As Long) As Boolean
        If Me.getElapsed(currentTime) > time Then
            Return True
        Else
            Return False
        End If
        End Function
    

        Public Overridable Overloads Function isElapsedTNT(ByVal time As Long) As Boolean
        If Me.getElapsedTNT() > time Then
            Return True
        Else
            Return False
        End If
        End Function
    

        Public Overridable Overloads Sub setStartTime(ByVal startTime As Long)
        Me.f_startTime = startTime
        End Sub
    

        Public Overridable Overloads Function getStartTime() As Long
        Return Me.f_startTime
        End Function
    

        Public Overridable Overloads Sub setStartTimeTNT()
        Me.f_startTime = JSystem.currentTimeMillis()
        End Sub
    

        Public Overridable Overloads Sub pause()
        Me.f_elapsedTimeAtPause = Me.getElapsedTNT()
        Me.f_startTime = JLong.f_MAX_VALUE
        End Sub
    

        Public Overridable Overloads Function [resume]() As Boolean
        If Me.f_elapsedTimeAtPause <> JLong.f_MIN_VALUE Then
            Me.f_startTime = JSystem.currentTimeMillis() + Me.f_elapsedTimeAtPause
            Me.f_elapsedTimeAtPause = JLong.f_MIN_VALUE
            Me.setStartTimeTNT()
            Return True
        End If
        Return False
        End Function
    

        Public Overridable Overloads Function toStringAt(ByVal currentTime As Long) As String
        Dim elapsed As Long = Me.getElapsed(currentTime)
        If elapsed > 0 Then
            Dim commonLabels_ As CommonLabels = CommonLabels.getInstance()
            Dim elapsedAsString As String = JLong.toString(elapsed)
            Return JR.toString(New StringMaker().append(commonLabels_.f_START).appendlong(Me.f_startTime).append(commonLabels_.f_CURRENT).appendlong(currentTime).append(commonLabels_.f_ELAPSED).append(elapsedAsString))
        Else
            Return StringUtil.getInstance().f_EMPTY_STRING
        End If
        End Function
    

        Public Overrides Function ToString() As String
        Dim currentTime As Long = JSystem.currentTimeMillis()
        Dim elapsed As Long = Me.getElapsed(currentTime)
        If elapsed > 0 Then
            Dim commonLabels_ As CommonLabels = CommonLabels.getInstance()
            Dim elapsedAsString As String = JLong.toString(elapsed)
            Return JR.toString(New StringMaker().append(commonLabels_.f_START).appendlong(Me.f_startTime).append(commonLabels_.f_CURRENT).appendlong(currentTime).append(commonLabels_.f_ELAPSED).append(elapsedAsString))
        Else
            Return StringUtil.getInstance().f_EMPTY_STRING
        End If
        End Function
    End Class

End Namespace

