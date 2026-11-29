' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

'
' AllBinary Open License Version 1
' Copyright (c) 2009 AllBinary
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

    Public Class TrackballGameInputMotionEventProcessor
        Inherits MotionEventProcessor
        Public f_logUtil As LogUtil
        Public f_listener As SingleKeyPressGameKeyFromMotionGestureEventListener
        Public f_commonStrings As CommonStrings
        Public Shared f_PROCESSOR As TrackballGameInputMotionEventProcessor

        Shared Sub New()
            TrackballGameInputMotionEventProcessor.f_PROCESSOR = New TrackballGameInputMotionEventProcessor()
        End Sub

        Private Sub jfields_TrackballGameInputMotionEventProcessor()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_listener = New SingleKeyPressGameKeyFromMotionGestureEventListener()
            Me.f_commonStrings = CommonStrings.getInstance()
        End Sub
    

        Public Shared Overloads Function getInstance() As TrackballGameInputMotionEventProcessor
        Return TrackballGameInputMotionEventProcessor.f_PROCESSOR
        End Function
    

        Public Sub New()
            Me.jfields_TrackballGameInputMotionEventProcessor()
        End Sub
    

        Public Overloads Overrides Sub process(ByVal motionEvent As MotionEvent)
        Try
            Dim x As Single = motionEvent.getX()
            Dim y As Single = motionEvent.getY()
            If x < 0 Then
                Me.f_listener.onCompleteMotionGestureInputEvent(LeftTrackballInputToGameKeyEventAction.getInstance())
            ElseIf x > 0 Then
                Me.f_listener.onCompleteMotionGestureInputEvent(RightTrackballInputToGameKeyEventAction.getInstance())
            End If
            If y < 0 Then
                Me.f_listener.onCompleteMotionGestureInputEvent(UpTrackballInputToGameKeyEventAction.getInstance())
            ElseIf y > 0 Then
                Me.f_listener.onCompleteMotionGestureInputEvent(DownTrackballInputToGameKeyEventAction.getInstance())
            End If
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, Me.f_commonStrings.f_PROCESS, e)
            Else
                Throw
            End If
        End Try
        End Sub
    End Class

End Namespace

