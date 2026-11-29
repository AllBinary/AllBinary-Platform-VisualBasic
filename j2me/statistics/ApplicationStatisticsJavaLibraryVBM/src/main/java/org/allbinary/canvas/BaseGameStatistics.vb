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

    Public Class BaseGameStatistics
        Public f_timeDelayHelper As TimeDelayHelper
        Public f_updateDelayHelper As TimeDelayHelper
        Public f_totalRefreshes As Long
        Public f_totalFrames As Long
        Public f_gameTickTimeDelayHelper As GameTickTimeDelayHelper
        Public f_DEFAULT_SCALE_FACTOR As Integer
        Public f_NOT As String
        Public f_EMPTY_STRING As String
        Public f_STRING_ARRAY As String()
        Public f_SPACE_CHAR As Char
        Public f_PLUS_CHAR As Char
        Public f_X_CHAR As Char
        Public f_CHAR_ARRAY As Char()()
        Public f_primitiveLongSingleton As PrimitiveLongSingleton

        Private Sub jfields_BaseGameStatistics()
            Me.f_timeDelayHelper = New TimeDelayHelper(JInteger.f_MAX_VALUE)
            Me.f_updateDelayHelper = New TimeDelayHelper(2000)
            Me.f_gameTickTimeDelayHelper = GameTickTimeDelayHelperFactory.getInstance()
            Me.f_DEFAULT_SCALE_FACTOR = ScaleFactorFactory.getInstance().f_DEFAULT_SCALE_FACTOR
            Me.f_NOT = "Not enough Time to Calculate"
            Me.f_EMPTY_STRING = StringUtil.getInstance().f_EMPTY_STRING
            Me.f_STRING_ARRAY = New String() {" Total Time: ", Me.f_EMPTY_STRING, " Total Frames: ", Me.f_EMPTY_STRING, " Frames/10 Sec: ", Me.f_EMPTY_STRING, " Total Paints: ", Me.f_EMPTY_STRING, " Paints/10 Sec: ", Me.f_EMPTY_STRING}
            Me.f_SPACE_CHAR = " "c
            Me.f_PLUS_CHAR = "+"c
            Me.f_X_CHAR = "X"c
            Me.f_CHAR_ARRAY = New Char()() {New Char() {"F"c, "r"c, "a"c, "m"c, "e"c, "s"c, "/"c, "1"c, "0"c, " "c, "S"c, "e"c, "c"c, ":"c}, New Char() {"X"c, "X"c}, New Char() {"P"c, "a"c, "i"c, "n"c, "t"c, "s"c, "/"c, "1"c, "0"c, " "c, "S"c, "e"c, "c"c, ":"c}, New Char() {"X"c, "X"c}}
            Me.f_primitiveLongSingleton = PrimitiveLongSingleton.getInstance()
        End Sub
    

        Public Sub New()
            Me.jfields_BaseGameStatistics()
        End Sub
    

        Public Overridable Overloads Sub init()
        Me.f_timeDelayHelper.setStartTimeTNT()
        Me.f_totalRefreshes = 0
        Me.f_totalFrames = 0
        End Sub
    

        Public Overridable Overloads Sub add(ByVal [string] As String)
        End Sub
    

        Public Overridable Overloads Sub process()
        End Sub
    

        Public Overridable Overloads Sub nextFrame()
        Me.f_totalFrames += 1L
        End Sub
    

        Public Overridable Overloads Sub nextRefresh()
        Me.f_totalRefreshes += 1L
        End Sub
    

        Public Overridable Overloads Function getRefreshRate() As Short
        Dim elapsed As Long = Me.f_timeDelayHelper.getElapsed(Me.f_gameTickTimeDelayHelper.f_startTime)
        If elapsed > 1 Then
            Dim time As Short = CShort((Me.f_totalRefreshes \ (elapsed >> Me.f_DEFAULT_SCALE_FACTOR)))
            Return time
        Else
            Return 0
        End If
        End Function
    

        Public Overridable Overloads Function getTimeDelayHelper() As TimeDelayHelper
        Return Me.f_timeDelayHelper
        End Function
    

        Public Overridable Overloads Function to2DCharArray() As Char()()
        Dim totalTime As Long = Me.f_timeDelayHelper.getElapsed(Me.f_gameTickTimeDelayHelper.f_startTime)
        totalTime = (totalTime >> Me.f_DEFAULT_SCALE_FACTOR)
        If (totalTime > 0) AndAlso Me.f_updateDelayHelper.isTime(Me.f_gameTickTimeDelayHelper.f_startTime) Then
            Dim framesPerSec As Integer = CInt((Me.f_totalFrames \ totalTime))
            If framesPerSec < 10 Then
                Me.f_CHAR_ARRAY(1)(0) = Me.f_SPACE_CHAR
                Me.f_CHAR_ARRAY(1)(1) = Me.f_primitiveLongSingleton.f_NUMBER_CHAR_ARRAY(framesPerSec)
            ElseIf framesPerSec < 100 Then
                Dim tens As Integer = framesPerSec \ 10
                Dim removeTens As Integer = tens * 10
                Me.f_CHAR_ARRAY(1)(0) = Me.f_primitiveLongSingleton.f_NUMBER_CHAR_ARRAY(tens)
                Me.f_CHAR_ARRAY(1)(1) = Me.f_primitiveLongSingleton.f_NUMBER_CHAR_ARRAY(framesPerSec - removeTens)
            Else
                Me.f_CHAR_ARRAY(1)(0) = Me.f_PLUS_CHAR
                Me.f_CHAR_ARRAY(1)(1) = Me.f_PLUS_CHAR
            End If
            Dim refreshesPerSec As Integer = CInt((Me.f_totalRefreshes \ totalTime))
            If refreshesPerSec < 10 Then
                Me.f_CHAR_ARRAY(3)(0) = Me.f_X_CHAR
                Me.f_CHAR_ARRAY(3)(1) = Me.f_primitiveLongSingleton.f_NUMBER_CHAR_ARRAY(refreshesPerSec)
            ElseIf refreshesPerSec < 100 Then
                Dim tens As Integer = refreshesPerSec \ 10
                Dim removeTens As Integer = tens * 10
                Me.f_CHAR_ARRAY(3)(0) = Me.f_primitiveLongSingleton.f_NUMBER_CHAR_ARRAY(refreshesPerSec \ 10)
                Me.f_CHAR_ARRAY(3)(1) = Me.f_primitiveLongSingleton.f_NUMBER_CHAR_ARRAY(refreshesPerSec - removeTens)
            Else
                Me.f_CHAR_ARRAY(3)(0) = Me.f_PLUS_CHAR
                Me.f_CHAR_ARRAY(3)(1) = Me.f_PLUS_CHAR
            End If
        End If
        Return Me.f_CHAR_ARRAY
        End Function
    

        Public Overridable Overloads Function toStringArray() As String()
        Dim totalTime As Long = Me.f_timeDelayHelper.getElapsed(Me.f_gameTickTimeDelayHelper.f_startTime)
        totalTime = (totalTime \ 10000)
        If totalTime > 0 Then
            Me.f_STRING_ARRAY(1) = JLong.toString(totalTime)
            Me.f_STRING_ARRAY(3) = JLong.toString(Me.f_totalFrames)
            Me.f_STRING_ARRAY(5) = JLong.toString(Me.f_totalFrames \ totalTime)
            Me.f_STRING_ARRAY(7) = JLong.toString(Me.f_totalRefreshes)
            Me.f_STRING_ARRAY(9) = JLong.toString(Me.f_totalRefreshes \ totalTime)
        Else
            Dim [string] As String = Me.f_EMPTY_STRING
            Me.f_STRING_ARRAY(1) = [string]
            Me.f_STRING_ARRAY(3) = [string]
            Me.f_STRING_ARRAY(5) = [string]
            Me.f_STRING_ARRAY(7) = [string]
            Me.f_STRING_ARRAY(9) = [string]
        End If
        Return Me.f_STRING_ARRAY
        End Function
    

        Public Overridable Overloads Function toStringAt(ByVal totalTime As Long) As String
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append(Me.f_STRING_ARRAY(0))
        stringBuffer.appendlong(totalTime)
        stringBuffer.append(Me.f_STRING_ARRAY(2))
        stringBuffer.appendlong(Me.f_totalFrames)
        stringBuffer.append(Me.f_STRING_ARRAY(4))
        stringBuffer.appendlong(Me.f_totalFrames \ totalTime)
        If Me.f_totalRefreshes > 0 Then
            stringBuffer.append(Me.f_STRING_ARRAY(6))
            stringBuffer.appendlong(Me.f_totalRefreshes)
            stringBuffer.append(Me.f_STRING_ARRAY(8))
            stringBuffer.appendlong(Me.f_totalRefreshes \ totalTime)
            stringBuffer.append(CommonSeps.getInstance().f_NEW_LINE)
        End If
        Return JR.toString(stringBuffer)
        End Function
    

        Public Overrides Function ToString() As String
        Dim totalTime As Long = Me.f_timeDelayHelper.getElapsed(Me.f_gameTickTimeDelayHelper.f_startTime)
        totalTime = (totalTime \ 1000)
        If totalTime > 0 Then
            Return Me.toStringAt(totalTime)
        Else
            Return Me.f_NOT
        End If
        End Function
    End Class

End Namespace

