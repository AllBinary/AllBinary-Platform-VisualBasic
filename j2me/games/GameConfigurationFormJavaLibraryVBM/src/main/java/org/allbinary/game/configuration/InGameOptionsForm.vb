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

    Public Class InGameOptionsForm
        Inherits CommandForm
        Public Shared f_DISPLAY As Command
        Public Shared f_SAVE As Command
        Public Shared f_DEFAULT As Command

        Shared Sub New()
            InGameOptionsForm.f_DISPLAY = New Command("Options In Game", StringUtil.getInstance().f_EMPTY_STRING, Command.f_SCREEN, 1)
            InGameOptionsForm.f_SAVE = New Command("Save", StringUtil.getInstance().f_EMPTY_STRING, Command.f_SCREEN, 1)
            InGameOptionsForm.f_DEFAULT = New Command("Default", StringUtil.getInstance().f_EMPTY_STRING, Command.f_SCREEN, 1)
        End Sub
    

        Public Sub New(ByVal commandListener_ As CommandListener, ByVal title As String, ByVal backgrounBasicColor As BasicColor, ByVal foregroundBasicColor As BasicColor)
            MyBase.New(commandListener_, title, backgrounBasicColor, foregroundBasicColor)
        
        Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, Me.f_commonStrings.f_CONSTRUCTOR)
        Dim gameFeatureFormUtil_ As GameFeatureFormUtil = GameFeatureFormUtil.getInstance()
        gameFeatureFormUtil_.addChoiceGroup(Me, InGameFeatureChoiceGroups.getExclusiveInstance().[get](), Choice.JStatic.f_EXCLUSIVE)
        gameFeatureFormUtil_.addChoiceGroup(Me, InGameFeatureChoiceGroups.getMultipleInstance().[get](), Choice.JStatic.f_MULTIPLE)
        Me.initCommands(commandListener_)
        End Sub
    

        Public Overloads Overrides Sub initCommands(ByVal cmdListener As CommandListener)
        Me.removeAllCommands()
        Me.addCommand(GameCommandsFactory.getInstance().f_CLOSE_AND_SHOW_GAME_CANVAS)
        Me.addCommand(InGameOptionsForm.f_DEFAULT)
        Me.setCommandListener(cmdListener)
        End Sub
    End Class

End Namespace

