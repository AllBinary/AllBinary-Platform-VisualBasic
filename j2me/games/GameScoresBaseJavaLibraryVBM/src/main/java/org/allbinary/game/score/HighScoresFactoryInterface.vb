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

    Public Interface HighScoresFactoryInterface
        Overloads Sub fetchHighScores(ByVal gameInfo_ As GameInfo, ByVal highScoresResultsListener_ As HighScoresResultsListener)
        Overloads Sub fetchHighScoresPreload(ByVal gameInfo_ As GameInfo, ByVal highScoresResultsListener_ As HighScoresResultsListener, ByVal preload As Boolean)
        Overloads Function createHighScoresHelper() As HighScoresHelperBaseInterface
    End Interface

End Namespace

