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

    Public Class EndGameProcessor
        Inherits Processor
        Public f_gameStateFactory As GameStateFactory
        Public f_gameCanvas As AllBinaryGameCanvas
        Public f_WAIT As Long

        Private Sub jfields_EndGameProcessor()
            Me.f_gameStateFactory = GameStateFactory.getInstance()
            Me.f_WAIT = 5000
        End Sub
    

        Public Sub New(ByVal gameCanvas As AllBinaryGameCanvas)
            Me.jfields_EndGameProcessor()
        Me.f_gameCanvas = gameCanvas
        End Sub
    

        Public Overloads Overrides Sub process()
        If Me.f_gameCanvas.isHighScoreSubmitted() Then
            If Me.f_gameCanvas.getGameStateTimeHelper().isElapsedTNT(Me.f_WAIT) Then
                If JR.same(Me.f_gameCanvas.getGameState(), Me.f_gameStateFactory.f_SHOW_END_RESULT_GAME_STATE) Then
                    Dim highScoresBase As HighScoresHelperBase = CType(Me.f_gameCanvas.f_highScoresHelper, HighScoresHelperBase)
                    Dim highScores_ As HighScores = highScoresBase.getSelectedHighScores()
                    If Not JR.same(highScores_, NullHighScoresSingletonFactory.getInstance()) Then
                        highScoresBase.selectHighScores()
                        Me.f_gameCanvas.getRealHighScoresPaintable().setHighScores(highScores_)
                        Me.f_gameCanvas.setGameState(Me.f_gameStateFactory.f_SHOW_HIGH_SCORE_GAME_STATE)
                        Me.f_gameCanvas.setHighScoresPaintable(Me.f_gameCanvas.getRealHighScoresPaintable())
                    End If
                ElseIf JR.same(Me.f_gameCanvas.getGameState(), Me.f_gameStateFactory.f_SHOW_HIGH_SCORE_GAME_STATE) Then
                    Me.f_gameCanvas.setGameState(Me.f_gameStateFactory.f_SHOW_END_RESULT_GAME_STATE)
                    Me.f_gameCanvas.setHighScoresPaintable(NullPaintable.getInstance())
                End If
            End If
        End If
        End Sub
    End Class

End Namespace

