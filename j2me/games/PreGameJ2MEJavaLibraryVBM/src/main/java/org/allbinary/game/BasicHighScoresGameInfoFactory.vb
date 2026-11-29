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

    Public Class BasicHighScoresGameInfoFactory
        Public f_MULTI_PLAYER_SERVER As GameInfo
        Public f_SINGLE_PLAYER_SERVER As GameInfo
        Public Shared f_SINGLETON As BasicHighScoresGameInfoFactory

        Shared Sub New()
            BasicHighScoresGameInfoFactory.f_SINGLETON = New BasicHighScoresGameInfoFactory()
        End Sub

        Public Sub New()
            Me.jfields_BasicHighScoresGameInfoFactory()
        End Sub

        Private Sub jfields_BasicHighScoresGameInfoFactory()
            Me.f_MULTI_PLAYER_SERVER = New GameInfo(GameTypeFactory.getInstance().f_MULTI_PLAYER, GameMode.f_SERVER, PlayerTypesFactory.getInstance().f_PLAYER_TYPE_ONE, 0, 0)
            Me.f_SINGLE_PLAYER_SERVER = New GameInfo(GameTypeFactory.getInstance().f_SINGLE_PLAYER, GameMode.f_SERVER, PlayerTypesFactory.getInstance().f_PLAYER_TYPE_ONE, 0, 0)
        End Sub
    

        Public Shared Overloads Function getInstance() As BasicHighScoresGameInfoFactory
        Return BasicHighScoresGameInfoFactory.f_SINGLETON
        End Function
    End Class

End Namespace

