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
        Public f_poolName As String
        Public f_priority As Integer
        Public f_isAlive As Boolean
        Public f_taskQueue As BasicArrayList
        Public f_threadID As Integer
        Public f_numThreads As Integer
        Public f_runningTask As Boolean
        Public Const f_ROOT_NAME As String = "-PooledThread-"
        Public Shared f_NORMAL_PRIORITY As Integer

        Shared Sub New()
            ThreadPool.f_NORMAL_PRIORITY = Thread.f_NORM_PRIORITY
        End Sub

        Private Sub jfields_ThreadPool()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
            Me.f_NULL_RUNNABLE = NullRunnable.getInstance()
            Me.f_threadPoolStrings = ThreadPoolStrings.getInstance()
            Me.f_threadObjectUtil = ThreadObjectUtil.getInstance()
            Me.f_isAlive = False
            Me.f_taskQueue = BasicArrayListUtil.getInstance().getImmutableInstance()
        End Sub
    

        Public Sub New(ByVal poolName As String, ByVal numThreads As Integer, ByVal priority As Integer)
            Me.jfields_ThreadPool()
        Me.f_poolName = poolName
        Me.f_priority = priority
        Me.f_numThreads = numThreads
        End Sub
    

        Public Overridable Overloads Sub init()
        If Not (Me.f_isAlive) Then
            Me.f_isAlive = True
            Me.f_taskQueue = New BasicArrayListD()
            Dim pooledThread_ As PooledThread = Nothing
            If True Then
            Dim i As Integer = 0
            Do While i < Me.f_numThreads
                pooledThread_ = New PooledThread(Me)
                pooledThread_.setPriority(Me.f_priority)
                pooledThread_.start()
            jcontinue1:
                i += 1
            Loop
            End If
            jbreak1:
        End If
        End Sub
    

        Public Overridable Overloads Sub runAPriorityTask()
        Throw JR.toThrow(New JRuntimeException())
        End Sub
    

        Public Overridable Overloads Sub runTaskWithPriority(ByVal task As PriorityRunnable)
        If True Then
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
                        GoTo jbreak2
                    End If
                jcontinue2:
                    index_f += 1
                Loop
                End If
                jbreak2:
                If JR.same(lowerPriorityRunnable, Me.f_threadObjectUtil.f_NULL_PRIORITY_RUNNABLE) Then
                    Me.f_taskQueue.add(task)
                Else
                    Dim index As Integer = Me.f_taskQueue.indexOf(lowerPriorityRunnable)
                    Me.f_taskQueue.addAt(index, task)
                End If
                JR.notify(Me)
            End If
        End If
        End Sub
    

        Public Overridable Overloads Sub runTask(ByVal task As Runnable)
        If True Then
            If Not (Me.f_isAlive) Then
                Me.init()
            End If
            If task IsNot Nothing Then
                Me.f_taskQueue.add(task)
                JR.notify(Me)
            End If
        End If
        End Sub
    

        Public Overridable Overloads Function getTask() As Runnable
        If True Then
            Do While Me.f_taskQueue.size() = 0
                If Not (Me.f_isAlive) Then
                    Return Me.f_NULL_RUNNABLE
                End If
                JR.wait(Me)
            jcontinue3:
            Loop
            jbreak3:
            Dim runnable_ As Runnable = CType(Me.f_taskQueue.removeAt(0), Runnable)
            Return runnable_
        End If
        End Function
    

        Public Overridable Overloads Sub clear()
        If True Then
            If Me.f_isAlive Then
                Me.f_taskQueue.clear()
            End If
        End If
        End Sub
    

        Public Overridable Overloads Sub close()
        If True Then
            If Me.f_isAlive Then
                Me.f_isAlive = False
                Me.f_taskQueue.clear()
            End If
        End If
        End Sub
    

        Public Overridable Overloads Sub join()
        If True Then
            Me.f_isAlive = False
            Me.f_taskQueue.clear()
            JR.notifyAll(Me)
        End If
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
        End If
        End Sub
    

        Public Overridable Overloads Sub startTask(ByVal task As Runnable)
        End Sub
    

        Public Overridable Overloads Sub completedTask(ByVal task As Runnable)
        End Sub
    

        Public Overridable Overloads Function createName() As String
        Return JR.toString(New StringMaker().append(Me.f_poolName).append(ThreadPool.f_ROOT_NAME).appendint(JR.postInc(Me.f_threadID)))
        End Function
    End Class

End Namespace

