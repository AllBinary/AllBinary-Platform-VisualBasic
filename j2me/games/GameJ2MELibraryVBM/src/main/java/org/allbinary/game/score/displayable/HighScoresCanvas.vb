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

    Public Class HighScoresCanvas
        Inherits GameCommandCanvas
        Implements HighScoresResultsListener
        Public f_paintable As Paintable
        Public f_highScoreCommandsFactory As HighScoreCommandsFactory
        Public f_waitPaintable As SimpleTextPaintable
        Public f_highScoresPaintable As HighScoresPaintable
        Public f_highScoresFactoryInterface As HighScoresFactoryInterface
        Public f_colorFillPaintable As ColorFillBasePaintable
        Public f_highScoresHelper As HighScoresHelperBase
        Public f_gameInfo As GameInfo
        Public f_highScoresCanvasInputProcessor As HighScoresCanvasInputProcessor
        Public f_currentCommand As Command
        Public f_hasPainted As Boolean
        Public Const f_NAME As String = "HighScoresCanvas"

        Private Sub jfields_HighScoresCanvas()
            Me.f_paintable = NullPaintable.getInstance()
            Me.f_highScoreCommandsFactory = HighScoreCommandsFactory.getInstance()
            Me.f_waitPaintable = New SimpleTextPaintable(Me.f_commonStrings.f_PLEASE_WAIT_FOR_SERVER, BasicColorFactory.getInstance().f_WHITE)
            Me.f_highScoresHelper = New HighScoresHelperBase()
            Me.f_currentCommand = Me.f_highScoreCommandsFactory.f_HIGH_SCORE_COMMANDS(0)
            Me.f_hasPainted = False
        End Sub
    

        Public Sub New(ByVal commandListener_ As CommandListener, ByVal allBinaryGameLayerManager_ As AllBinaryGameLayerManager, ByVal gameInfo_ As GameInfo, ByVal paintable_ As HighScoresPaintable, ByVal highScoresFactoryInterface_ As HighScoresFactoryInterface, ByVal highScoresCanvasInputProcessorFactoryInterface_ As HighScoresCanvasInputProcessorFactoryInterface)
            MyBase.New(commandListener_, HighScoresCanvas.f_NAME, allBinaryGameLayerManager_.getBackgroundBasicColor(), allBinaryGameLayerManager_.getForegroundBasicColor())
            Me.jfields_HighScoresCanvas()
        
        Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, Me.f_commonStrings.f_CONSTRUCTOR)
        Me.f_highScoresPaintable = paintable_
        Me.f_highScoresFactoryInterface = highScoresFactoryInterface_
        Me.f_highScoresCanvasInputProcessor = highScoresCanvasInputProcessorFactoryInterface_.getInstance(Me)
        Me.f_gameInfo = gameInfo_
        Me.f_waitPaintable.setBasicColorP(allBinaryGameLayerManager_.getForegroundBasicColor())
        Me.getHighScoresPaintable().setBasicColorP(allBinaryGameLayerManager_.getForegroundBasicColor())
        Me.f_colorFillPaintable = ColorFillPaintableFactory.getInstance().getInstance(allBinaryGameLayerManager_.getBackgroundBasicColor(), False)
        If Me.f_highScoresHelper.getHighScoresArray().Length = NoHighScoresFactory.getInstance().f_NO_HIGH_SCORES.Length Then
            Me.setPaintable(Me.f_waitPaintable)
        Else
            Me.f_logUtil.putF("Show HighScores that are already loaded", Me, Me.f_commonStrings.f_CONSTRUCTOR)
            Me.updateCommand(Me.f_currentCommand)
            Me.setPaintable(Me.getHighScoresPaintable())
        End If
        SecondaryThreadPool.getInstance().runTask(New HighScoreRunnable(Me))
        End Sub
    

        Public Overloads Overrides Sub initCommands(ByVal cmdListener As CommandListener)
        Me.removeAllCommands()
        Me.addCommand(GameCommandsFactory.getInstance().f_CLOSE_AND_SHOW_GAME_CANVAS)
        Me.setCommandListener(cmdListener)
        End Sub
    

        Public Overloads Overrides Sub open()
        MyBase.open()
        Me.f_highScoresCanvasInputProcessor.open()
        End Sub
    

        Public Overloads Overrides Sub close()
        MyBase.close()
        Me.f_highScoresCanvasInputProcessor.close()
        End Sub
    

        Public Overloads Overrides Sub paint(ByVal graphics_ As Graphics)
        Me.f_colorFillPaintable.paint(graphics_)
        Me.f_paintable.paint(graphics_)
        If Not JR.same(Me.f_waitPaintable, Me.f_paintable) Then
            Me.f_highScoresCanvasInputProcessor.paint(graphics_)
        End If
        MyBase.paint(graphics_)
        Me.f_hasPainted = True
        End Sub
    

        Public Overridable Overloads Sub executeUpdate()
        Try
            Me.f_highScoresFactoryInterface.fetchHighScores(Me.getGameInfo(), Me)
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, Me.f_commonStrings.f_UPDATE, e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overloads Function getHighScoresPaintable() As HighScoresPaintable
        Return Me.f_highScoresPaintable
        End Function
    

        Public Overridable Overloads Sub setHighScoresArray(ByVal highScoresArray As HighScores())
        Try
            If highScoresArray IsNot Nothing Then
                Me.f_logUtil.putF(JR.toString(New StringMaker().append(Me.f_commonStrings.f_START).appendint(highScoresArray.Length)), Me, "setHighScoresArray")
            Else
                Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, "setHighScoresArray")
            End If
            Me.f_highScoresHelper.setHighScoresArray(highScoresArray)
            Me.updateCommand(Me.f_currentCommand)
            Me.setPaintable(Me.getHighScoresPaintable())
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, Me.f_commonStrings.f_UPDATE, e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Sub updateCommand(ByVal command_ As Command)
        Me.f_logUtil.putF(JR.toString(New StringMaker().append(Me.f_commonStrings.f_START).append(Me.f_stringUtil.toString(command_))), Me, Me.f_commonStrings.f_UPDATE)
        Dim gameCommandsFactory_ As GameCommandsFactory = GameCommandsFactory.getInstance()
        If Me.f_highScoreCommandsFactory.isHighScoreCommand(command_) Then
            Dim index As Integer = Me.f_highScoreCommandsFactory.getIndex(command_)
            Dim nextIndex As Integer = index + 1
            Dim highScoresArray As HighScores() = Me.f_highScoresHelper.getHighScoresArray()
            If nextIndex >= highScoresArray.Length Then
                nextIndex = 0
            End If
            If highScoresArray.Length > 0 Then
                Me.getHighScoresPaintable().setHighScores(highScoresArray(index))
            Else
                Me.getHighScoresPaintable().setHighScores(NullHighScoresSingletonFactory.getInstance())
            End If
            If index <> nextIndex Then
                Me.removeAllCommands()
                Me.addCommand(gameCommandsFactory_.f_CLOSE_AND_SHOW_GAME_CANVAS)
                Me.addCommand(Me.f_highScoreCommandsFactory.f_HIGH_SCORE_COMMANDS(nextIndex))
            End If
        End If
        Me.f_currentCommand = command_
        Me.close()
        MyBase.initMenu()
        Me.open()
        Me.f_repaintBehavior.onChangeRepaint(Me)
        End Sub
    

        Public Overridable Overloads Function getGameInfo() As GameInfo
        Return Me.f_gameInfo
        End Function
    

        Public Overloads Sub setPaintable(ByVal paintable_ As Paintable)
        Me.f_paintable = paintable_
        Me.f_repaintBehavior.onChangeRepaint(Me)
        End Sub

        Private Sub jimpl_HighScoresResultsListener_setHighScoresArray_1(ByVal jp0 As HighScores()) Implements HighScoresResultsListener.setHighScoresArray
            Me.setHighScoresArray(jp0)
        End Sub
    End Class

End Namespace

