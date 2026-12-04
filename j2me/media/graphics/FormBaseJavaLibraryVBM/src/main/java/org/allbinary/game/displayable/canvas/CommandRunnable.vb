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

    Public Class CommandRunnable
        Implements Runnable
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_commandFormInputProcessor As CommandFormInputProcessor
        Public f_command As Command

        Private Sub jfields_CommandRunnable()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
        End Sub
    

        Public Sub New(ByVal commandFormInputProcessor_ As CommandFormInputProcessor, ByVal command_ As Command)
            Me.jfields_CommandRunnable()
        Me.f_commandFormInputProcessor = commandFormInputProcessor_
        Me.f_command = command_
        End Sub
    

        Public Overridable Overloads Sub run()
        Try
            Me.f_logUtil.putF(Me.f_commonStrings.f_START_RUNNABLE, Me, Me.f_commonStrings.f_RUN)
            Dim canvas_ As MyCanvas = Me.f_commandFormInputProcessor.getCanvas()
            Dim commandListener_ As CommandListener = canvas_.getCustomCommandListener()
            commandListener_.commandAction(Me.f_command, canvas_)
            Me.f_logUtil.putF(Me.f_commonStrings.f_END_RUNNABLE, Me, Me.f_commonStrings.f_RUN)
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, Me.f_commonStrings.f_RUN, e)
            Else
                Throw
            End If
        End Try
        End Sub

        Private Sub jimpl_Runnable_run_1() Implements Runnable.run
            Me.run()
        End Sub
    End Class

End Namespace

