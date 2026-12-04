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

    Public Class SingleKeyPressGameKeyFromMotionGestureEventListener
        Inherits CompleteMotionGestureInputEventListener
        Public f_logUtil As LogUtil

        Public Sub New()
            Me.jfields_SingleKeyPressGameKeyFromMotionGestureEventListener()
        End Sub

        Private Sub jfields_SingleKeyPressGameKeyFromMotionGestureEventListener()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Overloads Overrides Sub onEvent(ByVal eventObject As AllBinaryEventObject)
        ForcedLogUtil.log(EventStrings.getInstance().f_PERFORMANCE_MESSAGE, Me)
        End Sub
    

        Public Overloads Overrides Sub onCompleteMotionGestureInputEvent(ByVal completeMotionGestureInputEvent_ As CompleteMotionGestureInputEvent)
        Try
            Dim gameKeyCompleteMotionGestureInputEvent_ As GameKeyCompleteMotionGestureInputEvent = CType(completeMotionGestureInputEvent_, GameKeyCompleteMotionGestureInputEvent)
            Dim gameKeyEvent_ As GameKeyEvent = gameKeyCompleteMotionGestureInputEvent_.getGameKeyEvent()
            PressGameKeyEventHandler.getInstance().fireEvent(gameKeyEvent_)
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

