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

    Public Class PreGameSelectionGameInputProcessor
        Inherits Processor
        Implements GameInputProcessorInterface, PlayerGameInputCompositeInterface
        Public f_logUtil As LogUtil
        Public f_gameCanvas As AllBinaryGameCanvas
        Public f_preGameSelectorPaintable As PreGameSelectorPaintable
        Public f_inputTimeHelper As TimeDelayHelper
        Public f_nextGameState As GameState
        Public f_playerGameInput As PlayerGameInput
        Public f_lockedIndex As Integer
        Public f_abRunnable As ABRunnable

        Private Sub jfields_PreGameSelectionGameInputProcessor()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_inputTimeHelper = New TimeDelayHelper(650)
            Me.f_abRunnable = New PreGameSelectionRunnable(Me)
        End Sub
    

        Public Sub New(ByVal gameCanvas As AllBinaryGameCanvas, ByVal preGameSelectorPaintable_ As PreGameSelectorPaintable, ByVal nextGameState As GameState, ByVal lockedIndex As Integer)
            Me.jfields_PreGameSelectionGameInputProcessor()
        Me.f_gameCanvas = gameCanvas
        Me.f_preGameSelectorPaintable = preGameSelectorPaintable_
        Me.f_nextGameState = nextGameState
        Me.f_playerGameInput = New GameInputProcessorComposite("Pre Game Selection", Me)
        Me.f_lockedIndex = lockedIndex
        End Sub
    

        Public Overloads Overrides Sub process()
        Me.getPlayerGameInput().update()
        End Sub
    

        Public Overridable Overloads Sub onInput(ByVal list As BasicArrayList)
        Dim size As Integer = list.size()
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Dim anyType As Object = list.[get](index)
            Dim key As Integer = GameKeyEventUtil.getKey(anyType)
            If (((key = Canvas.f_LEFT) OrElse (key = Canvas.f_RIGHT)) OrElse (key = Canvas.f_UP)) OrElse (key = Canvas.f_DOWN) Then
                If Me.f_inputTimeHelper.isTimeTNT() Then
                    SecondaryPlayerQueueFactory.getInstance().add(SelectSound.getInstance())
                    Me.getPreGameSelectorPaintable().getPreGameSelectionForm().processInputKey(key)
                    GoTo jbreak1
                End If
            ElseIf key = Canvas.f_KEY_NUM0 Then
                Dim selectedIndex As Integer = Me.f_preGameSelectorPaintable.getPreGameSelectionForm().getSelectedIndex()
                If (selectedIndex < Me.f_lockedIndex) OrElse (Not (LockedUtil.getInstance().isLocked())) Then
                    If Not (Me.f_abRunnable.isRunning()) Then
                        Me.f_abRunnable.setRunning(True)
                        ThreadObjectUtil.getInstance().processThread(Me.f_abRunnable)
                    End If
                    GoTo jbreak1
                Else
                    LockedFeatureNotificationUtil.getInstance().fire()
                End If
            End If
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        list.clear()
        End Sub
    

        Public Overridable Overloads Function getPreGameSelectorPaintable() As PreGameSelectorPaintable
        Return Me.f_preGameSelectorPaintable
        End Function
    

        Public Overridable Overloads Sub processInput(ByVal layerManager_ As AllBinaryLayerManager)
        End Sub
    

        Public Overridable Overloads Sub initInputProcessors()
        End Sub
    

        Public Overridable Overloads Function getName() As String
        Return JR.toString(Me)
        End Function
    

        Public Overridable Overloads Function getPlayerGameInput() As PlayerGameInput
        Return Me.f_playerGameInput
        End Function

        Private Sub jimpl_GameInputProcessorInterface_onInput_1(ByVal jp0 As BasicArrayList) Implements GameInputProcessorInterface.onInput
            Me.onInput(jp0)
        End Sub

        Private Function jimpl_PlayerGameInputCompositeInterface_getPlayerGameInput_1() As PlayerGameInput Implements PlayerGameInputCompositeInterface.getPlayerGameInput
            Return Me.getPlayerGameInput()
        End Function

        Private Sub jimpl_GameInputInterface_processInput_1(ByVal jp0 As AllBinaryLayerManager) Implements GameInputInterface.processInput
            Me.processInput(jp0)
        End Sub

        Private Sub jimpl_GameInputInterface_initInputProcessors_2() Implements GameInputInterface.initInputProcessors
            Me.initInputProcessors()
        End Sub

        Private Function jimpl_NamedInterface_getName_1() As String Implements NamedInterface.getName
            Return Me.getName()
        End Function
    End Class

    Public Class PreGameSelectionRunnable
        Inherits ABRunnable
        Public f_inputProcessor As PreGameSelectionGameInputProcessor
        

        Public Sub New(ByVal inputProcessor_ As PreGameSelectionGameInputProcessor)
            Me.f_inputProcessor = inputProcessor_
        End Sub
        

        Public Overridable Overloads Sub run()
            Try
                Me.setRunning(True)
                SecondaryPlayerQueueFactory.getInstance().add(SelectSound.getInstance())
                Me.f_inputProcessor.f_gameCanvas.setGameState(Me.f_inputProcessor.f_nextGameState)
                GameKeyEventHandler.getInstance().removeListener(Me.f_inputProcessor.getPlayerGameInput())
                Me.setRunning(False)
            Catch jex1 As System.Exception
                Dim jt1 As Object = JR.throwable(jex1)
                If TypeOf jt1 Is JException Then
                    Dim e As JException = jt1
                Me.setRunning(False)
                Dim logUtil_ As LogUtil = LogUtil.getInstance()
                Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
                logUtil_.put(commonStrings_.f_EXCEPTION, Me, commonStrings_.f_RUN, e)
                Else
                    Throw
                End If
            End Try
        End Sub
    End Class

End Namespace

