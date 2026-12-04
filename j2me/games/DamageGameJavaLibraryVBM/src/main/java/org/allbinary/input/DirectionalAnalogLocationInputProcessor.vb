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

    Public Class DirectionalAnalogLocationInputProcessor
        Inherits AnalogLocationInputProcessor
        Implements GameKeyEventSourceInterface
        Public f_logUtil As LogUtil
        Public f_inputProcessorArray As GameInputProcessor()
        Public f_gameKeyFactory As GameKeyFactory
        Public f_leftGameKeyEvent As GameKeyEvent
        Public f_rightGameKeyEvent As GameKeyEvent
        Public f_upGameKeyEvent As GameKeyEvent
        Public f_downGameKeyEvent As GameKeyEvent
        Public f_leftTriggerGameKeyEvent As GameKeyEvent
        Public f_rightTriggerGameKeyEvent As GameKeyEvent

        Private Sub jfields_DirectionalAnalogLocationInputProcessor()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_gameKeyFactory = GameKeyFactory.getInstance()
            Me.f_leftGameKeyEvent = GameKeyEvent.f_NONE
            Me.f_rightGameKeyEvent = GameKeyEvent.f_NONE
            Me.f_upGameKeyEvent = GameKeyEvent.f_NONE
            Me.f_downGameKeyEvent = GameKeyEvent.f_NONE
            Me.f_leftTriggerGameKeyEvent = GameKeyEvent.f_NONE
            Me.f_rightTriggerGameKeyEvent = GameKeyEvent.f_NONE
        End Sub
    

        Public Sub New(ByVal inputProcessorArray As GameInputProcessor())
            Me.jfields_DirectionalAnalogLocationInputProcessor()
        Me.f_inputProcessorArray = inputProcessorArray
        Try
            Me.f_leftGameKeyEvent = GameKeyEventFactory.getInstance().getInstanceForInput(Me, Me.f_gameKeyFactory.f_LEFT)
            Me.f_rightGameKeyEvent = GameKeyEventFactory.getInstance().getInstanceForInput(Me, Me.f_gameKeyFactory.f_RIGHT)
            Me.f_upGameKeyEvent = GameKeyEventFactory.getInstance().getInstanceForInput(Me, Me.f_gameKeyFactory.f_UP)
            Me.f_downGameKeyEvent = GameKeyEventFactory.getInstance().getInstanceForInput(Me, Me.f_gameKeyFactory.f_DOWN)
            Me.f_leftTriggerGameKeyEvent = GameKeyEventFactory.getInstance().getInstanceForInput(Me, Me.f_gameKeyFactory.f_KEY_NUM0)
            Me.f_rightTriggerGameKeyEvent = GameKeyEventFactory.getInstance().getInstanceForInput(Me, Me.f_gameKeyFactory.f_KEY_NUM5)
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
            Me.f_logUtil.put(commonStrings_.f_EXCEPTION, Me, commonStrings_.f_CONSTRUCTOR, e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overloads Overrides Sub process(ByVal allbinaryLayerManager_ As AllBinaryLayerManager, ByVal analogLocationInput_ As AnalogLocationInput)
        Try
            Dim customGPoint_ As CustomGPoint = Nothing
            customGPoint_ = analogLocationInput_.getCustomGPoint()
            Dim x As Integer = customGPoint_.getX()
            Dim y As Integer = customGPoint_.getY()
            Dim leftTrigger As Integer = analogLocationInput_.getLeftTrigger()
            Dim rightTrigger As Integer = analogLocationInput_.getRightTrigger()
            If x < 0 Then
                Me.f_inputProcessorArray(Me.f_leftGameKeyEvent.getKey()).processAnalog(allbinaryLayerManager_, Me.f_leftGameKeyEvent, x)
            ElseIf x > 0 Then
                Me.f_inputProcessorArray(Me.f_rightGameKeyEvent.getKey()).processAnalog(allbinaryLayerManager_, Me.f_rightGameKeyEvent, x)
            End If
            If y < 0 Then
                Me.f_inputProcessorArray(Me.f_downGameKeyEvent.getKey()).processAnalog(allbinaryLayerManager_, Me.f_downGameKeyEvent, y)
            ElseIf y > 0 Then
                Me.f_inputProcessorArray(Me.f_upGameKeyEvent.getKey()).processAnalog(allbinaryLayerManager_, Me.f_upGameKeyEvent, y)
            End If
            If leftTrigger > 0 Then
                Me.f_inputProcessorArray(Me.f_leftTriggerGameKeyEvent.getKey()).processAnalog(allbinaryLayerManager_, Me.f_leftTriggerGameKeyEvent, leftTrigger)
            End If
            If rightTrigger > 0 Then
                Me.f_inputProcessorArray(Me.f_rightTriggerGameKeyEvent.getKey()).processAnalog(allbinaryLayerManager_, Me.f_rightTriggerGameKeyEvent, rightTrigger)
            End If
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
            Me.f_logUtil.put("Unable to process analog input", Me, commonStrings_.f_PROCESS, e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Function getSourceId() As Integer
        Return 0
        End Function

        Private Function jimpl_GameKeyEventSourceInterface_getSourceId_1() As Integer Implements GameKeyEventSourceInterface.getSourceId
            Return Me.getSourceId()
        End Function
    End Class

End Namespace

