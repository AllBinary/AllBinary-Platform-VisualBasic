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

    Public Class LicenseRegistrationTextBox
        Inherits CustomTextBox
        Public f_logUtil As LogUtil
        Public f_pleaseWaitPaintable As Paintable
        Public f_paintable As Paintable
        Public Shared f_DISPLAY_COMMAND As Command
        Public Shared f_SUBMIT_COMMAND As Command

        Shared Sub New()
            LicenseRegistrationTextBox.f_DISPLAY_COMMAND = New Command("Register", StringUtil.getInstance().f_EMPTY_STRING, Command.f_SCREEN, 3)
            LicenseRegistrationTextBox.f_SUBMIT_COMMAND = New Command("Submit", StringUtil.getInstance().f_EMPTY_STRING, Command.f_SCREEN, 3)
        End Sub

        Private Sub jfields_LicenseRegistrationTextBox()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_pleaseWaitPaintable = New SimpleTextPaintable(Me.f_commonStrings.f_PLEASE_WAIT, BasicColorFactory.getInstance().f_WHITE)
            Me.f_paintable = NullPaintable.getInstance()
        End Sub
    

        Public Sub New(ByVal cmdListener As CommandListener, ByVal backgrounBasicColor As BasicColor, ByVal foregroundBasicColor As BasicColor)
            MyBase.New(cmdListener, "Enter Registration Code:", StringUtil.getInstance().f_EMPTY_STRING, 60, TextField.f_ANY, Font.getDefaultFont(), backgrounBasicColor, foregroundBasicColor)
            Me.jfields_LicenseRegistrationTextBox()
        
        End Sub
    

        Public Overloads Overrides Sub initCommands(ByVal cmdListener As CommandListener)
        Me.removeAllCommands()
        Me.addCommand(GameCommandsFactory.getInstance().f_CLOSE_AND_SHOW_GAME_CANVAS)
        Me.addCommand(GameCommandsFactory.getInstance().f_TOGGLE_KEYBOARD)
        Me.addCommand(LicenseRegistrationTextBox.f_SUBMIT_COMMAND)
        Me.setCommandListener(cmdListener)
        End Sub
    

        Public Overloads Overrides Sub open()
        Try
            Dim virtualKeyboardEventHandler_ As VirtualKeyboardEventHandler = VirtualKeyboardEventHandler.getInstance()
            virtualKeyboardEventHandler_.fireEvent(virtualKeyboardEventHandler_.f_SHOW_EVENT)
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "open", e)
            Else
                Throw
            End If
        End Try
        MyBase.open()
        Me.f_paintable = NullPaintable.getInstance()
        Me.repaint()
        End Sub
    

        Public Overloads Overrides Sub close()
        Try
            Dim virtualKeyboardEventHandler_ As VirtualKeyboardEventHandler = VirtualKeyboardEventHandler.getInstance()
            virtualKeyboardEventHandler_.fireEvent(virtualKeyboardEventHandler_.f_HIDE_EVENT)
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "open", e)
            Else
                Throw
            End If
        End Try
        Me.f_paintable = Me.f_pleaseWaitPaintable
        Me.repaint()
        MyBase.close()
        End Sub
    

        Public Overloads Overrides Sub paint(ByVal graphics_ As Graphics)
        MyBase.paint(graphics_)
        Me.f_paintable.paint(graphics_)
        End Sub
    

        Public Overloads Overrides Sub submit()
        Dim commandListener_ As CommandListener = Me.getCustomCommandListener()
        commandListener_.commandAction(LicenseRegistrationTextBox.f_SUBMIT_COMMAND, Me)
        End Sub
    End Class

End Namespace

