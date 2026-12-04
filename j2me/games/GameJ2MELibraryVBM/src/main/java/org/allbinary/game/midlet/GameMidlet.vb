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

    Public Class GameMidlet
        Inherits ProgressMidlet
        Implements CommandListener
        Public f_enumerationUtil As EnumerationUtil
        Public f_basicColorFactory As BasicColorFactory
        Public f_features As Features
        Public f_midletStrings As MidletStrings
        Public f_myCommandsFactory As MyCommandsFactory
        Public f_gameStrings As GameStrings
        Public f_gameAdStateFactory As GameAdStateFactory
        Public f_gameStateFactory As GameStateFactory
        Public f_tsUtil As TsUtil
        Public f_DISPLAYABLE As String
        Public f_COMMAND_NAME As String
        Public f_NO_COMMAND As String
        Public f_NO_DISPLAYABLE As String
        Public f_COMMAND_ACTION As String
        Public f_PAUSE_APP_BACKGROUND As String
        Public f_UN_PAUSE_APP_BACKGROUND As String
        Public f_aboutCommandProcessor As AboutCommandProcessor
        Public f_webCommandProcessor As WebCommandProcessor
        Public f_gameMidletStateFactory As GameMidletStateFactory
        Public f_gameStartTimeHelper As TimeDelayHelper
        Public f_fullScreenUtil As FullScreenUtil
        Public f_debugInterface As DebugInterface
        Public f_allbinaryGameCanvasRunnableInterface As GameCanvasRunnableInterface
        Public f_thread As Thread
        Public f_loadGameForm As CommandForm
        Public f_isFullScreen As Boolean
        Public f_resized As Boolean
        Public f_startedBefore As Boolean

        Private Sub jfields_GameMidlet()
            Me.f_enumerationUtil = EnumerationUtil.getInstance()
            Me.f_basicColorFactory = BasicColorFactory.getInstance()
            Me.f_features = Features.getInstance()
            Me.f_midletStrings = MidletStrings.getInstance()
            Me.f_myCommandsFactory = MyCommandsFactory.getInstance()
            Me.f_gameStrings = GameStrings.getInstance()
            Me.f_gameAdStateFactory = GameAdStateFactory.getInstance()
            Me.f_gameStateFactory = GameStateFactory.getInstance()
            Me.f_tsUtil = TsUtil.getInstance()
            Me.f_DISPLAYABLE = " Displayable: "
            Me.f_COMMAND_NAME = "command Name/Label: "
            Me.f_NO_COMMAND = "No Command"
            Me.f_NO_DISPLAYABLE = "No Displayable"
            Me.f_COMMAND_ACTION = JR.toString(New StringMaker().append("GameMidlet::").append(Me.f_midletStrings.f_COMMAND_ACTION))
            Me.f_PAUSE_APP_BACKGROUND = "pauseAppBackground"
            Me.f_UN_PAUSE_APP_BACKGROUND = "unPauseAppBackground"
            Me.f_aboutCommandProcessor = AboutCommandProcessor.getInstance()
            Me.f_webCommandProcessor = WebCommandProcessor.getInstance()
            Me.f_gameMidletStateFactory = GameMidletStateFactory.getInstance()
            Me.f_gameStartTimeHelper = New TimeDelayHelper(240)
            Me.f_fullScreenUtil = FullScreenUtil.getInstance()
            Me.f_allbinaryGameCanvasRunnableInterface = NullGameCanvasRunnable.f_NULL_GAME_CANVAS_RUNNABLE
            Me.f_thread = NullThread.f_NULL_THREAD
            Me.f_startedBefore = False
        End Sub
    

        Public Sub New(ByVal clientInformationFactory_ As ClientInformationFactory)
            MyBase.New(clientInformationFactory_)
            Me.jfields_GameMidlet()
        
        SmallIntegerSingletonFactory.getInstance().initWithRange(&H291, 6)
        Me.f_loadGameForm = CommandForm.getNullCommandForm()
        Dim progressCanvas_ As ProgressCanvas = ProgressCanvasFactory.getInstance()
        progressCanvas_.init(Me)
        GameFeatureEventHandler.getInstance().addListenerInterface(ChangedGameFeatureListener.getInstance())
        GamePersistanceSingleton.getInstance().clear()
        Me.f_debugInterface = DebugFactory.getInstance()
        Me.init()
        End Sub
    

        Public Overridable Overloads Sub init()
        End Sub
    

        Public Overridable Overloads Sub setDemo()
        Throw JR.toThrow(New JException(Me.f_commonStrings.f_NOT_IMPLEMENTED))
        End Sub
    

        Public Overridable Overloads Sub createGame()
        Throw JR.toThrow(New JException(Me.f_commonStrings.f_NOT_IMPLEMENTED))
        End Sub
    

        Public Overridable Overloads Sub mediaShutdown()
        Throw JR.toThrow(New JException(Me.f_commonStrings.f_NOT_IMPLEMENTED))
        End Sub
    

        Public Overridable Overloads Sub stopAll()
        End Sub
    

        Public Overloads Overrides Sub pauseApp()
        Me.pauseAppBackground(True)
        Dim gameAdState_ As GameAdState = Me.f_gameAdStateFactory.getCurrentInstance()
        gameAdState_.getAdvertisements().stopAll()
        End Sub
    

        Public Overridable Overloads Sub pauseAppBackground(ByVal background As Boolean)
        Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, Me.f_PAUSE_APP_BACKGROUND)
        If Not JR.same(Me.f_allbinaryGameCanvasRunnableInterface, NullGameCanvasRunnable.f_NULL_GAME_CANVAS_RUNNABLE) Then
            Me.f_allbinaryGameCanvasRunnableInterface.pause()
        Else
            Me.f_logUtil.putF("<<<<<< Null", Me, Me.f_PAUSE_APP_BACKGROUND)
        End If
        AllBinarySensorManager.getInstance().shutdown()
        End Sub
    

        Public Overridable Overloads Sub unPauseApp()
        Me.unPauseAppBackground(True)
        Dim gameAdState_ As GameAdState = Me.f_gameAdStateFactory.getCurrentInstance()
        gameAdState_.getAdvertisements().startAll()
        End Sub
    

        Public Overridable Overloads Sub unPauseAppBackground(ByVal background As Boolean)
        Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, Me.f_UN_PAUSE_APP_BACKGROUND)
        AllBinarySensorManager.getInstance().init()
        Dim gameCanvasRunnableInterface_ As GameCanvasRunnableInterface = Me.f_allbinaryGameCanvasRunnableInterface
        If Not JR.same(gameCanvasRunnableInterface_, NullGameCanvasRunnable.f_NULL_GAME_CANVAS_RUNNABLE) Then
            gameCanvasRunnableInterface_.unPause()
        Else
            Me.f_logUtil.putF("<<<<<< Null", Me, Me.f_UN_PAUSE_APP_BACKGROUND)
        End If
        End Sub
    

        Public Overloads Overrides Sub destroyAppInRunnable(ByVal unconditional As Boolean, ByVal isProgress As Boolean)
        Dim progressCanvas_ As ProgressCanvas = ProgressCanvasFactory.getInstance()
        If isProgress Then
            progressCanvas_.start()
            Me.commandAction(Me.f_myCommandsFactory.f_SET_DISPLAYABLE, progressCanvas_)
        End If
        Me.destroyApp(unconditional)
        If isProgress Then
            progressCanvas_.[end]()
        End If
        End Sub
    

        Public Overloads Overrides Sub destroyApp(ByVal unconditional As Boolean)
        Dim METHOD_NAME As String = "GameMidlet::destroyApp"
        Try
            PreLogUtil.put(JR.toString(GameStatisticsFactory.getInstance()), Me, METHOD_NAME)
            Dim gameAdState_ As GameAdState = Me.f_gameAdStateFactory.getCurrentInstance()
            gameAdState_.getAdvertisements().stopAll()
            If Not (Me.isDestroyed()) Then
                Me.stopGameCanvasRunnableInterface()
                Me.setGameCanvasRunnableInterface(NullGameCanvasRunnable.f_NULL_GAME_CANVAS_RUNNABLE)
                Me.mediaShutdown()
            Else
                Me.f_logUtil.putF("Midlet Managment Error: Midlet Should Only Be Destroyed Once", Me, METHOD_NAME)
            End If
            MyBase.destroyApp(True)
            PreLogUtil.put(Me.f_commonStrings.f_END, Me, METHOD_NAME)
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, METHOD_NAME, e)
            Else
                Throw
            End If
        End Try
        Me.f_logUtil.putF(Me.f_commonStrings.f_END, Me, METHOD_NAME)
        End Sub
    

        Public Overloads Overrides Sub startApp()
        Try
            Dim gameAdState_ As GameAdState = Me.f_gameAdStateFactory.getCurrentInstance()
            gameAdState_.getAdvertisements().startAll()
            Dim START_APP As String = "startApp"
            Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, START_APP)
            Dim gameCanvasRunnableInterface_ As Object = Me.f_allbinaryGameCanvasRunnableInterface
            If JR.same(gameCanvasRunnableInterface_, NullGameCanvasRunnable.f_NULL_GAME_CANVAS_RUNNABLE) Then
                Me.f_gameMidletStateFactory.setCurrentGameState(Me.f_gameStateFactory.f_NO_GAME_STATE)
                Me.setDemo()
            Else
                Me.f_logUtil.putF("GameCanvasRunnableInterface is available", Me, START_APP)
                If JR.same(gameCanvasRunnableInterface_, Me.getCurrentDisplayable()) Then
                    Me.unPauseAppBackground(False)
                Else
                    Me.f_logUtil.putF("GameCanvasRunnableInterface is not current displayable", Me, START_APP)
                End If
            End If
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "startApp", e)
            Me.destroyApp(False)
            Me.notifyDestroyed()
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overloads Overrides Sub commandAction(ByVal command_ As Command, ByVal displayable_ As Displayable)
        Try
            Dim displayableAsString As String = Me.f_NO_DISPLAYABLE
            If displayable_ IsNot Nothing Then
                displayableAsString = JR.toString(displayable_)
            End If
            Dim label As String = Me.f_NO_COMMAND
            If command_ IsNot Nothing Then
                label = command_.getLabel()
            End If
            PreLogUtil.put(JR.toString(New StringMaker().append(Me.f_COMMAND_NAME).append(label).append(Me.f_DISPLAYABLE).append(displayableAsString)), Me, Me.f_COMMAND_ACTION)
            Dim gameCommandsFactory_ As GameCommandsFactory = GameCommandsFactory.getInstance()
            Dim allbinaryGameCanvasRunnableInterface As GameCanvasRunnableInterface = Me.f_allbinaryGameCanvasRunnableInterface
            Dim gameCanvasRunnableInterface_ As Object = allbinaryGameCanvasRunnableInterface
            If JR.same(command_, gameCommandsFactory_.f_SHOW_GAME_CANVAS) Then
                If (Not JR.same(Me.getDisplay().getCurrent(), gameCanvasRunnableInterface_)) AndAlso (allbinaryGameCanvasRunnableInterface.[getType]() <> NullGameCanvasRunnable.f_NULL_GAME_CANVAS_RUNNABLE.[getType]()) Then
                    Me.setDisplay(CType(gameCanvasRunnableInterface_, Displayable))
                End If
                Me.unPauseAppBackground(False)
            ElseIf JR.same(command_, gameCommandsFactory_.f_CLOSE_AND_SHOW_GAME_CANVAS) Then
                Dim menuListener_ As MenuListener = CType(displayable_, MenuListener)
                menuListener_.close()
                Me.setDisplay(CType(gameCanvasRunnableInterface_, Displayable))
                Me.unPauseAppBackground(False)
            ElseIf JR.same(command_, gameCommandsFactory_.f_EXIT_COMMAND) Then
                If GameMidletEventHandler.getInstance().getEventListenerInterfaceListP().size() = 0 Then
                    Me.exitProgress(True)
                End If
                GameMidletEventHandler.getInstance().fireEvent(New DemoGameMidletEvent(Me, DemoGameMidletStateFactory.getInstance().f_NONE))
            ElseIf JR.same(command_, gameCommandsFactory_.f_EXIT_WITHOUT_PROGRESS_COMMAND) Then
                Me.exitProgress(False)
            ElseIf ((JR.same(command_, gameCommandsFactory_.f_START_COMMAND)) OrElse (JR.same(command_, gameCommandsFactory_.f_RESTART_COMMAND))) OrElse (JR.same(command_, gameCommandsFactory_.f_CONTINUE_COMMAND)) Then
                If (Not JR.same(Me.f_gameMidletStateFactory.getCurrentGameState(), Me.f_gameStateFactory.f_PLAYING_GAME_STATE)) OrElse (JR.same(command_, gameCommandsFactory_.f_RESTART_COMMAND)) Then
                    If Me.f_gameStartTimeHelper.isTimeTNT() Then
                        If (JR.same(command_, gameCommandsFactory_.f_START_COMMAND)) AndAlso Me.isDemoLoading() Then
                            Me.f_logUtil.putF("Trying to Start Game Before Loading Complete", Me, Me.f_midletStrings.f_COMMAND_ACTION)
                        Else
                            Me.f_startedBefore = True
                            Me.createGame()
                            Me.f_gameMidletStateFactory.setCurrentGameState(Me.f_gameStateFactory.f_PLAYING_GAME_STATE)
                        End If
                    Else
                        Me.f_logUtil.putF("Starting Game Too Often", Me, Me.f_midletStrings.f_COMMAND_ACTION)
                    End If
                Else
                    Me.f_logUtil.putF("Already in playing state", Me, Me.f_COMMAND_ACTION)
                End If
            ElseIf JR.same(command_, gameCommandsFactory_.f_BUY_COMMAND) Then
                Dim inApplicationPurchaseFactory_ As InApplicationPurchaseFactory = InApplicationPurchaseFactory.getInstance()
                Dim list_ As BasicArrayList = LockableFeatureFactory.getInstance().getList()
                Dim lockableFeature_ As LockableFeature = CType(list_.[get](0), LockableFeature)
                If (list_.size() > 0) AndAlso (Not (inApplicationPurchaseFactory_.isPurchased(lockableFeature_))) Then
                    inApplicationPurchaseFactory_.purchase(lockableFeature_)
                Else
                    TextNotificationUtil.getInstance().fireSuccess("Already Purchased")
                End If
            ElseIf JR.same(command_, gameCommandsFactory_.f_QUIT_COMMAND) Then
                If Me.f_gameStartTimeHelper.isTimeTNT() Then
                    If TypeOf displayable_ Is HighScoreTextBox Then
                        Dim menuListener_ As MenuListener = CType(displayable_, MenuListener)
                        menuListener_.close()
                    End If
                    Me.stopGameCanvasRunnableInterface()
                    Me.f_gameMidletStateFactory.setCurrentGameState(Me.f_gameStateFactory.f_NO_GAME_STATE)
                    Me.setDemo()
                End If
            ElseIf JR.same(command_, Me.f_myCommandsFactory.f_RESUME_COMMAND) Then
                Me.unPauseAppBackground(False)
            ElseIf JR.same(command_, Me.f_myCommandsFactory.f_PAUSE_COMMAND) Then
                Me.pauseAppBackground(False)
            ElseIf JR.same(command_, Me.f_myCommandsFactory.f_SET_DISPLAYABLE) Then
                Me.pauseAppBackground(False)
                Me.setDisplay(displayable_)
            ElseIf JR.same(command_, gameCommandsFactory_.f_SET_MENU_DISPLAYABLE) Then
                Me.pauseAppBackground(False)
                Dim menuListener_ As MenuListener = CType(displayable_, MenuListener)
                menuListener_.open()
                Me.setDisplay(displayable_)
            ElseIf JR.same(command_, gameCommandsFactory_.f_START_TRACE) Then
                Me.f_debugInterface.start()
                Dim gameCanvas As AllBinaryGameCanvas = CType(allbinaryGameCanvasRunnableInterface, AllBinaryGameCanvas)
                gameCanvas.addCommand(gameCommandsFactory_.f_STOP_TRACE)
                gameCanvas.removeCommand(gameCommandsFactory_.f_START_TRACE)
            ElseIf JR.same(command_, gameCommandsFactory_.f_STOP_TRACE) Then
                Me.pauseAppBackground(False)
                Me.f_debugInterface.[stop]()
                Me.unPauseAppBackground(False)
                Dim gameCanvas As AllBinaryGameCanvas = CType(allbinaryGameCanvasRunnableInterface, AllBinaryGameCanvas)
                gameCanvas.addCommand(gameCommandsFactory_.f_START_TRACE)
                gameCanvas.removeCommand(gameCommandsFactory_.f_STOP_TRACE)
            ElseIf JR.same(command_, gameCommandsFactory_.f_DEFAULT_OPTIONS) Then
                Dim tempDisplayable As Displayable = displayable_
                If TypeOf tempDisplayable Is GameOptionsForm Then
                    GameFeatureFormUtil.getInstance().setDefault(CType(tempDisplayable, CommandForm))
                End If
            ElseIf JR.same(command_, GameInputMappingInstructionsCanvas.f_DISPLAY) Then
                Dim tempDisplayable As Displayable = displayable_
                If TypeOf tempDisplayable Is GameInputMappingCanvas Then
                    Dim gameInputMappingCanvas_ As GameInputMappingCanvas = CType(tempDisplayable, GameInputMappingCanvas)
                    gameInputMappingCanvas_.update()
                End If
                Me.commandAction(gameCommandsFactory_.f_SET_MENU_DISPLAYABLE, Me.getInputMappingInstructionsCanvas())
            ElseIf HighScoreCommandsFactory.getInstance().isHighScoreCommand(command_) Then
                Dim tempDisplayable As Displayable = displayable_
                If TypeOf tempDisplayable Is HighScoresCanvas Then
                    Dim highScoresCanvas_ As HighScoresCanvas = CType(tempDisplayable, HighScoresCanvas)
                    highScoresCanvas_.updateCommand(command_)
                End If
            ElseIf JR.same(command_, HighScoreCommands.getInstance().f_DISPLAY) Then
                Me.commandAction(gameCommandsFactory_.f_SET_MENU_DISPLAYABLE, Me.createHighScoresCanvas())
            ElseIf JR.same(command_, GameInputMappingInstructionsCanvas.f_CLOSE) Then
                Dim menuListener_ As MenuListener = CType(displayable_, MenuListener)
                menuListener_.close()
                Me.commandAction(GameInputMappingCanvas.f_DISPLAY, NullCanvas.f_NULL_CANVAS)
            ElseIf JR.same(command_, GameInputMappingCanvas.f_DISPLAY) Then
                If J2MEUtil.isHTML() Then
                    Me.pauseAppBackground(False)
                End If
                Me.commandAction(gameCommandsFactory_.f_SET_MENU_DISPLAYABLE, Me.getInputMappingCanvas())
            ElseIf JR.same(command_, GameInputMappingCanvas.f_DEFAULT) Then
                Dim tempDisplayable As Displayable = displayable_
                If TypeOf tempDisplayable Is GameInputMappingCanvas Then
                    Dim gameInputMappingCanvas_ As GameInputMappingCanvas = CType(tempDisplayable, GameInputMappingCanvas)
                    gameInputMappingCanvas_.setDefault()
                End If
            ElseIf JR.same(command_, InGameOptionsForm.f_DISPLAY) Then
                Me.pauseAppBackground(False)
                Dim progressCanvas_ As ProgressCanvas = ProgressCanvasFactory.getInstance()
                progressCanvas_.addNormalPortion(50, "In Game Options")
                Dim layerManager_ As AllBinaryGameLayerManager = Me.createGameLayerManager()
                Dim inGameOptionsFormFactory_ As InGameOptionsFormFactory = InGameOptionsFormFactory.getInstance()
                inGameOptionsFormFactory_.init(Me, New InGameFeatures(), "Options In Game", layerManager_.getBackgroundBasicColor(), layerManager_.getForegroundBasicColor())
                Dim inGameOptionsForm_ As CommandForm = inGameOptionsFormFactory_.[get]()
                inGameOptionsForm_.setItemStateListener(allbinaryGameCanvasRunnableInterface)
                Me.commandAction(gameCommandsFactory_.f_SET_MENU_DISPLAYABLE, inGameOptionsForm_)
            ElseIf JR.same(command_, InGameOptionsForm.f_DEFAULT) Then
                Dim inGameOptionsForm_ As InGameOptionsForm = CType(InGameOptionsFormFactory.getInstance().[get](), InGameOptionsForm)
                GameFeatureFormUtil.getInstance().setDefault(inGameOptionsForm_)
            ElseIf JR.same(command_, gameCommandsFactory_.f_DISPLAY_OPTIONS) Then
                AllBinaryMediaManager.setMuted(True)
                Me.stopAll()
                Dim mainFeatureFactory_ As MainFeatureFactory = MainFeatureFactory.getInstance()
                Me.f_isFullScreen = Me.f_features.isFeature(mainFeatureFactory_.f_FULL_SCREEN)
                ResizableListenerHandler.getInstance().fireEvent(True)
                Me.setResized(False)
                Me.commandAction(gameCommandsFactory_.f_SET_MENU_DISPLAYABLE, Me.getGameOptionsForm())
            ElseIf JR.same(command_, gameCommandsFactory_.f_CLOSE_OPTIONS) Then
                ResizableListenerHandler.getInstance().fireEvent(False)
                Me.commandAction(gameCommandsFactory_.f_CLOSE_AND_SHOW_GAME_CANVAS, displayable_)
                Dim stringBuffer As StringMaker = New StringMaker()
                stringBuffer.append("Close isFullScreen/change: ")
                stringBuffer.appendboolean(Me.f_isFullScreen)
                stringBuffer.appendboolean(Me.f_fullScreenUtil.isScreenChange(Me.f_isFullScreen))
                stringBuffer.append(" isResized: ")
                stringBuffer.appendboolean(Me.isResized())
                PreLogUtil.put(JR.toString(stringBuffer), Me, Me.f_COMMAND_ACTION)
                If Me.isResized() OrElse Me.f_fullScreenUtil.isScreenChange(Me.f_isFullScreen) Then
                    Me.updateFullScreen()
                End If
                AllBinaryMediaManager.setMuted(False)
            ElseIf JR.same(command_, gameCommandsFactory_.f_DISPLAY_LOAD_FORM) Then
                Me.pauseAppBackground(False)
                Dim keyValuePersistance_ As KeyValuePersistance = GamePersistanceSingleton.getInstance()
                keyValuePersistance_.clear()
                keyValuePersistance_.loadAll(Me.f_abeClientInformation)
                If JR.same(Me.getLoadGameForm(), CommandForm.getNullCommandForm()) Then
                    Dim layerManager_ As AllBinaryGameLayerManager = Me.createGameLayerManager()
                    Me.setLoadGameForm(New LoadGameForm(Me, "Load Game", layerManager_.getBackgroundBasicColor(), layerManager_.getForegroundBasicColor()))
                Else
                    Me.getLoadGameForm().update()
                End If
                Me.commandAction(gameCommandsFactory_.f_SET_MENU_DISPLAYABLE, Me.getLoadGameForm())
            ElseIf JR.same(command_, gameCommandsFactory_.f_LOAD_FILE) Then
                Dim loadGameForm_ As LoadGameForm = CType(Me.getLoadGameForm(), LoadGameForm)
                Dim index As Integer = loadGameForm_.getSelectedId()
                If index <> (-1) Then
                    Dim keyValuePersistance_ As KeyValuePersistance = GamePersistanceSingleton.getInstance()
                    Me.setStartStateHashtable(keyValuePersistance_.[get](index))
                    Dim menuListener_ As MenuListener = Me.getLoadGameForm()
                    menuListener_.close()
                    PreLogUtil.put(JR.toString(BasicMotionGesturesHandler.getInstance()), Me, Me.f_COMMAND_ACTION)
                    Me.commandAction(gameCommandsFactory_.f_START_COMMAND, NullCanvas.f_NULL_CANVAS)
                    PreLogUtil.put(JR.toString(BasicMotionGesturesHandler.getInstance()), Me, Me.f_COMMAND_ACTION)
                End If
            ElseIf JR.same(command_, gameCommandsFactory_.f_DELETE_FILE) Then
                Dim loadGameForm_ As LoadGameForm = CType(Me.getLoadGameForm(), LoadGameForm)
                Dim index As Integer = loadGameForm_.getSelectedText()
                If index <> (-1) Then
                    Dim keyValuePersistance_ As KeyValuePersistance = GamePersistanceSingleton.getInstance()
                    keyValuePersistance_.delete(Me.f_abeClientInformation, index)
                    keyValuePersistance_.clear()
                    keyValuePersistance_.loadAllSize(Me.f_abeClientInformation, 1)
                    Me.getLoadGameForm().update()
                End If
            ElseIf JR.same(command_, gameCommandsFactory_.f_SAVE) Then
                Dim keyValuePersistance_ As KeyValuePersistance = GamePersistanceSingleton.getInstance()
                Me.pauseAppBackground(False)
                keyValuePersistance_.save(Me.f_abeClientInformation, Me.getCurrentStateHashtable())
                Me.unPauseAppBackground(False)
            ElseIf JR.same(command_, HighScoreUtil.f_SUBMIT_TEXTBOX_COMMAND) Then
                Me.f_logUtil.putF("Submitted Score", Me, Me.f_COMMAND_ACTION)
                If TypeOf displayable_ Is HighScoreTextBox Then
                    Dim highScoreTextBox_ As HighScoreTextBox = CType(displayable_, HighScoreTextBox)
                    highScoreTextBox_.f_submitted = True
                End If
                allbinaryGameCanvasRunnableInterface.setHighScoreSubmitted(True)
                Me.commandAction(gameCommandsFactory_.f_CLOSE_AND_SHOW_GAME_CANVAS, displayable_)
            ElseIf JR.same(command_, gameCommandsFactory_.f_DISPLAY_ABOUT) Then
                Me.f_aboutCommandProcessor.process(Me, gameCommandsFactory_.f_SET_MENU_DISPLAYABLE, Me.getAboutCanvas())
            ElseIf JR.same(command_, gameCommandsFactory_.f_OPEN_WEB_URL) Then
                Me.f_webCommandProcessor.process(Me, gameCommandsFactory_.f_OPEN_WEB_URL, NullCanvas.f_NULL_CANVAS)
            ElseIf JR.same(command_, gameCommandsFactory_.f_TOGGLE_KEYBOARD) Then
                Dim virtualKeyboardEventHandler_ As VirtualKeyboardEventHandler = VirtualKeyboardEventHandler.getInstance()
                virtualKeyboardEventHandler_.fireEvent(virtualKeyboardEventHandler_.f_SHOW_EVENT)
            ElseIf Me.f_tsUtil.compareTo(command_.getLabel(), gameCommandsFactory_.f_TOGGLE_FULLSCREEN.getLabel()) = 0 Then
                Dim mainFeatureFactory_ As MainFeatureFactory = MainFeatureFactory.getInstance()
                Dim isFullScreen As Boolean = Me.f_features.isFeature(mainFeatureFactory_.f_FULL_SCREEN)
                If isFullScreen Then
                    Me.f_features.removeDefault(mainFeatureFactory_.f_FULL_SCREEN)
                Else
                    Me.f_features.addDefault(mainFeatureFactory_.f_FULL_SCREEN)
                End If
                Me.updateFullScreen()
            End If
        Catch jex3 As System.Exception
            Dim jt3 As Object = JR.throwable(jex3)
            If TypeOf jt3 Is JException Then
                Dim e As JException = jt3
            Me.f_logUtil.put(JR.toString(New StringMaker().append(Me.f_commonStrings.f_EXCEPTION_LABEL).append(command_.getLabel())), Me, Me.f_midletStrings.f_COMMAND_ACTION, e)
            If Not JR.same(command_, GameCommandsFactory.getInstance().f_EXIT_COMMAND) Then
                Me.exitProgress(False)
            End If
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overloads Sub updateFullScreen()
        Dim mainFeatureFactory_ As MainFeatureFactory = MainFeatureFactory.getInstance()
        Dim isFullScreen As Boolean = Me.f_features.isFeature(mainFeatureFactory_.f_FULL_SCREEN)
        Dim displayable_ As Displayable = Me.getDisplay().getCurrent()
        If TypeOf displayable_ Is Canvas Then
            Dim canvas_ As Canvas = CType(displayable_, Canvas)
            canvas_.setFullScreenMode(isFullScreen)
        End If
        End Sub
    

        Public Overridable Overloads Sub onEvent(ByVal eventObject As AllBinaryEventObject)
        ForcedLogUtil.log(EventStrings.getInstance().f_PERFORMANCE_MESSAGE, Me)
        End Sub
    

        Public Overridable Overloads Function getInputMappingInstructionsCanvas() As MyCanvas
        Return New GameInputMappingInstructionsCanvas(Me, Me.createGameLayerManager())
        End Function
    

        Public Overridable Overloads Function getInputMappingCanvas() As MyCanvas
        Return New GameInputMappingCanvas(Me.f_abeClientInformation, Me, Me.createGameLayerManager(), Me.getHelpPaintable())
        End Function
    

        Public Overridable Overloads Function getAboutCanvas() As MyCanvas
        Return New BasicPaintablesCanvas(Me, CanvasStrings.getInstance().f_ABOUT, Me.createGameLayerManager(), AboutPaintableFactory.getInstance().f_paintableArray)
        End Function
    

        Public Overridable Overloads Function getHelpPaintable() As HelpPaintable
        Throw JR.toThrow(New JException(Me.f_commonStrings.f_NOT_IMPLEMENTED))
        End Function
    

        Public Overridable Overloads Function createHighScoresCanvas() As HighScoresCanvas
        Throw JR.toThrow(New JException(Me.f_commonStrings.f_NOT_IMPLEMENTED))
        End Function
    

        Public Overridable Overloads Sub startGameCanvasRunnableInterface()
        Dim threadFactoryUtil_ As ThreadFactoryUtil = ThreadFactoryUtil.getInstance()
        Me.f_thread = threadFactoryUtil_.getInstanceGameCanvasRunnable(Me.f_allbinaryGameCanvasRunnableInterface)
        Me.f_logUtil.putF(JR.toString(New StringMaker().append("Thread Priority: ").appendint(Me.f_thread.getPriority())), Me, "startGameCanvasRunnableInterface")
        Me.f_allbinaryGameCanvasRunnableInterface.setThread(Me.f_thread)
        threadFactoryUtil_.start(Me.f_thread)
        End Sub
    

        Public Overridable Overloads Sub stopGameCanvasRunnableInterface()
        Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, Me.f_gameStrings.f_STOP_GAME_CANVAS_RUNNABLE_INTERFACE)
        GameNotificationEventHandler.getInstance().removeAllListeners()
        ColorChangeEventHandler.getInstance().removeAllListeners()
        GameEventHandlerUtil.removeAllListeners()
        Dim gameCanvasRunnableInterface_ As GameCanvasRunnableInterface = Me.f_allbinaryGameCanvasRunnableInterface
        If Not JR.same(gameCanvasRunnableInterface_, NullGameCanvasRunnable.f_NULL_GAME_CANVAS_RUNNABLE) Then
            Me.f_logUtil.putF(JR.toString(New StringMaker().append("Set Running False: ").append(JR.toString(gameCanvasRunnableInterface_))), Me, Me.f_gameStrings.f_STOP_GAME_CANVAS_RUNNABLE_INTERFACE)
            gameCanvasRunnableInterface_.setRunning(False)
        Else
            Me.f_logUtil.putF("StopGame - Could Not Stop", Me, Me.f_gameStrings.f_STOP_GAME_CANVAS_RUNNABLE_INTERFACE)
        End If
        ThreadUtil.getInstance().join(Me.f_thread)
        Dim progressCanvas_ As ProgressCanvas = ProgressCanvasFactory.getInstance()
        If Me.f_features.isFeature(MainFeatureFactory.getInstance().f_LOAD_ALL) Then
            progressCanvas_.addNormalPortion(50, "Stopped Game Runnable")
        Else
            progressCanvas_.addNormalPortion(50, "Stopped Main Runnable")
        End If
        Me.f_logUtil.putF(Me.f_commonStrings.f_END, Me, Me.f_gameStrings.f_STOP_GAME_CANVAS_RUNNABLE_INTERFACE)
        End Sub
    

        Public Overridable Overloads Function getGameCanvasRunnableInterface() As GameCanvasRunnableInterface
        Return Me.f_allbinaryGameCanvasRunnableInterface
        End Function
    

        Public Overridable Overloads Sub setGameCanvasRunnableInterface(ByVal gameCanvasRunnableInterface_ As GameCanvasRunnableInterface)
        Me.f_allbinaryGameCanvasRunnableInterface = gameCanvasRunnableInterface_
        End Sub
    

        Public Overridable Overloads Function createGameLayerManager() As AllBinaryGameLayerManager
        Dim gameInfo_ As GameInfo = New GameInfo(GameTypeFactory.getInstance().f_SINGLE_PLAYER, GameMode.f_SERVER, PlayerTypesFactory.getInstance().f_PLAYER_TYPE_ONE, 1, 1)
        Return New AllBinaryGameLayerManager(Me.f_basicColorFactory.f_BLACK, Me.f_basicColorFactory.f_WHITE, gameInfo_)
        End Function
    

        Public Overridable Overloads Function getGameOptionsForm() As CommandForm
        Dim layerManager_ As AllBinaryGameLayerManager = Me.createGameLayerManager()
        Return GameOptionsFormFactory.getInstance().init(Me, "Game Options", layerManager_.getBackgroundBasicColor(), layerManager_.getForegroundBasicColor())
        End Function
    

        Public Overridable Overloads Sub save()
        Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, Me.f_commonStrings.f_SAVE)
        Dim hashtable_ As ABHashtable = Me.getCurrentStateHashtable()
        GamePersistanceSingleton.getInstance().save(Me.f_abeClientInformation, hashtable_)
        End Sub
    

        Public Overloads Overrides Function getCurrentStateHashtable() As ABHashtable
        Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, "getCurrentStateHashtable")
        Dim hashtable_ As ABHashtable = StdUtil.getInstance().createHashtable()
        If Not JR.same(Me.f_allbinaryGameCanvasRunnableInterface, NullGameCanvasRunnable.f_NULL_GAME_CANVAS_RUNNABLE) Then
            Dim currentHashtable As ABHashtable = Me.f_allbinaryGameCanvasRunnableInterface.getCurrentStateHashtable()
            Dim enumeration_ As Enumeration = currentHashtable.keys()
            Dim key As Object = Nothing
            Do While Me.f_enumerationUtil.hasMoreElements(enumeration_)
                key = Me.f_enumerationUtil.nextElement(enumeration_)
                hashtable_.put(key, currentHashtable.[get](key))
            jcontinue1:
            Loop
            jbreak1:
        End If
        Return hashtable_
        End Function
    

        Public Overridable Overloads Sub setLoadGameForm(ByVal loadGameForm_ As LoadGameForm)
        Me.f_loadGameForm = loadGameForm_
        End Sub
    

        Public Overridable Overloads Function getLoadGameForm() As CommandForm
        Return Me.f_loadGameForm
        End Function
    

        Public Overridable Overloads Sub setResized(ByVal resized As Boolean)
        Me.f_resized = resized
        End Sub
    

        Public Overridable Overloads Function isResized() As Boolean
        Return Me.f_resized
        End Function
    

        Public Overridable Overloads Function isDemoLoading() As Boolean
        If Me.f_startedBefore Then
            Return False
        End If
        Dim displayable_ As Displayable = Me.getDisplay().getCurrent()
        If TypeOf displayable_ Is DemoCanvas Then
            Dim demoCanvas_ As DemoCanvas = CType(displayable_, DemoCanvas)
            If demoCanvas_.isDemoLoading() Then
                Return True
            End If
        End If
        Return False
        End Function

        Private Sub jimpl_CommandListener_commandAction_1(ByVal jp0 As Command, ByVal jp1 As Displayable) Implements CommandListener.commandAction
            Me.commandAction(jp0, jp1)
        End Sub
    End Class

End Namespace

