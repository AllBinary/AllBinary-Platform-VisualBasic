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

    Public Class LogConfigTypeFactory
        Public f_NO_DESCRIPTION As String
        Public f_INIT_SERVER As LogConfigType
        Public f_LOBBY_SERVER As LogConfigType
        Public f_GAME_SERVER As LogConfigType
        Public f_GAME_SIMULATOR As LogConfigType
        Public f_CUSTOM_TYPES As LogConfigType
        Public Shared f_instance As LogConfigTypeFactory

        Shared Sub New()
            LogConfigTypeFactory.f_instance = New LogConfigTypeFactory()
        End Sub

        Private Sub jfields_LogConfigTypeFactory()
            Me.f_NO_DESCRIPTION = "No Description"
            Me.f_INIT_SERVER = New LogConfigType("Init Server", Me.f_NO_DESCRIPTION)
            Me.f_LOBBY_SERVER = New LogConfigType("Lobby Server", Me.f_NO_DESCRIPTION)
            Me.f_GAME_SERVER = New LogConfigType("Game Server", Me.f_NO_DESCRIPTION)
            Me.f_GAME_SIMULATOR = New LogConfigType("Game Simulator", Me.f_NO_DESCRIPTION)
            Me.f_CUSTOM_TYPES = New LogConfigType("Custom Types", Me.f_NO_DESCRIPTION)
        End Sub
    

        Public Shared Overloads Function getInstance() As LogConfigTypeFactory
        Return LogConfigTypeFactory.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_LogConfigTypeFactory()
        LogConfigTypes.f_LOGGING.add(Me.f_INIT_SERVER)
        End Sub
    End Class

End Namespace

