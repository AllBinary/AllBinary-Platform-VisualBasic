' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

Namespace AllBinary

    Public Class GameMidletStateFactory
        Public f_logUtil As LogUtil
        Public f_currentGameState As GameState
        Public Shared f_INSTANCE As GameMidletStateFactory

        Shared Sub New()
            GameMidletStateFactory.f_INSTANCE = New GameMidletStateFactory()
        End Sub

        Private Sub jfields_GameMidletStateFactory()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_currentGameState = GameStateFactory.getInstance().f_NO_GAME_STATE
        End Sub
    

        Public Sub New()
            Me.jfields_GameMidletStateFactory()
        End Sub
    

        Public Shared Overloads Function getInstance() As GameMidletStateFactory
        Return GameMidletStateFactory.f_INSTANCE
        End Function
    

        Public Overridable Overloads Function getCurrentGameState() As GameState
        Return Me.f_currentGameState
        End Function
    

        Public Overridable Overloads Sub setCurrentGameState(ByVal currentGameState As GameState)
        Me.f_logUtil.putF(JR.toString(New StringMaker().append(CommonLabels.getInstance().f_CURRENT).append(" GameState: ").append(StringUtil.getInstance().toString(currentGameState))), Me, "setCurrentGameState")
        Me.f_currentGameState = currentGameState
        End Sub
    End Class

End Namespace

