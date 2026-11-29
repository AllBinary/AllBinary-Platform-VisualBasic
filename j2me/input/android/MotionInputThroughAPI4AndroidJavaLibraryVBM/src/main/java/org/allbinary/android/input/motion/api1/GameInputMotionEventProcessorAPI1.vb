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

    Public Class GameInputMotionEventProcessorAPI1
        Inherits BaseGameInputMotionEventProcessor
        Public f_logUtil As LogUtil
        Public f_motionRecognizer As MotionRecognizer
        Public Shared f_instance As Object

        Shared Sub New()
            GameInputMotionEventProcessorAPI1.f_instance = NullUtil.getInstance().f_NULL_OBJECT
        End Sub

        Private Sub jfields_GameInputMotionEventProcessorAPI1()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_motionRecognizer = New AllMotionRecognizer()
        End Sub
    

        Public Shared Overloads Function getInstance() As GameInputMotionEventProcessorAPI1
        If JR.same(GameInputMotionEventProcessorAPI1.f_instance, NullUtil.getInstance().f_NULL_OBJECT) Then
            GameInputMotionEventProcessorAPI1.f_instance = New GameInputMotionEventProcessorAPI1()
        End If
        Return CType(GameInputMotionEventProcessorAPI1.f_instance, GameInputMotionEventProcessorAPI1)
        End Function
    

        Public Sub New()
            Me.jfields_GameInputMotionEventProcessorAPI1()
        End Sub
    

        Public Overloads Overrides Sub process(ByVal motionEvent As MotionEvent)
        Try
            Dim x As Integer = CInt(motionEvent.getX())
            Dim y As Integer = CInt(motionEvent.getY())
            Dim action As Integer = motionEvent.getAction()
            If action = MotionEvent.f_ACTION_DOWN Then
                Me.f_motionRecognizer.processStartMotionEvent(x, y, motionEvent.getDeviceId(), 0)
            ElseIf (action = MotionEvent.f_ACTION_UP) OrElse (action = MotionEvent.f_ACTION_CANCEL) Then
                Me.f_motionRecognizer.processEndMotionEvent(x, y, motionEvent.getDeviceId(), 0)
            ElseIf action = MotionEvent.f_ACTION_MOVE Then
                Me.f_motionRecognizer.processDraggedMotionEvent(x, y, motionEvent.getDeviceId(), 0)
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

