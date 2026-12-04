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

    Public Class ReleaseControlledMotionGestureListener
        Implements MotionGestureEventListener
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_currentMotionGesture As MotionGestureInput
        Public f_isMouseGestureOccurring As Boolean
        Public f_motionGestureCollection As BasicArrayList
        Public f_signed As CompleteMotionGestureListenerInterface

        Private Sub jfields_ReleaseControlledMotionGestureListener()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
            Me.f_currentMotionGesture = TouchMotionGestureFactory.getInstance().f_NO_MOTION
            Me.f_isMouseGestureOccurring = False
            Me.f_motionGestureCollection = New BasicArrayListD()
        End Sub
    

        Public Sub New(ByVal signed As CompleteMotionGestureListenerInterface)
            Me.jfields_ReleaseControlledMotionGestureListener()
        Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, Me.f_commonStrings.f_CONSTRUCTOR)
        Me.f_signed = signed
        End Sub
    

        Public Overridable Overloads Sub onEvent(ByVal eventObject As AllBinaryEventObject)
        ForcedLogUtil.log(Me.f_commonStrings.f_NOT_IMPLEMENTED, Me)
        End Sub
    

        Public Overridable Overloads Sub onUpMotionGestureEvent(ByVal ev As MotionGestureEvent)
        Me.onMotionGestureEvent(ev)
        End Sub
    

        Public Overridable Overloads Sub onDownMotionGestureEvent(ByVal ev As MotionGestureEvent)
        Me.onMotionGestureEvent(ev)
        End Sub
    

        Public Overridable Overloads Sub onLeftMotionGestureEvent(ByVal ev As MotionGestureEvent)
        Me.onMotionGestureEvent(ev)
        End Sub
    

        Public Overridable Overloads Sub onRightMotionGestureEvent(ByVal ev As MotionGestureEvent)
        Me.onMotionGestureEvent(ev)
        End Sub
    

        Public Overridable Overloads Sub onDiagonalDownRightMotionGestureEvent(ByVal ev As MotionGestureEvent)
        Me.onMotionGestureEvent(ev)
        End Sub
    

        Public Overridable Overloads Sub onDiagonalDownLeftMotionGestureEvent(ByVal ev As MotionGestureEvent)
        Me.onMotionGestureEvent(ev)
        End Sub
    

        Public Overridable Overloads Sub onDiagonalUpRightMotionGestureEvent(ByVal ev As MotionGestureEvent)
        Me.onMotionGestureEvent(ev)
        End Sub
    

        Public Overridable Overloads Sub onDiagonalUpLeftMotionGestureEvent(ByVal ev As MotionGestureEvent)
        Me.onMotionGestureEvent(ev)
        End Sub
    

        Public Overridable Overloads Sub onPressedMotionGestureEvent(ByVal ev As MotionGestureEvent)
        Me.f_isMouseGestureOccurring = True
        Me.f_currentMotionGesture = TouchMotionGestureFactory.getInstance().f_NO_MOTION
        Me.onMotionGestureEvent(ev)
        End Sub
    

        Public Overridable Overloads Sub onScrolledMotionGestureEvent(ByVal motionGestureEvent_ As MotionGestureEvent)
        End Sub
    

        Public Overridable Overloads Sub released(ByVal ev As MotionGestureEvent)
        Try
            If Me.f_isMouseGestureOccurring = False Then
            Return
            End If
            Me.f_isMouseGestureOccurring = False
            Me.f_signed.onMotionGestureCompleted(Me.f_motionGestureCollection)
            Me.f_motionGestureCollection.clear()
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Me.f_logUtil.put(JR.toString(New StringMaker().append(Me.f_commonStrings.f_EXCEPTION_LABEL).append(StringUtil.getInstance().toString(ev.getMotionGesture()))), Me, "release", e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Sub onMotionGestureEvent(ByVal ev As MotionGestureEvent)
        If Me.f_isMouseGestureOccurring = False Then
        Return
        End If
        Dim motionGestureInput_ As MotionGestureInput = ev.getMotionGesture()
        If JR.same(motionGestureInput_, TouchMotionGestureFactory.getInstance().f_PRESSED) Then
            Me.onPressedMotionGestureEvent(ev)
        ElseIf JR.same(motionGestureInput_, TouchMotionGestureFactory.getInstance().f_RELEASED) Then
            Me.released(ev)
        Else
            If Not JR.same(Me.f_currentMotionGesture, motionGestureInput_) Then
                Me.f_currentMotionGesture = motionGestureInput_
                Me.f_motionGestureCollection.add(ev.getMotionGesture())
            End If
        End If
        End Sub

        Private Sub jimpl_MotionGestureEventListener_onPressedMotionGestureEvent_1(ByVal jp0 As MotionGestureEvent) Implements MotionGestureEventListener.onPressedMotionGestureEvent
            Me.onPressedMotionGestureEvent(jp0)
        End Sub

        Private Sub jimpl_MotionGestureEventListener_onUpMotionGestureEvent_2(ByVal jp0 As MotionGestureEvent) Implements MotionGestureEventListener.onUpMotionGestureEvent
            Me.onUpMotionGestureEvent(jp0)
        End Sub

        Private Sub jimpl_MotionGestureEventListener_onDownMotionGestureEvent_3(ByVal jp0 As MotionGestureEvent) Implements MotionGestureEventListener.onDownMotionGestureEvent
            Me.onDownMotionGestureEvent(jp0)
        End Sub

        Private Sub jimpl_MotionGestureEventListener_onLeftMotionGestureEvent_4(ByVal jp0 As MotionGestureEvent) Implements MotionGestureEventListener.onLeftMotionGestureEvent
            Me.onLeftMotionGestureEvent(jp0)
        End Sub

        Private Sub jimpl_MotionGestureEventListener_onRightMotionGestureEvent_5(ByVal jp0 As MotionGestureEvent) Implements MotionGestureEventListener.onRightMotionGestureEvent
            Me.onRightMotionGestureEvent(jp0)
        End Sub

        Private Sub jimpl_MotionGestureEventListener_onDiagonalDownRightMotionGestureEvent_6(ByVal jp0 As MotionGestureEvent) Implements MotionGestureEventListener.onDiagonalDownRightMotionGestureEvent
            Me.onDiagonalDownRightMotionGestureEvent(jp0)
        End Sub

        Private Sub jimpl_MotionGestureEventListener_onDiagonalDownLeftMotionGestureEvent_7(ByVal jp0 As MotionGestureEvent) Implements MotionGestureEventListener.onDiagonalDownLeftMotionGestureEvent
            Me.onDiagonalDownLeftMotionGestureEvent(jp0)
        End Sub

        Private Sub jimpl_MotionGestureEventListener_onDiagonalUpRightMotionGestureEvent_8(ByVal jp0 As MotionGestureEvent) Implements MotionGestureEventListener.onDiagonalUpRightMotionGestureEvent
            Me.onDiagonalUpRightMotionGestureEvent(jp0)
        End Sub

        Private Sub jimpl_MotionGestureEventListener_onDiagonalUpLeftMotionGestureEvent_9(ByVal jp0 As MotionGestureEvent) Implements MotionGestureEventListener.onDiagonalUpLeftMotionGestureEvent
            Me.onDiagonalUpLeftMotionGestureEvent(jp0)
        End Sub

        Private Sub jimpl_MotionGestureEventListener_released_10(ByVal jp0 As MotionGestureEvent) Implements MotionGestureEventListener.released
            Me.released(jp0)
        End Sub

        Private Sub jimpl_BaseMotionGestureEventListener_onMotionGestureEvent_1(ByVal jp0 As MotionGestureEvent) Implements BaseMotionGestureEventListener.onMotionGestureEvent
            Me.onMotionGestureEvent(jp0)
        End Sub

        Private Sub jimpl_BaseMotionGestureEventListener_onScrolledMotionGestureEvent_2(ByVal jp0 As MotionGestureEvent) Implements BaseMotionGestureEventListener.onScrolledMotionGestureEvent
            Me.onScrolledMotionGestureEvent(jp0)
        End Sub

        Private Sub jimpl_EventListenerInterface_onEvent_1(ByVal jp0 As AllBinaryEventObject) Implements EventListenerInterface.onEvent
            Me.onEvent(jp0)
        End Sub
    End Class

End Namespace

