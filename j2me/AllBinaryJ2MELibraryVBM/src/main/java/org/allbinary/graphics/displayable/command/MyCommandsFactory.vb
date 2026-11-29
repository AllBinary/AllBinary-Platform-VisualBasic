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

    Public Class MyCommandsFactory
        Public f_NO_COMMAND As Command
        Public f_GAUGE_CHANGE As Command
        Public f_SET_DISPLAYABLE As Command
        Public f_PAUSE_COMMAND As Command
        Public f_RESUME_COMMAND As Command
        Public Shared f_instance As MyCommandsFactory

        Shared Sub New()
            MyCommandsFactory.f_instance = New MyCommandsFactory()
        End Sub

        Private Sub jfields_MyCommandsFactory()
            Me.f_NO_COMMAND = New Command(StringUtil.getInstance().f_EMPTY_STRING, StringUtil.getInstance().f_EMPTY_STRING, -1, -1)
            Me.f_GAUGE_CHANGE = New Command("GAUGE_CHANGE", StringUtil.getInstance().f_EMPTY_STRING, Command.f_ITEM, 1)
            Me.f_SET_DISPLAYABLE = New Command("Display", StringUtil.getInstance().f_EMPTY_STRING, Command.f_SCREEN, 2)
            Me.f_PAUSE_COMMAND = New Command("Pause", StringUtil.getInstance().f_EMPTY_STRING, Command.f_SCREEN, 0)
            Me.f_RESUME_COMMAND = New Command("Resume", StringUtil.getInstance().f_EMPTY_STRING, Command.f_SCREEN, 0)
        End Sub
    

        Public Shared Overloads Function getInstance() As MyCommandsFactory
        Return MyCommandsFactory.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_MyCommandsFactory()
        End Sub
    End Class

End Namespace

