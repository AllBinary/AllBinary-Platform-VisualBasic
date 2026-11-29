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

    Public Class CheatGameInputProcessor
        Inherits PlayerGameInput
        Public f_PROCESS_GAME As String
        Public f_gameCanvas As AllBinaryGameCanvas
        Public f_gameKeyFactory As GameKeyFactory
        Public Shared f_inputProcessor As SpecialGameInputInterface

        Shared Sub New()
            CheatGameInputProcessor.f_inputProcessor = SpecialGameInputFactory.f_NO_SPECIAL_GAME_INPUT
        End Sub

        Private Sub jfields_CheatGameInputProcessor()
            Me.f_PROCESS_GAME = "processGame"
            Me.f_gameKeyFactory = GameKeyFactory.getInstance()
        End Sub
    

        Public Sub New(ByVal gameCanvas As AllBinaryGameCanvas)
            MyBase.New(New BasicArrayListD(), New BasicArrayListD(), -1)
            Me.jfields_CheatGameInputProcessor()
        
        Me.f_gameCanvas = gameCanvas
        End Sub
    

        Public Overloads Overrides Sub update()
        Try
            Dim gameLayerManager As AllBinaryGameLayerManager = Me.f_gameCanvas.getLayerManager()
            Dim list As BasicArrayList = Me.getGameKeyEventList()
            Dim size As Integer = list.size()
            If True Then
            Dim index As Integer = 0
            Do While index < size
                Dim anyType As Object = list.f_objectArray(index)
                Dim key As Integer = GameKeyEventUtil.getKey(anyType)
                If key = Me.f_gameKeyFactory.f_LEVEL_DOWN.getId() Then
                    CheatGameInputProcessor.f_inputProcessor.strafeLeft()
                    GoTo jbreak1
                ElseIf key = Me.f_gameKeyFactory.f_LEVEL_UP.getId() Then
                    CheatGameInputProcessor.f_inputProcessor.strafeRight()
                    GoTo jbreak1
                End If
                If key = Me.f_gameKeyFactory.f_LEFT.getId() Then
                    CheatGameInputProcessor.f_inputProcessor.left()
                    GoTo jbreak1
                ElseIf key = Me.f_gameKeyFactory.f_RIGHT.getId() Then
                    CheatGameInputProcessor.f_inputProcessor.right()
                    GoTo jbreak1
                ElseIf key = Me.f_gameKeyFactory.f_UP.getId() Then
                    CheatGameInputProcessor.f_inputProcessor.up()
                    GoTo jbreak1
                ElseIf key = Me.f_gameKeyFactory.f_DOWN.getId() Then
                    CheatGameInputProcessor.f_inputProcessor.down()
                    GoTo jbreak1
                ElseIf key = Me.f_gameKeyFactory.f_KEY_NUM1.getId() Then
                    CheatGameInputProcessor.f_inputProcessor.special1(gameLayerManager, GameKeyEvent.f_NONE)
                    GoTo jbreak1
                ElseIf key = Me.f_gameKeyFactory.f_KEY_NUM3.getId() Then
                    CheatGameInputProcessor.f_inputProcessor.special2(gameLayerManager, GameKeyEvent.f_NONE)
                    GoTo jbreak1
                End If
            jcontinue1:
                index += 1
            Loop
            End If
            jbreak1:
            list.clear()
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, Me.f_commonStrings.f_UPDATE, e)
            Else
                Throw
            End If
        End Try
        End Sub
    End Class

End Namespace

