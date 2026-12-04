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

    Public Class RunnableCanvas
        Inherits MyCanvas
        Implements RunnableInterface
        Public f_nullUtil As NullUtil
        Public f_stdUtil As StdUtil
        Public f_systemWrapper As ABSystemWrapper
        Public f_tsUtil As TsUtil
        Public f_thread_u0 As Thread
        Public f_currentThread As Thread
        Public f_running As Boolean
        Public f_loopTimeHelper As TimeDelayHelper
        Public f_runnableCanvasRefreshHelper As Processor
        Public f_commonLabels As CommonLabels
        Public f_threadObjectUtil As ThreadObjectUtil
        Public f_SET_RUNNING As String
        Public f_IS_RUNNING As String
        Public f_THREAD_u6 As String
        Public f_NOT_EQUAL As String
        Public f_PAUSE_SLEEP As String
        Public f_START_PAUSE As String
        Public f_END_PAUSE As String
        Public f_PROCESS_LOOP_SLEEP As String
        Public f_pauseWait As Long
        Public f_notified As Boolean

        Private Sub jfields_RunnableCanvas()
            Me.f_nullUtil = NullUtil.getInstance()
            Me.f_stdUtil = StdUtil.getInstance()
            Me.f_systemWrapper = ABSystemWrapper.getInstance()
            Me.f_tsUtil = TsUtil.getInstance()
            Me.f_thread_u0 = NullThread.f_NULL_THREAD
            Me.f_currentThread = NullThread.f_NULL_THREAD
            Me.f_loopTimeHelper = New TimeDelayHelper(NullWaitGameRunnable.getInstance().f_WAIT)
            Me.f_runnableCanvasRefreshHelper = Processor.getInstance()
            Me.f_commonLabels = CommonLabels.getInstance()
            Me.f_threadObjectUtil = ThreadObjectUtil.getInstance()
            Me.f_SET_RUNNING = "setRunning"
            Me.f_IS_RUNNING = "isRunning"
            Me.f_THREAD_u6 = "Thread: "
            Me.f_NOT_EQUAL = " != "
            Me.f_PAUSE_SLEEP = "pause sleep"
            Me.f_START_PAUSE = "start pause - game thread sleep at: "
            Me.f_END_PAUSE = "end pause - game thread sleep at: "
            Me.f_PROCESS_LOOP_SLEEP = "processLoopSleep"
            Me.f_pauseWait = 0
            Me.f_notified = False
        End Sub
    

        Public Sub New(ByVal commandListener_ As CommandListener, ByVal childNameList As BasicArrayList, ByVal hasParam As Boolean)
            MyBase.New(CommonStrings.getInstance().f_UNKNOWN, childNameList)
            Me.jfields_RunnableCanvas()
        
        Me.f_logUtil.putF(JR.toString(New StringMaker().append("RunnableCanvas delay: ").appendint(Me.f_loopTimeHelper.f_delay)), Me, Me.f_commonStrings.f_CONSTRUCTOR)
        Me.f_runnableCanvasRefreshHelper = New RunnableCanvasRefreshHelper(Me)
        If commandListener_ IsNot Nothing Then
            Me.initCommands(commandListener_)
        ElseIf hasParam Then
            Me.f_logUtil.putF("commandListener was null", Me, "initCommands")
        End If
        End Sub
    

        Public Overridable Overloads Sub initCommands(ByVal cmdListener As CommandListener)
        Me.f_logUtil.putF(Me.f_commonStrings.f_NOT_IMPLEMENTED, Me, "initCommands")
        End Sub
    

        Public Overridable Overloads Function isMainCanvas() As Boolean
        If Me.getCustomCommandListener() IsNot Nothing Then
            Return True
        Else
            Return False
        End If
        End Function
    

        Public Overridable Overloads Sub setThread(ByVal thread_ As Thread)
        Me.f_thread_u0 = thread_
        End Sub
    

        Public Overridable Overloads Sub setRunning(ByVal running As Boolean)
        Me.f_running = running
        If Not (Me.f_running) Then
            Me.f_thread_u0 = NullThread.f_NULL_THREAD
            If True Then
                Me.f_threadObjectUtil.notifyObject(Me)
            End If
        End If
        Me.f_logUtil.putF(JR.toString(New StringMaker().append(Me.f_IS_RUNNING).appendboolean(Me.f_running)), Me, Me.f_SET_RUNNING)
        End Sub
    

        Public Overridable Overloads Function isRunning() As Boolean
        If JR.same(Me.f_thread_u0, Me.f_currentThread) Then
            Return Me.f_running
        Else
            Dim stringBuffer As StringMaker = New StringMaker()
            stringBuffer.append(Me.f_THREAD_u6)
            If Me.f_thread_u0 IsNot Nothing Then
                stringBuffer.append(JR.toString(Me.f_thread_u0))
            End If
            stringBuffer.append(Me.f_NOT_EQUAL)
            If Me.f_currentThread IsNot Nothing Then
                stringBuffer.append(StringUtil.getInstance().toString(Me.f_currentThread))
            End If
            Me.f_logUtil.putF(JR.toString(stringBuffer), Me, Me.f_IS_RUNNING)
            Return False
        End If
        End Function
    

        Public Overridable Overloads Function getLoopTimeHelperP() As TimeDelayHelper
        Return Me.f_loopTimeHelper
        End Function
    

        Public Overridable Overloads Sub setWait(ByVal wait As Integer)
        Me.f_loopTimeHelper.f_delay = wait
        Me.f_pauseWait = (CLng(wait)) * 3
        Me.f_logUtil.putF(JR.toString(New StringMaker().append("setWait - delay: ").appendint(Me.f_loopTimeHelper.f_delay)), Me, Me.f_commonStrings.f_CONSTRUCTOR)
        End Sub
    

        Public Overridable Overloads Function getWait() As Integer
        Return Me.f_loopTimeHelper.f_delay
        End Function
    

        Public Overridable Overloads Sub setCurrentThread()
        Me.f_currentThread = Thread.currentThread()
        End Sub
    

        Public Overridable Overloads Sub setCurrentThreadFake()
        Me.f_currentThread = Me.f_thread_u0
        End Sub
    

        Public Overloads Overrides Sub showNotify()
        Try
            Me.stopWaiting()
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "showNotify", e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overloads Sub stopWaiting()
        Me.f_notified = True
        If True Then
            Me.f_threadObjectUtil.notifyObject(Me)
        End If
        Me.repaint()
        End Sub
    

        Public Overridable Overloads Sub waitOnNotify(ByVal wait As Long)
        If Not (Me.f_notified) Then
            If wait > 0 Then
                Me.f_threadObjectUtil.waitObjectFor(Me, wait)
            Else
                Me.f_threadObjectUtil.waitObject(Me)
            End If
        End If
        End Sub
    

        Public Overridable Overloads Sub processSleep()
        Thread.sleep(Me.f_pauseWait)
        End Sub
    

        Public Overridable Overloads Function isPausable() As Boolean
        Return False
        End Function
    

        Public Overridable Overloads Sub processGameSleep(ByVal sleep As Long)
        Thread.sleep(sleep)
        End Sub
    

        Public Overridable Overloads Sub processLoopSleep()
        Me.f_runnableCanvasRefreshHelper.process()
        If Me.isPaused() Then
            Dim stringMaker_ As StringMaker = New StringMaker()
            If Me.isRunning() AndAlso (Not (Me.isSingleThread())) Then
                stringMaker_.delete(0, stringMaker_.length())
                Dim currentTimeMillis As Long = Me.f_systemWrapper.currentTimeMillis()
                Me.f_logUtil.putF(JR.toString(stringMaker_.append(Me.f_START_PAUSE).appendlong(currentTimeMillis).append(Me.f_PAUSE_SLEEP).appendlong(Me.f_pauseWait)), Me, Me.f_PROCESS_LOOP_SLEEP)
                Do While (Me.isPaused() AndAlso Me.isRunning()) AndAlso (Not (Me.isSingleThread()))
                    Me.processSleep()
                    If Not (Me.isPausable()) Then
                        stringMaker_.delete(0, stringMaker_.length())
                        Me.f_logUtil.putF(JR.toString(stringMaker_.append(Me.f_END_PAUSE).appendlong(currentTimeMillis)), Me, Me.f_PROCESS_LOOP_SLEEP)
                        Return
                    End If
                jcontinue1:
                Loop
                jbreak1:
            End If
        End If
        Dim elapsedTime As Long = Me.f_loopTimeHelper.getElapsedTNT()
        Dim wait As Long = CLng(Me.f_loopTimeHelper.f_delay)
        If elapsedTime > wait Then
            elapsedTime = wait
        Else
            Me.processGameSleep(wait - elapsedTime)
        End If
        End Sub
    

        Public Overridable Overloads Function isSingleThread() As Boolean
        Return False
        End Function
    

        Public Overridable Overloads Sub run()
        Me.setCurrentThread()
        End Sub
    

        Public Overridable Overloads Sub end2()
        End Sub
    

        Public Overridable Overloads Function [getType]() As Integer
        Return -1
        End Function

        Private Function jimpl_RunnableInterface_isRunning_1() As Boolean Implements RunnableInterface.isRunning
            Return Me.isRunning()
        End Function

        Private Sub jimpl_RunnableInterface_setRunning_2(ByVal jp0 As Boolean) Implements RunnableInterface.setRunning
            Me.setRunning(jp0)
        End Sub

        Private Sub jimpl_RunnableInterface_setThread_3(ByVal jp0 As Thread) Implements RunnableInterface.setThread
            Me.setThread(jp0)
        End Sub

        Private Sub jimpl_Runnable_run_1() Implements Runnable.run
            Me.run()
        End Sub
    End Class

End Namespace

