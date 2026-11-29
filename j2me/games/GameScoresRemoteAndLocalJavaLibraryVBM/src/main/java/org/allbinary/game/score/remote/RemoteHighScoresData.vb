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

    Public Class RemoteHighScoresData
        Public f_HIGH_SCORES As String
        Public f_CUSTOMER_USER_NAME As String
        Public f_DISPLAY_NAME As String
        Public f_SCORE As String
        Public f_GAME_INFO As String
        Public f_GAME_CONFIGURATION As String
        Public Shared f_SINGLETON As RemoteHighScoresData

        Shared Sub New()
            RemoteHighScoresData.f_SINGLETON = New RemoteHighScoresData()
        End Sub

        Public Sub New()
            Me.jfields_RemoteHighScoresData()
        End Sub

        Private Sub jfields_RemoteHighScoresData()
            Me.f_HIGH_SCORES = "HIGH_SCORES"
            Me.f_CUSTOMER_USER_NAME = "CUSTOMER_USER_NAME"
            Me.f_DISPLAY_NAME = "DISPLAY_NAME"
            Me.f_SCORE = "SCORE"
            Me.f_GAME_INFO = "GAME_INFO"
            Me.f_GAME_CONFIGURATION = "GAME_CONFIGURATION"
        End Sub
    

        Public Shared Overloads Function getInstance() As RemoteHighScoresData
        Return RemoteHighScoresData.f_SINGLETON
        End Function
    End Class

End Namespace

