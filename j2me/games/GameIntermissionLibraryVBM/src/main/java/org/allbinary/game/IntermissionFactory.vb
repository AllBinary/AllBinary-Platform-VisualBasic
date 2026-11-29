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

    Public Class IntermissionFactory
        Public f_START_LEVEL_INTERMISSION_GAME_STATE As GameState
        Public f_WAIT_LEVEL_INTERMISSION_GAME_STATE As GameState
        Public f_SHOW_RESULTS_LEVEL_INTERMISSION_GAME_STATE As GameState
        Public f_SHOW_HIGH_SCORE_LEVEL_INTERMISSION_GAME_STATE As GameState
        Public Shared f_instance As IntermissionFactory

        Shared Sub New()
            IntermissionFactory.f_instance = New IntermissionFactory()
        End Sub

        Public Sub New()
            Me.jfields_IntermissionFactory()
        End Sub

        Private Sub jfields_IntermissionFactory()
            Me.f_START_LEVEL_INTERMISSION_GAME_STATE = GameStateFactory.getInstance().createGameState("START_LEVEL_INTERMISSION_GAME_STATE")
            Me.f_WAIT_LEVEL_INTERMISSION_GAME_STATE = GameStateFactory.getInstance().createGameState("WAIT_LEVEL_INTERMISSION_GAME_STATE")
            Me.f_SHOW_RESULTS_LEVEL_INTERMISSION_GAME_STATE = GameStateFactory.getInstance().createGameState("SHOW_RESULTS_LEVEL_INTERMISSION_GAME_STATE")
            Me.f_SHOW_HIGH_SCORE_LEVEL_INTERMISSION_GAME_STATE = GameStateFactory.getInstance().createGameState("SHOW_HIGH_SCORE_LEVEL_INTERMISSION_GAME_STATE")
        End Sub
    

        Public Shared Overloads Function getInstance() As IntermissionFactory
        Return IntermissionFactory.f_instance
        End Function
    End Class

End Namespace

