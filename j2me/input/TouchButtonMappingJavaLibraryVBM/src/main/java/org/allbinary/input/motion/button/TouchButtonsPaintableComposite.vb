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

    Public Class TouchButtonsPaintableComposite
        Inherits ProcessPaintable
        Implements CompleteMotionGestureInputEventListenerInterface
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_inputMappingInterface As InputMappingInterface
        Public f_touchButtonsPaintable As TouchButtonsMappingPaintable
        Public f_timeHelper As TimeDelayHelper
        Public f_released As Boolean
        Public f_METHOD_NAME As String
        Public f_RELEASE As String
        Public f_FAST_REPEAT As String
        Public f_IGNORE As String

        Private Sub jfields_TouchButtonsPaintableComposite()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
            Me.f_timeHelper = New TimeDelayHelper(250)
            Me.f_released = True
            Me.f_METHOD_NAME = "onCompleteMotionGestureInputEvent"
            Me.f_RELEASE = "Ignoring: MotionGestureInput Release"
            Me.f_FAST_REPEAT = "Ignoring: MotionGestureInput Repeated To Quickly"
            Me.f_IGNORE = "Ignoring: Until Released"
        End Sub
    

        Public Sub New(ByVal inputMappingInterface As InputMappingInterface, ByVal basicColor As BasicColor)
            Me.jfields_TouchButtonsPaintableComposite()
        Me.f_inputMappingInterface = inputMappingInterface
        CompleteMotionGestureInputEventHandler.getInstance().addListenerInterface(Me)
        Me.f_touchButtonsPaintable = New TouchButtonsMappingPaintable(basicColor)
        End Sub
    

        Public Overridable Overloads Sub onEvent(ByVal eventObject As AllBinaryEventObject)
        ForcedLogUtil.log(EventStrings.getInstance().f_PERFORMANCE_MESSAGE, Me)
        End Sub
    

        Public Overridable Overloads Sub onCompleteMotionGestureInputEvent(ByVal completeMotionGestureInputEvent As CompleteMotionGestureInputEvent)
        Try
            Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, "onCompleteMotionGestureInputEvent")
            Dim touchMotionGestureFactory As TouchMotionGestureFactory = TouchMotionGestureFactory.getInstance()
            Dim gameKeyCompleteMotionGestureInputEvent As GameKeyCompleteMotionGestureInputEvent = CType(completeMotionGestureInputEvent, GameKeyCompleteMotionGestureInputEvent)
            Dim gameKey As GameKey = gameKeyCompleteMotionGestureInputEvent.getGameKey()
            Dim motionGestureInput As MotionGestureInput = completeMotionGestureInputEvent.getMotionGestureInput()
            If JR.same(motionGestureInput, touchMotionGestureFactory.f_RELEASED) Then
                Me.f_logUtil.putF(Me.f_RELEASE, Me, Me.f_METHOD_NAME)
                Me.f_released = True
                Return
            End If
            If (JR.same(motionGestureInput, TouchMotionGestureFactory.getInstance().f_NO_MOTION)) AndAlso (Not (Me.f_timeHelper.isTimeTNT())) Then
                Me.f_logUtil.putF(Me.f_FAST_REPEAT, Me, Me.f_METHOD_NAME)
                Return
            End If
            If Not (Me.f_released) Then
                Me.f_logUtil.putF(Me.f_IGNORE, Me, Me.f_METHOD_NAME)
                Return
            End If
            Me.f_released = False
            Me.f_logUtil.putF(JR.toString(New StringMaker().append("GameKey: ").append(StringUtil.getInstance().toString(gameKey)).append(" MotionGestureInput: ").append(StringUtil.getInstance().toString(motionGestureInput))), Me, Me.f_METHOD_NAME)
            Me.f_inputMappingInterface.processInputMapping(gameKey, motionGestureInput)
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, Me.f_METHOD_NAME, e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overloads Overrides Sub process()
        CompleteMotionGestureInputEventHandler.getInstance().removeListener(Me)
        End Sub

        Private Sub jimpl_CompleteMotionGestureInputEventListenerInterface_onCompleteMotionGestureInputEvent_1(ByVal jp0 As CompleteMotionGestureInputEvent) Implements CompleteMotionGestureInputEventListenerInterface.onCompleteMotionGestureInputEvent
            Me.onCompleteMotionGestureInputEvent(jp0)
        End Sub

        Private Sub jimpl_EventListenerInterface_onEvent_1(ByVal jp0 As AllBinaryEventObject) Implements EventListenerInterface.onEvent
            Me.onEvent(jp0)
        End Sub
    End Class

End Namespace

