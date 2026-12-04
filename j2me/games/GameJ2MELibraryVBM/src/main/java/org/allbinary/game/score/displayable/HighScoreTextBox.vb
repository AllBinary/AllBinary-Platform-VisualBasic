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

    Public Class HighScoreTextBox
        Inherits CustomTextBox
        Public f_virtualKeyboardEventHandler As VirtualKeyboardEventHandler
        Public f_highScoreUtil As HighScoreUtil
        Public f_pleaseWait As Paintable
        Public f_paintable As Paintable
        Public f_submitted As Boolean

        Private Sub jfields_HighScoreTextBox()
            Me.f_virtualKeyboardEventHandler = VirtualKeyboardEventHandler.getInstance()
            Me.f_pleaseWait = New SimpleTextPaintable(Me.f_commonStrings.f_PLEASE_WAIT, BasicColorFactory.getInstance().f_WHITE)
            Me.f_paintable = NullPaintable.getInstance()
            Me.f_submitted = False
        End Sub
    

        Public Sub New(ByVal highScoresFactoryInterface_ As HighScoresFactoryInterface, ByVal highScoresHelper As HighScoresHelperBaseInterface, ByVal abeClientInformation As AbeClientInformationInterface, ByVal gameInfo_ As GameInfo, ByVal cmdListener As CommandListener, ByVal name As String, ByVal highScore_ As HighScore, ByVal backgrounBasicColor As BasicColor, ByVal foregroundBasicColor As BasicColor)
            MyBase.New(cmdListener, "New High Score Enter Name:", name, 12, TextField.f_ANY, Font.getDefaultFont(), backgrounBasicColor, foregroundBasicColor)
            Me.jfields_HighScoreTextBox()
        
        Me.f_highScoreUtil = New HighScoreUtil(highScoresFactoryInterface_, highScoresHelper, abeClientInformation, gameInfo_, cmdListener, name, highScore_)
        Dim operatingSystemInterface_ As GenericOperatingSystem = OperatingSystemFactory.getInstance().getOperatingSystemInstance()
        If operatingSystemInterface_.isOverScan() Then
            Dim username As String = InApplicationPurchaseFactory.getInstance().getUserName()
            Me.getTextFieldItem().setString(username)
        End If
        End Sub
    

        Public Overloads Overrides Sub initCommands(ByVal cmdListener As CommandListener)
        Me.removeAllCommands()
        PostGameCommandFactory.getInstance().addCommands(Me)
        Me.addCommand(HighScoreUtil.f_SUBMIT_TEXTBOX_COMMAND)
        Me.setCommandListener(cmdListener)
        End Sub
    

        Public Overloads Overrides Sub open()
        Me.f_virtualKeyboardEventHandler.open()
        Me.f_paintable = NullPaintable.getInstance()
        MyBase.open()
        End Sub
    

        Public Overloads Overrides Sub close()
        Me.f_virtualKeyboardEventHandler.close()
        Me.f_paintable = Me.f_pleaseWait
        Me.f_repaintBehavior.onChangeRepaint(Me)
        MyBase.close()
        Me.removeCommand(HighScoreUtil.f_SUBMIT_TEXTBOX_COMMAND)
        Me.update()
        If Me.f_submitted Then
            Me.f_highScoreUtil.saveHighScore()
        Else
        End If
        Me.f_paintable = NullPaintable.getInstance()
        Me.f_repaintBehavior.onChangeRepaint(Me)
        End Sub
    

        Public Overloads Overrides Sub update()
        Dim name As String = Me.getTextFieldItem().getString()
        Me.f_highScoreUtil.update(name)
        MyBase.update()
        End Sub
    

        Public Overloads Overrides Sub paint(ByVal graphics_ As Graphics)
        MyBase.paint(graphics_)
        Me.f_paintable.paint(graphics_)
        End Sub
    

        Public Overridable Overloads Sub saveHighScore()
        Me.f_highScoreUtil.saveHighScore()
        End Sub
    

        Public Overloads Overrides Sub submit()
        Me.f_highScoreUtil.submit(Me)
        End Sub
    End Class

End Namespace

