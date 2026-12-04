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

    Public Class NoHighScoresFactory
        Inherits HighScoresBase
        Public f_logUtil As LogUtil
        Public f_NO_HIGH_SCORES As HighScores()
        Public Shared f_instance As NoHighScoresFactory

        Shared Sub New()
            NoHighScoresFactory.f_instance = New NoHighScoresFactory()
        End Sub

        Private Sub jfields_NoHighScoresFactory()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_NO_HIGH_SCORES = New HighScores((0) - 1) {}
        End Sub
    

        Public Shared Overloads Function getInstance() As NoHighScoresFactory
        Return NoHighScoresFactory.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_NoHighScoresFactory()
        End Sub
    

        Public Overloads Overrides Sub fetchHighScores(ByVal gameInfo_ As GameInfo, ByVal highScoresResultsListener_ As HighScoresResultsListener)
        Me.f_logUtil.putF("Getting No HighScores", Me, "fetchHighScores")
        highScoresResultsListener_.setHighScoresArray(Me.f_NO_HIGH_SCORES)
        End Sub
    

        Public Overloads Overrides Function createHighScoresHelper() As HighScoresHelperBaseInterface
        Return New HighScoresHelperBase()
        End Function
    End Class

End Namespace

