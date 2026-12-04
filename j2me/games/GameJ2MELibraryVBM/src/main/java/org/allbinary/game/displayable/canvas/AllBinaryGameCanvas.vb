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

    Public Class AllBinaryGameCanvas
        Inherits RunnableCanvas
        Implements AllBinaryGameCanvasInterface, GameCanvasRunnableInterface, MenuListener, IntermissionCompositeInterface, IntermissionEnableListenerInterface, PopupMenuInterface, DisplayChangeEventListener, UpdateMyFontInterface
        Public f_basicColorFactory As BasicColorFactory
        Public f_basicSetColorUtil As BasicColorSetUtil
        Public f_touchFeatureFactory As TouchFeatureFactory
        Public f_openGLFeatureFactory As OpenGLFeatureFactory
        Public f_touchButtonFactory As TouchButtonFactory
        Public f_gameAdStateFactory As GameAdStateFactory
        Public f_gameStrings As GameStrings
        Public f_gameInputStrings As GameInputStrings
        Public f_gameStateFactory As GameStateFactory
        Public f_gameTickTimeDelayHelper As GameTickTimeDelayHelper
        Public f_gameTickDisplayInfoSingleton As GameTickDisplayInfoSingleton
        Public f_gameRunnable As GameCanvasRunnable
        Public f_gamePauseRunnable As GameCanvasPauseRunnable
        Public f_formUtil As FormUtil
        Public f_myFormUtil As MyFormUtil
        Public f_updateMyFontProcessor As MyFontProcessor
        Public f_myFontProcessor As MyFontProcessor
        Public f_gameSpecificPaintable As Paintable
        Public f_sensorGameUpdateProcessor As SensorGameUpdateProcessor
        Public f_endGameInfo As EndGameInfo
        Public f_startIntermissionInterface As IntermissionInterface
        Public f_endLevelIntermissionInterface As IntermissionInterface
        Public f_gameLayerManager As AllBinaryGameLayerManager
        Public f_gameState As GameState
        Public f_gameOver As Boolean
        Public f_initialized As Boolean
        Public f_gameStateTimeHelper As TimeDelayHelper
        Public f_highScoresHelper As HighScoresHelperBaseInterface
        Public f_highScoreSubmitted As Boolean
        Public f_realHighScoresPaintable As HighScoresPaintable
        Public f_highScoresPaintable As Paintable
        Public f_localPlayerGameInputList As BasicArrayList
        Public f_isCheating As Boolean
        Public f_hashtable As ABHashtable
        Public f_isSingleKeyRepeatableProcessing As Boolean
        Public f_gameInitializationInterfaceFactoryInterface As BasicBuildGameInitializerFactory
        Public f_touchButtonsPaintable As Paintable
        Public f_touchPaintable As Paintable
        Public f_cheatProcessor As PlayerGameInput
        Public f_gameInputProcessor As Processor
        Public f_endGameProcessor As Processor
        Public f_realEndGameProcessor As Processor
        Public f_startIntermissionProcessor As Processor
        Public f_realStartIntermissionProcessor As Processor
        Public f_endGamePaintable As Paintable
        Public f_endGameStatePaintable As Paintable
        Public f_nonBotPaintable As Paintable
        Public f_intermissionPaintable As Paintable
        Public f_startIntermissionPaintable As InitUpdatePaintable
        Public f_mainStateProcessor As Processor
        Public f_processGameProcessor As Processor
        Public f_highScoresFactoryInterface As HighScoresFactoryInterface
        Public f_startLevel As Integer
        Public f_mainMenuInputProcessor As BasicMenuInputProcessor
        Public f_popupMenuInputProcessor As BasicMenuInputProcessor
        Public f_menuInputProcessor As BasicMenuInputProcessor
        Public f_menuForm As ScrollSelectionForm
        Public f_formPaintable As Paintable
        Public f_openMenuPaintable As Paintable
        Public f_menuPaintable As Paintable
        Public f_currentTouchInputFactory As BaseTouchInput
        Public f_colorFillPaintable As ColorFillBasePaintable
        Public f_baseGameStatistics As BaseGameStatistics
        Public f_primaryPlayerQueue As PlayerQueue
        Public f_secondaryPlayerQueue As PlayerQueue
        Public f_BUILD_GAME As String
        Public f_gameTypeFactory As GameTypeFactory
        Public f_screenCapture As ScreenCapture
        Public f_basicMotionGesturesHandler As BasicMotionGesturesHandler
        Public f_gameKeyEventHandler As GameKeyEventHandler
        Public f_gameBehavior As DemoGameBehavior
        Public f_menuBehavior As BaseMenuBehavior
        Public f_progressPaintable As PaintableInterface
        Public f_fontHeightP As Integer
        Public f_gameCanvasStartListener As DemoPaintableInterface
        Public f_rawGameInputProcessor As InputProcessor
        Public f_rawInputProcessor As InputProcessor
        Public f_inputProcessor As InputProcessor
        Public f_YIELD_SLEEP As Long
        Public Const f_id As Integer = 0
        Public Const f_TYPE As Integer = 2

        Private Sub jfields_AllBinaryGameCanvas()
            Me.f_basicColorFactory = BasicColorFactory.getInstance()
            Me.f_basicSetColorUtil = BasicColorSetUtil.getInstance()
            Me.f_touchFeatureFactory = TouchFeatureFactory.getInstance()
            Me.f_openGLFeatureFactory = OpenGLFeatureFactory.getInstance()
            Me.f_touchButtonFactory = TouchButtonFactory.getInstance()
            Me.f_gameAdStateFactory = GameAdStateFactory.getInstance()
            Me.f_gameStrings = GameStrings.getInstance()
            Me.f_gameInputStrings = GameInputStrings.getInstance()
            Me.f_gameStateFactory = GameStateFactory.getInstance()
            Me.f_gameTickTimeDelayHelper = GameTickTimeDelayHelperFactory.getInstance()
            Me.f_gameTickDisplayInfoSingleton = GameTickDisplayInfoSingleton.getInstance()
            Me.f_gameRunnable = New GameCanvasRunnable(Me)
            Me.f_gamePauseRunnable = New GameCanvasPauseRunnable(Me)
            Me.f_formUtil = FormUtil.getInstance()
            Me.f_myFormUtil = MyFormUtil.getInstance()
            Me.f_updateMyFontProcessor = New UpdateMyFontProcessor(Me)
            Me.f_myFontProcessor = Me.f_updateMyFontProcessor
            Me.f_gameSpecificPaintable = NullPaintable.getInstance()
            Me.f_sensorGameUpdateProcessor = New SingleSensorGameUpdateProcessor()
            Me.f_endGameInfo = New EndGameInfo()
            Me.f_startIntermissionInterface = New Intermission()
            Me.f_endLevelIntermissionInterface = New Intermission()
            Me.f_gameLayerManager = AllBinaryGameLayerManager.getNullInstance()
            Me.f_gameState = Me.f_gameStateFactory.f_NO_GAME_STATE
            Me.f_gameStateTimeHelper = New TimeDelayHelper(0)
            Me.f_realHighScoresPaintable = New HighScoresPaintable()
            Me.f_highScoresPaintable = NullPaintable.getInstance()
            Me.f_localPlayerGameInputList = New BasicArrayListD()
            Me.f_hashtable = Me.f_stdUtil.f_NULL_TABLE
            Me.f_gameInitializationInterfaceFactoryInterface = BasicBuildGameInitializerFactory.f_NULL_BASE_BUILD_GMAE_INITIALIZER_FACTORY
            Me.f_touchButtonsPaintable = NullPaintable.getInstance()
            Me.f_touchPaintable = NullPaintable.getInstance()
            Me.f_cheatProcessor = NoPlayerGameInput.getInstance()
            Me.f_gameInputProcessor = Processor.getInstance()
            Me.f_endGameProcessor = Processor.getInstance()
            Me.f_realEndGameProcessor = Processor.getInstance()
            Me.f_startIntermissionProcessor = Processor.getInstance()
            Me.f_realStartIntermissionProcessor = Processor.getInstance()
            Me.f_endGamePaintable = NullPaintable.getInstance()
            Me.f_endGameStatePaintable = NullPaintable.getInstance()
            Me.f_nonBotPaintable = NullPaintable.getInstance()
            Me.f_intermissionPaintable = NullPaintable.getInstance()
            Me.f_startIntermissionPaintable = NullInitUpdatePaintable.getInstance()
            Me.f_mainStateProcessor = Processor.getInstance()
            Me.f_processGameProcessor = Processor.getInstance()
            Me.f_mainMenuInputProcessor = NoMenuInputProcessor.getInstance()
            Me.f_popupMenuInputProcessor = NoMenuInputProcessor.getInstance()
            Me.f_menuInputProcessor = NoMenuInputProcessor.getInstance()
            Me.f_menuForm = ScrollSelectionForm.getNullScrollSelectionForm()
            Me.f_formPaintable = NullPaintable.getInstance()
            Me.f_openMenuPaintable = NullPaintable.getInstance()
            Me.f_menuPaintable = NullPaintable.getInstance()
            Me.f_currentTouchInputFactory = NoButtonsTouchInputFactory.getInstance()
            Me.f_colorFillPaintable = ColorFillPaintableFactory.getInstance().getInstance(Me.f_basicColorFactory.f_BLACK, True)
            Me.f_baseGameStatistics = GameStatisticsFactory.getInstance()
            Me.f_primaryPlayerQueue = PrimaryPlayerQueueFactory.getInstance()
            Me.f_secondaryPlayerQueue = SecondaryPlayerQueueFactory.getInstance()
            Me.f_BUILD_GAME = "buildGame"
            Me.f_gameTypeFactory = GameTypeFactory.getInstance()
            Me.f_screenCapture = ScreenCaptureFactory.getInstance()
            Me.f_basicMotionGesturesHandler = BasicMotionGesturesHandler.getInstance()
            Me.f_gameKeyEventHandler = GameKeyEventHandler.getInstance()
            Me.f_progressPaintable = ProgressCanvasFactory.getLazyInstance()
            Me.f_gameCanvasStartListener = NullDemoPaintable.f_NULL_DEMO_PAINTABLE
            Me.f_rawGameInputProcessor = New GameCanvasInputProcessor(Me)
            Me.f_rawInputProcessor = New FormInputProcessor(Me)
            Me.f_inputProcessor = Me.getRawGameInputProcessor()
            Me.f_YIELD_SLEEP = 100
        End Sub
    

        Public Sub New(ByVal commandListener_ As CommandListener, ByVal gameLayerManager As AllBinaryGameLayerManager, ByVal highScoresFactoryInterface_ As HighScoresFactoryInterface, ByVal gameInitializationInterfaceFactoryInterface_ As BasicBuildGameInitializerFactory, ByVal buffered As Boolean)
            MyBase.New(commandListener_, CanvasStrings.getInstance().f_EMPTY_CHILD_NAME_LIST, True)
            Me.jfields_AllBinaryGameCanvas()
        
        Me.f_highScoresHelper = highScoresFactoryInterface_.createHighScoresHelper()
        Me.f_gameInitializationInterfaceFactoryInterface = gameInitializationInterfaceFactoryInterface_
        Me.init(gameLayerManager, buffered)
        Me.f_highScoresFactoryInterface = highScoresFactoryInterface_
        If (JR.same(Me.f_gameLayerManager.getGameInfo().getGameType(), Me.f_gameTypeFactory.f_BOT)) OrElse (JR.same(Me.f_gameLayerManager.getGameInfo().getGameType(), Me.f_gameTypeFactory.f_NONE)) Then
            Me.f_gameBehavior = DemoGameBehavior.getInstance()
            Me.f_menuBehavior = BaseMenuBehavior.getInstance()
        Else
            Me.f_gameBehavior = BaseGameBehavior.getInstance()
            Me.f_menuBehavior = Me.getInGameMenuBehavior()
        End If
        Me.initPopupMenu()
        Me.initMenu()
        Me.initSpecialPaint()
        DisplayChangeEventHandler.getInstance().addListenerInterface(Me)
        End Sub
    

        Public Overridable Overloads Sub updateMeasurement(ByVal graphics_ As Graphics)
        Try
            Dim font_ As Font = graphics_.getFont()
            Me.f_logUtil.putF(JR.toString(New StringMaker().append(Me.f_commonStrings.f_START).append(Me.f_canvasStrings.f_FD_WIDTH).appendint(MyFontProcessor.defaultCharWidth(font_)).append(Me.f_canvasStrings.f_FD_HEIGHT).appendint(font_.getHeight())), Me, Me.f_canvasStrings.f_UPDATE_MEASUREMENT)
            Me.f_fontHeightP = font_.getHeight()
            Me.f_myFormUtil.updateMeasurement(graphics_)
            Dim popupMenuRectangle As Rectangle = Me.f_myFormUtil.getPopupMenuRectangle()
            Dim basicPopupMenuPaintable_ As BasicPopupMenuPaintable = (CType(Me.getOpenMenuPaintable(), BasicPopupMenuPaintable))
            basicPopupMenuPaintable_.init(popupMenuRectangle)
            If Not JR.same(Me.getPopupMenuInputProcessor(), NoMenuInputProcessor.getInstance()) Then
                Dim popupMenuInputProcessor_ As PopupMenuInputProcessor = (CType(Me.getPopupMenuInputProcessor(), PopupMenuInputProcessor))
                popupMenuInputProcessor_.init(popupMenuRectangle)
            End If
            Me.f_myFontProcessor = MyFontProcessor.getInstance()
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
    

        Public Overridable Overloads Function getInGameMenuBehavior() As BaseMenuBehavior
        Return InGameMenuBehavior.getInstance()
        End Function
    

        Public Overloads Overrides Sub setCurrentThread()
        If J2MEUtil.isHTML() Then
            MyBase.setCurrentThreadFake()
        Else
            MyBase.setCurrentThread()
        End If
        End Sub
    

        Public Overridable Overloads Sub onEvent(ByVal eventObject As AllBinaryEventObject)
        ForcedLogUtil.log(EventStrings.getInstance().f_PERFORMANCE_MESSAGE, Me)
        End Sub
    

        Public Overridable Overloads Sub onDisplayChangeEvent(ByVal displayChangeEvent_ As DisplayChangeEvent)
        Try
            Me.f_logUtil.putF(JR.toString(New StringMaker().append(Me.f_commonStrings.f_START).append(JR.toString(DisplayInfoSingleton.getInstance()))), Me, Me.f_canvasStrings.f_UPDATE_MEASUREMENT)
            Me.f_myFontProcessor = Me.f_updateMyFontProcessor
            Me.f_menuBehavior.onDisplayChangeEvent(Me, displayChangeEvent_)
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, Me.f_canvasStrings.f_ON_DISPLAY_CHANGE_EVENT, e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Sub updateMenuFromEvent(ByVal displayChangeEvent_ As DisplayChangeEvent)
        Dim formType_ As FormType = FormTypeFactory.getInstance().getFormType()
        Dim rectangle_ As Rectangle = Me.f_formUtil.createFormRectangle()
        Me.f_menuForm.init(rectangle_, formType_)
        If Not JR.same(Me.f_currentTouchInputFactory, NoButtonsTouchInputFactory.getInstance()) Then
            Me.f_touchButtonFactory.toggle(Me.isPaused(), Me.f_currentTouchInputFactory.getList())
        End If
        Me.f_myFontProcessor = Me.f_updateMyFontProcessor
        End Sub
    

        Public Overloads Overrides Sub processSleep()
        MyBase.processSleep()
        If AllBinaryMediaManager.update() Then
            If Not (Me.f_primaryPlayerQueue.process()) Then
                Me.f_secondaryPlayerQueue.process()
            End If
        End If
        If Me.f_menuInputProcessor.processInputList() <> (-1) Then
            Me.f_runnableCanvasRefreshHelper.process()
        End If
        End Sub
    

        Public Overridable Overloads Sub initPopupMenu()
        If JR.same(Me.f_popupMenuInputProcessor, NoMenuInputProcessor.getInstance()) Then
            Dim features_ As Features = Features.getInstance()
            Dim popupMenuRectangle As Rectangle = Me.f_myFormUtil.getPopupMenuRectangle()
            If features_.isFeature(Me.f_touchFeatureFactory.f_TOUCH_ENABLED) Then
                Me.setOpenMenuPaintable(New BasicPopupMenuPaintable(popupMenuRectangle, Me.f_gameLayerManager.getBackgroundBasicColor(), Me.f_gameLayerManager.getForegroundBasicColor()))
                Me.setPopupMenuInputProcessor(New PopupMenuInputProcessor(New BasicArrayListD(), -1, Me, popupMenuRectangle))
            End If
        Else
        End If
        End Sub
    

        Public Overridable Overloads Sub initMenu()
        Try
            Me.f_menuBehavior.initMenu(Me)
        Catch jex3 As System.Exception
            Dim jt3 As Object = JR.throwable(jex3)
            If TypeOf jt3 Is JException Then
                Dim e As JException = jt3
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "initMenu", e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Sub initMenu2()
        Me.closeMenu()
        Dim formType_ As FormType = FormTypeFactory.getInstance().getFormType()
        Dim gameLimitedCommandTextItemArrayFactory_ As GameLimitedCommandTextItemArrayFactory = GameLimitedCommandTextItemArrayFactory.getInstance()
        Dim commandTextItemArrayFactory_ As CommandTextItemArrayFactory = gameLimitedCommandTextItemArrayFactory_.getCommandTextItemArrayFactory()
        Dim items As ABCustomItem() = commandTextItemArrayFactory_.getInstance(Me.getCommandStack(), Me.f_gameLayerManager.getBackgroundBasicColor(), Me.f_gameLayerManager.getForegroundBasicColor())
        Dim rectangle_ As Rectangle = Me.f_formUtil.createFormRectangle()
        Me.setMenuForm(CommandCurrentSelectionFormFactory.getInstance(StringUtil.getInstance().f_EMPTY_STRING, items, rectangle_, formType_, 25, False, Me.f_gameLayerManager.getBackgroundBasicColor(), Me.f_gameLayerManager.getForegroundBasicColor()))
        Dim scrollSelectionForm_ As ScrollSelectionForm = Me.getMenuForm()
        Dim features_ As Features = Features.getInstance()
        If features_.isFeature(Me.f_touchFeatureFactory.f_TOUCH_ENABLED) Then
            Me.f_mainMenuInputProcessor = New PopupCommandFormInputProcessor(New BasicArrayListD(), -1, Me, scrollSelectionForm_, CType(Me.getPopupMenuInputProcessor(), PopupMenuInputProcessor))
        Else
        End If
        Me.setMenuInputProcessor(Me.getPopupMenuInputProcessor())
        If Not JR.same(scrollSelectionForm_, ScrollSelectionFormNoneFactory.getInstance()) Then
            Me.setFormPaintable(New FormPaintable(scrollSelectionForm_))
        Else
        End If
        Me.closeMenu()
        End Sub
    

        Public Overridable Overloads Sub updateMenu()
        Try
            Me.f_menuBehavior.updateMenu(Me)
        Catch jex4 As System.Exception
            Dim jt4 As Object = JR.throwable(jex4)
            If TypeOf jt4 Is JException Then
                Dim e As JException = jt4
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "initMenu", e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Sub updateMenu2()
        Dim scrollSelectionForm_ As ScrollSelectionForm = Me.getMenuForm()
        scrollSelectionForm_.deleteAll()
        Dim gameLimitedCommandTextItemArrayFactory_ As GameLimitedCommandTextItemArrayFactory = GameLimitedCommandTextItemArrayFactory.getInstance()
        Dim commandTextItemArrayFactory_ As CommandTextItemArrayFactory = gameLimitedCommandTextItemArrayFactory_.getCommandTextItemArrayFactory()
        Dim items As ABCustomItem() = commandTextItemArrayFactory_.getInstance(Me.getCommandStack(), Me.f_gameLayerManager.getBackgroundBasicColor(), Me.f_gameLayerManager.getForegroundBasicColor())
        Dim size As Integer = items.Length
        If True Then
        Dim index As Integer = 0
        Do While index < size
            scrollSelectionForm_.append(items(index))
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        Dim formType_ As FormType = FormTypeFactory.getInstance().getFormType()
        Dim rectangle_ As Rectangle = Me.f_formUtil.createFormRectangle()
        scrollSelectionForm_.init(rectangle_, formType_)
        End Sub
    

        Public Overloads Overrides Sub pause()
        Me.f_gameBehavior.pause(Me)
        Me.closeMenu()
        MyBase.pause()
        Me.f_touchButtonFactory.toggle(Me.isPaused(), BasicArrayListUtil.getInstance().getImmutableInstance())
        Me.f_tsUtil.gc()
        End Sub
    

        Public Overloads Overrides Sub unPause()
        Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, Me.f_gameStrings.f_UNPAUSE)
        Me.closeMenu()
        Me.f_tsUtil.gc()
        MyBase.unPause()
        Me.f_touchButtonFactory.toggle(Me.isPaused(), BasicArrayListUtil.getInstance().getImmutableInstance())
        Me.f_gameBehavior.unPause(Me)
        End Sub
    

        Public Overloads Overrides Function isPausable() As Boolean
        If JR.same(CurrentDisplayableFactory.getInstance().getUsedRunnable(), NullWaitGameRunnable.getInstance()) Then
            Return True
        Else
            Return False
        End If
        End Function
    

        Public Overridable Overloads Sub popupMenu()
        Me.f_menuBehavior.popupMenu(Me)
        End Sub
    

        Public Overridable Overloads Sub popupMenu2()
        Me.f_primaryPlayerQueue.add(SelectSound.getInstance())
        Me.setMenuPaintable(Me.getFormPaintable())
        Me.setMenuInputProcessor(Me.f_mainMenuInputProcessor)
        Me.f_basicMotionGesturesHandler.addListenerInterface(Me.f_mainMenuInputProcessor)
        Me.f_gameKeyEventHandler.addListener(Me.f_mainMenuInputProcessor)
        End Sub
    

        Public Overridable Overloads Sub toggleMenu()
        Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, Me.f_gameStrings.f_TOGGLE_MENU)
        If JR.same(Me.getMenuPaintable(), Me.getOpenMenuPaintable()) Then
            Me.pause()
            Me.updateMenu()
            Me.popupMenu()
        ElseIf JR.same(Me.getMenuPaintable(), Me.getFormPaintable()) Then
            Me.f_primaryPlayerQueue.add(SelectSound.getInstance())
            Me.unPause()
        End If
        End Sub
    

        Public Overridable Overloads Sub closeMenu()
        Me.f_menuBehavior.closeMenu(Me)
        End Sub
    

        Public Overridable Overloads Sub closeMenu2()
        Me.setMenuPaintable(Me.getOpenMenuPaintable())
        Me.f_basicMotionGesturesHandler.removeListener(Me.f_mainMenuInputProcessor)
        Me.f_gameKeyEventHandler.removeListener(Me.f_mainMenuInputProcessor)
        Me.setMenuInputProcessor(Me.getPopupMenuInputProcessor())
        End Sub
    

        Public Overridable Overloads Sub open()
        Me.f_basicMotionGesturesHandler.addListenerInterface(Me.f_menuInputProcessor)
        Me.f_gameKeyEventHandler.addListener(Me.f_menuInputProcessor)
        End Sub
    

        Public Overridable Overloads Sub close()
        Me.f_basicMotionGesturesHandler.removeListener(Me.f_menuInputProcessor)
        Me.f_gameKeyEventHandler.removeListener(Me.f_menuInputProcessor)
        Me.f_primaryPlayerQueue.clear()
        Me.f_secondaryPlayerQueue.clear()
        End Sub
    

        Public Overridable Overloads Sub processorInit()
        Me.setMainStateProcessor(Processor.getInstance())
        Me.setProcessGameProcessorInit()
        End Sub
    

        Public Overridable Overloads Sub setProcessGameProcessorInit()
        Me.setProcessGameProcessor(New GameProcessor(Me))
        End Sub
    

        Public Overridable Overloads Sub initSpecialPaint()
        Me.f_menuBehavior.initSpecialPaint(Me)
        End Sub
    

        Public Overloads Sub init(ByVal gameLayerManager As AllBinaryGameLayerManager, ByVal buffered As Boolean)
        Me.f_gameStateTimeHelper.setStartTimeTNT()
        Me.setHighScoreSubmitted(False)
        Me.setLayerManager(gameLayerManager)
        If Not (buffered) Then
            Dim BUFF_MESSAGE As String = "XXX Not Buffering Causes Concurrency Issues XXX"
            Me.f_logUtil.putF(BUFF_MESSAGE, Me, Me.f_commonStrings.f_CONSTRUCTOR)
        Else
            Throw JR.toThrow(New JException("Buffering is disabled"))
        End If
        Me.setGameInputProcessor(Processor.getInstance())
        Dim features_ As Features = Features.getInstance()
        If features_.isFeature(GameFeatureFactory.getInstance().f_CHEATING) Then
            Me.f_isCheating = True
            Me.f_cheatProcessor = New CheatGameInputProcessor(Me)
            Me.f_gameKeyEventHandler.addListener(Me.f_cheatProcessor)
        Else
            Me.f_isCheating = False
            Me.f_cheatProcessor = NoPlayerGameInput.getInstance()
        End If
        Me.f_realEndGameProcessor = New EndGameProcessor(Me)
        Me.setEndGameProcessor(Processor.getInstance())
        Me.f_realStartIntermissionProcessor = New StartIntermissionProcessor(Me)
        Me.f_startIntermissionProcessor = Processor.getInstance()
        Me.setEndGameStatePaintable(New EndGamePaintable(Me))
        Me.setEndGamePaintable(NullPaintable.getInstance())
        Me.setIntermissionPaintable(NullPaintable.getInstance())
        Me.getStartIntermissionInterface().setListener(Me)
        End Sub
    

        Public Overridable Overloads Sub notifyIntermission(ByVal enable As Boolean)
        If enable Then
            Me.f_startIntermissionProcessor = Me.f_realStartIntermissionProcessor
        Else
            Me.f_startIntermissionProcessor = Processor.getInstance()
        End If
        If enable Then
            Me.setIntermissionPaintable(Me.getStartIntermissionPaintable())
        Else
            Me.setIntermissionPaintable(NullPaintable.getInstance())
        End If
        End Sub
    

        Public Overridable Overloads Sub mediaInit()
        ForcedLogUtil.log(Me.f_commonStrings.f_NOT_IMPLEMENTED, Me)
        End Sub
    

        Public Overridable Overloads Sub initConfigurable(ByVal abeClientInformation As AbeClientInformationInterface)
        Dim progressCanvas_ As ProgressCanvas = ProgressCanvasFactory.getInstance()
        progressCanvas_.addNormalPortion(50, "Setting Configurables")
        GameInitializationUtil.getInstance().initGame(abeClientInformation, Me, Me.f_gameInitializationInterfaceFactoryInterface)
        Dim gameFeatureFactory_ As GameFeatureFactory = GameFeatureFactory.getInstance()
        Dim changedGameFeatureListener_ As ChangedGameFeatureListener = ChangedGameFeatureListener.getInstance()
        If changedGameFeatureListener_.isChangedFeature(gameFeatureFactory_.f_SOUND) Then
            Dim features_ As Features = Features.getInstance()
            Me.f_logUtil.putF(JR.toString(New StringMaker().append("Sound Changing To: ").appendboolean(features_.isFeature(gameFeatureFactory_.f_SOUND))), Me, "initConfigurable")
            Me.mediaInit()
            changedGameFeatureListener_.remove(gameFeatureFactory_.f_SOUND)
        End If
        Dim sensorFeatureFactory_ As SensorFeatureFactory = SensorFeatureFactory.getInstance()
        If (changedGameFeatureListener_.isChangedFeature(sensorFeatureFactory_.f_ORIENTATION_SENSORS) OrElse changedGameFeatureListener_.isChangedFeature(sensorFeatureFactory_.f_NO_ORIENTATION)) OrElse changedGameFeatureListener_.isChangedFeature(sensorFeatureFactory_.f_SIMULATED_ORIENTATION_SENSORS) Then
            changedGameFeatureListener_.remove(sensorFeatureFactory_.f_NO_ORIENTATION)
            changedGameFeatureListener_.remove(sensorFeatureFactory_.f_ORIENTATION_SENSORS)
            changedGameFeatureListener_.remove(sensorFeatureFactory_.f_SIMULATED_ORIENTATION_SENSORS)
        End If
        Dim resourceLoadingLevelFactory_ As ResourceLoadingLevelFactory = ResourceLoadingLevelFactory.getInstance()
        Me.loadResourceLoadingLevel(resourceLoadingLevelFactory_.f_LOAD_GAME)
        End Sub
    

        Public Overridable Overloads Sub initApp(ByVal abeClientInformation As AbeClientInformationInterface)
        Me.initConfigurable(abeClientInformation)
        Me.processorInit()
        Me.f_sensorGameUpdateProcessor.process(Me.f_gameLayerManager)
        Me.f_sensorGameUpdateProcessor.sendNotifications(Me.f_gameLayerManager)
        Me.initTouch()
        End Sub
    

        Public Overridable Overloads Sub initTouch()
        Dim gameInitializedEvent_ As GameInitializedEvent = GameInitializationUtil.getInstance().f_EVENT
        Dim resourceLoadingLevelFactory_ As ResourceLoadingLevelFactory = ResourceLoadingLevelFactory.getInstance()
        gameInitializedEvent_.setResourceLoadingLevel(resourceLoadingLevelFactory_.f_LOAD_TOUCH)
        GameInitializedEventHandler.getInstance().fireEvent(gameInitializedEvent_)
        Me.f_touchButtonFactory.defaultList()
        Me.updateTouch()
        Me.postInitTouch()
        End Sub
    

        Public Overridable Overloads Sub updateCurrentTouchInputFactory(ByVal nextTouchInput As BaseTouchInput)
        If Not JR.same(nextTouchInput, Me.f_currentTouchInputFactory) Then
            Me.f_currentTouchInputFactory = nextTouchInput
            PreLogUtil.put(JR.toString(Me.f_currentTouchInputFactory), Me, Me.f_gameInputStrings.f_UDPATE_CURRENT_TOUCH_INPUT_FACTORY)
            Me.f_touchButtonFactory.toggle(Me.isPaused(), Me.f_currentTouchInputFactory.getList())
        End If
        End Sub
    

        Public Overridable Overloads Sub updateTouch()
        Me.f_gameBehavior.updateTouch(Me)
        End Sub
    

        Public Overridable Overloads Sub updateTouch2()
        Dim features_ As Features = Features.getInstance()
        If features_.isFeature(Me.f_touchFeatureFactory.f_AUTO_HIDE_SHOW_SCREEN_BUTTONS) Then
            If (Me.f_gameLayerManager.getGameInfo().getCurrentLevel() - Me.getStartLevel()) = 1 Then
                Me.setTouchPaintableP(NullPaintable.getInstance())
            End If
        End If
        End Sub
    

        Public Overridable Overloads Sub postInitTouch()
        Me.setTouchButtonsPaintable(TouchButtonsPaintableFactory.getInstance(Me.f_gameLayerManager.getForegroundBasicColor()))
        Me.updateScreenButtonPaintable()
        End Sub
    

        Public Overloads Overrides Sub initCommands(ByVal cmdListener As CommandListener)
        Me.removeAllCommands()
        Me.addCommands()
        Me.setCommandListener(cmdListener)
        End Sub
    

        Public Overridable Overloads Sub addCommands()
        Dim gameCommandsFactory_ As GameCommandsFactory = GameCommandsFactory.getInstance()
        Dim myCommandsFactory_ As MyCommandsFactory = MyCommandsFactory.getInstance()
        If Not JR.same(DebugFactory.getInstance(), NoDebug.getInstance()) Then
            Me.addCommand(gameCommandsFactory_.f_START_TRACE)
        End If
        Me.addCommand(gameCommandsFactory_.f_RESTART_COMMAND)
        Me.addCommand(myCommandsFactory_.f_PAUSE_COMMAND)
        Me.addCommand(gameCommandsFactory_.f_QUIT_COMMAND)
        Dim isOverScan As Boolean = OperatingSystemFactory.getInstance().getOperatingSystemInstance().isOverScan()
        If J2MEUtil.isHTML() Then
        ElseIf SWTUtil.f_isSWT Then
        ElseIf Not (isOverScan) Then
            If TouchScreenFactory.getInstance().isTouch() AndAlso New InGameFeatures().isAny() Then
                Me.addCommand(InGameOptionsForm.f_DISPLAY)
            End If
            Me.addCommand(gameCommandsFactory_.f_SAVE)
            Me.addCommand(gameCommandsFactory_.f_DISPLAY_LOAD_FORM)
        End If
        End Sub
    

        Public Overridable Overloads Sub itemStateChanged(ByVal item As LcduiItem)
        Try
            Dim itemLabel As String = item.getLabel()
            Me.f_logUtil.putF(JR.toString(New StringMaker().append(Me.f_commonLabels.f_ITEM_LABEL).append(itemLabel)), Me, "itemStateChanged")
            If TypeOf item Is ChoiceGroup Then
                Dim gameFeatureUtil_ As GameFeatureUtil = GameFeatureUtil.getInstance()
                If gameFeatureUtil_.isExclusive(itemLabel) Then
                    gameFeatureUtil_.updateExclusiveForChoiceGroup(CType(item, ChoiceGroup))
                Else
                    gameFeatureUtil_.updateMultiple(CType(item, ChoiceGroup))
                End If
            End If
            Me.f_sensorGameUpdateProcessor.process(Me.f_gameLayerManager)
            Me.updateTouch()
            Me.updateScreenButtonPaintable()
            Me.f_sensorGameUpdateProcessor.sendNotifications(Me.f_gameLayerManager)
        Catch jex5 As System.Exception
            Dim jt5 As Object = JR.throwable(jex5)
            If TypeOf jt5 Is JException Then
                Dim e As JException = jt5
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "itemStateChanged", e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Sub updateScreenButtonPaintable()
        Me.f_gameBehavior.updateScreenButtonPaintable(Me)
        End Sub
    

        Public Overridable Overloads Sub updateScreenButtonPaintable2()
        Dim features_ As Features = Features.getInstance()
        If features_.isFeature(Me.f_touchFeatureFactory.f_AUTO_HIDE_SHOW_SCREEN_BUTTONS) Then
            Me.setTouchPaintableP(Me.getTouchButtonsPaintable())
            Me.setStartLevel(Me.f_gameLayerManager.getGameInfo().getCurrentLevel())
        ElseIf features_.isFeature(Me.f_touchFeatureFactory.f_SHOW_SCREEN_BUTTONS) Then
            Me.setTouchPaintableP(Me.getTouchButtonsPaintable())
        ElseIf features_.isFeature(Me.f_touchFeatureFactory.f_HIDE_SCREEN_BUTTONS) Then
            Me.setTouchPaintableP(NullPaintable.getInstance())
        Else
            Me.setTouchPaintableP(NullPaintable.getInstance())
        End If
        End Sub
    

        Public Overridable Overloads Function getLayerManager() As AllBinaryGameLayerManager
        Return Me.f_gameLayerManager
        End Function
    

        Public Overridable Overloads Sub setLayerManager(ByVal layerManager_ As AllBinaryGameLayerManager)
        Me.f_gameLayerManager = layerManager_
        End Sub
    

        Public Overridable Overloads Function isGameOver() As Boolean
        Return Me.f_gameOver
        End Function
    

        Public Overridable Overloads Sub setGameOver(ByVal gameOver As Boolean)
        Me.f_gameOver = gameOver
        End Sub
    

        Public Overridable Overloads Sub processGameOver()
        PreLogUtil.put(Me.f_commonStrings.f_START, Me, Me.f_gameStrings.f_SET_GAME_OVER)
        Me.setGameOver(True)
        Me.removePauseCommand()
        Me.setGameState(Me.f_gameStateFactory.f_SHOW_END_RESULT_GAME_STATE)
        Me.setEndGamePaintable(Me.getEndGameStatePaintable())
        End Sub
    

        Public Overridable Overloads Function isHighScoreSubmitted() As Boolean
        Return Me.f_highScoreSubmitted
        End Function
    

        Public Overridable Overloads Sub setHighScoreSubmitted(ByVal highScoreSubmitted As Boolean)
        Me.f_highScoreSubmitted = highScoreSubmitted
        If highScoreSubmitted Then
            Me.f_highScoresHelper.setSelectedHighScores(NullHighScoresSingletonFactory.getInstance())
        End If
        Me.f_logUtil.putF(JR.toString(New StringMaker().append("isHighScoreSubmitted: ").appendboolean(highScoreSubmitted)), Me, "setHighScoreSubmitted")
        End Sub
    

        Public Overridable Overloads Function getGameState() As GameState
        Return Me.f_gameState
        End Function
    

        Public Overridable Overloads Sub setGameState(ByVal gameState_ As GameState)
        Me.f_logUtil.putF(JR.toString(New StringMaker().append(Me.f_gameStrings.f_GAME_STATE).append(Me.f_stringUtil.toString(gameState_))), Me, Me.f_gameStrings.f_SET_GAME_STATE)
        Me.f_gameState = gameState_
        Me.f_gameStateTimeHelper.setStartTimeTNT()
        Me.updateEndGameProcessor()
        Me.updateGameKeyEventProcessor()
        Me.f_gameBehavior.setGameState(Me)
        End Sub
    

        Public Overridable Overloads Sub updateGameState()
        Dim gameAdState_ As GameAdState = Me.f_gameAdStateFactory.getCurrentInstance()
        gameAdState_.processAdState(Me.f_gameState, Me.f_gameLayerManager.getGameInfo().getGameType())
        If Not JR.same(Me.f_gameState, Me.f_gameStateFactory.f_PLAYING_GAME_STATE) Then
            gameAdState_.processPageAdState()
        End If
        End Sub
    

        Public Overloads Sub updateGameKeyEventProcessor()
        If (Not JR.same(Me.getGameState(), Me.f_gameStateFactory.f_PLAYING_GAME_STATE)) OrElse Me.f_isCheating Then
        Else
        End If
        End Sub
    

        Public Overridable Overloads Sub removeAllGameKeyInputListenersOnBuild()
        Me.removeAllGameKeyInputListeners()
        End Sub
    

        Public Overridable Overloads Sub removeAllGameKeyInputListeners()
        Me.f_gameBehavior.removeAllGameKeyInputListeners(Me)
        End Sub
    

        Public Overridable Overloads Sub removeAllGameKeyInputListeners2()
        Me.f_logUtil.putF("Remove PlayerInput Listeners", Me, "removeAllGameKeyInputListeners")
        If True Then
        Dim index As Integer = Me.f_localPlayerGameInputList.size() - 1
        Do While index >= 0
            Dim playerGameInput_ As PlayerGameInput = CType(Me.f_localPlayerGameInputList.[get](index), PlayerGameInput)
            Me.removeKeyInputListener(playerGameInput_)
            playerGameInput_.removeNonAIInputGameKeyEvents()
        jcontinue2:
            index -= 1
        Loop
        End If
        jbreak2:
        End Sub
    

        Public Overridable Overloads Sub removeKeyInputListener(ByVal playerGameInput_ As PlayerGameInput)
        Me.f_gameKeyEventHandler.removeListener(playerGameInput_)
        End Sub
    

        Public Overridable Overloads Sub updateEndGameProcessor()
        Me.f_gameBehavior.updateEndGameProcessor(Me)
        End Sub
    

        Public Overridable Overloads Sub updateEndGameProcessor2()
        If (JR.same(Me.getGameState(), Me.f_gameStateFactory.f_SHOW_END_RESULT_GAME_STATE)) OrElse (JR.same(Me.getGameState(), Me.f_gameStateFactory.f_SHOW_HIGH_SCORE_GAME_STATE)) Then
            Me.setEndGameProcessor(Me.f_realEndGameProcessor)
        Else
            Me.setEndGameProcessor(Processor.getInstance())
        End If
        End Sub
    

        Public Overridable Overloads Sub buildGameInit(ByVal isPortion As Boolean)
        End Sub
    

        Public Overridable Overloads Sub cleanupGame()
        Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, Me.f_commonStrings.f_CLEANUP)
        Dim progressCanvas_ As ProgressCanvas = ProgressCanvasFactory.getInstance()
        progressCanvas_.addNormalPortion(10, "Cleaning Up")
        Me.f_primaryPlayerQueue.clear()
        Me.f_secondaryPlayerQueue.clear()
        GameLevelDisplayChangeEventListenersFactory.getInstance().clear()
        End Sub
    

        Public Overridable Overloads Sub loadResourceLoadingLevel(ByVal resourceLoadingLevel_ As ResourceLoadingLevel)
        Dim gameInitializedEvent_ As GameInitializedEvent = GameInitializationUtil.getInstance().f_EVENT
        gameInitializedEvent_.setResourceLoadingLevel(resourceLoadingLevel_)
        GameInitializedEventHandler.getInstance().fireEvent(gameInitializedEvent_)
        End Sub
    

        Public Overridable Overloads Sub loadResources(ByVal level As Integer)
        Dim gameInitializedEvent_ As GameInitializedEvent = GameInitializationUtil.getInstance().f_EVENT
        gameInitializedEvent_.setLevel(level)
        GameInitializedEventHandler.getInstance().fireEvent(gameInitializedEvent_)
        End Sub
    

        Public Overridable Overloads Sub updateColor()
        End Sub
    

        Public Overridable Overloads Sub buildGame(ByVal portion As Integer)
        Me.f_screenCapture.endRecording()
        Me.f_screenCapture.startRecording()
        Dim progressCanvas_ As ProgressCanvas = ProgressCanvasFactory.getInstance()
        Dim features_ As Features = Features.getInstance()
        progressCanvas_.addNormalPortion(portion, "Generic Build")
        Me.removeAllGameKeyInputListenersOnBuild()
        Me.updateTouch()
        progressCanvas_.addNormalPortion(portion, "High Scores")
        Me.f_highScoresFactoryInterface.fetchHighScores(Me.f_gameLayerManager.getGameInfo(), Me.f_highScoresHelper)
        Me.setHighScoresPaintable(NullPaintable.getInstance())
        progressCanvas_.addNormalPortion(portion, "Finishing.")
        Me.getEndGameInfoP().update(Me.getLayerManager().getGameInfo(), Me)
        Me.f_isSingleKeyRepeatableProcessing = features_.isFeature(InputFeatureFactory.getInstance().f_SINGLE_KEY_REPEAT_PRESS)
        Me.setGameOver(False)
        progressCanvas_.addNormalPortion(portion, "Finishing..")
        Me.updateColor()
        Me.getStartIntermissionPaintable().update()
        If Not (Me.isRunningInAnotherThread()) Then
            Return
        End If
        progressCanvas_.addNormalPortion(portion, "Finishing...")
        If Me.isMainCanvas() OrElse (Not (Me.isInitialized())) Then
            If features_.isFeature(MainFeatureFactory.getInstance().f_LOAD_ONDEMAND) Then
                If Me.getCustomCommandListener() IsNot Nothing Then
                    progressCanvas_.[end]()
                End If
            Else
                progressCanvas_.[end]()
            End If
            Me.setInitialized(True)
        End If
        If JR.same(Me.getCustomCommandListener(), NullCommandListener.f_NULL_COMMAND_LISTENER) Then
            Me.f_logUtil.putF("Show Game Paintable in DemoCanvas Thread", Me, Me.f_BUILD_GAME)
            Me.f_gameCanvasStartListener.showGamePaintable()
        Else
            Me.f_logUtil.putF("No GameCanvasStartListener", Me, Me.f_BUILD_GAME)
        End If
        Me.f_colorFillPaintable.setBasicColorP(Me.f_gameLayerManager.getBackgroundBasicColor())
        Me.f_gameBehavior.buildGame(Me)
        End Sub
    

        Public Overridable Overloads Sub buildGame2()
        PreLogUtil.put(JR.toString(New StringMaker().append(Me.f_gameInputStrings.f_ENABLE_PLAYER_GAME_INPUTS).appendint(Me.f_localPlayerGameInputList.size())), Me, Me.f_BUILD_GAME)
        Dim playerGameInput_ As PlayerGameInput = Nothing
        If True Then
        Dim index As Integer = Me.f_localPlayerGameInputList.size() - 1
        Do While index >= 0
            playerGameInput_ = CType(Me.f_localPlayerGameInputList.[get](index), PlayerGameInput)
            PreLogUtil.put(JR.toString(New StringMaker().append(Me.f_gameInputStrings.f_ENABLE_PLAYER_GAME_INPUT).append(JR.toString(playerGameInput_))), Me, Me.f_BUILD_GAME)
            playerGameInput_.removeNonAIInputGameKeyEvents()
            Me.addKeyInputListener(playerGameInput_)
        jcontinue3:
            index -= 1
        Loop
        End If
        jbreak3:
        End Sub
    

        Public Overridable Overloads Sub addKeyInputListener(ByVal playerGameInput_ As PlayerGameInput)
        GameKeyEventHandler.getInstance().addListenerForPlayer(playerGameInput_, playerGameInput_.getPlayerInputId())
        End Sub
    

        Public Overridable Overloads Sub setGameCanvasStartListener(ByVal gameCanvasStartListener As DemoPaintableInterface)
        Me.f_gameCanvasStartListener = gameCanvasStartListener
        End Sub
    

        Public Overridable Overloads Sub loadState()
        Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, Me.f_commonStrings.f_LOAD)
        Dim hashtable_ As ABHashtable = Me.getLoadStateHashtable()
        If (hashtable_ IsNot Nothing) AndAlso (hashtable_.size() > 0) Then
            Dim levelAsString As String = CType(hashtable_.[get](CObj(GameInfo.f_LEVEL_NAME)), String)
            Dim level As Integer = JInteger.valueOf(levelAsString).intValue()
            Dim gameInfo_ As GameInfo = Me.f_gameLayerManager.getGameInfo()
            gameInfo_.setCurrentLevel(level)
        End If
        End Sub
    

        Public Overridable Overloads Function getLoadStateHashtable() As ABHashtable
        Me.f_logUtil.putF(JR.toString(New StringMaker().append(Me.f_commonLabels.f_START_LABEL).append(Me.f_stringUtil.toString(Me.f_hashtable))), Me, "getLoadStateHashtable")
        Return Me.f_hashtable
        End Function
    

        Public Overridable Overloads Sub setLoadStateHashtable(ByVal hashtable_ As ABHashtable)
        Me.f_logUtil.putF(JR.toString(New StringMaker().append(Me.f_commonLabels.f_START_LABEL).append(Me.f_stringUtil.toString(hashtable_))), Me, "setLoadStateHashtable")
        Me.f_hashtable = hashtable_
        End Sub
    

        Public Overridable Overloads Function getCurrentStateHashtable() As ABHashtable
        Dim hashtable_ As ABHashtable = Me.f_stdUtil.createHashtable()
        Dim level As Integer = Me.f_gameLayerManager.getGameInfo().getCurrentLevel()
        hashtable_.put(JString.toString(GameInfo.f_LEVEL_NAME), JInteger.toString(level))
        Me.f_logUtil.putF(JR.toString(New StringMaker().append("End: ").append(Me.f_stringUtil.toString(hashtable_))), Me, "getCurrentStateHashtable")
        Return hashtable_
        End Function
    

        Public Overridable Overloads Sub paintGameOver(ByVal graphics_ As Graphics)
        ForcedLogUtil.log(Me.f_commonStrings.f_NOT_IMPLEMENTED, Me)
        End Sub
    

        Public Overloads Overrides Sub draw(ByVal graphics_ As Graphics)
        Me.f_colorFillPaintable.paint(graphics_)
        Me.f_basicSetColorUtil.setBasicColorP(graphics_, Me.f_gameLayerManager.getForegroundBasicColor())
        Me.f_gameSpecificPaintable.paint(graphics_)
        End Sub
    

        Public Overridable Overloads Sub clear(ByVal graphics_ As Graphics)
        Me.f_colorFillPaintable.paint(graphics_)
        End Sub
    

        Public Overloads Overrides Sub paint(ByVal graphics_ As Graphics)
        Me.f_myFontProcessor.process(graphics_)
        Me.f_baseGameStatistics.nextRefresh()
        Me.draw(graphics_)
        Me.f_menuPaintable.paint(graphics_)
        Me.f_progressPaintable.paint(graphics_)
        End Sub
    

        Public Overridable Overloads Sub paintThreed(ByVal graphics_ As Graphics)
        End Sub
    

        Public Overridable Overloads Sub processEndLevelIntermissionGameState()
        End Sub
    

        Public Overridable Overloads Sub nonBotPaint(ByVal graphics_ As Graphics)
        Me.f_endGamePaintable.paint(graphics_)
        Me.f_intermissionPaintable.paint(graphics_)
        Me.paintIntermission(graphics_)
        Me.f_touchPaintable.paint(graphics_)
        End Sub
    

        Public Overridable Overloads Sub paintIntermission(ByVal graphics_ As Graphics)
        End Sub
    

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
        Me.f_inputProcessor.keyPressedByDevice(keyCode, deviceId)
        End Sub
    

        Public Overloads Overrides Sub keyRepeatedByDevice(ByVal keyCode As Integer, ByVal deviceId As Integer)
        If Me.f_isSingleKeyRepeatableProcessing Then
            Me.f_inputProcessor.keyPressedByDevice(keyCode, deviceId)
        End If
        End Sub
    

        Public Overloads Overrides Sub keyReleasedByDevice(ByVal keyCode As Integer, ByVal deviceId As Integer)
        Me.f_inputProcessor.keyReleasedByDevice(Me, keyCode, deviceId)
        End Sub
    

        Public Overridable Overloads Sub handleRawKey(ByVal keyCode As Integer, ByVal deviceId As Integer, ByVal repeated As Boolean)
        End Sub
    

        Public Overridable Overloads Function endProgress(ByVal isProgress As Boolean) As Integer
        Dim portion As Integer = 30
        If isProgress AndAlso Me.isMainCanvas() Then
            Dim myCommandsFactory_ As MyCommandsFactory = MyCommandsFactory.getInstance()
            Dim progressCanvas_ As ProgressCanvas = ProgressCanvasFactory.getInstance()
            progressCanvas_.start()
            Me.getCustomCommandListener().commandAction(myCommandsFactory_.f_SET_DISPLAYABLE, progressCanvas_)
            portion = 4
        End If
        Return portion
        End Function
    

        Public Overridable Overloads Sub processPlayingGame()
        Me.f_cheatProcessor.update()
        Me.f_sensorGameUpdateProcessor.getInputSensor().update()
        Me.f_gameInputProcessor.process()
        Me.f_gameLayerManager.process()
        Me.f_startIntermissionProcessor.process()
        End Sub
    

        Public Overridable Overloads Sub threadInit()
        End Sub
    

        Public Overridable Overloads Sub processGame()
        MyBase.process()
        If AllBinaryMediaManager.update() Then
            If Not (Me.f_primaryPlayerQueue.process()) Then
                Me.f_secondaryPlayerQueue.process()
            End If
        End If
        Me.f_mainStateProcessor.process()
        Me.f_menuInputProcessor.processInputList()
        Me.f_endGameProcessor.process()
        Me.f_baseGameStatistics.nextFrame()
        End Sub
    

        Public Overridable Overloads Sub notifyDonePainting()
        If True Then
            Me.f_threadObjectUtil.notifyObject(Me)
        End If
        End Sub
    

        Public Overridable Overloads Sub shouldWait()
        Dim features_ As Features = Features.getInstance()
        If AndroidUtil.isAndroid() Then
        ElseIf features_.isFeature(Me.f_openGLFeatureFactory.f_OPENGL_2D) Then
        Else
            If features_.isDefault(Me.f_openGLFeatureFactory.f_OPENGL) Then
                Dim openGLImageSpecificFactory_ As OpenGLImageSpecificFactory = OpenGLImageSpecificFactory.getInstance()
                Do While openGLImageSpecificFactory_.f_updating
                    Thread.sleep(Me.f_YIELD_SLEEP)
                jcontinue4:
                Loop
                jbreak4:
            End If
        End If
        End Sub
    

        Public Overloads Overrides Sub run()
        Try
            Me.f_logUtil.putF(Me.f_commonStrings.f_START_RUNNABLE, Me, Me.f_commonStrings.f_RUN)
            Dim progressCanvas_ As ProgressCanvas = ProgressCanvasFactory.getInstance()
            progressCanvas_.addNormalPortion(50, "Game Thread")
            Me.setCurrentThread()
            Me.setRunning(True)
            If JR.same(Me.getCustomCommandListener(), NullCommandListener.f_NULL_COMMAND_LISTENER) Then
                Thread.sleep(Me.f_YIELD_SLEEP)
            End If
            Me.shouldWait()
            Me.threadInit()
            If JR.same(Me.getCustomCommandListener(), NullCommandListener.f_NULL_COMMAND_LISTENER) Then
                Thread.sleep(Me.f_YIELD_SLEEP)
            End If
            Me.open()
            Dim gameAdState_ As GameAdState = Me.f_gameAdStateFactory.getCurrentInstance()
            gameAdState_.init()
            gameAdState_.setGameIsReady(True)
            Me.f_gameBehavior.run(Me)
            Me.f_logUtil.putF(Me.f_commonStrings.f_END_RUNNABLE, Me, Me.f_commonStrings.f_RUN)
        Catch jex6 As System.Exception
            Dim jt6 As Object = JR.throwable(jex6)
            If TypeOf jt6 Is JException Then
                Dim e As JException = jt6
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, Me.f_commonStrings.f_RUN, e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Sub run2()
        Dim features_ As Features = Features.getInstance()
        If features_.isDefault(Me.f_openGLFeatureFactory.f_OPENGL_AS_GAME_THREAD) OrElse J2MEUtil.isHTML() Then
            If features_.isDefault(Me.f_openGLFeatureFactory.f_OPENGL_AS_GAME_THREAD) Then
                Me.f_logUtil.putF(Me.f_openGLFeatureFactory.f_OPENGL_AS_GAME_THREAD.getName(), Me, Me.f_commonStrings.f_RUN)
            End If
            If J2MEUtil.isHTML() Then
                Me.f_logUtil.putF(GraphicsStrings.getInstance().f_HTML, Me, Me.f_commonStrings.f_RUN)
            End If
            Dim currentDisplayableFactory_ As CurrentDisplayableFactory = CurrentDisplayableFactory.getInstance()
            currentDisplayableFactory_.setRunnable(Me.f_gameRunnable)
            currentDisplayableFactory_.setDisplayable(Me)
            OpenGLThreadUtil.getInstance().onResume()
        ElseIf features_.isDefault(Me.f_openGLFeatureFactory.f_OPENGL_AND_GAME_HAVE_DIFFERENT_THREADS) Then
            Me.f_logUtil.putF(Me.f_openGLFeatureFactory.f_OPENGL_AND_GAME_HAVE_DIFFERENT_THREADS.getName(), Me, Me.f_commonStrings.f_RUN)
            OpenGLThreadUtil.getInstance().onResume()
            Do While Me.isRunning()
                Me.run3()
            jcontinue6:
            Loop
            jbreak6:
            Me.[end]()
        Else
            Me.f_logUtil.putF("this thread", Me, Me.f_commonStrings.f_RUN)
            Do While Me.isRunning()
                Me.run3()
            jcontinue5:
            Loop
            jbreak5:
            Me.[end]()
        End If
        End Sub
    

        Public Overridable Overloads Sub run3()
        Me.f_loopTimeHelper.setStartTime(Me.f_gameTickTimeDelayHelper.setStartTime())
        Me.f_gameTickDisplayInfoSingleton.update()
        Me.processGame()
        Me.processLoopSleep()
        End Sub
    

        Public Overloads Overrides Sub setRunning(ByVal running As Boolean)
        MyBase.setRunning(running)
        Try
            Dim features_ As Features = Features.getInstance()
            If running Then
            Else
                If features_.isDefault(Me.f_openGLFeatureFactory.f_OPENGL) OrElse SWTUtil.f_isSWT Then
                    If Not JR.same(Me.f_gameLayerManager.getGameInfo().getGameType(), Me.f_gameTypeFactory.f_BOT) Then
                        Dim currentDisplayableFactory_ As CurrentDisplayableFactory = CurrentDisplayableFactory.getInstance()
                        currentDisplayableFactory_.clearRunnable()
                    End If
                    Me.[end]()
                End If
            End If
        Catch jex7 As System.Exception
            Dim jt7 As Object = JR.throwable(jex7)
            If TypeOf jt7 Is JException Then
                Dim e As JException = jt7
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, Me.f_SET_RUNNING, e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Sub [end]()
        Me.f_screenCapture.endRecording()
        Me.f_baseGameStatistics.add(JR.toString(New StringMaker().append(JR.toString(Me.f_baseGameStatistics)).append(CommonSeps.getInstance().f_NEW_LINE)))
        Me.f_baseGameStatistics.init()
        Me.f_gameKeyEventHandler.removeListener(Me.f_cheatProcessor)
        Me.close()
        Me.removeAllGameKeyInputListeners()
        Me.endGameThread()
        End Sub
    

        Public Overridable Overloads Sub endGameThread()
        DisplayChangeEventHandler.getInstance().removeListener(Me)
        GameLevelDisplayChangeEventListenersFactory.getInstance().clear()
        Dim gameAdState_ As GameAdState = Me.f_gameAdStateFactory.getCurrentInstance()
        gameAdState_.notPlayingAdState()
        End Sub
    

        Public Overridable Overloads Function createHighScore(ByVal score As Long) As HighScore
        Dim gameInfo_ As GameInfo = Me.f_gameLayerManager.getGameInfo()
        Return New HighScore(0, "NONE", New GameInfo(gameInfo_.getGameType(), gameInfo_.getGameMode(), PlayerTypesFactory.getInstance().f_PLAYER_TYPE_ONE, 0, 0), score)
        End Function
    

        Public Overridable Overloads Sub setHighScore(ByVal abeClientInformation As AbeClientInformationInterface, ByVal name As String, ByVal score As Long, ByVal autoSubmit As Boolean, ByVal isLast As Boolean)
        Me.f_gameBehavior.setHighScore(abeClientInformation, Me, name, score, autoSubmit, isLast)
        End Sub
    

        Public Overridable Overloads Sub setHighScore2(ByVal abeClientInformation As AbeClientInformationInterface, ByVal name As String, ByVal score As Long, ByVal autoSubmit As Boolean, ByVal isLast As Boolean)
        Dim highScore_ As HighScore = Me.createHighScore(score)
        Dim textBox As HighScoreTextBox = New HighScoreTextBox(Me.f_highScoresFactoryInterface, Me.f_highScoresHelper, abeClientInformation, Me.f_gameLayerManager.getGameInfo(), Me.getCustomCommandListener(), name, highScore_, Me.f_gameLayerManager.getBackgroundBasicColor(), Me.f_gameLayerManager.getForegroundBasicColor())
        If isLast Then
            Me.getCustomCommandListener().commandAction(GameCommandsFactory.getInstance().f_SET_MENU_DISPLAYABLE, textBox)
        End If
        If autoSubmit Then
            SecondaryThreadPool.getInstance().runTask(New SaveHighScoreRunnable(isLast, textBox))
        End If
        End Sub
    

        Public Overridable Overloads Function getGameStateTimeHelper() As TimeDelayHelper
        Return Me.f_gameStateTimeHelper
        End Function
    

        Public Overridable Overloads Sub setInitialized(ByVal initialized As Boolean)
        Me.f_initialized = initialized
        End Sub
    

        Public Overridable Overloads Function isInitialized() As Boolean
        Return Me.f_initialized
        End Function
    

        Public Overridable Overloads Function getSourceId() As Integer
        Return AllBinaryGameCanvas.f_id
        End Function
    

        Public Overridable Overloads Sub setProgressPaintable(ByVal paintable_ As PaintableInterface)
        Me.f_progressPaintable = paintable_
        End Sub
    

        Public Overridable Overloads Function getStartIntermissionInterface() As IntermissionInterface
        Return Me.f_startIntermissionInterface
        End Function
    

        Public Overridable Overloads Function getEndLevelIntermissionInterface() As IntermissionInterface
        Return Me.f_endLevelIntermissionInterface
        End Function
    

        Public Overridable Overloads Sub setTouchPaintableP(ByVal paintable_ As Paintable)
        Me.f_touchPaintable = paintable_
        End Sub
    

        Public Overridable Overloads Function getTouchPaintableP() As Paintable
        Return Me.f_touchPaintable
        End Function
    

        Public Overridable Overloads Sub setEndGamePaintable(ByVal endGamePaintable_ As Paintable)
        Me.f_endGamePaintable = endGamePaintable_
        End Sub
    

        Public Overridable Overloads Function getEndGamePaintable() As Paintable
        Return Me.f_endGamePaintable
        End Function
    

        Public Overridable Overloads Sub setIntermissionPaintable(ByVal intermissionPaintable As Paintable)
        Me.f_intermissionPaintable = intermissionPaintable
        End Sub
    

        Public Overridable Overloads Function getIntermissionPaintable() As Paintable
        Return Me.f_intermissionPaintable
        End Function
    

        Public Overridable Overloads Function getEndGameInfoP() As EndGameInfo
        Return Me.f_endGameInfo
        End Function
    

        Public Overridable Overloads Sub setHighScoresPaintable(ByVal highScoresPaintable_ As Paintable)
        Me.f_highScoresPaintable = highScoresPaintable_
        End Sub
    

        Public Overridable Overloads Function getHighScoresPaintable() As Paintable
        Return Me.f_highScoresPaintable
        End Function
    

        Public Overridable Overloads Function getRealHighScoresPaintable() As HighScoresPaintable
        Return Me.f_realHighScoresPaintable
        End Function
    

        Public Overridable Overloads Sub clearPlayerGameInputList()
        Dim playerGameInput_ As PlayerGameInput = Nothing
        If True Then
        Dim index As Integer = Me.f_localPlayerGameInputList.size() - 1
        Do While index >= 0
            playerGameInput_ = CType(Me.f_localPlayerGameInputList.[get](index), PlayerGameInput)
            Me.f_gameKeyEventHandler.removeListener(playerGameInput_)
        jcontinue7:
            index -= 1
        Loop
        End If
        jbreak7:
        Me.f_localPlayerGameInputList.clear()
        End Sub
    

        Public Overridable Overloads Sub addPlayerGameInput(ByVal playerGameInput_ As PlayerGameInput)
        Me.f_localPlayerGameInputList.add(playerGameInput_)
        End Sub
    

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
    

        Public Overridable Overloads Function getStartLevel() As Integer
        Return Me.f_startLevel
        End Function
    

        Public Overridable Overloads Sub setStartLevel(ByVal startLevel As Integer)
        Me.f_startLevel = startLevel
        End Sub
    

        Public Overridable Overloads Sub setTouchButtonsPaintable(ByVal touchButtonsPaintable As Paintable)
        Me.f_touchButtonsPaintable = touchButtonsPaintable
        End Sub
    

        Public Overridable Overloads Function getTouchButtonsPaintable() As Paintable
        Return Me.f_touchButtonsPaintable
        End Function
    

        Public Overridable Overloads Sub setGameInputProcessor(ByVal gameInputProcessor As Processor)
        Me.f_gameInputProcessor = gameInputProcessor
        End Sub
    

        Public Overridable Overloads Function getGameInputProcessor() As Processor
        Return Me.f_gameInputProcessor
        End Function
    

        Public Overridable Overloads Sub setEndGameProcessor(ByVal endGameProcessor_ As Processor)
        Me.f_endGameProcessor = endGameProcessor_
        End Sub
    

        Public Overridable Overloads Function getEndGameProcessor() As Processor
        Return Me.f_endGameProcessor
        End Function
    

        Public Overridable Overloads Sub setEndGameStatePaintable(ByVal endGameStatePaintable As Paintable)
        Me.f_endGameStatePaintable = endGameStatePaintable
        End Sub
    

        Public Overridable Overloads Function getEndGameStatePaintable() As Paintable
        Return Me.f_endGameStatePaintable
        End Function
    

        Public Overridable Overloads Sub setNonBotPaintableP(ByVal nonBotPaintable As Paintable)
        Me.f_nonBotPaintable = nonBotPaintable
        End Sub
    

        Public Overridable Overloads Function getNonBotPaintableP() As Paintable
        Return Me.f_nonBotPaintable
        End Function
    

        Public Overridable Overloads Sub setStartIntermissionPaintable(ByVal startIntermissionPaintable As InitUpdatePaintable)
        Me.f_startIntermissionPaintable = startIntermissionPaintable
        End Sub
    

        Public Overridable Overloads Function getStartIntermissionPaintable() As InitUpdatePaintable
        Return Me.f_startIntermissionPaintable
        End Function
    

        Public Overridable Overloads Sub setMainStateProcessor(ByVal mainStateProcessor As Processor)
        Me.f_mainStateProcessor = mainStateProcessor
        End Sub
    

        Public Overridable Overloads Function getMainStateProcessor() As Processor
        Return Me.f_mainStateProcessor
        End Function
    

        Public Overridable Overloads Sub setProcessGameProcessor(ByVal processGameProcessor As Processor)
        Me.f_processGameProcessor = processGameProcessor
        End Sub
    

        Public Overridable Overloads Function getProcessGameProcessor() As Processor
        Return Me.f_processGameProcessor
        End Function
    

        Public Overridable Overloads Sub setOpenMenuPaintable(ByVal openMenuPaintable As Paintable)
        Me.f_openMenuPaintable = openMenuPaintable
        End Sub
    

        Public Overridable Overloads Function getOpenMenuPaintable() As Paintable
        Return Me.f_openMenuPaintable
        End Function
    

        Public Overridable Overloads Sub setPopupMenuInputProcessor(ByVal popupMenuInputProcessor_ As BasicMenuInputProcessor)
        Me.f_popupMenuInputProcessor = popupMenuInputProcessor_
        End Sub
    

        Public Overridable Overloads Function getPopupMenuInputProcessor() As BasicMenuInputProcessor
        Return Me.f_popupMenuInputProcessor
        End Function
    

        Public Overridable Overloads Function getSensorGameUpdateProcessor() As SensorGameUpdateProcessor
        Return Me.f_sensorGameUpdateProcessor
        End Function
    

        Public Overridable Overloads Function getRawGameInputProcessor() As InputProcessor
        Return Me.f_rawGameInputProcessor
        End Function
    

        Public Overridable Overloads Function getRawInputProcessor() As InputProcessor
        Return Me.f_rawInputProcessor
        End Function
    

        Public Overridable Overloads Sub setInputProcessor(ByVal inputProcessor_ As InputProcessor)
        Me.f_inputProcessor = inputProcessor_
        End Sub
    

        Public Overridable Overloads Function getInputProcessor() As InputProcessor
        Return Me.f_inputProcessor
        End Function
    

        Public Overridable Overloads Sub setMenuPaintable(ByVal menuPaintable As Paintable)
        Me.f_menuPaintable = menuPaintable
        End Sub
    

        Public Overridable Overloads Function getMenuPaintable() As Paintable
        Return Me.f_menuPaintable
        End Function
    

        Public Overloads Sub setFormPaintable(ByVal formPaintable_ As Paintable)
        Me.f_formPaintable = formPaintable_
        End Sub
    

        Public Overridable Overloads Function getFormPaintable() As Paintable
        Return Me.f_formPaintable
        End Function
    

        Public Overridable Overloads Sub setGameSpecificPaintableP(ByVal gameSpecificPaintable As Paintable)
        Me.f_gameSpecificPaintable = gameSpecificPaintable
        End Sub
    

        Public Overridable Overloads Function getGameSpecificPaintableP() As Paintable
        Return Me.f_gameSpecificPaintable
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
    

        Public Overloads Overrides Function [getType]() As Integer
        Return AllBinaryGameCanvas.f_TYPE
        End Function
    

        Public Overloads Overrides Function getTitle() As String
        Return MyBase.getTitle()
        End Function
    

        Public Overloads Overrides Function isPaused() As Boolean
        Return MyBase.isPaused()
        End Function

        Private Function jimpl_AllBinaryGameCanvasInterface_getLayerManager_1() As AllBinaryGameLayerManager Implements AllBinaryGameCanvasInterface.getLayerManager
            Return Me.getLayerManager()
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

        Private Function jimpl_IntermissionCompositeInterface_getStartIntermissionInterface_1() As IntermissionInterface Implements IntermissionCompositeInterface.getStartIntermissionInterface
            Return Me.getStartIntermissionInterface()
        End Function

        Private Function jimpl_IntermissionCompositeInterface_getEndLevelIntermissionInterface_2() As IntermissionInterface Implements IntermissionCompositeInterface.getEndLevelIntermissionInterface
            Return Me.getEndLevelIntermissionInterface()
        End Function

        Private Sub jimpl_IntermissionEnableListenerInterface_notifyIntermission_1(ByVal jp0 As Boolean) Implements IntermissionEnableListenerInterface.notifyIntermission
            Me.notifyIntermission(jp0)
        End Sub

        Private Sub jimpl_PopupMenuInterface_popupMenu_1() Implements PopupMenuInterface.popupMenu
            Me.popupMenu()
        End Sub

        Private Sub jimpl_PopupMenuInterface_closeMenu_2() Implements PopupMenuInterface.closeMenu
            Me.closeMenu()
        End Sub

        Private Sub jimpl_PopupMenuInterface_toggleMenu_3() Implements PopupMenuInterface.toggleMenu
            Me.toggleMenu()
        End Sub

        Private Sub jimpl_DisplayChangeEventListener_onDisplayChangeEvent_1(ByVal jp0 As DisplayChangeEvent) Implements DisplayChangeEventListener.onDisplayChangeEvent
            Me.onDisplayChangeEvent(jp0)
        End Sub

        Private Sub jimpl_UpdateMyFontInterface_updateMeasurement_1(ByVal jp0 As Graphics) Implements UpdateMyFontInterface.updateMeasurement
            Me.updateMeasurement(jp0)
        End Sub

        Private Sub jimpl_DisplayableInterface_addCommand_1(ByVal jp0 As Command) Implements DisplayableInterface.addCommand
            Me.addCommand(jp0)
        End Sub

        Private Function jimpl_DisplayableInterface_getHeight_2() As Integer Implements DisplayableInterface.getHeight
            Return Me.getHeight()
        End Function

        Private Function jimpl_DisplayableInterface_getWidth_3() As Integer Implements DisplayableInterface.getWidth
            Return Me.getWidth()
        End Function

        Private Sub jimpl_DisplayableInterface_removeCommand_4(ByVal jp0 As Command) Implements DisplayableInterface.removeCommand
            Me.removeCommand(jp0)
        End Sub

        Private Sub jimpl_DisplayableInterface_setCommandListener_5(ByVal jp0 As CommandListener) Implements DisplayableInterface.setCommandListener
            Me.setCommandListener(jp0)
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

