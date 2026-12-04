' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2025 AllBinary 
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

    Public Class PooledThread
        Inherits Thread
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_threadObjectUtil As ThreadObjectUtil
        Public f_threadPool As ThreadPool
        Public f_INTERRUPT_EXCEPTION As String

        Private Sub jfields_PooledThread()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
            Me.f_threadObjectUtil = ThreadObjectUtil.getInstance()
            Me.f_INTERRUPT_EXCEPTION = "Exit InterruptedException"
        End Sub
    

        Public Sub New(ByVal threadPool_ As ThreadPool)
            MyBase.New(threadPool_.createName())
            Me.jfields_PooledThread()
        
        Me.f_logUtil.putF(Me.f_commonStrings.f_CONSTRUCTOR, Me, Me.f_commonStrings.f_CONSTRUCTOR)
        Me.f_threadPool = threadPool_
        End Sub
    

        Public Overloads Overrides Sub run()
        Me.f_threadPool.threadStarted()
        Do While True
            Dim task2 As Runnable = Me.f_threadObjectUtil.f_NULL_PRIORITY_RUNNABLE
            Try
                task2 = Me.f_threadPool.getTask()
                Me.f_threadPool.f_runningTask = True
                Me.f_threadPool.startTask(task2)
            Catch jex1 As System.Exception
                Dim jt1 As Object = JR.throwable(jex1)
                If TypeOf jt1 Is JInterruptedException Then
                    Dim ex As JInterruptedException = jt1
                Dim logUtil_ As LogUtil = LogUtil.getInstance()
                logUtil_.putF(Me.f_INTERRUPT_EXCEPTION, Me, Me.f_commonStrings.f_RUN)
                GoTo jbreak1
                Else
                    Throw
                End If
            End Try
            If JR.same(task2, Me.f_threadObjectUtil.f_NULL_PRIORITY_RUNNABLE) Then
                GoTo jbreak1
            End If
            Try
                task2.run()
                Me.f_threadPool.completedTask(task2)
                Me.f_threadPool.f_runningTask = False
            Catch jex2 As System.Exception
                Dim jt2 As Object = JR.throwable(jex2)
                If TypeOf jt2 Is JException Then
                    Dim e As JException = jt2
                Dim logUtil_ As LogUtil = LogUtil.getInstance()
                logUtil_.put(JR.toString(New StringMaker().append(Me.f_commonStrings.f_EXCEPTION_LABEL).append(StringUtil.getInstance().toString(task2))), Me, Me.f_commonStrings.f_RUN, e)
                Else
                    Throw
                End If
            End Try
        jcontinue1:
        Loop
        jbreak1:
        Me.f_threadPool.threadStopped()
        End Sub
    End Class

End Namespace

