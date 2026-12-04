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

    Public Class HighScoreCommandsBaseFactory
        Public f_logUtil As LogUtil
        Public f_HIGH_SCORE_COMMANDS As Command()

        Private Sub jfields_HighScoreCommandsBaseFactory()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New(ByVal HIGH_SCORE_COMMANDS As Command())
            Me.jfields_HighScoreCommandsBaseFactory()
        Me.f_HIGH_SCORE_COMMANDS = HIGH_SCORE_COMMANDS
        End Sub
    

        Public Overridable Overloads Function isHighScoreCommand(ByVal command_ As Command) As Boolean
        If True Then
        Dim index As Integer = Me.f_HIGH_SCORE_COMMANDS.Length - 1
        Do While index >= 0
            If JR.same(command_, Me.f_HIGH_SCORE_COMMANDS(index)) Then
                Return True
            End If
        jcontinue1:
            index -= 1
        Loop
        End If
        jbreak1:
        Return False
        End Function
    

        Public Overridable Overloads Function getIndex(ByVal command_ As Command) As Integer
        If True Then
        Dim index As Integer = Me.f_HIGH_SCORE_COMMANDS.Length - 1
        Do While index >= 0
            If JR.same(command_, Me.f_HIGH_SCORE_COMMANDS(index)) Then
                Return index
            End If
        jcontinue2:
            index -= 1
        Loop
        End If
        jbreak2:
        Throw JR.toThrow(New JException("No Such Command"))
        End Function
    End Class

End Namespace

