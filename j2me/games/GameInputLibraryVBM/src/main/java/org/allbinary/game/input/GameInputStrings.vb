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

    Public Class GameInputStrings
        Public f_PROCESS_INPUT As String
        Public f_KEY_PRESSED As String
        Public f_KEY_RELEASED As String
        Public f_KEY_REPEATED As String
        Public f_ON_PRESS_GAME_KEY As String
        Public f_ON_DOWN_GAME_KEY As String
        Public f_ON_UP_GAME_KEY As String
        Public f_NO_KEY As String
        Public f_ADD_KEY_EVENT As String
        Public f_REMOVE_KEY_EVENT As String
        Public f_STRAFE_LEFT As String
        Public f_STRAFE_RIGHT As String
        Public f_PROCESS_MOTION_INPUT As String
        Public f_UDPATE_CURRENT_TOUCH_INPUT_FACTORY As String
        Public f_ENABLE_PLAYER_GAME_INPUTS As String
        Public f_ENABLE_PLAYER_GAME_INPUT As String
        Public Shared f_instance As GameInputStrings

        Shared Sub New()
            GameInputStrings.f_instance = New GameInputStrings()
        End Sub

        Public Sub New()
            Me.jfields_GameInputStrings()
        End Sub

        Private Sub jfields_GameInputStrings()
            Me.f_PROCESS_INPUT = "processInput"
            Me.f_KEY_PRESSED = "keyPressed"
            Me.f_KEY_RELEASED = "keyReleased"
            Me.f_KEY_REPEATED = "keyRepeated"
            Me.f_ON_PRESS_GAME_KEY = "onPressGameKeyEvent"
            Me.f_ON_DOWN_GAME_KEY = "onDownGameKeyEvent"
            Me.f_ON_UP_GAME_KEY = "onUpGameKeyEvent"
            Me.f_NO_KEY = "Key Code Not Mapped For Game: "
            Me.f_ADD_KEY_EVENT = "addGameKeyEvent"
            Me.f_REMOVE_KEY_EVENT = "removeGameKeyEvent"
            Me.f_STRAFE_LEFT = "strafeLeft"
            Me.f_STRAFE_RIGHT = "strafeRight"
            Me.f_PROCESS_MOTION_INPUT = "processMotionInput"
            Me.f_UDPATE_CURRENT_TOUCH_INPUT_FACTORY = "updateCurrentTouchInputFactory"
            Me.f_ENABLE_PLAYER_GAME_INPUTS = "Enabling PlayerGameInputs: "
            Me.f_ENABLE_PLAYER_GAME_INPUT = "Enabling PlayerGameInput: "
        End Sub
    

        Public Shared Overloads Function getInstance() As GameInputStrings
        Return GameInputStrings.f_instance
        End Function
    End Class

End Namespace

