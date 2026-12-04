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

    Public Class GameKeyFromMotionGestureEventListener
        Inherits CompleteMotionGestureInputEventListener
        Public f_logUtil As LogUtil
        Public f_previousGameKeyEvent As GameKeyEvent

        Public Sub New()
            Me.jfields_GameKeyFromMotionGestureEventListener()
        End Sub

        Private Sub jfields_GameKeyFromMotionGestureEventListener()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_previousGameKeyEvent = GameKeyEvent.f_NONE
        End Sub
    

        Public Overloads Overrides Sub onEvent(ByVal eventObject As AllBinaryEventObject)
        ForcedLogUtil.log(EventStrings.getInstance().f_PERFORMANCE_MESSAGE, Me)
        End Sub
    

        Public Overloads Overrides Sub onCompleteMotionGestureInputEvent(ByVal completeMotionGestureInputEvent_ As CompleteMotionGestureInputEvent)
        Try
            Dim gameKeyCompleteMotionGestureInputEvent_ As GameKeyCompleteMotionGestureInputEvent = CType(completeMotionGestureInputEvent_, GameKeyCompleteMotionGestureInputEvent)
            Dim gameKeyEvent_ As GameKeyEvent = gameKeyCompleteMotionGestureInputEvent_.getGameKeyEvent()
            If Not JR.same(gameKeyEvent_, Me.f_previousGameKeyEvent) Then
                If Not JR.same(Me.f_previousGameKeyEvent, GameKeyEvent.f_NONE) Then
                    UpGameKeyEventHandler.getInstance().fireEvent(Me.f_previousGameKeyEvent)
                End If
                Me.f_previousGameKeyEvent = gameKeyEvent_
                If (gameKeyEvent_ IsNot Nothing) AndAlso (Not JR.same(gameKeyEvent_, GameKeyEvent.f_NONE)) Then
                    DownGameKeyEventHandler.getInstance().fireEvent(gameKeyEvent_)
                End If
            End If
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
            Me.f_logUtil.put(commonStrings_.f_EXCEPTION, Me, "onCompleteMotionGestureInputEvent", e)
            Else
                Throw
            End If
        End Try
        End Sub
    End Class

End Namespace

