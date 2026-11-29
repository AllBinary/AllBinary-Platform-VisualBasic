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

    Public Class HighScoreCommands
        Public f_DISPLAY As Command
        Public f_PERSONAL As Command
        Public f_WORLD As Command
        Public Shared f_instance As HighScoreCommands

        Shared Sub New()
            HighScoreCommands.f_instance = New HighScoreCommands()
        End Sub

        Public Sub New()
            Me.jfields_HighScoreCommands()
        End Sub

        Private Sub jfields_HighScoreCommands()
            Me.f_DISPLAY = New Command("Scores", StringUtil.getInstance().f_EMPTY_STRING, Command.f_SCREEN, 1)
            Me.f_PERSONAL = New Command("Personal", StringUtil.getInstance().f_EMPTY_STRING, Command.f_SCREEN, 1)
            Me.f_WORLD = New Command("World", StringUtil.getInstance().f_EMPTY_STRING, Command.f_SCREEN, 1)
        End Sub
    

        Public Shared Overloads Function getInstance() As HighScoreCommands
        Return HighScoreCommands.f_instance
        End Function
    End Class

End Namespace

