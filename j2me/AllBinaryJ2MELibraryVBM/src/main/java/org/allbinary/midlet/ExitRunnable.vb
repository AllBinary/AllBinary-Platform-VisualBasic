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

    Public Class ExitRunnable
        Implements Runnable
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_midlet As AllBinaryMidlet
        Public f_processor As Processor
        Public f_isProgress As Boolean

        Private Sub jfields_ExitRunnable()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
        End Sub
    

        Public Sub New(ByVal midlet_ As AllBinaryMidlet, ByVal processor_ As Processor, ByVal isProgress As Boolean)
            Me.jfields_ExitRunnable()
        Me.f_midlet = midlet_
        Me.f_isProgress = isProgress
        Me.f_processor = processor_
        End Sub
    

        Public Overridable Overloads Sub run()
        Try
            Me.f_logUtil.putF(Me.f_commonStrings.f_START_RUNNABLE, Me, Me.f_commonStrings.f_RUN)
            Me.f_midlet.destroyAppInRunnable(False, Me.f_isProgress)
            Me.f_midlet.setDisplay(NullCanvas.f_NULL_CANVAS)
            Me.f_midlet.notifyDestroyed()
            Me.f_logUtil.putF(Me.f_commonStrings.f_END_RUNNABLE, Me, Me.f_commonStrings.f_RUN)
            Me.f_processor.process()
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, Me.f_commonStrings.f_RUN, e)
            Try
                Me.f_processor.process()
            Catch jex2 As System.Exception
                Dim jt2 As Object = JR.throwable(jex2)
                If TypeOf jt2 Is JException Then
                    Dim e2 As JException = jt2
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, Me.f_commonStrings.f_RUN, e)
                Else
                    Throw
                End If
            End Try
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

