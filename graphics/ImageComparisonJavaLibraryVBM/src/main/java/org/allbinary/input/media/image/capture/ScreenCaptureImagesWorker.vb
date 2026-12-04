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

    Public Class ScreenCaptureImagesWorker
        Inherits BasicEventHandler
        Implements CaptureWorkerInterface
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_running As Boolean
        Public f_screenScavangerRobot As ScreenScavangerRobot
        Public Shared f_index As Long

        Private Sub jfields_ScreenCaptureImagesWorker()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
        End Sub
    

        Public Sub New()
            Me.jfields_ScreenCaptureImagesWorker()
        Me.f_screenScavangerRobot = New ScreenScavangerRobot()
        ScreenCaptureImagesWorker.f_index = ProcessingFrameIndexFactory.[next]()
        End Sub
    

        Public Overridable Overloads Function isRunning() As Boolean
        Return Me.f_running
        End Function
    

        Public Overridable Overloads Sub setRunning(ByVal running As Boolean)
        Me.f_running = running
        End Sub
    

        Public Overridable Overloads Sub setThread(ByVal thread_ As Thread)
        End Sub
    

        Public Overridable Overloads Sub run()
        Try
            Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, Me.f_commonStrings.f_RUN)
            Me.setRunning(True)
            Dim timeHelper As TimeDelayHelper = New TimeDelayHelper(1000)
            Do While Me.isRunning()
                timeHelper.setStartTimeTNT()
                Dim bufferedImage As BufferedImage = Me.f_screenScavangerRobot.getScreenAsBufferedImages()(0)
                Dim frame As Object = JR.boxLong(ScreenCaptureImagesWorker.f_index)
                ScreenCaptureImagesWorker.f_index += 1L
                CapturedBufferedImagesCacheSingleton.getInstance().add(New BufferedImageFrameCacheable(bufferedImage, frame))
                Dim capturedImageEvent As CapturedImageWorkerResultsEvent = New CapturedImageWorkerResultsEvent(Me, frame, bufferedImage)
                Me.fireEvent(capturedImageEvent)
                Me.f_logUtil.putF(JR.str(CommonLabels.getInstance().f_ELAPSED) & JR.str(timeHelper.getElapsedTNT()), Me, Me.f_commonStrings.f_RUN)
                Me.setRunning(False)
            jcontinue1:
            Loop
            jbreak1:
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

        Private Function jimpl_RunnableInterface_isRunning_1() As Boolean Implements RunnableInterface.isRunning
            Return Me.isRunning()
        End Function

        Private Sub jimpl_RunnableInterface_setRunning_2(ByVal jp0 As Boolean) Implements RunnableInterface.setRunning
            Me.setRunning(jp0)
        End Sub

        Private Sub jimpl_RunnableInterface_setThread_3(ByVal jp0 As Thread) Implements RunnableInterface.setThread
            Me.setThread(jp0)
        End Sub

        Private Sub jimpl_BasicEventHandlerInterface_addListenerInterface_1(ByVal jp0 As EventListenerInterface) Implements BasicEventHandlerInterface.addListenerInterface
            Me.addListenerInterface(jp0)
        End Sub

        Private Sub jimpl_BasicEventHandlerInterface_addListeners_2(ByVal jp0 As BasicArrayList) Implements BasicEventHandlerInterface.addListeners
            Me.addListeners(jp0)
        End Sub

        Private Sub jimpl_BasicEventHandlerInterface_fireEvent_3(ByVal jp0 As AllBinaryEventObject) Implements BasicEventHandlerInterface.fireEvent
            Me.fireEvent(jp0)
        End Sub

        Private Sub jimpl_BasicEventHandlerInterface_removeAllListeners_4() Implements BasicEventHandlerInterface.removeAllListeners
            Me.removeAllListeners()
        End Sub

        Private Sub jimpl_BasicEventHandlerInterface_removeListener_5(ByVal jp0 As EventListenerInterface) Implements BasicEventHandlerInterface.removeListener
            Me.removeListener(jp0)
        End Sub

        Private Sub jimpl_Runnable_run_1() Implements Runnable.run
            Me.run()
        End Sub
    End Class

End Namespace

