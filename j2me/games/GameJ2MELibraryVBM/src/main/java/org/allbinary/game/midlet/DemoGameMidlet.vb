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

    Public Class DemoGameMidlet
        Inherits GameMidlet
    

        Public Sub New(ByVal clientInformationFactory As ClientInformationFactory)
            MyBase.New(clientInformationFactory)
        
        End Sub
    

        Public Overridable Overloads Function isContinue() As Boolean
        Dim hashtable As ABHashtable = Me.getStartStateHashtable()
        If (hashtable IsNot Nothing) AndAlso (hashtable.size() > 0) Then
            Return True
        Else
            Return False
        End If
        End Function
    

        Public Overridable Overloads Function getHighestLevel() As Integer
        Return 1
        End Function
    

        Public Overridable Overloads Function createDemoGameCanvasRunnableInterface() As GameCanvasRunnableInterface
        Me.f_logUtil.putF(Me.f_commonStrings.f_NOT_IMPLEMENTED, Me, Me.f_commonStrings.f_CREATE)
        Return NullGameCanvasRunnable.f_NULL_GAME_CANVAS_RUNNABLE
        End Function
    

        Public Overridable Overloads Function createGameCanvasRunnable(ByVal allBinaryGameLayerManager As AllBinaryGameLayerManager) As GameCanvasRunnableInterface
        Throw JR.toThrow(New JException(Me.f_commonStrings.f_NOT_IMPLEMENTED))
        End Function
    

        Public Overridable Overloads Function createGameCanvasRunnableInterface() As GameCanvasRunnableInterface
        Return Me.createGameCanvasRunnable(Me.createGameLayerManager())
        End Function
    

        Public Overridable Overloads Sub demoSetup()
        End Sub
    

        Public Overridable Overloads Sub postDemoSetup()
        End Sub
    

        Public Overloads Overrides Sub setDemo()
        Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, "setDemo")
        Dim progressCanvas As ProgressCanvas = ProgressCanvasFactory.getInstance()
        progressCanvas.start()
        PrimaryThreadPool.getInstance().runTask(New DemoRunnable(Me))
        End Sub
    

        Public Overloads Overrides Sub createGame()
        Dim CREATE_GAME As String = "createGame"
        Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, CREATE_GAME)
        Dim progressCanvas As ProgressCanvas = ProgressCanvasFactory.getInstance()
        progressCanvas.start()
        Dim hashtable As ABHashtable = Me.getStartStateHashtable()
        Me.setStartStateHashtable(StdUtil.getInstance().f_NULL_TABLE)
        PrimaryThreadPool.getInstance().runTask(New CreateGameRunnable(Me, hashtable))
        Me.f_logUtil.putF(Me.f_commonStrings.f_END, Me, CREATE_GAME)
        End Sub
    

        Public Overridable Overloads Function isReady() As Boolean
        Return True
        End Function
    End Class

End Namespace

