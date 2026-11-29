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

    Public Class RemoteErrorHighScoresSingletonFactory
        Public Shared f_SINGLETON As HighScores

        Shared Sub New()
            RemoteErrorHighScoresSingletonFactory.f_SINGLETON = New HighScores(CommonStrings.getInstance().f_LOADING, "Remote High Scores Did Not Load", CommonStrings.getInstance().f_PERIODS)
        End Sub

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance() As HighScores
        Return RemoteErrorHighScoresSingletonFactory.f_SINGLETON
        End Function
    End Class

End Namespace

