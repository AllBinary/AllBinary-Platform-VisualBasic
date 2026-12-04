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

    Public Class GameInputMotionEventProcessorAPI5
        Inherits BaseGameInputMotionEventProcessor
        Public f_logUtil As LogUtil
        Public f_displayInfo As DisplayInfoSingleton
        Public f_motionRecognizerArray As MotionRecognizer()
        Public f_TOTAL_MINUS_ONE As Integer
        Public Shared f_instance As Object

        Shared Sub New()
            GameInputMotionEventProcessorAPI5.f_instance = NullUtil.getInstance().f_NULL_OBJECT
        End Sub

        Private Sub jfields_GameInputMotionEventProcessorAPI5()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_displayInfo = DisplayInfoSingleton.getInstance()
        End Sub
    

        Public Shared Overloads Function getInstance() As GameInputMotionEventProcessorAPI5
        If JR.same(GameInputMotionEventProcessorAPI5.f_instance, NullUtil.getInstance().f_NULL_OBJECT) Then
            GameInputMotionEventProcessorAPI5.f_instance = New GameInputMotionEventProcessorAPI5()
        End If
        Return CType(GameInputMotionEventProcessorAPI5.f_instance, GameInputMotionEventProcessorAPI5)
        End Function
    

        Public Sub New()
            Me.jfields_GameInputMotionEventProcessorAPI5()
        Dim size As Integer = GameInputMotionInfoAPI5.getInstance().f_MAX_POINTERS
        Me.f_motionRecognizerArray = New AllMotionRecognizer((size) - 1) {}
        Me.f_TOTAL_MINUS_ONE = size
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Me.f_motionRecognizerArray(index) = New AllMotionRecognizer()
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        End Sub
    

        Public Overloads Function isValid(ByVal pointerId As Integer) As Boolean
        If pointerId > Me.f_TOTAL_MINUS_ONE Then
            Dim message As String = "Log that the pointer Ids are not what would be expected or Android has more than what I set my stuff to support pointerId: "
            ForcedLogUtil.log(JR.str(message) & JR.str(pointerId), Me)
            Return False
        Else
            Return True
        End If
        End Function
    

        Public Overloads Overrides Sub process(ByVal motionEvent As MotionEvent)
        Try
            Dim action As Integer = motionEvent.getAction()
            Dim total As Integer = Me.f_motionRecognizerArray.Length
            If total > motionEvent.getPointerCount() Then
                total = motionEvent.getPointerCount()
            Else
                Dim message As String = "Log that Android has more pointers than I have expected so increase it motionEvent.getPointerCount(): "
                ForcedLogUtil.log(JR.str(message) & JR.str(motionEvent.getPointerCount()), Me)
            End If
            Dim totalMinusOne As Integer = total - 1
            If action = MotionEvent.f_ACTION_DOWN Then
                If True Then
                Dim pointerIndex As Integer = totalMinusOne
                Do While pointerIndex >= 0
                    Dim pointerId As Integer = motionEvent.getPointerId(pointerIndex)
                    If Me.isValid(pointerId) Then
                        Dim scalableListener_ As ScalableListener = Me.f_displayInfo.getScalableListener()
                        Dim x As Integer = CInt(((motionEvent.getX(pointerIndex) - Me.f_displayInfo.getLeft()) / scalableListener_.getRatio(Me.f_displayInfo.getRatio())))
                        Dim y As Integer = CInt(((motionEvent.getY(pointerIndex) - Me.f_displayInfo.getTop()) / scalableListener_.getRatio(Me.f_displayInfo.getRatio())))
                        Me.f_motionRecognizerArray(pointerId).processStartMotionEvent(x, y, motionEvent.getDeviceId(), 0)
                    End If
                jcontinue4:
                    pointerIndex -= 1
                Loop
                End If
                jbreak4:
            ElseIf (action = MotionEvent.f_ACTION_UP) OrElse (action = MotionEvent.f_ACTION_CANCEL) Then
                If True Then
                Dim pointerIndex As Integer = totalMinusOne
                Do While pointerIndex >= 0
                    Dim pointerId As Integer = motionEvent.getPointerId(pointerIndex)
                    If Me.isValid(pointerId) Then
                        Dim scalableListener_ As ScalableListener = Me.f_displayInfo.getScalableListener()
                        Dim x As Integer = CInt(((motionEvent.getX(pointerIndex) - Me.f_displayInfo.getLeft()) / scalableListener_.getRatio(Me.f_displayInfo.getRatio())))
                        Dim y As Integer = CInt(((motionEvent.getY(pointerIndex) - Me.f_displayInfo.getTop()) / scalableListener_.getRatio(Me.f_displayInfo.getRatio())))
                        Me.f_motionRecognizerArray(pointerId).processEndMotionEvent(x, y, motionEvent.getDeviceId(), 0)
                    End If
                jcontinue3:
                    pointerIndex -= 1
                Loop
                End If
                jbreak3:
            ElseIf action = MotionEvent.f_ACTION_MOVE Then
                If True Then
                Dim pointerIndex As Integer = totalMinusOne
                Do While pointerIndex >= 0
                    Dim pointerId As Integer = motionEvent.getPointerId(pointerIndex)
                    If Me.isValid(pointerId) Then
                        Dim scalableListener_ As ScalableListener = Me.f_displayInfo.getScalableListener()
                        Dim x As Integer = CInt(((motionEvent.getX(pointerIndex) - Me.f_displayInfo.getLeft()) / scalableListener_.getRatio(Me.f_displayInfo.getRatio())))
                        Dim y As Integer = CInt(((motionEvent.getY(pointerIndex) - Me.f_displayInfo.getTop()) / scalableListener_.getRatio(Me.f_displayInfo.getRatio())))
                        Me.f_motionRecognizerArray(pointerId).processDraggedMotionEvent(x, y, motionEvent.getDeviceId(), 0)
                    End If
                jcontinue2:
                    pointerIndex -= 1
                Loop
                End If
                jbreak2:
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

