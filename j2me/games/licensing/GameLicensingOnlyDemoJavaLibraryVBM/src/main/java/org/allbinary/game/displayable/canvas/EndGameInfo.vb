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

    Public Class EndGameInfo
        Public f_NORMAL_GAME_OVER_WIN As String
        Public f_TEASER_DEMO_GAME_END_LAST_LEVEL As String
        Public f_TEASER_DEMO_GAME_END As String
        Public f_gameOverStr As String
        Public f_winStr As String

        Public Sub New()
            Me.jfields_EndGameInfo()
        End Sub

        Private Sub jfields_EndGameInfo()
            Me.f_NORMAL_GAME_OVER_WIN = "You Won"
            Me.f_TEASER_DEMO_GAME_END_LAST_LEVEL = "End of Demo."
            Me.f_TEASER_DEMO_GAME_END = "Demo Game Over."
            Me.f_gameOverStr = StringUtil.getInstance().f_EMPTY_STRING
            Me.f_winStr = Me.f_gameOverStr
        End Sub
    

        Public Overloads Sub update(ByVal gameInfo_ As GameInfo, ByVal myCanvas_ As MyCanvas)
        If gameInfo_.isLastLevel() Then
            Me.setWinStr(Me.f_TEASER_DEMO_GAME_END_LAST_LEVEL)
            Me.setGameOverStr(Me.f_TEASER_DEMO_GAME_END_LAST_LEVEL)
        Else
            Me.setWinStr(Me.f_NORMAL_GAME_OVER_WIN)
            Me.setGameOverStr(Me.f_TEASER_DEMO_GAME_END)
        End If
        End Sub
    

        Public Overridable Overloads Function getGameOverStr() As String
        Return Me.f_gameOverStr
        End Function
    

        Public Overridable Overloads Sub setGameOverStr(ByVal gameOverStr As String)
        Me.f_gameOverStr = gameOverStr
        End Sub
    

        Public Overridable Overloads Function getWinStr() As String
        Return Me.f_winStr
        End Function
    

        Public Overridable Overloads Sub setWinStr(ByVal winStr As String)
        Me.f_winStr = winStr
        End Sub
    End Class

End Namespace

