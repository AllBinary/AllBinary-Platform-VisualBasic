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

    Public Class ThreadPool
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_NULL_RUNNABLE As NullRunnable
        Public f_threadPoolStrings As ThreadPoolStrings
        Public f_threadObjectUtil As ThreadObjectUtil
        Public f_isAlive As Boolean
        Public f_taskQueue As BasicArrayList
        Public f_numThreads As Integer
        Public f_runningTask As Boolean
        Public f_currentPriorityRunnable As PriorityRunnable
        Public Const f_NORMAL_PRIORITY As Integer = 5

        Private Sub jfields_ThreadPool()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
            Me.f_NULL_RUNNABLE = NullRunnable.getInstance()
            Me.f_threadPoolStrings = ThreadPoolStrings.getInstance()
            Me.f_threadObjectUtil = ThreadObjectUtil.getInstance()
            Me.f_taskQueue = New BasicArrayListD()
            Me.f_currentPriorityRunnable = Me.f_threadObjectUtil.f_NULL_PRIORITY_RUNNABLE
        End Sub
    

        Public Sub New(ByVal poolName As String, ByVal numThreads As Integer, ByVal priority As Integer)
            Me.jfields_ThreadPool()
        End Sub
    

        Public Overridable Overloads Sub runAPriorityTask()
        If Not (Me.f_currentPriorityRunnable.isDone()) Then
            Me.f_currentPriorityRunnable.run()
        Else
            Dim runnable_ As Runnable = Me.getTask()
            If JR.same(runnable_, Me.f_NULL_RUNNABLE) Then
                Return
            End If
            Me.f_currentPriorityRunnable = CType(runnable_, PriorityRunnable)
            If Not ((JR.same(Me.f_currentPriorityRunnable, Me.f_threadObjectUtil.f_NULL_PRIORITY_RUNNABLE))) Then
                Me.f_currentPriorityRunnable.reset()
                Me.f_currentPriorityRunnable.run()
            End If
        End If
        End Sub
    

        Public Overridable Overloads Sub runATask()
        Dim runnable_ As Runnable = Me.getTask()
        If runnable_ IsNot Nothing Then
            runnable_.run()
        End If
        End Sub
    

        Public Overridable Overloads Sub init()
        If Not (Me.f_isAlive) Then
            Me.f_isAlive = True
            Me.f_taskQueue = New BasicArrayListD()
        End If
        End Sub
    

        Public Overridable Overloads Sub runTaskWithPriority(ByVal task As PriorityRunnable)
        If Not (Me.f_isAlive) Then
            Me.init()
        End If
        If task IsNot Nothing Then
            Dim size As Integer = Me.f_taskQueue.size()
            Dim runnable_ As PriorityRunnable = Nothing
            Dim lowerPriorityRunnable As PriorityRunnable = Me.f_threadObjectUtil.f_NULL_PRIORITY_RUNNABLE
            If True Then
            Dim index_f As Integer = 0
            Do While index_f < size
                runnable_ = CType(Me.f_taskQueue.[get](index_f), PriorityRunnable)
                If runnable_.getPriority() > task.getPriority() Then
                    lowerPriorityRunnable = runnable_
                    GoTo jbreak1
                End If
            jcontinue1:
                index_f += 1
            Loop
            End If
            jbreak1:
            If JR.same(lowerPriorityRunnable, Me.f_threadObjectUtil.f_NULL_PRIORITY_RUNNABLE) Then
                Me.f_taskQueue.add(task)
            Else
                Dim index As Integer = Me.f_taskQueue.indexOf(lowerPriorityRunnable)
                Me.f_taskQueue.addAt(index, task)
            End If
        End If
        End Sub
    

        Public Overridable Overloads Sub runTask(ByVal task As Runnable)
        If Not (Me.f_isAlive) Then
            Me.init()
        End If
        If task IsNot Nothing Then
            Me.f_taskQueue.add(task)
        End If
        End Sub
    

        Public Overridable Overloads Function getTask() As Runnable
        If Me.f_taskQueue.isEmpty() Then
            Return Me.f_NULL_RUNNABLE
        End If
        Return CType(Me.f_taskQueue.removeAt(0), Runnable)
        End Function
    

        Public Overridable Overloads Sub clear()
        Me.f_taskQueue.clear()
        End Sub
    

        Public Overridable Overloads Sub close()
        If Me.f_isAlive Then
            Me.f_isAlive = False
            Me.f_taskQueue.clear()
            Me.f_currentPriorityRunnable = Me.f_threadObjectUtil.f_NULL_PRIORITY_RUNNABLE
        End If
        End Sub
    

        Public Overridable Overloads Sub join()
        Me.f_isAlive = False
        Me.f_taskQueue.clear()
        Me.f_currentPriorityRunnable = Me.f_threadObjectUtil.f_NULL_PRIORITY_RUNNABLE
        End Sub
    

        Public Overridable Overloads Function isBusy() As Boolean
        If Not (Me.f_isAlive) Then
            Return False
        End If
        If Me.f_taskQueue.size() > 0 Then
            Return True
        End If
        If Me.f_runningTask Then
            Return True
        End If
        Return False
        End Function
    

        Public Overridable Overloads Sub threadStarted()
        End Sub
    

        Public Overridable Overloads Sub threadStopped()
        If Me.f_numThreads = 1 Then
            Me.f_isAlive = False
            Me.f_taskQueue.clear()
            Me.f_currentPriorityRunnable = Me.f_threadObjectUtil.f_NULL_PRIORITY_RUNNABLE
        End If
        End Sub
    

        Public Overridable Overloads Sub startTask(ByVal task As Runnable)
        End Sub
    

        Public Overridable Overloads Sub completedTask(ByVal task As Runnable)
        End Sub
    End Class

End Namespace

