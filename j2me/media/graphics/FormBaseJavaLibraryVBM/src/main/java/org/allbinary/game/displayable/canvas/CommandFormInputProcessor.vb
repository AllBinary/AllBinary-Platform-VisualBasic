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

    Public Class CommandFormInputProcessor
        Inherits BasicMenuInputProcessor
        Public f_MOTION_GESTURE_SOURCE_ID As Integer
        Public f_CLICK_DELAY As Integer
        Public f_clickTimeHelper As TimeDelayHelper
        Public f_DOUBLE_CLICK_DELAY As Integer
        Public f_doubleClickTimeHelper As TimeDelayHelper
        Public f_isSingleKeyProcessing As Boolean
        Public f_form As ScrollSelectionForm
        Public f_hasPressed As Boolean
        Public f_PROCESS_COMMAND As String
        Public f_NAME_LABEL As String

        Private Sub jfields_CommandFormInputProcessor()
            Me.f_MOTION_GESTURE_SOURCE_ID = GameKeyEventFactory.getInstance().f_MOTION_GESTURE_SOURCE_ID
            Me.f_CLICK_DELAY = 150
            Me.f_clickTimeHelper = New TimeDelayHelper(Me.f_CLICK_DELAY)
            Me.f_DOUBLE_CLICK_DELAY = 1200
            Me.f_doubleClickTimeHelper = New TimeDelayHelper(Me.f_DOUBLE_CLICK_DELAY)
            Me.f_isSingleKeyProcessing = InputFeatureFactory.getInstance().isSingleKeyProcessing()
            Me.f_hasPressed = False
            Me.f_PROCESS_COMMAND = "processCommand"
            Me.f_NAME_LABEL = " ScrollSelectionForm: "
        End Sub
    

        Public Sub New(ByVal gameKeyEventList As BasicArrayList, ByVal playerInputId As Integer, ByVal gameCanvas As MyCanvas, ByVal form As ScrollSelectionForm)
            MyBase.New(gameKeyEventList, playerInputId, gameCanvas)
            Me.jfields_CommandFormInputProcessor()
        
        Me.f_form = form
        End Sub
    

        Public Overridable Overloads Function processInput(ByVal key As Integer) As Integer
        If (((key = Canvas.f_LEFT) OrElse (key = Canvas.f_RIGHT)) OrElse (key = Canvas.f_UP)) OrElse (key = Canvas.f_DOWN) Then
            PrimaryPlayerQueueFactory.getInstance().add(SelectSound.getInstance())
            Me.f_form.processInputKey(key)
            Return 1
        ElseIf key = Canvas.f_FIRE Then
            PrimaryPlayerQueueFactory.getInstance().add(SelectSound.getInstance())
            Return Me.processCommand()
        End If
        Return 0
        End Function
    

        Public Overloads Function processCommand() As Integer
        Dim commandCurrentSelectionForm_ As CommandCurrentSelectionForm = CType(Me.f_form, CommandCurrentSelectionForm)
        Dim command_ As Command = commandCurrentSelectionForm_.getSelectedCommand()
        Me.f_logUtil.putF(JR.toString(command_), Me, Me.f_PROCESS_COMMAND)
        Dim features_ As Features = Features.getInstance()
        Dim openGLFeatureFactory_ As OpenGLFeatureFactory = OpenGLFeatureFactory.getInstance()
        If (SWTUtil.f_isSWT AndAlso features_.isFeature(openGLFeatureFactory_.f_OPENGL)) AndAlso (Not JR.same(command_, GameCommandsFactory.getInstance().f_EXIT_COMMAND)) Then
            Call New CommandRunnable(Me, command_).run()
        Else
            PrimaryThreadPool.getInstance().runTask(New CommandRunnable(Me, command_))
        End If
        If JR.same(command_, GameCommandsFactory.getInstance().f_QUIT_COMMAND) Then
            Return -1
        Else
            Return 1
        End If
        End Function
    

        Public Overloads Overrides Function processInputList() As Integer
        Try
            Dim motionInputsIndex As Integer = Me.processMotionInputs()
            Dim list As BasicArrayList = Me.getGameKeyEventList()
            Dim size As Integer = list.size()
            Dim key As Integer = 0
            Dim gameKeyEvent_ As GameKeyEvent = Nothing
            If True Then
            Dim index As Integer = 0
            Do While index < size
                gameKeyEvent_ = CType(list.f_objectArray(index), GameKeyEvent)
                key = gameKeyEvent_.getKey()
                If gameKeyEvent_.getSourceId() <> Me.f_MOTION_GESTURE_SOURCE_ID Then
                    If Me.processInput(key) = 1 Then
                        GoTo jbreak1
                    End If
                End If
            jcontinue1:
                index += 1
            Loop
            End If
            jbreak1:
            Me.clear()
            If (size > 0) OrElse (motionInputsIndex >= 0) Then
                Return 1
            Else
                Return -1
            End If
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, Me.f_gameInputStrings.f_PROCESS_INPUT, e)
            Return -1
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Function processMotionInputs() As Integer
        Dim lastIndex As Integer = Me.f_motionGestureEventList.size() - 1
        If lastIndex >= 0 Then
            Dim motionGestureEvent_ As MotionGestureEvent = CType(Me.f_motionGestureEventList.f_objectArray(lastIndex), MotionGestureEvent)
            Me.processMotionInput(motionGestureEvent_)
        End If
        Me.f_motionGestureEventList.clear()
        Return lastIndex
        End Function
    

        Public Overridable Overloads Sub processMotionInput(ByVal motionGestureEvent_ As MotionGestureEvent)
        Dim touchMotionGestureFactory_ As TouchMotionGestureFactory = TouchMotionGestureFactory.getInstance()
        Dim motionGestureInput_ As MotionGestureInput = motionGestureEvent_.getMotionGesture()
        If JR.same(motionGestureInput_, touchMotionGestureFactory_.f_RELEASED) Then
            Dim point As GPoint = motionGestureEvent_.getCurrentPoint()
            If Me.f_form.isInForm(point) Then
                Dim index As Integer = Me.f_form.getSelectedIndexForPoint(point)
                If index <> (-1) Then
                    PrimaryPlayerQueueFactory.getInstance().add(SelectSound.getInstance())
                    If index = Me.f_form.getSelectedIndex() Then
                        If Me.f_clickTimeHelper.isTimeTNT() Then
                            Me.processCommand()
                        End If
                    Else
                        Me.f_form.setSelectedIndex(index)
                    End If
                Else
                End If
            End If
            If Me.f_hasPressed Then
                If Not (Me.f_doubleClickTimeHelper.isTimeTNT()) Then
                    Me.f_logUtil.putF("Double Press", Me, Me.f_gameInputStrings.f_PROCESS_MOTION_INPUT)
                    Me.processCommand()
                End If
                Me.f_doubleClickTimeHelper.f_delay = Me.f_DOUBLE_CLICK_DELAY
                Me.f_doubleClickTimeHelper.setStartTimeTNT()
            End If
            Me.f_hasPressed = False
        ElseIf JR.same(motionGestureInput_, touchMotionGestureFactory_.f_PRESSED) Then
            Me.f_doubleClickTimeHelper.f_delay = 0
            Me.f_hasPressed = True
        End If
        End Sub
    

        Public Overrides Function ToString() As String
        Return JR.toString(New StringMaker().append(MyBase.ToString()).append(Me.f_NAME_LABEL).append(JR.toString(Me.f_form)))
        End Function
    End Class

End Namespace

