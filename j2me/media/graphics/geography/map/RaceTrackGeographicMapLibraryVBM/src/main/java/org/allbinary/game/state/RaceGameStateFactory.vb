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

    Public Class RaceGameStateFactory
        Public f_START_GAME_STATE As GameState
        Public f_YELLOW_LIGHT_GAME_STATE As GameState
        Public f_RED_LIGHT_GAME_STATE As GameState
        Public Shared f_instance As Object

        Shared Sub New()
            RaceGameStateFactory.f_instance = NullUtil.getInstance().f_NULL_OBJECT
        End Sub

        Public Sub New()
            Me.jfields_RaceGameStateFactory()
        End Sub

        Private Sub jfields_RaceGameStateFactory()
            Me.f_START_GAME_STATE = GameStateFactory.getInstance().createGameState("START_GAME_STATE")
            Me.f_YELLOW_LIGHT_GAME_STATE = GameStateFactory.getInstance().createGameState("YELLOW_LIGHT_GAME_STATE")
            Me.f_RED_LIGHT_GAME_STATE = GameStateFactory.getInstance().createGameState("RED_LIGHT_GAME_STATE")
        End Sub
    

        Public Shared Overloads Function getInstance() As RaceGameStateFactory
        If JR.same(RaceGameStateFactory.f_instance, NullUtil.getInstance().f_NULL_OBJECT) Then
            RaceGameStateFactory.f_instance = New RaceGameStateFactory()
        End If
        Return CType(RaceGameStateFactory.f_instance, RaceGameStateFactory)
        End Function
    End Class

End Namespace

