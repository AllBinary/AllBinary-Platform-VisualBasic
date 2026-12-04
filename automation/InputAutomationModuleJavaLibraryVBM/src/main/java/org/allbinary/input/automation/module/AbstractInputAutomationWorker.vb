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

    Public Class AbstractInputAutomationWorker
        Implements RunnableInterface
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_index As Long
        Public f_running As Boolean
        Public f_inputAutomationActionInterface As InputAutomationActionInterface
        Public f_captureWorkerInterface As CaptureWorkerInterface
        Public f_imageComparisonWorker As ImageComparisonWorker
        Public f_motionRectanglesWorker As MotionRectanglesWorker
        Public f_captureThread As Thread

        Private Sub jfields_AbstractInputAutomationWorker()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
        End Sub
    

        Public Sub New(ByVal inputAutomationActionInterface_ As InputAutomationActionInterface)
            Me.jfields_AbstractInputAutomationWorker()
        End Sub
    

        Public Overridable Overloads Sub setThread(ByVal thread_ As Thread)
        End Sub
    

        Public Overridable Overloads Function isRunning() As Boolean
        Return Me.f_running
        End Function
    

        Public Overridable Overloads Sub setRunning(ByVal running As Boolean)
        Me.f_running = running
        End Sub
    

        Public Overridable Overloads Function isAnyDataWorkerRunning() As Boolean
        If (Me.f_captureThread IsNot Nothing) AndAlso (((Me.f_captureThread.isAlive() OrElse Me.getCaptureWorker().isRunning()) OrElse Me.getMotionRectanglesWorker().isRunning()) OrElse Me.getImageComparisonWorker().isRunning()) Then
            Return True
        End If
        Return False
        End Function
    

        Public Overridable Overloads Sub startDataWorkers()
        If Not (Me.isAnyDataWorkerRunning()) Then
            Me.f_captureThread = New Thread(Me.getCaptureWorker())
            Me.f_logUtil.putF("Starting CaptureWorkers - Need more images - Thread State: " & JR.str(JR.toString(Me.f_captureThread.getState())), Me, "startCaptureWorkers")
            Me.f_captureThread.start()
        End If
        End Sub
    

        Public Overridable Overloads Sub waitForDataWorkers()
        Do While Me.isAnyDataWorkerRunning()
            Me.f_logUtil.putF("Waiting", Me, Me.f_commonStrings.f_RUN)
            Thread.sleep(250)
        jcontinue1:
        Loop
        jbreak1:
        End Sub
    

        Public Overridable Overloads Sub stopDataWorkers()
        Me.getCaptureWorker().setRunning(False)
        End Sub
    

        Public Overridable Overloads Sub process()
        Throw JR.toThrow(New JRuntimeException())
        End Sub
    

        Public Overridable Overloads Sub run()
        Try
            Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, Me.f_commonStrings.f_RUN)
            Me.setRunning(True)
            Dim timeHelper As TimeDelayHelper = New TimeDelayHelper(1000)
            Do While Me.isRunning()
                timeHelper.setStartTimeTNT()
                Me.process()
                Me.f_index += 1L
                Me.f_logUtil.putF(JR.str(CommonLabels.getInstance().f_ELAPSED) & JR.str(timeHelper.getElapsedTNT()) & " Index: " & JR.str(Me.f_index), Me, Me.f_commonStrings.f_RUN)
            jcontinue2:
            Loop
            jbreak2:
            Me.stopDataWorkers()
            Me.waitForDataWorkers()
            Me.f_logUtil.putF(Me.f_commonStrings.f_END, Me, Me.f_commonStrings.f_RUN)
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
    

        Public Overridable Overloads Function getInputAutomationActionInterface() As InputAutomationActionInterface
        Return Me.f_inputAutomationActionInterface
        End Function
    

        Public Overridable Overloads Sub setInputAutomationActionInterface(ByVal inputAutomationActionInterface_ As InputAutomationActionInterface)
        Me.f_inputAutomationActionInterface = inputAutomationActionInterface_
        End Sub
    

        Public Overridable Overloads Function getCaptureWorker() As CaptureWorkerInterface
        Return Me.f_captureWorkerInterface
        End Function
    

        Public Overridable Overloads Sub setCaptureWorker(ByVal captureWorkerInterface_ As CaptureWorkerInterface)
        Me.f_captureWorkerInterface = captureWorkerInterface_
        End Sub
    

        Public Overridable Overloads Function getImageComparisonWorker() As ImageComparisonWorker
        Return Me.f_imageComparisonWorker
        End Function
    

        Public Overridable Overloads Sub setImageComparisonWorker(ByVal imageComparisonWorker_ As ImageComparisonWorker)
        Me.f_imageComparisonWorker = imageComparisonWorker_
        End Sub
    

        Public Overridable Overloads Function getMotionRectanglesWorker() As MotionRectanglesWorker
        Return Me.f_motionRectanglesWorker
        End Function
    

        Public Overridable Overloads Sub setMotionRectanglesWorker(ByVal motionRectanglesWorker_ As MotionRectanglesWorker)
        Me.f_motionRectanglesWorker = motionRectanglesWorker_
        End Sub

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

