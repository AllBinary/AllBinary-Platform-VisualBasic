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

    Public Class GameStateFactory
        Public f_index As Integer
        Public f_NO_GAME_STATE As GameState
        Public f_PLAYING_GAME_STATE As GameState
        Public f_SHOW_END_RESULT_GAME_STATE As GameState
        Public f_SHOW_HIGH_SCORE_GAME_STATE As GameState
        Public Shared f_instance As Object

        Shared Sub New()
            GameStateFactory.f_instance = NullUtil.getInstance().f_NULL_OBJECT
        End Sub

        Private Sub jfields_GameStateFactory()
            Me.f_index = 0
            Me.f_NO_GAME_STATE = Me.createGameState("NO_GAME_STATE")
            Me.f_PLAYING_GAME_STATE = Me.createGameState("PLAYING_GAME_STATE")
            Me.f_SHOW_END_RESULT_GAME_STATE = Me.createGameState("SHOW_END_RESULT_GAME_STATE")
            Me.f_SHOW_HIGH_SCORE_GAME_STATE = Me.createGameState("SHOW_HIGH_SCORE_GAME_STATE")
        End Sub
    

        Public Shared Overloads Function getInstance() As GameStateFactory
        If JR.same(GameStateFactory.f_instance, NullUtil.getInstance().f_NULL_OBJECT) Then
            GameStateFactory.f_instance = New GameStateFactory()
        End If
        Return CType(GameStateFactory.f_instance, GameStateFactory)
        End Function
    

        Public Sub New()
            Me.jfields_GameStateFactory()
        End Sub
    

        Public Overridable Overloads Function createGameState(ByVal name As String) As GameState
        Return New GameState(name, JR.postInc(Me.f_index))
        End Function
    End Class

End Namespace

