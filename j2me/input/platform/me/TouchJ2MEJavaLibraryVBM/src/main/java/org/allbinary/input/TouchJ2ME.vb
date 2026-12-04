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

    Public Class TouchJ2ME
        Public f_logUtil As LogUtil
        Public f_DEVICE_ID As Integer
        Public f_motionRecognizer As AllMotionRecognizer

        Private Sub jfields_TouchJ2ME()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_DEVICE_ID = 0
            Me.f_motionRecognizer = New AllMotionRecognizer()
        End Sub
    

        Public Sub New()
            Me.jfields_TouchJ2ME()
        Dim motionGesturesHandler As BasicMotionGesturesHandler = Me.f_motionRecognizer.getMotionGestureRecognizer().getMotionGesturesHandler()
        motionGesturesHandler.addListenerInterface(New GameMotionGestureListener(MotionGestureReceiveInterfaceFactory.getInstance()))
        End Sub
    

        Public Overridable Overloads Sub pointerDragged(ByVal x As Integer, ByVal y As Integer)
        Try
            Me.f_motionRecognizer.processDraggedMotionEvent(x, y, Me.f_DEVICE_ID, 0)
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
            Me.f_logUtil.put(commonStrings_.f_EXCEPTION, Me, "pointerDragged", e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Sub pointerPressed(ByVal x As Integer, ByVal y As Integer)
        Try
            Me.f_motionRecognizer.processStartMotionEvent(x, y, Me.f_DEVICE_ID, 0)
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
            Me.f_logUtil.put(commonStrings_.f_EXCEPTION, Me, "pointerPressed", e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Sub pointerReleased(ByVal x As Integer, ByVal y As Integer)
        Try
            Me.f_motionRecognizer.processEndMotionEvent(x, y, Me.f_DEVICE_ID, 0)
        Catch jex3 As System.Exception
            Dim jt3 As Object = JR.throwable(jex3)
            If TypeOf jt3 Is JException Then
                Dim e As JException = jt3
            Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
            Me.f_logUtil.put(commonStrings_.f_EXCEPTION, Me, "pointerReleased", e)
            Else
                Throw
            End If
        End Try
        End Sub
    End Class

End Namespace

