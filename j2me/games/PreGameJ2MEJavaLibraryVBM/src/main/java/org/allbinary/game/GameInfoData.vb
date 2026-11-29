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

    Public Class GameInfoData
        Public f_GAME_TYPE As String
        Public f_GAME_MODE As String
        Public f_PLAYER_TYPE As String
        Public f_HIGHEST_LEVEL As String
        Public f_CURRENT_LEVEL As String
        Public f_SOFTWARE_INFORMATION As String
        Public Shared f_instance As GameInfoData

        Shared Sub New()
            GameInfoData.f_instance = New GameInfoData()
        End Sub

        Private Sub jfields_GameInfoData()
            Me.f_GAME_TYPE = "GAME_TYPE"
            Me.f_GAME_MODE = "GAME_MODE"
            Me.f_PLAYER_TYPE = "PLAYER_TYPE"
            Me.f_HIGHEST_LEVEL = "HIGHEST_LEVEL"
            Me.f_CURRENT_LEVEL = "CURRENT_LEVEL"
            Me.f_SOFTWARE_INFORMATION = "SOFTWARE_INFORMATION"
        End Sub
    

        Public Shared Overloads Function getInstance() As GameInfoData
        Return GameInfoData.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_GameInfoData()
        End Sub
    End Class

End Namespace

