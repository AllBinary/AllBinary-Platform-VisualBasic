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

    Public Interface GameCanvasRunnableInterface
        Inherits RunnableInterface, PaintableInterface, ItemStateListener, GameStateCompositeInterface
        Overloads Function getTitle() As String
        Overloads Function isInitialized() As Boolean
        Overloads Function isPaused() As Boolean
        Overloads Sub unPause()
        Overloads Sub pause()
        Overloads Function isHighScoreSubmitted() As Boolean
        Overloads Sub setHighScoreSubmitted(ByVal highScoreSubmitted As Boolean)
        Overloads Sub processGameOver()
        Overloads Function isGameOver() As Boolean
        Overloads Sub initCommands(ByVal cmdListener As CommandListener)
        Overloads Function getCurrentStateHashtable() As ABHashtable
        Overloads Function getLoadStateHashtable() As ABHashtable
        Overloads Sub setLoadStateHashtable(ByVal hashtable_ As ABHashtable)
        Overloads Function [getType]() As Integer
    End Interface

End Namespace

