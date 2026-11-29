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

    Public Class HighScoreCommandsFactory
        Inherits HighScoreCommandsBaseFactory
        Public Shared f_instance As HighScoreCommandsFactory

        Shared Sub New()
            HighScoreCommandsFactory.f_instance = New HighScoreCommandsFactory()
        End Sub
    

        Public Shared Overloads Function getInstance() As HighScoreCommandsFactory
        Return HighScoreCommandsFactory.f_instance
        End Function
    

        Public Sub New()
            MyBase.New(New Command() {HighScoreCommands.getInstance().f_PERSONAL, HighScoreCommands.getInstance().f_WORLD})
        
        End Sub
    End Class

End Namespace

