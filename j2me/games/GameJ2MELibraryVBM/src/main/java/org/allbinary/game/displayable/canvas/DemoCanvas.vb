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

    Public Class DemoCanvas
        Inherits RunnableCanvas
        Implements GameCanvasRunnableInterface, MenuListener, DisplayChangeEventListener, DemoPaintableInterface
        Public f_basicColorFactory As BasicColorFactory
        Public f_myCommandsFactory As MyCommandsFactory
        Public f_gameAdStateFactory As GameAdStateFactory
        Public f_gameInputStrings As GameInputStrings
        Public f_gameStateFactory As GameStateFactory
        Public f_threadFactoryUtil As ThreadFactoryUtil
        Public f_formUtil As FormUtil
        Public f_fullscreenPaintable As Paintable
        Public f_basicGameDemoPaintable As StatePaintable
        Public f_specialAnimationInterface As SpecialAnimation
        Public f_paintedSpecialAnimationInterface As Animation
        Public f_fullScreenUtil As FullScreenUtil
        Public f_gameCanvas As AllBinaryGameCanvas
        Public f_highScoresHelper As HighScoresHelperBase
        Public f_realHighScoresPaintable As HighScoresPaintable
        Public f_highScoresPaintable As Paintable
        Public f_state As Integer
        Public f_canvasThread As Thread
        Public f_timeDelayHelper As TimeDelayHelper
        Public f_basicColor As BasicColor
        Public f_abeClientInformation As AbeClientInformationInterface
        Public f_highScoresFactoryInterface As HighScoresFactoryInterface
        Public f_menuInputProcessor As BasicMenuInputProcessor
        Public f_menuForm As ScrollSelectionForm
        Public f_gameInitializationInterfaceFactoryInterface As BasicBuildGameInitializerFactory
        Public f_initialized As Boolean
        Public f_demoGameRunnable As DemoGameStartupRunnable
        Public f_defaultPaintableInterface As Paintable
        Public f_paintableInterface As PaintableInterface
        Public f_overlayPaintable As InitUpdatePaintable
        Public f_progressPaintable As PaintableInterface
        Public f_tempWait As Integer
        Public f_inputToGameKeyMapping As InputToGameKeyMapping
        Public f_gameRunnable As GameRunnable
        Public f_isSingleKeyRepeatableProcessing As Boolean
        Public f_NONE As GameKey
        Public f_gameKeyEventFactory As GameKeyEventFactory
        Public f_lastKeyNotMapped As Integer
        Public f_SET_STATE As String
        Public f_baseGameStatistics As BaseGameStatistics
        Public Const f_id As Integer = 0
        Public Const f_BOT_GAME_STATS As String = "Bot Game Statistics: "
        Public Const f_TYPE As Integer = 3

        Private Sub jfields_DemoCanvas()
            Me.f_basicColorFactory = BasicColorFactory.getInstance()
            Me.f_myCommandsFactory = MyCommandsFactory.getInstance()
            Me.f_gameAdStateFactory = GameAdStateFactory.getInstance()
            Me.f_gameInputStrings = GameInputStrings.getInstance()
            Me.f_gameStateFactory = GameStateFactory.getInstance()
            Me.f_threadFactoryUtil = ThreadFactoryUtil.getInstance()
            Me.f_formUtil = FormUtil.getInstance()
            Me.f_fullscreenPaintable = FullScreenPaintableFactory.getInstance().f_paintable
            Me.f_basicGameDemoPaintable = StatePaintableFactory.getInstance()
            Me.f_specialAnimationInterface = SpecialAnimation.getInstance()
            Me.f_paintedSpecialAnimationInterface = SpecialAnimation.getInstance()
            Me.f_fullScreenUtil = FullScreenUtil.getInstance()
            Me.f_gameCanvas = NullGameCanvas.getInstance()
            Me.f_highScoresHelper = New HighScoresHelper()
            Me.f_realHighScoresPaintable = New HighScoresPaintable()
            Me.f_highScoresPaintable = NullPaintable.getInstance()
            Me.f_state = 0
            Me.f_canvasThread = NullThread.f_NULL_THREAD
            Me.f_timeDelayHelper = New TimeDelayHelper(6000)
            Me.f_basicColor = Me.f_basicColorFactory.f_RED
            Me.f_menuInputProcessor = NoMenuInputProcessor.getInstance()
            Me.f_menuForm = ScrollSelectionForm.getNullScrollSelectionForm()
            Me.f_defaultPaintableInterface = NullPaintable.getInstance()
            Me.f_paintableInterface = NullPaintable.getInstance()
            Me.f_progressPaintable = ProgressCanvasFactory.getLazyInstance()
            Me.f_tempWait = NullWaitGameRunnable.getInstance().f_WAIT
            Me.f_inputToGameKeyMapping = PlatformInputMappingFactory.getInstance().getPersistentInputMappingInstance().getInputMapping()
            Me.f_gameRunnable = NullWaitGameRunnable.getInstance()
            Me.f_isSingleKeyRepeatableProcessing = Features.getInstance().isFeature(InputFeatureFactory.getInstance().f_SINGLE_KEY_REPEAT_PRESS)
            Me.f_NONE = GameKeyFactory.getInstance().f_NONE
            Me.f_gameKeyEventFactory = GameKeyEventFactory.getInstance()
            Me.f_lastKeyNotMapped = -1
            Me.f_SET_STATE = "setState"
            Me.f_baseGameStatistics = GameStatisticsFactory.getInstance()
        End Sub
    

        Public Sub New(ByVal abeClientInformation As AbeClientInformationInterface, ByVal commandListener_ As CommandListener, ByVal highScoresFactoryInterface_ As HighScoresFactoryInterface, ByVal paintable_ As Paintable, ByVal overlayPaintable As InitUpdatePaintable, ByVal gameInitializationInterfaceFactoryInterface_ As BasicBuildGameInitializerFactory, ByVal isContinue As Boolean)
            MyBase.New(commandListener_, CurrentDisplayableFactory.getInstance().f_DEFAULT_CHILD_NAME_LIST, True)
            Me.jfields_DemoCanvas()
        
        Me.f_abeClientInformation = abeClientInformation
        Me.setWait(NullWaitGameRunnable.getInstance().f_WAIT)
        Me.f_gameInitializationInterfaceFactoryInterface = gameInitializationInterfaceFactoryInterface_
        GameInitializationUtil.getInstance().initDemo(abeClientInformation, Me, gameInitializationInterfaceFactoryInterface_)
        ResizableListenerHandler.getInstance().fireEvent(False)
        Me.f_overlayPaintable = overlayPaintable
        Me.f_highScoresFactoryInterface = highScoresFactoryInterface_
        Me.setDefaultPaintableInterface(paintable_)
        Me.setPaintableInterface(Me.getDefaultPaintableInterface())
        If isContinue Then
            Me.addCommand(GameCommandsFactory.getInstance().f_CONTINUE_COMMAND)
        End If
        If ChangedGameFeatureListener.getInstance().isChangedFeature(GameFeatureFactory.getInstance().f_SOUND) Then
            Me.mediaInit()
        End If
        Me.f_demoGameRunnable = New DemoGameStartupRunnable(Me)
        DisplayChangeEventHandler.getInstance().addListenerInterface(Me)
        End Sub
    

        Public Overridable Overloads Sub onEvent(ByVal eventObject As AllBinaryEventObject)
        ForcedLogUtil.log(EventStrings.getInstance().f_PERFORMANCE_MESSAGE, Me)
        End Sub
    

        Public Overridable Overloads Sub onDisplayChangeEvent(ByVal displayChangeEvent_ As DisplayChangeEvent)
        Try
            Me.f_logUtil.putF(JR.toString(New StringMaker().append(Me.f_commonLabels.f_START_LABEL).append(JR.toString(Me.f_displayInfo))), Me, Me.f_canvasStrings.f_ON_DISPLAY_CHANGE_EVENT)
            Dim scrollSelectionForm_ As ScrollSelectionForm = Me.getMenuForm()
            If scrollSelectionForm_ IsNot Nothing Then
                Dim formType_ As FormType = FormTypeFactory.getInstance().getFormType()
                Dim rectangle_ As Rectangle = Me.f_formUtil.createFormRectangle()
                scrollSelectionForm_.init(rectangle_, formType_)
            End If
            Me.f_overlayPaintable.init()
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, Me.f_canvasStrings.f_ON_DISPLAY_CHANGE_EVENT, e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Function getCustomCommands() As Object()
        Dim gameCommandsFactory_ As GameCommandsFactory = GameCommandsFactory.getInstance()
        If J2MEUtil.isHTML() Then
            Dim commandArray As Object() = New Object() {gameCommandsFactory_.f_START_COMMAND, HighScoreCommands.getInstance().f_DISPLAY, GameInputMappingCanvas.f_DISPLAY, gameCommandsFactory_.f_DISPLAY_ABOUT}
            Return commandArray
        Else
            Dim commandList As BasicArrayList = New BasicArrayListD()
            commandList.add(gameCommandsFactory_.f_START_COMMAND)
            Dim inApplicationPurchaseFactory_ As InApplicationPurchaseFactory = InApplicationPurchaseFactory.getInstance()
            If inApplicationPurchaseFactory_.isEnabled() Then
                Dim list_ As BasicArrayList = LockableFeatureFactory.getInstance().getList()
                If (list_.size() > 0) AndAlso (Not (inApplicationPurchaseFactory_.isPurchased(CType(list_.[get](0), LockableFeature)))) Then
                    commandList.add(gameCommandsFactory_.f_BUY_COMMAND)
                End If
            End If
            commandList.add(HighScoreCommands.getInstance().f_DISPLAY)
            Try
                Dim isOverScan As Boolean = OperatingSystemFactory.getInstance().getOperatingSystemInstance().isOverScan()
                If SWTUtil.f_isSWT Then
                    commandList.add(GameInputMappingCanvas.f_DISPLAY)
                ElseIf Not (isOverScan) Then
                    commandList.add(gameCommandsFactory_.f_DISPLAY_OPTIONS)
                    commandList.add(gameCommandsFactory_.f_DISPLAY_LOAD_FORM)
                    commandList.add(GameInputMappingCanvas.f_DISPLAY)
                End If
            Catch jex2 As System.Exception
                Dim jt2 As Object = JR.throwable(jex2)
                If TypeOf jt2 Is JException Then
                    Dim e As JException = jt2
                Else
                    Throw
                End If
            End Try
            commandList.add(gameCommandsFactory_.f_DISPLAY_ABOUT)
            Dim commandArray As Object() = commandList.toArray()
            Return commandArray
        End If
        End Function
    

        Public Overloads Overrides Sub initCommands(ByVal cmdListener As CommandListener)
        Me.removeAllCommands()
        Dim commandArray As Object() = Me.getCustomCommands()
        Dim size As Integer = commandArray.Length
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Me.addCommand(CType(commandArray(index), Command))
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        CustomGameMenuUtil.add(Me)
        Me.setCommandListener(cmdListener)
        End Sub
    

        Public Overridable Overloads Sub initPostPaint()
        End Sub
    

        Public Overridable Overloads Sub mediaInit()
        AllBinaryMediaManager.init(EarlySoundsFactory.getInstance())
        End Sub
    

        Public Overridable Overloads Sub itemStateChanged(ByVal item As LcduiItem)
        ForcedLogUtil.log(Me.f_commonStrings.f_NOT_IMPLEMENTED, Me)
        End Sub
    

        Public Overridable Overloads Sub initMenu()
        Me.close()
        Dim commandTextItemArrayFactory_ As CommandTextItemArrayFactory = DemoLimitedCommandTextItemArrayFactory.getInstance().getCommandTextItemArrayFactory()
        Dim items As ABCustomItem() = commandTextItemArrayFactory_.getInstance(Me.getCommandStack(), Me.f_basicColorFactory.f_BLACK, Me.f_basicColorFactory.f_WHITE)
        Dim formType_ As FormType = FormTypeFactory.getInstance().getFormType()
        Dim rectangle_ As Rectangle = Me.f_formUtil.createFormRectangle()
        PreLogUtil.put(JR.toString(New StringMaker().append(Me.f_commonLabels.f_START_LABEL).append(JR.toString(Me.f_displayInfo))), Me, "initMenu")
        Dim scrollSelectionForm_ As ScrollSelectionForm = CommandCurrentSelectionFormFactory.getInstance(StringUtil.getInstance().f_EMPTY_STRING, items, rectangle_, formType_, 15, True, Me.f_basicColorFactory.f_BLACK, Me.f_basicColorFactory.f_WHITE)
        Me.setMenuForm(scrollSelectionForm_)
        Dim formType2 As FormType = FormTypeFactory.getInstance().getFormType()
        Dim rectangle2 As Rectangle = Me.f_formUtil.createFormRectangle()
        scrollSelectionForm_.init(rectangle2, formType2)
        If Not JR.same(Me.getMenuForm(), ScrollSelectionFormNoneFactory.getInstance()) Then
            Me.setMenuInputProcessor(New CommandFormInputProcessor(New BasicArrayListD(), -1, Me, Me.getMenuForm()))
        End If
        Me.open()
        End Sub
    

        Public Overridable Overloads Sub open()
        BasicMotionGesturesHandler.getInstance().addListenerInterface(Me.getMenuInputProcessor())
        GameKeyEventHandler.getInstance().addListener(Me.getMenuInputProcessor())
        End Sub
    

        Public Overridable Overloads Sub close()
        BasicMotionGesturesHandler.getInstance().removeListener(Me.getMenuInputProcessor())
        GameKeyEventHandler.getInstance().removeListener(Me.getMenuInputProcessor())
        End Sub
    

        Public Overridable Overloads Function getSourceId() As Integer
        Return DemoCanvas.f_id
        End Function
    

        Public Overloads Overrides Sub keyPressed(ByVal keyCode As Integer)
        Me.keyPressedByDevice(keyCode, 0)
        End Sub
    

        Public Overloads Overrides Sub keyReleased(ByVal keyCode As Integer)
        Me.keyReleasedByDevice(keyCode, 0)
        End Sub
    

        Public Overloads Overrides Sub keyRepeated(ByVal keyCode As Integer)
        Me.keyRepeatedByDevice(keyCode, 0)
        End Sub
    

        Public Overloads Overrides Sub keyPressedByDevice(ByVal keyCode As Integer, ByVal deviceId As Integer)
        Me.addGameKeyEvent(keyCode, False)
        End Sub
    

        Public Overloads Overrides Sub keyReleasedByDevice(ByVal keyCode As Integer, ByVal deviceId As Integer)
        Me.removeGameKeyEvent(keyCode, False)
        End Sub
    

        Public Overloads Overrides Sub keyRepeatedByDevice(ByVal keyCode As Integer, ByVal deviceId As Integer)
        If Me.f_isSingleKeyRepeatableProcessing Then
            Me.addGameKeyEvent(keyCode, True)
        End If
        End Sub
    

        Public Overloads Sub addGameKeyEvent(ByVal keyCode As Integer, ByVal repeated As Boolean)
        Try
            Dim gameKey_ As GameKey = Me.f_inputToGameKeyMapping.getInstanceForCanvas(Me, keyCode)
            If Not JR.same(gameKey_, Me.f_NONE) Then
                Dim gameKeyEvent_ As GameKeyEvent = Me.f_gameKeyEventFactory.getInstanceForInput(Me, gameKey_)
                DownGameKeyEventHandler.getInstance().fireEvent(gameKeyEvent_)
            Else
                If Me.f_lastKeyNotMapped <> keyCode Then
                    Me.f_lastKeyNotMapped = keyCode
                    Me.f_logUtil.putF(JR.toString(New StringMaker().append(Me.f_gameInputStrings.f_NO_KEY).appendint(keyCode)), Me, Me.f_gameInputStrings.f_ADD_KEY_EVENT)
                End If
            End If
        Catch jex3 As System.Exception
            Dim jt3 As Object = JR.throwable(jex3)
            If TypeOf jt3 Is JException Then
                Dim e As JException = jt3
            Me.f_logUtil.put("Key Event Error", Me, Me.f_gameInputStrings.f_ADD_KEY_EVENT, e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overloads Sub removeGameKeyEvent(ByVal keyCode As Integer, ByVal repeated As Boolean)
        Try
            Dim gameKey_ As GameKey = Me.f_inputToGameKeyMapping.getInstanceForCanvas(Me, keyCode)
            If Not JR.same(gameKey_, Me.f_NONE) Then
                Dim gameKeyEvent_ As GameKeyEvent = Me.f_gameKeyEventFactory.getInstanceForInput(Me, gameKey_)
                UpGameKeyEventHandler.getInstance().fireEvent(gameKeyEvent_)
            Else
                Me.f_logUtil.putF(JR.toString(New StringMaker().append(Me.f_gameInputStrings.f_NO_KEY).appendint(keyCode)), Me, Me.f_gameInputStrings.f_REMOVE_KEY_EVENT)
            End If
        Catch jex4 As System.Exception
            Dim jt4 As Object = JR.throwable(jex4)
            If TypeOf jt4 Is JException Then
                Dim e As JException = jt4
            Me.f_logUtil.put("Key Event Error", Me, Me.f_gameInputStrings.f_REMOVE_KEY_EVENT, e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overloads Overrides Sub pause()
        Me.close()
        Me.setPaused(True)
        Me.f_gameRunnable = NullWaitGameRunnable.getInstance()
        Me.f_gameCanvas.pause()
        End Sub
    

        Public Overloads Overrides Sub unPause()
        Me.open()
        Me.f_gameCanvas.unPause()
        Me.f_gameRunnable = Me.f_gameCanvas.f_gameRunnable
        Me.setPaused(False)
        End Sub
    

        Public Overloads Overrides Function isPausable() As Boolean
        If JR.same(CurrentDisplayableFactory.getInstance().getUsedRunnable(), NullWaitGameRunnable.getInstance()) Then
            Return True
        Else
            Return False
        End If
        End Function
    

        Public Overridable Overloads Function isGameOver() As Boolean
        Me.f_logUtil.putF(JR.toString(New StringMaker().append(Me.f_commonStrings.f_NOT_IMPLEMENTED).append(" since not a game")), Me, "isGameOver")
        Return False
        End Function
    

        Public Overridable Overloads Sub setLoadStateHashtable(ByVal hashtable_ As ABHashtable)
        Me.f_logUtil.putF("Trying to continue a demo lol - only continue a game canvas not the demo", Me, "setLoadStateHashtable")
        End Sub
    

        Public Overridable Overloads Function getLoadStateHashtable() As ABHashtable
        Me.f_logUtil.putF("Trying to continue a demo lol - only continue a game canvas not the demo", Me, "getLoadStateHashtable")
        Return Me.f_stdUtil.f_NULL_TABLE
        End Function
    

        Public Overridable Overloads Function getCurrentStateHashtable() As ABHashtable
        Me.f_logUtil.putF("Trying to save the AI lol", Me, "getCurrentStateHashtable")
        Return Me.f_stdUtil.f_NULL_TABLE
        End Function
    

        Public Overridable Overloads Sub setHighScoreSubmitted(ByVal isNotUsed As Boolean)
        End Sub
    

        Public Overloads Overrides Sub paint(ByVal graphics_ As Graphics)
        Me.f_paintableInterface.paint(graphics_)
        Me.f_paintedSpecialAnimationInterface.paintXY(graphics_, 0, 0)
        Me.f_highScoresPaintable.paint(graphics_)
        Me.getBasicGameDemoPaintable().paint(graphics_)
        Me.f_overlayPaintable.paint(graphics_)
        Me.f_fullscreenPaintable.paint(graphics_)
        Me.f_progressPaintable.paint(graphics_)
        End Sub
    

        Public Overridable Overloads Sub paintThreed(ByVal graphics_ As Graphics)
        Me.f_paintableInterface.paintThreed(graphics_)
        Me.f_paintedSpecialAnimationInterface.paintThreedXYZ(graphics_, 0, 0, 0)
        End Sub
    

        Public Overridable Overloads Sub processGameOver()
        Me.f_logUtil.putF("Not Implemented since not a game", Me, "setGameOver")
        End Sub
    

        Public Overridable Overloads Sub demoStateChange()
        Dim newState As Integer = Me.f_state + 1
        If newState > 2 Then
            newState = 0
        ElseIf newState = 2 Then
            If Not (Me.f_highScoresHelper.isAnyHighScores()) Then
                newState = 0
            Else
                Dim highScores_ As HighScores = Me.f_highScoresHelper.getNextHighScores()
                If JR.same(highScores_, NullHighScoresSingletonFactory.getInstance()) Then
                    newState = 0
                Else
                    Me.getRealHighScoresPaintable().setHighScores(highScores_)
                End If
            End If
        End If
        Me.setState(newState)
        Me.updateDemoState()
        End Sub
    

        Public Overridable Overloads Sub updateDemoState()
        PreLogUtil.put(JR.toString(SmallIntegerSingletonFactory.getInstance().createInstance(Me.f_state)), Me, Me.f_SET_STATE)
        Me.getBasicGameDemoPaintable().setState(Me.f_state)
        If Me.f_state = 0 Then
            Me.f_highScoresPaintable = NullPaintable.getInstance()
            Me.f_paintedSpecialAnimationInterface = Me.getSpecialAnimationInterface()
            If (Not (Me.f_demoGameRunnable.isRunning())) AndAlso Me.f_gameCanvas.isInitialized() Then
                Me.getSpecialAnimationInterface().reset()
            End If
        ElseIf Me.f_state = 1 Then
            Me.f_paintedSpecialAnimationInterface = SpecialAnimation.getInstance()
        ElseIf Me.f_state = 2 Then
            Me.f_highScoresPaintable = Me.getRealHighScoresPaintable()
        End If
        Dim gameAdState_ As GameAdState = Me.f_gameAdStateFactory.getCurrentInstance()
        gameAdState_.processPageAdState()
        End Sub
    

        Public Overridable Overloads Function getNextRandom() As Integer
        Throw JR.toThrow(New JException(Me.f_commonStrings.f_NOT_IMPLEMENTED))
        End Function
    

        Public Overridable Overloads Function createGameLayerManager(ByVal randomValue As Integer) As AllBinaryGameLayerManager
        Throw JR.toThrow(New JException(Me.f_commonStrings.f_NOT_IMPLEMENTED))
        End Function
    

        Public Overridable Overloads Function createRunnable(ByVal randomLevel As Integer) As GameCanvasRunnableInterface
        Throw JR.toThrow(New JException(Me.f_commonStrings.f_NOT_IMPLEMENTED))
        End Function
    

        Public Overridable Overloads Sub create()
        PreLogUtil.put(Me.f_commonStrings.f_START, Me, "create")
        Me.f_highScoresPaintable = NullPaintable.getInstance()
        Dim randomLevel As Integer = Me.getNextRandom()
        Me.f_gameCanvas = CType(Me.createRunnable(randomLevel), AllBinaryGameCanvas)
        Me.f_basicColor = Me.f_gameCanvas.getLayerManager().getForegroundBasicColor()
        Me.getRealHighScoresPaintable().setBasicColorP(Me.f_basicColor)
        Me.f_gameCanvas.setGameCanvasStartListener(Me)
        Dim gameInfo_ As GameInfo = Me.f_gameCanvas.getLayerManager().getGameInfo()
        Me.getHighScoresFactoryInterface().fetchHighScores(gameInfo_, Me.f_highScoresHelper)
        End Sub
    

        Public Overridable Overloads Sub start()
        Dim gameCanvas As AllBinaryGameCanvas = Me.f_gameCanvas
        PreLogUtil.put(JR.toString(New StringMaker().append("Game Thread in DemoCanvas: ").append(Me.f_stringUtil.toString(gameCanvas))), Me, Me.f_commonStrings.f_START)
        Me.f_canvasThread = Me.f_threadFactoryUtil.getInstanceGameCanvasRunnable(gameCanvas)
        Me.f_gameCanvas.setThread(Me.f_canvasThread)
        Me.f_threadFactoryUtil.start(Me.f_canvasThread)
        If Me.getWait() = NullWaitGameRunnable.getInstance().f_WAIT Then
            Me.setWait(Me.getTempWait())
        End If
        End Sub
    

        Public Overridable Overloads Sub preDemoProcess()
        If (Not (Me.f_gameCanvas.isInitialized())) OrElse (JR.sameString(Me.f_gameCanvas.getTitle(), NullGameCanvas.f_NO_GAME)) Then
            If AllBinaryMediaManager.update() Then
                If Not (PrimaryPlayerQueueFactory.getInstance().process()) Then
                    SecondaryPlayerQueueFactory.getInstance().process()
                End If
            End If
        End If
        Me.f_overlayPaintable.update()
        End Sub
    

        Public Overloads Overrides Sub process()
        MyBase.process()
        Me.getMenuInputProcessor().processInputList()
        Me.preDemoProcess()
        If Me.f_state = 0 Then
            Dim indexedAnimationBehavior_ As IndexedAnimationBehavior = (CType(Me.getSpecialAnimationInterface().getAnimationBehavior(), IndexedAnimationBehavior))
            If indexedAnimationBehavior_.f_loopIndex < 1 Then
                Me.f_timeDelayHelper.setStartTimeTNT()
            End If
            Dim demoGameMidlet_ As DemoGameMidlet = CType(Me.getCustomCommandListener(), DemoGameMidlet)
            If (Not JR.same(Me.f_gameCanvas, NullGameCanvas.getInstance())) AndAlso Me.f_gameCanvas.isGameOver() Then
                Me.stopGameDemo()
                Dim randomLevel As Integer = Me.getNextRandom()
                Dim gameInfo_ As GameInfo = Me.f_gameCanvas.getLayerManager().getGameInfo()
                gameInfo_.setCurrentLevel(randomLevel)
                Me.f_gameCanvas.setGameOver(False)
                Me.start()
            ElseIf (JR.same(Me.f_gameCanvas, NullGameCanvas.getInstance())) AndAlso demoGameMidlet_.isReady() Then
                If Not (Me.f_demoGameRunnable.isRunning()) Then
                    Me.startDemoGame()
                    Me.f_demoGameRunnable.setRunning(True)
                    Dim thread_ As Thread = Me.f_threadFactoryUtil.getInstanceForRunnable(Me.f_demoGameRunnable)
                    Me.f_demoGameRunnable.setThread(thread_)
                    Me.f_threadFactoryUtil.start(thread_)
                End If
            End If
        End If
        End Sub
    

        Public Overloads Sub startDemoGame()
        DemoCanvasProgressUtil.showProgress(Me)
        End Sub
    

        Public Overridable Overloads Sub stopGameDemo()
        If Not JR.same(Me.f_gameCanvas, NullGameCanvas.getInstance()) Then
            Me.f_logUtil.putF("Set Running False", Me, "stopGameDemo")
            Me.f_gameCanvas.setRunning(False)
        End If
        ThreadUtil.getInstance().join(Me.f_canvasThread)
        End Sub
    

        Public Overridable Overloads Sub showGamePaintable()
        Dim METHOD_NAME As String = "showGamePaintable"
        PreLogUtil.put(Me.f_commonStrings.f_START, Me, METHOD_NAME)
        Dim isDefault As Boolean = J2MEUtil.isHTML()
        If ((Not JR.same(Me.f_gameCanvas, NullGameCanvas.getInstance())) AndAlso ((Me.f_gameCanvas.isRunning() OrElse isDefault) OrElse SWTUtil.f_isSWT)) AndAlso (Not ((JR.same(Me.f_gameCanvas.[getType](), NullGameCanvas.f_TYPE)))) Then
            Me.f_gameRunnable = Me.f_gameCanvas.f_gameRunnable
            PreLogUtil.put("Showing Game", Me, METHOD_NAME)
            Me.setPaintableInterface(Me.f_gameCanvas)
        Else
            Me.f_gameRunnable = NullWaitGameRunnable.getInstance()
            PreLogUtil.put("Not Showing Game", Me, METHOD_NAME)
            Me.setPaintableInterface(Me.getDefaultPaintableInterface())
        End If
        End Sub
    

        Public Overridable Overloads Function isReadyForStateChange() As Boolean
        Return (Not (Me.f_demoGameRunnable.isRunning())) AndAlso Me.f_gameCanvas.isInitialized()
        End Function
    

        Public Overridable Overloads Sub processGame()
        Me.f_gameRunnable.run()
        If (Not (Me.f_specialAnimationInterface.isComplete())) AndAlso Me.isReadyForStateChange() Then
            Me.f_specialAnimationInterface.nextFrame()
        End If
        If Me.f_timeDelayHelper.isTimeTNT() AndAlso Me.isReadyForStateChange() Then
            Me.demoStateChange()
        Else
            Me.process()
        End If
        End Sub
    

        Public Overloads Overrides Sub run()
        Me.f_logUtil.putF(Me.f_commonStrings.f_START_RUNNABLE, Me, Me.f_commonStrings.f_RUN)
        Try
            Dim progressCanvas_ As ProgressCanvas = ProgressCanvasFactory.getInstance()
            Dim features_ As Features = Features.getInstance()
            Dim openGLFeatureFactory_ As OpenGLFeatureFactory = OpenGLFeatureFactory.getInstance()
            progressCanvas_.addNormalPortion(50, "Demo Thread")
            Me.setCurrentThread()
            Me.setRunning(True)
            If features_.isFeature(MainFeatureFactory.getInstance().f_LOAD_ONDEMAND) Then
                progressCanvas_.[end]()
            Else
                progressCanvas_.addNormalPortion(50, "Demo Thread Running")
            End If
            Me.f_fullScreenUtil.initOnRun(Me, Me.getCustomCommandListener())
            Me.initMenu()
            Me.initPostPaint()
            Me.updateDemoState()
            If features_.isDefault(openGLFeatureFactory_.f_OPENGL_AS_GAME_THREAD) Then
                Do While (JR.same(Me.f_gameCanvas, NullGameCanvas.getInstance())) OrElse (Not (Me.f_gameCanvas.isInitialized()))
                    Me.f_loopTimeHelper.setStartTimeTNT()
                    Me.processGame()
                    Me.processLoopSleep()
                jcontinue2:
                Loop
                jbreak2:
                Dim demoGameRunnable_ As DemoGameRunnable = New DemoGameRunnable(Me)
                Dim currentDisplayableFactory_ As CurrentDisplayableFactory = CurrentDisplayableFactory.getInstance()
                currentDisplayableFactory_.setRunnable(demoGameRunnable_)
                currentDisplayableFactory_.setMyCanvas(Me)
                OpenGLThreadUtil.getInstance().onResume()
            End If
            If features_.isDefault(openGLFeatureFactory_.f_OPENGL_AS_GAME_THREAD) OrElse J2MEUtil.isHTML() Then
                Dim demoGameRunnable_ As DemoGameRunnable = New DemoGameRunnable(Me)
                Dim currentDisplayableFactory_ As CurrentDisplayableFactory = CurrentDisplayableFactory.getInstance()
                currentDisplayableFactory_.setRunnable(demoGameRunnable_)
                currentDisplayableFactory_.setMyCanvas(Me)
            Else
                Do While Me.isRunning()
                    Me.run3()
                jcontinue3:
                Loop
                jbreak3:
                Me.[end]()
            End If
        Catch jex5 As System.Exception
            Dim jt5 As Object = JR.throwable(jex5)
            If TypeOf jt5 Is JException Then
                Dim e As JException = jt5
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, Me.f_commonStrings.f_RUN, e)
            Else
                Throw
            End If
        End Try
        Me.f_logUtil.putF(Me.f_commonStrings.f_END_RUNNABLE, Me, Me.f_commonStrings.f_RUN)
        End Sub
    

        Public Overridable Overloads Sub run3()
        Me.f_loopTimeHelper.setStartTimeTNT()
        Me.processGame()
        Me.processLoopSleep()
        End Sub
    

        Public Overloads Overrides Sub setRunning(ByVal running As Boolean)
        MyBase.setRunning(running)
        Try
            Dim features_ As Features = Features.getInstance()
            Dim openGLFeatureFactory_ As OpenGLFeatureFactory = OpenGLFeatureFactory.getInstance()
            If running Then
            Else
                If (features_.isDefault(openGLFeatureFactory_.f_OPENGL) OrElse J2MEUtil.isHTML()) OrElse SWTUtil.f_isSWT Then
                    Dim currentDisplayableFactory_ As CurrentDisplayableFactory = CurrentDisplayableFactory.getInstance()
                    currentDisplayableFactory_.clearRunnable()
                    Me.[end]()
                End If
            End If
        Catch jex6 As System.Exception
            Dim jt6 As Object = JR.throwable(jex6)
            If TypeOf jt6 Is JException Then
                Dim e As JException = jt6
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, Me.f_SET_RUNNING, e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Sub [end]()
        Dim progressCanvas_ As ProgressCanvas = ProgressCanvasFactory.getInstance()
        Dim features_ As Features = Features.getInstance()
        Me.f_baseGameStatistics.add(JR.toString(New StringMaker().append(DemoCanvas.f_BOT_GAME_STATS).append(JR.toString(Me.f_baseGameStatistics)).append(CommonSeps.getInstance().f_NEW_LINE)))
        Me.f_baseGameStatistics.init()
        If features_.isFeature(MainFeatureFactory.getInstance().f_LOAD_ONDEMAND) Then
            progressCanvas_.start()
        End If
        Me.f_logUtil.putF("Demo End", Me, Me.f_commonStrings.f_RUN)
        Me.close()
        DisplayChangeEventHandler.getInstance().removeListener(Me)
        Me.stopGameDemo()
        End Sub
    

        Public Overridable Overloads Sub setGameState(ByVal gameState_ As GameState)
        End Sub
    

        Public Overridable Overloads Function getGameState() As GameState
        Return Me.f_gameStateFactory.f_PLAYING_GAME_STATE
        End Function
    

        Public Overridable Overloads Function getGameCanvasRunnableInterface() As AllBinaryGameCanvas
        Return Me.f_gameCanvas
        End Function
    

        Public Overridable Overloads Function isDemoLoading() As Boolean
        Dim gameCanvas As AllBinaryGameCanvas = Me.f_gameCanvas
        If JR.same(gameCanvas, NullGameCanvas.getInstance()) Then
            Return True
        ElseIf gameCanvas.isInitialized() Then
            Return False
        End If
        Return True
        End Function
    

        Public Overridable Overloads Function getState() As Integer
        Return Me.f_state
        End Function
    

        Public Overridable Overloads Sub setState(ByVal state As Integer)
        Me.f_state = state
        End Sub
    

        Public Overridable Overloads Function isHighScoreSubmitted() As Boolean
        Me.f_logUtil.putF("Wow the AI got a high score!", Me, "isHighScoreSubmitted")
        Return False
        End Function
    

        Public Overridable Overloads Function getRealHighScoresPaintable() As HighScoresPaintable
        Return Me.f_realHighScoresPaintable
        End Function
    

        Public Overridable Overloads Sub setSpecialAnimationInterface(ByVal specialAnimationInterface_ As SpecialAnimation)
        specialAnimationInterface_.setFrame(0)
        Me.f_specialAnimationInterface = specialAnimationInterface_
        End Sub
    

        Public Overridable Overloads Function getSpecialAnimationInterface() As SpecialAnimation
        Return Me.f_specialAnimationInterface
        End Function
    

        Public Overridable Overloads Sub setPaintableInterface(ByVal paintableInterface_ As PaintableInterface)
        Me.f_paintableInterface = paintableInterface_
        End Sub
    

        Public Overridable Overloads Function getPaintableInterface() As PaintableInterface
        Return Me.f_paintableInterface
        End Function
    

        Public Overridable Overloads Sub setDefaultPaintableInterface(ByVal defaultPaintableInterface As Paintable)
        Me.f_defaultPaintableInterface = defaultPaintableInterface
        End Sub
    

        Public Overridable Overloads Function getDefaultPaintableInterface() As Paintable
        Return Me.f_defaultPaintableInterface
        End Function
    

        Public Overridable Overloads Function getHighScoresFactoryInterface() As HighScoresFactoryInterface
        Return Me.f_highScoresFactoryInterface
        End Function
    

        Public Overridable Overloads Sub setMenuInputProcessor(ByVal menuInputProcessor As BasicMenuInputProcessor)
        Me.f_menuInputProcessor = menuInputProcessor
        End Sub
    

        Public Overridable Overloads Function getMenuInputProcessor() As BasicMenuInputProcessor
        Return Me.f_menuInputProcessor
        End Function
    

        Public Overridable Overloads Function getMenuForm() As ScrollSelectionForm
        Return Me.f_menuForm
        End Function
    

        Public Overridable Overloads Sub setMenuForm(ByVal menuForm As ScrollSelectionForm)
        Me.f_menuForm = menuForm
        End Sub
    

        Public Overridable Overloads Function isInitialized() As Boolean
        Return Me.f_initialized
        End Function
    

        Public Overridable Overloads Function getOverlayPaintable() As Paintable
        Return Me.f_overlayPaintable
        End Function
    

        Public Overridable Overloads Sub setBasicGameDemoPaintable(ByVal basicGameDemoPaintable As StatePaintable)
        Me.f_basicGameDemoPaintable = basicGameDemoPaintable
        End Sub
    

        Public Overridable Overloads Function getBasicGameDemoPaintable() As StatePaintable
        Return Me.f_basicGameDemoPaintable
        End Function
    

        Public Overridable Overloads Sub setTempWait(ByVal tempWait As Integer)
        Me.f_tempWait = tempWait
        End Sub
    

        Public Overridable Overloads Function getTempWait() As Integer
        Return Me.f_tempWait
        End Function
    

        Public Overloads Overrides Function isSingleThread() As Boolean
        Return OpenGLFeatureUtil.getInstance().isAnyThreed() OrElse SWTUtil.f_isSWT
        End Function
    

        Public Overridable Overloads Function isRunningInAnotherThread() As Boolean
        Dim features_ As Features = Features.getInstance()
        Dim openGLFeatureFactory_ As OpenGLFeatureFactory = OpenGLFeatureFactory.getInstance()
        If features_.isDefault(openGLFeatureFactory_.f_OPENGL_AS_GAME_THREAD) Then
            Return True
        Else
            Return Me.isRunning()
        End If
        End Function
    

        Public Overridable Overloads Function getGameInitializationInterfaceFactoryInterface() As BasicBuildGameInitializerFactory
        Return Me.f_gameInitializationInterfaceFactoryInterface
        End Function
    

        Public Overloads Overrides Function [getType]() As Integer
        Return DemoCanvas.f_TYPE
        End Function
    

        Public Overloads Overrides Function getTitle() As String
        Return MyBase.getTitle()
        End Function
    

        Public Overloads Overrides Function isPaused() As Boolean
        Return MyBase.isPaused()
        End Function

        Private Function jimpl_GameCanvasRunnableInterface_getTitle_1() As String Implements GameCanvasRunnableInterface.getTitle
            Return Me.getTitle()
        End Function

        Private Function jimpl_GameCanvasRunnableInterface_isInitialized_2() As Boolean Implements GameCanvasRunnableInterface.isInitialized
            Return Me.isInitialized()
        End Function

        Private Function jimpl_GameCanvasRunnableInterface_isPaused_3() As Boolean Implements GameCanvasRunnableInterface.isPaused
            Return Me.isPaused()
        End Function

        Private Sub jimpl_GameCanvasRunnableInterface_unPause_4() Implements GameCanvasRunnableInterface.unPause
            Me.unPause()
        End Sub

        Private Sub jimpl_GameCanvasRunnableInterface_pause_5() Implements GameCanvasRunnableInterface.pause
            Me.pause()
        End Sub

        Private Function jimpl_GameCanvasRunnableInterface_isHighScoreSubmitted_6() As Boolean Implements GameCanvasRunnableInterface.isHighScoreSubmitted
            Return Me.isHighScoreSubmitted()
        End Function

        Private Sub jimpl_GameCanvasRunnableInterface_setHighScoreSubmitted_7(ByVal jp0 As Boolean) Implements GameCanvasRunnableInterface.setHighScoreSubmitted
            Me.setHighScoreSubmitted(jp0)
        End Sub

        Private Sub jimpl_GameCanvasRunnableInterface_processGameOver_8() Implements GameCanvasRunnableInterface.processGameOver
            Me.processGameOver()
        End Sub

        Private Function jimpl_GameCanvasRunnableInterface_isGameOver_9() As Boolean Implements GameCanvasRunnableInterface.isGameOver
            Return Me.isGameOver()
        End Function

        Private Sub jimpl_GameCanvasRunnableInterface_initCommands_10(ByVal jp0 As CommandListener) Implements GameCanvasRunnableInterface.initCommands
            Me.initCommands(jp0)
        End Sub

        Private Function jimpl_GameCanvasRunnableInterface_getCurrentStateHashtable_11() As ABHashtable Implements GameCanvasRunnableInterface.getCurrentStateHashtable
            Return Me.getCurrentStateHashtable()
        End Function

        Private Function jimpl_GameCanvasRunnableInterface_getLoadStateHashtable_12() As ABHashtable Implements GameCanvasRunnableInterface.getLoadStateHashtable
            Return Me.getLoadStateHashtable()
        End Function

        Private Sub jimpl_GameCanvasRunnableInterface_setLoadStateHashtable_13(ByVal jp0 As ABHashtable) Implements GameCanvasRunnableInterface.setLoadStateHashtable
            Me.setLoadStateHashtable(jp0)
        End Sub

        Private Function jimpl_GameCanvasRunnableInterface_getType_14() As Integer Implements GameCanvasRunnableInterface.[getType]
            Return Me.[getType]()
        End Function

        Private Sub jimpl_MenuListener_open_1() Implements MenuListener.open
            Me.open()
        End Sub

        Private Sub jimpl_MenuListener_close_2() Implements MenuListener.close
            Me.close()
        End Sub

        Private Sub jimpl_DisplayChangeEventListener_onDisplayChangeEvent_1(ByVal jp0 As DisplayChangeEvent) Implements DisplayChangeEventListener.onDisplayChangeEvent
            Me.onDisplayChangeEvent(jp0)
        End Sub

        Private Sub jimpl_DemoPaintableInterface_showGamePaintable_1() Implements DemoPaintableInterface.showGamePaintable
            Me.showGamePaintable()
        End Sub

        Private Function jimpl_RunnableInterface_isRunning_1() As Boolean Implements RunnableInterface.isRunning
            Return Me.isRunning()
        End Function

        Private Sub jimpl_RunnableInterface_setRunning_2(ByVal jp0 As Boolean) Implements RunnableInterface.setRunning
            Me.setRunning(jp0)
        End Sub

        Private Sub jimpl_RunnableInterface_setThread_3(ByVal jp0 As Thread) Implements RunnableInterface.setThread
            Me.setThread(jp0)
        End Sub

        Private Sub jimpl_PaintableInterface_paint_1(ByVal jp0 As Graphics) Implements PaintableInterface.paint
            Me.paint(jp0)
        End Sub

        Private Sub jimpl_PaintableInterface_paintThreed_2(ByVal jp0 As Graphics) Implements PaintableInterface.paintThreed
            Me.paintThreed(jp0)
        End Sub

        Private Sub jimpl_ItemStateListener_itemStateChanged_1(ByVal jp0 As LcduiItem) Implements ItemStateListener.itemStateChanged
            Me.itemStateChanged(jp0)
        End Sub

        Private Sub jimpl_GameStateCompositeInterface_setGameState_1(ByVal jp0 As GameState) Implements GameStateCompositeInterface.setGameState
            Me.setGameState(jp0)
        End Sub

        Private Function jimpl_GameStateCompositeInterface_getGameState_2() As GameState Implements GameStateCompositeInterface.getGameState
            Return Me.getGameState()
        End Function

        Private Function jimpl_GameKeyEventSourceInterface_getSourceId_1() As Integer Implements GameKeyEventSourceInterface.getSourceId
            Return Me.getSourceId()
        End Function

        Private Sub jimpl_EventListenerInterface_onEvent_1(ByVal jp0 As AllBinaryEventObject) Implements EventListenerInterface.onEvent
            Me.onEvent(jp0)
        End Sub

        Private Sub jimpl_Runnable_run_1() Implements Runnable.run
            Me.run()
        End Sub
    End Class

End Namespace

