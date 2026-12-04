' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2002 AllBinary 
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

    Public Class CommandForm
        Inherits Form
        Implements MyCommandInterface, MenuListener
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_repaintProcessor As Processor
        Public f_commandStack As ABStack
        Public Shared f_NULL_COMMAND_FORM As Object

        Shared Sub New()
            CommandForm.f_NULL_COMMAND_FORM = NullUtil.getInstance().f_NULL_OBJECT
        End Sub

        Private Sub jfields_CommandForm()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
            Me.f_repaintProcessor = ScreenRepaintProcessorFactory.getInstance().create(Me)
        End Sub
    

        Public Shared Overloads Function getNullCommandForm() As CommandForm
        If JR.same(CommandForm.f_NULL_COMMAND_FORM, NullUtil.getInstance().f_NULL_OBJECT) Then
            CommandForm.f_NULL_COMMAND_FORM = New CommandForm(NullCommandListener.f_NULL_COMMAND_LISTENER, StringUtil.getInstance().f_EMPTY_STRING, BasicColorFactory.getInstance().f_BLACK, BasicColorFactory.getInstance().f_WHITE)
        End If
        Return CType(CommandForm.f_NULL_COMMAND_FORM, CommandForm)
        End Function
    

        Public Sub New(ByVal commandListener_ As CommandListener, ByVal formTitle As String, ByVal backgrounBasicColor As BasicColor, ByVal foregroundBasicColor As BasicColor)
            MyBase.New(formTitle)
            Me.jfields_CommandForm()
        
        Me.f_commandStack = StdUtil.getInstance().createStack()
        Try
            Me.f_repaintProcessor.process()
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e_ As JException = jt1
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, Me.f_commonStrings.f_CONSTRUCTOR, e_)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Sub initCommands(ByVal cmdListener As CommandListener)
        End Sub
    

        Public Overridable Overloads Sub open()
        Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, "open")
        End Sub
    

        Public Overridable Overloads Sub close()
        Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, Me.f_commonStrings.f_CLOSE)
        End Sub
    

        Public Overridable Overloads Sub update()
        Me.f_repaintProcessor.process()
        End Sub
    

        Public Overridable Overloads Function getSourceId() As Integer
        Return 0
        End Function
    

        Public Overloads Overrides Sub addCommand(ByVal command_ As Command)
        Me.f_commandStack.push(command_)
        MyBase.addCommand(command_)
        End Sub
    

        Public Overridable Overloads Sub removeAllCommands()
        Dim size As Integer = Me.f_commandStack.size()
        If True Then
        Dim index As Integer = 0
        Do While index < size
            MyBase.removeCommand(CType(Me.f_commandStack.pop(), Command))
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        End Sub

        Private Sub jimpl_MyCommandInterface_addCommand_1(ByVal jp0 As Command) Implements MyCommandInterface.addCommand
            Me.addCommand(jp0)
        End Sub

        Private Sub jimpl_MyCommandInterface_removeAllCommands_2() Implements MyCommandInterface.removeAllCommands
            Me.removeAllCommands()
        End Sub

        Private Sub jimpl_MenuListener_open_1() Implements MenuListener.open
            Me.open()
        End Sub

        Private Sub jimpl_MenuListener_close_2() Implements MenuListener.close
            Me.close()
        End Sub

        Private Function jimpl_GameKeyEventSourceInterface_getSourceId_1() As Integer Implements GameKeyEventSourceInterface.getSourceId
            Return Me.getSourceId()
        End Function
    End Class

End Namespace

