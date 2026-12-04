' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2025 AllBinary 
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

    Public Class NullGameCanvasRunnable
        Implements GameCanvasRunnableInterface
        Public f_gameStateFactory As GameStateFactory
        Public Shared f_NULL_GAME_CANVAS_RUNNABLE As NullGameCanvasRunnable

        Shared Sub New()
            NullGameCanvasRunnable.f_NULL_GAME_CANVAS_RUNNABLE = New NullGameCanvasRunnable()
        End Sub

        Public Sub New()
            Me.jfields_NullGameCanvasRunnable()
        End Sub

        Private Sub jfields_NullGameCanvasRunnable()
            Me.f_gameStateFactory = GameStateFactory.getInstance()
        End Sub
    

        Public Overridable Overloads Function getTitle() As String
        Return StringUtil.getInstance().f_EMPTY_STRING
        End Function
    

        Public Overridable Overloads Function isInitialized() As Boolean
        Return False
        End Function
    

        Public Overridable Overloads Function isPaused() As Boolean
        Return False
        End Function
    

        Public Overridable Overloads Sub unPause()
        End Sub
    

        Public Overridable Overloads Sub pause()
        End Sub
    

        Public Overridable Overloads Function isHighScoreSubmitted() As Boolean
        Return False
        End Function
    

        Public Overridable Overloads Sub setHighScoreSubmitted(ByVal highScoreSubmitted As Boolean)
        End Sub
    

        Public Overridable Overloads Sub processGameOver()
        End Sub
    

        Public Overridable Overloads Function isGameOver() As Boolean
        Return False
        End Function
    

        Public Overridable Overloads Sub initCommands(ByVal cmdListener As CommandListener)
        End Sub
    

        Public Overridable Overloads Function getCurrentStateHashtable() As ABHashtable
        Return StdUtil.getInstance().f_NULL_TABLE
        End Function
    

        Public Overridable Overloads Function getLoadStateHashtable() As ABHashtable
        Return StdUtil.getInstance().f_NULL_TABLE
        End Function
    

        Public Overridable Overloads Sub setLoadStateHashtable(ByVal hashtable_ As ABHashtable)
        End Sub
    

        Public Overridable Overloads Function [getType]() As Integer
        Return -1
        End Function
    

        Public Overridable Overloads Sub setGameState(ByVal gameState_ As GameState)
        End Sub
    

        Public Overridable Overloads Function getGameState() As GameState
        Return Me.f_gameStateFactory.f_NO_GAME_STATE
        End Function
    

        Public Overridable Overloads Sub itemStateChanged(ByVal item As LcduiItem)
        End Sub
    

        Public Overridable Overloads Sub paint(ByVal graphics_ As Graphics)
        End Sub
    

        Public Overridable Overloads Sub paintThreed(ByVal graphics_ As Graphics)
        End Sub
    

        Public Overridable Overloads Function isRunning() As Boolean
        Return False
        End Function
    

        Public Overridable Overloads Sub setRunning(ByVal isRunning As Boolean)
        End Sub
    

        Public Overridable Overloads Sub setThread(ByVal thread_ As Thread)
        End Sub
    

        Public Overridable Overloads Sub run()
        End Sub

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

        Private Sub jimpl_Runnable_run_1() Implements Runnable.run
            Me.run()
        End Sub
    End Class

End Namespace

