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

    Public Class GameCommandsFactory
        Public f_TOGGLE_FULLSCREEN As Command
        Public f_TOGGLE_KEYBOARD As Command
        Public f_SET_MENU_DISPLAYABLE As Command
        Public f_APPLICATION_UPDATE As Command
        Public f_DISPLAY_ABOUT As Command
        Public f_OPEN_WEB_URL As Command
        Public f_CLOSE_OPTIONS As Command
        Public f_DISPLAY_OPTIONS As Command
        Public f_START_TRACE As Command
        Public f_STOP_TRACE As Command
        Public f_DEFAULT_OPTIONS As Command
        Public f_SHOW_GAME_CANVAS As Command
        Public f_CLOSE_AND_SHOW_GAME_CANVAS As Command
        Public f_QUIT_COMMAND As Command
        Public f_RESTART_COMMAND As Command
        Public f_DISPLAY_SAVE_FORM As Command
        Public f_SAVE As Command
        Public f_DISPLAY_LOAD_FORM As Command
        Public f_LOAD_FILE As Command
        Public f_DELETE_FILE As Command
        Public f_EXIT_COMMAND As Command
        Public f_EXIT_WITHOUT_PROGRESS_COMMAND As Command
        Public f_START_COMMAND As Command
        Public f_CONTINUE_COMMAND As Command
        Public f_SELECT_COMMAND As Command
        Public f_FEATURE_UPDATE As Command
        Public f_BUY_COMMAND As Command
        Public Shared f_instance As Object

        Shared Sub New()
            GameCommandsFactory.f_instance = NullUtil.getInstance().f_NULL_OBJECT
        End Sub

        Private Sub jfields_GameCommandsFactory()
            Me.f_TOGGLE_FULLSCREEN = New Command("Toggle FullScreen", StringUtil.getInstance().f_EMPTY_STRING, Command.f_SCREEN, 1)
            Me.f_TOGGLE_KEYBOARD = New Command("Keyboard", StringUtil.getInstance().f_EMPTY_STRING, Command.f_SCREEN, 1)
            Me.f_SET_MENU_DISPLAYABLE = New Command("Set Menu Displayable", StringUtil.getInstance().f_EMPTY_STRING, Command.f_SCREEN, 1)
            Me.f_APPLICATION_UPDATE = New Command(CommonStrings.getInstance().f_UPDATE, StringUtil.getInstance().f_EMPTY_STRING, Command.f_SCREEN, 1)
            Me.f_DISPLAY_ABOUT = New Command(CanvasStrings.getInstance().f_ABOUT, StringUtil.getInstance().f_EMPTY_STRING, Command.f_SCREEN, 2)
            Me.f_OPEN_WEB_URL = New Command("Open Web URL", StringUtil.getInstance().f_EMPTY_STRING, Command.f_SCREEN, 2)
            Me.f_CLOSE_OPTIONS = New Command("Back", StringUtil.getInstance().f_EMPTY_STRING, Command.f_SCREEN, 1)
            Me.f_DISPLAY_OPTIONS = New Command(CanvasStrings.getInstance().f_OPTIONS, StringUtil.getInstance().f_EMPTY_STRING, Command.f_SCREEN, 2)
            Me.f_START_TRACE = New Command("Start Trace", StringUtil.getInstance().f_EMPTY_STRING, Command.f_SCREEN, 1)
            Me.f_STOP_TRACE = New Command("Stop Trace", StringUtil.getInstance().f_EMPTY_STRING, Command.f_SCREEN, 1)
            Me.f_DEFAULT_OPTIONS = New Command("Default", StringUtil.getInstance().f_EMPTY_STRING, Command.f_SCREEN, 1)
            Me.f_SHOW_GAME_CANVAS = New Command("Back to Game", StringUtil.getInstance().f_EMPTY_STRING, Command.f_SCREEN, 1)
            Me.f_CLOSE_AND_SHOW_GAME_CANVAS = New Command("Back", StringUtil.getInstance().f_EMPTY_STRING, Command.f_SCREEN, 1)
            Me.f_QUIT_COMMAND = New Command("Quit", StringUtil.getInstance().f_EMPTY_STRING, Command.f_STOP, 1)
            Me.f_RESTART_COMMAND = New Command("Restart", StringUtil.getInstance().f_EMPTY_STRING, Command.f_SCREEN, 0)
            Me.f_DISPLAY_SAVE_FORM = New Command("Save To", StringUtil.getInstance().f_EMPTY_STRING, Command.f_SCREEN, 3)
            Me.f_SAVE = New Command("Save", StringUtil.getInstance().f_EMPTY_STRING, Command.f_SCREEN, 3)
            Me.f_DISPLAY_LOAD_FORM = New Command("Load", StringUtil.getInstance().f_EMPTY_STRING, Command.f_SCREEN, 3)
            Me.f_LOAD_FILE = New Command("Load File", StringUtil.getInstance().f_EMPTY_STRING, Command.f_SCREEN, 3)
            Me.f_DELETE_FILE = New Command("Delete File", StringUtil.getInstance().f_EMPTY_STRING, Command.f_SCREEN, 1)
            Me.f_EXIT_COMMAND = New Command("Exit", StringUtil.getInstance().f_EMPTY_STRING, Command.f_EXIT, 2)
            Me.f_EXIT_WITHOUT_PROGRESS_COMMAND = New Command("Exit Without Progress", StringUtil.getInstance().f_EMPTY_STRING, Command.f_EXIT, 2)
            Me.f_START_COMMAND = New Command(CommonStrings.getInstance().f_START, StringUtil.getInstance().f_EMPTY_STRING, Command.f_SCREEN, 1)
            Me.f_CONTINUE_COMMAND = New Command("Continue", StringUtil.getInstance().f_EMPTY_STRING, Command.f_SCREEN, 1)
            Me.f_SELECT_COMMAND = New Command("Select", StringUtil.getInstance().f_EMPTY_STRING, Command.f_SCREEN, 1)
            Me.f_FEATURE_UPDATE = New Command("Feature Update", StringUtil.getInstance().f_EMPTY_STRING, Command.f_SCREEN, 1)
            Me.f_BUY_COMMAND = New Command("BUY", StringUtil.getInstance().f_EMPTY_STRING, Command.f_SCREEN, 1)
        End Sub
    

        Public Shared Overloads Function getInstance() As GameCommandsFactory
        If JR.same(GameCommandsFactory.f_instance, NullUtil.getInstance().f_NULL_OBJECT) Then
            GameCommandsFactory.f_instance = New GameCommandsFactory()
        End If
        Return CType(GameCommandsFactory.f_instance, GameCommandsFactory)
        End Function
    

        Public Sub New()
            Me.jfields_GameCommandsFactory()
        End Sub
    End Class

End Namespace

