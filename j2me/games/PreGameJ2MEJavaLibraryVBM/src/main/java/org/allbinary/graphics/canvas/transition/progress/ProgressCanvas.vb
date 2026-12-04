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

    Public Class ProgressCanvas
        Inherits RunnableCanvas
        Implements PaintableInterface, UpdateMyFontInterface
        Public f_hasPainted As Boolean
        Public f_backgroundBasicColor As BasicColor
        Public f_GAUGE_PAINTABLE As Paintable
        Public f_maxValue As Single
        Public f_gauge As ABCustomGaugeItem
        Public f_TEXT_u4 As String
        Public f_updateMyFontProcessor As MyFontProcessor
        Public f_myFontProcessor As MyFontProcessor
        Public f_allbinaryMidlet As AllBinaryMidlet
        Public f_value As Single
        Public f_text_u0 As String
        Public f_background As Boolean
        Public f_paintable As PaintableInterface
        Public f_inProgress As Boolean
        Public f_IN_GAME_PROCESSOR As Processor
        Public f_inGameProcessor As Processor
        Public f_progressEndListener As ProgressEndListener
        Public f_backgroundLabel As String
        Public f_START_BACKGROUND As String
        Public f_ADD_PORTION As String
        Public f_ADD_EARLY_PORTION As String

        Private Sub jfields_ProgressCanvas()
            Me.f_GAUGE_PAINTABLE = New ProgressPaintable(Me)
            Me.f_maxValue = 100.0F
            Me.f_TEXT_u4 = Me.f_commonStrings.f_LOADING
            Me.f_updateMyFontProcessor = New UpdateMyFontProcessor(Me)
            Me.f_myFontProcessor = Me.f_updateMyFontProcessor
            Me.f_allbinaryMidlet = AllBinaryMidlet.getNullInstance()
            Me.f_text_u0 = Me.f_TEXT_u4
            Me.f_background = True
            Me.f_paintable = Me.f_GAUGE_PAINTABLE
            Me.f_inProgress = False
            Me.f_IN_GAME_PROCESSOR = New ProgressCanvas_jAnon1(Me)
            Me.f_inGameProcessor = Processor.getInstance()
            Me.f_progressEndListener = ProgressEndListener.f_instance
            Me.f_backgroundLabel = "Background AI Game Loading..."
            Me.f_START_BACKGROUND = "startBackground"
            Me.f_ADD_PORTION = "addPortion"
            Me.f_ADD_EARLY_PORTION = "addEarlyPortion"
        End Sub
    

        Public Sub New(ByVal title As String, ByVal backgroundBasicColor As BasicColor, ByVal foregroundBasicColor As BasicColor)
            MyBase.New(NullCommandListener.f_NULL_COMMAND_LISTENER, CanvasStrings.getInstance().f_EMPTY_CHILD_NAME_LIST, False)
            Me.jfields_ProgressCanvas()
        
        Me.f_backgroundBasicColor = backgroundBasicColor
        Me.f_gauge = New ABCustomGaugeItem(StringUtil.getInstance().f_EMPTY_STRING, JR.d2i(Me.f_maxValue), 0, backgroundBasicColor, foregroundBasicColor)
        End Sub
    

        Public Overridable Overloads Sub updateMeasurement(ByVal graphics_ As Graphics)
        Dim font_ As Font = graphics_.getFont()
        Me.f_gauge.setHeight(font_.getHeight() + 2)
        Me.f_myFontProcessor = MyFontProcessor.getInstance()
        End Sub
    

        Public Overridable Overloads Sub init(ByVal gameMidlet As AllBinaryMidlet)
        Me.f_allbinaryMidlet = gameMidlet
        End Sub
    

        Public Overridable Overloads Sub update(ByVal graphics_ As Graphics)
        End Sub
    

        Public Overloads Overrides Sub initCommands(ByVal cmdListener As CommandListener)
        End Sub
    

        Public Overloads Function getMaxValue() As Single
        Return Me.f_maxValue
        End Function
    

        Public Overridable Overloads Sub start()
        Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, Me.f_commonStrings.f_START_METHOD_NAME)
        Me.setBackground(True)
        Me.f_gauge.setHeight(30)
        Me.f_gauge.setLabel(Me.f_commonStrings.f_PLEASE_WAIT)
        Me.setText(Me.f_TEXT_u4)
        Me.setValue(0)
        Me.f_inGameProcessor = Processor.getInstance()
        Me.f_paintable = Me.f_GAUGE_PAINTABLE
        Me.f_inProgress = True
        End Sub
    

        Public Overridable Overloads Sub startBackground(ByVal background As Boolean)
        Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, Me.f_START_BACKGROUND)
        Me.setBackground(background)
        Me.f_myFontProcessor = Me.f_updateMyFontProcessor
        Me.f_gauge.setLabel(Me.f_backgroundLabel)
        Me.setText(Me.f_TEXT_u4)
        Me.setValue(0)
        Me.f_inGameProcessor = Processor.getInstance()
        Me.f_paintable = Me.f_GAUGE_PAINTABLE
        End Sub
    

        Public Overridable Overloads Sub endActual()
        Me.f_allbinaryMidlet.commandAction(GameCommandsFactory.getInstance().f_SHOW_GAME_CANVAS, NullCanvas.f_NULL_CANVAS)
        Me.f_inProgress = False
        Me.inGame()
        End Sub
    

        Public Overridable Overloads Sub inGame()
        Me.f_progressEndListener.onEndEvent()
        Me.f_inGameProcessor = Me.f_IN_GAME_PROCESSOR
        End Sub
    

        Public Overridable Overloads Sub [end]()
        Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, Me.f_commonStrings.f_END_METHOD_NAME)
        Me.f_gauge.setValue(Me.getMaxValue())
        Me.endActual()
        Me.f_paintable = NullPaintable.getInstance()
        End Sub
    

        Public Overridable Overloads Sub endFromInitialLazyLoadingComplete()
        Me.f_progressEndListener.onEndEvent()
        Me.f_gauge.setValue(Me.getMaxValue())
        Me.f_inGameProcessor = Me.f_IN_GAME_PROCESSOR
        End Sub
    

        Public Overridable Overloads Function isInGame() As Boolean
        If JR.same(Me.f_inGameProcessor, Me.f_IN_GAME_PROCESSOR) Then
            Return True
        End If
        Return False
        End Function
    

        Public Overridable Overloads Sub endIfPaintedSinceStart()
        End Sub
    

        Public Overridable Overloads Sub addEarlyPortion(ByVal value As Integer, ByVal text As String, ByVal index As Integer)
        Me.setText(JR.toString(New StringMaker().append(text).append(JR.toString(SmallIntegerSingletonFactory.getInstance().getAt(index)))))
        Me.f_gauge.setValue(Me.f_gauge.getValue() + (Me.getMaxValue() / value))
        End Sub
    

        Public Overridable Overloads Sub addPortion(ByVal value As Integer, ByVal text As String, ByVal index As Integer)
        Me.setText(JR.toString(New StringMaker().append(text).append(JR.toString(SmallIntegerSingletonFactory.getInstance().getAt(index)))))
        PreLogUtil.put(Me.f_text_u0, Me, Me.f_ADD_PORTION)
        Me.f_gauge.setValue(Me.f_gauge.getValue() + (Me.getMaxValue() / value))
        End Sub
    

        Public Overridable Overloads Sub addNormalPortion(ByVal value As Integer, ByVal text As String)
        If Not JR.sameString(Me.f_text_u0, text) Then
            PreLogUtil.put(text, Me, Me.f_ADD_PORTION)
        End If
        Me.setText(text)
        Me.f_gauge.setValue(Me.f_gauge.getValue() + (Me.getMaxValue() / value))
        End Sub
    

        Public Overridable Overloads Sub setValue(ByVal value As Integer)
        Me.f_value = CSng(value)
        Me.f_gauge.setValue(CSng(value))
        End Sub
    

        Public Overloads Overrides Sub paint(ByVal graphics_ As Graphics)
        Me.f_paintable.paint(graphics_)
        End Sub
    

        Public Overridable Overloads Sub paint2(ByVal graphics_ As Graphics)
        Me.f_myFontProcessor.process(graphics_)
        graphics_.setColor(Me.f_backgroundBasicColor.intValue())
        graphics_.fillRect(0, 0, Me.f_displayInfo.getLastWidth(), Me.f_displayInfo.getLastHeight())
        Me.f_gauge.paintXY(graphics_, 0, 0)
        Me.f_hasPainted = True
        End Sub
    

        Public Overridable Overloads Sub paintThreed(ByVal graphics_ As Graphics)
        End Sub
    

        Public Overridable Overloads Function getValue() As Single
        Return Me.f_value
        End Function
    

        Public Overridable Overloads Sub setText(ByVal text As String)
        Me.f_text_u0 = text
        End Sub
    

        Public Overridable Overloads Function getText() As String
        Return Me.f_text_u0
        End Function
    

        Public Overridable Overloads Sub setBackground(ByVal background As Boolean)
        Me.f_background = background
        End Sub
    

        Public Overridable Overloads Function isBackground() As Boolean
        Return Me.f_background
        End Function

        Private Sub jimpl_PaintableInterface_paint_1(ByVal jp0 As Graphics) Implements PaintableInterface.paint
            Me.paint(jp0)
        End Sub

        Private Sub jimpl_PaintableInterface_paintThreed_2(ByVal jp0 As Graphics) Implements PaintableInterface.paintThreed
            Me.paintThreed(jp0)
        End Sub

        Private Sub jimpl_UpdateMyFontInterface_updateMeasurement_1(ByVal jp0 As Graphics) Implements UpdateMyFontInterface.updateMeasurement
            Me.updateMeasurement(jp0)
        End Sub
    End Class

    Public Class ProgressCanvas_jAnon1
        Inherits Processor
        Public jouter As ProgressCanvas
        Public f_pathFindingThreadPool As ThreadPool

        Public Sub New(ByVal jouter As ProgressCanvas)
            MyBase.New()
            Me.jouter = jouter
            Me.f_pathFindingThreadPool = PathFindingThreadPool.getInstance()
        End Sub

        Public Overloads Overrides Sub process()
            Me.f_pathFindingThreadPool.runAPriorityTask()
        End Sub
    End Class

End Namespace

