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

    Public Class GameStrings
        Public f_PROCESS_TICK As String
        Public f_ON_GAME_INITIALIZED As String
        Public f_UPDATESURFACE As String
        Public f_ON_SET_DISPLAYABLE As String
        Public f_UNPAUSE As String
        Public f_TOGGLE_MENU As String
        Public f_SET_GAME_OVER As String
        Public f_GAME_STATE As String
        Public f_SET_GAME_STATE As String
        Public f_STOP_GAME_CANVAS_RUNNABLE_INTERFACE As String
        Public Shared f_instance As GameStrings

        Shared Sub New()
            GameStrings.f_instance = New GameStrings()
        End Sub

        Public Sub New()
            Me.jfields_GameStrings()
        End Sub

        Private Sub jfields_GameStrings()
            Me.f_PROCESS_TICK = "processTick"
            Me.f_ON_GAME_INITIALIZED = "onGameInitialized"
            Me.f_UPDATESURFACE = "updateSurface"
            Me.f_ON_SET_DISPLAYABLE = "onSetDisplayable"
            Me.f_UNPAUSE = "unPause"
            Me.f_TOGGLE_MENU = "toggleMenu"
            Me.f_SET_GAME_OVER = "setGameOver"
            Me.f_GAME_STATE = "Game State: "
            Me.f_SET_GAME_STATE = "setGameState"
            Me.f_STOP_GAME_CANVAS_RUNNABLE_INTERFACE = "stopGameCanvasRunnableInterface"
        End Sub
    

        Public Shared Overloads Function getInstance() As GameStrings
        Return GameStrings.f_instance
        End Function
    End Class

End Namespace

