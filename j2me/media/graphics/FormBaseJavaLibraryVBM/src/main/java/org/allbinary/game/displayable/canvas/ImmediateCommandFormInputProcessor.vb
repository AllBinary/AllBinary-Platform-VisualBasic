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

    Public Class ImmediateCommandFormInputProcessor
        Inherits CommandFormInputProcessor
        Public f_timeHelper As TimeDelayHelper
        Public f_gameCommandCanvas As GameCommandCanvas

        Private Sub jfields_ImmediateCommandFormInputProcessor()
            Me.f_timeHelper = New TimeDelayHelper(25)
        End Sub
    

        Public Sub New(ByVal gameKeyEventList As BasicArrayList, ByVal playerInputId As Integer, ByVal gameCommandCanvas_ As GameCommandCanvas, ByVal form As ScrollSelectionForm)
            MyBase.New(gameKeyEventList, playerInputId, gameCommandCanvas_, form)
            Me.jfields_ImmediateCommandFormInputProcessor()
        
        Me.f_gameCommandCanvas = gameCommandCanvas_
        End Sub
    

        Public Overloads Overrides Sub onPressGameKeyEvent(ByVal gameKeyEvent_ As GameKeyEvent)
        Try
            MyBase.onPressGameKeyEvent(gameKeyEvent_)
            If Me.f_timeHelper.isTimeTNT() Then
                Me.processInputList()
                Me.f_gameCommandCanvas.f_repaintBehavior.onChangeRepaint(Me.getCanvas())
            End If
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, Me.f_gameInputStrings.f_ON_PRESS_GAME_KEY, e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overloads Overrides Sub onDownGameKeyEvent(ByVal gameKeyEvent_ As GameKeyEvent)
        Try
            MyBase.onDownGameKeyEvent(gameKeyEvent_)
            If Me.f_timeHelper.isTimeTNT() Then
                Me.processInputList()
                Me.f_gameCommandCanvas.f_repaintBehavior.onChangeRepaint(Me.getCanvas())
            End If
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, Me.f_gameInputStrings.f_ON_DOWN_GAME_KEY, e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overloads Overrides Sub onUpGameKeyEvent(ByVal gameKeyEvent_ As GameKeyEvent)
        Try
            MyBase.onUpGameKeyEvent(gameKeyEvent_)
            If Me.f_timeHelper.isTimeTNT() Then
                Me.processInputList()
                Me.f_gameCommandCanvas.f_repaintBehavior.onChangeRepaint(Me.getCanvas())
            End If
        Catch jex3 As System.Exception
            Dim jt3 As Object = JR.throwable(jex3)
            If TypeOf jt3 Is JException Then
                Dim e As JException = jt3
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, Me.f_gameInputStrings.f_ON_UP_GAME_KEY, e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overloads Overrides Sub onMotionGestureEvent(ByVal motionGestureEvent_ As MotionGestureEvent)
        Try
            MyBase.onMotionGestureEvent(motionGestureEvent_)
            If Me.f_timeHelper.isTimeTNT() Then
                Me.processInputList()
                Me.f_gameCommandCanvas.f_repaintBehavior.onChangeRepaint(Me.getCanvas())
            End If
        Catch jex4 As System.Exception
            Dim jt4 As Object = JR.throwable(jex4)
            If TypeOf jt4 Is JException Then
                Dim e As JException = jt4
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "onMotionGestureEvent", e)
            Else
                Throw
            End If
        End Try
        End Sub
    End Class

End Namespace

