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

    Public Class SaveGameForm
        Inherits CommandForm
        Public f_meUtil As MIDPUtil
        Public Shared f_FORM As CommandForm

        Shared Sub New()
            SaveGameForm.f_FORM = CommandForm.getNullCommandForm()
        End Sub

        Private Sub jfields_SaveGameForm()
            Me.f_meUtil = MIDPUtil.getInstance()
        End Sub
    

        Public Shared Overloads Function createForm(ByVal commandListener As CommandListener, ByVal title As String, ByVal backgrounBasicColor As BasicColor, ByVal foregroundBasicColor As BasicColor) As CommandForm
        SaveGameForm.f_FORM = New SaveGameForm(commandListener, title, backgrounBasicColor, foregroundBasicColor)
        Return SaveGameForm.f_FORM
        End Function
    

        Public Shared Overloads Function getInstance() As CommandForm
        Return SaveGameForm.f_FORM
        End Function
    

        Public Sub New(ByVal commandListener As CommandListener, ByVal title As String, ByVal backgrounBasicColor As BasicColor, ByVal foregroundBasicColor As BasicColor)
            MyBase.New(commandListener, title, backgrounBasicColor, foregroundBasicColor)
            Me.jfields_SaveGameForm()
        
        Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, Me.f_commonStrings.f_CONSTRUCTOR)
        Dim timeString As String = JLong.toString(ABSystemWrapper.getInstance().currentTimeMillis())
        Me.f_meUtil.appendItem(Me, New TextField("Name: ", timeString, 30, TextField.f_ANY))
        Me.initCommands(commandListener)
        End Sub
    

        Public Overloads Overrides Sub initCommands(ByVal cmdListener As CommandListener)
        Dim gameCommandsFactory As GameCommandsFactory = GameCommandsFactory.getInstance()
        Me.removeAllCommands()
        Me.addCommand(gameCommandsFactory.f_SAVE)
        Me.addCommand(gameCommandsFactory.f_CLOSE_AND_SHOW_GAME_CANVAS)
        Me.setCommandListener(cmdListener)
        End Sub
    End Class

End Namespace

