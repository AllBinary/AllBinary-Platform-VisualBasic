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

    Public Class GameCommandCanvas
        Inherits MyCanvas
        Implements MenuListener, DisplayChangeEventListener, UpdateMyFontInterface
        Public f_repaintProcessor As Processor
        Public f_gameInputStrings As GameInputStrings
        Public f_foregroundBasicColor As BasicColor
        Public f_backgroundBasicColor As BasicColor
        Public f_inputToGameKeyMapping As InputToGameKeyMapping
        Public f_gameKeyFactory As GameKeyFactory
        Public f_gameKeyEventFactory As GameKeyEventFactory
        Public f_downGameKeyEventHandler As DownGameKeyEventHandler
        Public f_upGameKeyEventHandler As UpGameKeyEventHandler
        Public f_repaintBehavior As RepaintBehavior
        Public f_updateMyFontProcessor As MyFontProcessor
        Public f_myFontProcessor As MyFontProcessor
        Public f_foregroundColor As Integer
        Public f_backgroundColor As Integer
        Public f_menuInputProcessor As BasicMenuInputProcessor
        Public f_menuPaintable As Paintable
        Public f_menuForm As PaintableForm
        Public f_isSingleKeyRepeatableProcessing As Boolean
        Public f_fontHeight As Integer
        Public Const f_id As Integer = 0

        Private Sub jfields_GameCommandCanvas()
            Me.f_repaintProcessor = ScreenRepaintProcessorFactory.getInstance().create(Me)
            Me.f_gameInputStrings = GameInputStrings.getInstance()
            Me.f_inputToGameKeyMapping = PlatformInputMappingFactory.getInstance().getPersistentInputMappingInstance().getInputMapping()
            Me.f_gameKeyFactory = GameKeyFactory.getInstance()
            Me.f_gameKeyEventFactory = GameKeyEventFactory.getInstance()
            Me.f_downGameKeyEventHandler = DownGameKeyEventHandler.getInstance()
            Me.f_upGameKeyEventHandler = UpGameKeyEventHandler.getInstance()
            Me.f_updateMyFontProcessor = New UpdateMyFontProcessor(Me)
            Me.f_myFontProcessor = Me.f_updateMyFontProcessor
            Me.f_menuInputProcessor = NoMenuInputProcessor.getInstance()
            Me.f_menuPaintable = NullPaintable.getInstance()
            Me.f_menuForm = PaintableForm.getNullPaintableForm()
            Me.f_isSingleKeyRepeatableProcessing = Features.getInstance().isFeature(InputFeatureFactory.getInstance().f_SINGLE_KEY_REPEAT_PRESS)
            Me.f_fontHeight = 0
        End Sub
    

        Public Sub New(ByVal cmdListener As CommandListener, ByVal name As String, ByVal backgroundBasicColor As BasicColor, ByVal foregroundBasicColor As BasicColor)
            MyBase.New(name, CanvasStrings.getInstance().f_EMPTY_CHILD_NAME_LIST)
            Me.jfields_GameCommandCanvas()
        
        Me.f_repaintBehavior = RepaintBehavior.getInstance()
        Me.f_foregroundBasicColor = foregroundBasicColor
        Me.f_backgroundBasicColor = backgroundBasicColor
        Me.f_foregroundColor = Me.f_foregroundBasicColor.intValue()
        Me.f_backgroundColor = Me.f_backgroundBasicColor.intValue()
        Me.initCommands(cmdListener)
        If Not JR.same(cmdListener, NullCommandListener.f_NULL_COMMAND_LISTENER) Then
            Try
                Me.initMenu()
                Me.f_repaintProcessor.process()
            Catch jex1 As System.Exception
                Dim jt1 As Object = JR.throwable(jex1)
                If TypeOf jt1 Is JException Then
                    Dim e As JException = jt1
                Throw JR.toThrow(New JRuntimeException())
                Else
                    Throw
                End If
            End Try
        End If
        End Sub
    

        Public Overridable Overloads Sub updateMeasurement(ByVal graphics_ As Graphics)
        Try
            Dim font_ As Font = graphics_.getFont()
            Me.f_logUtil.putF(JR.toString(New StringMaker().append(Me.f_commonStrings.f_START).append(Me.f_canvasStrings.f_FD_WIDTH).appendint(MyFontProcessor.defaultCharWidth(font_)).append(Me.f_canvasStrings.f_FD_HEIGHT).appendint(font_.getHeight())), Me, Me.f_canvasStrings.f_UPDATE_MEASUREMENT)
            Me.f_fontHeight = font_.getHeight()
            Dim rectangle_ As Rectangle = Me.createRectangle(Me.f_menuForm.size())
            Me.f_menuForm.init(rectangle_, FormTypeFactory.getInstance().f_VERTICAL_CENTER_FORM)
            Me.update()
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, Me.f_canvasStrings.f_ON_DISPLAY_CHANGE_EVENT, e)
            Else
                Throw
            End If
        End Try
        Me.f_myFontProcessor = MyFontProcessor.getInstance()
        End Sub
    

        Public Overridable Overloads Sub onEvent(ByVal eventObject As AllBinaryEventObject)
        ForcedLogUtil.log(EventStrings.getInstance().f_PERFORMANCE_MESSAGE, Me)
        End Sub
    

        Public Overridable Overloads Sub onDisplayChangeEvent(ByVal displayChangeEvent_ As DisplayChangeEvent)
        Me.f_logUtil.putF(JR.toString(New StringMaker().append(Me.f_commonStrings.f_START).append(JR.toString(DisplayInfoSingleton.getInstance()))), Me, Me.f_canvasStrings.f_ON_DISPLAY_CHANGE_EVENT)
        Me.f_myFontProcessor = Me.f_updateMyFontProcessor
        End Sub
    

        Public Overridable Overloads Sub initCommands(ByVal cmdListener As CommandListener)
        Me.removeAllCommands()
        Me.addCommand(GameCommandsFactory.getInstance().f_CLOSE_AND_SHOW_GAME_CANVAS)
        Me.setCommandListener(cmdListener)
        End Sub
    

        Public Overridable Overloads Sub initMenu()
        Dim form As ScrollSelectionForm = Me.createForm()
        Me.f_menuForm = form
        If Not JR.same(form, ScrollSelectionFormNoneFactory.getInstance()) Then
            Me.setMenuInputProcessor(New ImmediateCommandFormInputProcessor(New BasicArrayListD(), -1, Me, form))
            Me.f_menuPaintable = New FormPaintable(form)
        End If
        Me.f_repaintBehavior.onChangeRepaint(Me)
        End Sub
    

        Public Overridable Overloads Function createForm() As ScrollSelectionForm
        Dim items As ABCustomItem() = New CommandTextItemArrayFactory(New AllCommandsVisitor()).getInstance(Me.getCommandStack(), Me.f_backgroundBasicColor, Me.f_foregroundBasicColor)
        Dim rectangle_ As Rectangle = Me.createRectangle(items.Length)
        Return CommandCurrentSelectionFormFactory.getInstance(StringUtil.getInstance().f_EMPTY_STRING, items, rectangle_, FormTypeFactory.getInstance().f_VERTICAL_CENTER_FORM, 15, False, Me.f_backgroundBasicColor, Me.f_foregroundBasicColor)
        End Function
    

        Public Overridable Overloads Function createRectangle(ByVal size As Integer) As Rectangle
        Dim height As Integer = size * Me.f_fontHeight
        Dim startY As Integer = ((Me.f_displayInfo.getLastHeight() * 2) \ 3) - height
        Dim pointFactory_ As PointFactory = PointFactory.getInstance()
        Dim rectangle_ As Rectangle = New Rectangle(pointFactory_.createXY(30, startY), Me.f_displayInfo.getLastWidth() - 30, startY)
        Return rectangle_
        End Function
    

        Public Overridable Overloads Sub open()
        Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, "open")
        BasicMotionGesturesHandler.getInstance().addListenerInterface(Me.getMenuInputProcessor())
        GameKeyEventHandler.getInstance().addListener(Me.getMenuInputProcessor())
        DisplayChangeEventHandler.getInstance().addListenerInterface(Me)
        End Sub
    

        Public Overridable Overloads Sub close()
        Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, Me.f_commonStrings.f_CLOSE)
        BasicMotionGesturesHandler.getInstance().removeListener(Me.getMenuInputProcessor())
        GameKeyEventHandler.getInstance().removeListener(Me.getMenuInputProcessor())
        DisplayChangeEventHandler.getInstance().removeListener(Me)
        End Sub
    

        Public Overridable Overloads Sub update()
        Me.f_repaintProcessor.process()
        End Sub
    

        Public Overridable Overloads Function getSourceId() As Integer
        Return GameCommandCanvas.f_id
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
        Me.f_logUtil.putF(JR.toString(New StringMaker().append(CommonSeps.getInstance().f_SPACE).appendint(keyCode)), Me, Me.f_gameInputStrings.f_KEY_PRESSED)
        Me.addGameKeyEvent(keyCode, 0, False)
        End Sub
    

        Public Overloads Overrides Sub keyReleasedByDevice(ByVal keyCode As Integer, ByVal deviceId As Integer)
        Me.removeGameKeyEvent(keyCode, deviceId, False)
        End Sub
    

        Public Overloads Overrides Sub keyRepeatedByDevice(ByVal keyCode As Integer, ByVal deviceId As Integer)
        If Me.f_isSingleKeyRepeatableProcessing Then
            Me.addGameKeyEvent(keyCode, deviceId, True)
        End If
        End Sub
    

        Public Overloads Sub addGameKeyEvent(ByVal keyCode As Integer, ByVal deviceId As Integer, ByVal repeated As Boolean)
        Try
            Dim gameKey_ As GameKey = Me.f_inputToGameKeyMapping.getInstanceForCanvas(Me, keyCode)
            If Not JR.same(gameKey_, Me.f_gameKeyFactory.f_NONE) Then
                Dim gameKeyEvent_ As GameKeyEvent = Me.f_gameKeyEventFactory.getInstanceForInput(Me, gameKey_)
                Me.f_downGameKeyEventHandler.fireEvent(gameKeyEvent_)
                Me.f_downGameKeyEventHandler.getInstanceForDevice(deviceId).fireEvent(gameKeyEvent_)
            Else
                Me.f_logUtil.putF(JR.toString(New StringMaker().append(Me.f_gameInputStrings.f_NO_KEY).appendint(keyCode)), Me, Me.f_gameInputStrings.f_ADD_KEY_EVENT)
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
    

        Public Overloads Sub removeGameKeyEvent(ByVal keyCode As Integer, ByVal deviceId As Integer, ByVal repeated As Boolean)
        Try
            Dim gameKey_ As GameKey = Me.f_inputToGameKeyMapping.getInstanceForCanvas(Me, keyCode)
            If Not JR.same(gameKey_, Me.f_gameKeyFactory.f_NONE) Then
                Dim gameKeyEvent_ As GameKeyEvent = Me.f_gameKeyEventFactory.getInstanceForInput(Me, gameKey_)
                Me.f_upGameKeyEventHandler.fireEvent(gameKeyEvent_)
                Me.f_upGameKeyEventHandler.getInstanceForDevice(deviceId).fireEvent(gameKeyEvent_)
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
    

        Public Overloads Overrides Sub paint(ByVal graphics_ As Graphics)
        Me.f_myFontProcessor.process(graphics_)
        Me.f_menuPaintable.paint(graphics_)
        Me.f_repaintBehavior.repaint(Me)
        End Sub
    

        Public Overloads Sub setMenuInputProcessor(ByVal menuInputProcessor As BasicMenuInputProcessor)
        Me.f_menuInputProcessor = menuInputProcessor
        End Sub
    

        Public Overridable Overloads Function getMenuInputProcessor() As BasicMenuInputProcessor
        Return Me.f_menuInputProcessor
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

        Private Sub jimpl_UpdateMyFontInterface_updateMeasurement_1(ByVal jp0 As Graphics) Implements UpdateMyFontInterface.updateMeasurement
            Me.updateMeasurement(jp0)
        End Sub

        Private Function jimpl_GameKeyEventSourceInterface_getSourceId_1() As Integer Implements GameKeyEventSourceInterface.getSourceId
            Return Me.getSourceId()
        End Function

        Private Sub jimpl_EventListenerInterface_onEvent_1(ByVal jp0 As AllBinaryEventObject) Implements EventListenerInterface.onEvent
            Me.onEvent(jp0)
        End Sub
    End Class

End Namespace

