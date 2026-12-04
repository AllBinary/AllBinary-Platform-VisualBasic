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

    Public Class ImageComparisonWorker
        Inherits BasicEventHandler
        Implements CapturedImageWorkerResultsListener
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_bufferedImageVector As BasicArrayList
        Public f_imageComparatorConstraintsInterface As ImageComparatorConstraintsInterface
        Public f_imageComparator As ImageComparator
        Public f_running As Boolean
        Public f_index2 As Integer

        Private Sub jfields_ImageComparisonWorker()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
            Me.f_bufferedImageVector = New BasicArrayListD()
        End Sub
    

        Public Sub New(ByVal imageComparatorConstraintsInterface_ As ImageComparatorConstraintsInterface)
            Me.jfields_ImageComparisonWorker()
        Me.f_imageComparatorConstraintsInterface = imageComparatorConstraintsInterface_
        Me.f_imageComparator = New ImageComparator(imageComparatorConstraintsInterface_)
        End Sub
    

        Public Overridable Overloads Function isRunning() As Boolean
        Return Me.f_running
        End Function
    

        Public Overridable Overloads Sub setRunning(ByVal running As Boolean)
        Me.f_running = running
        End Sub
    

        Public Overridable Overloads Sub onCaptureEvent(ByVal capturedImageWorkerResultsEvent_ As CapturedImageWorkerResultsEvent)
        Me.f_bufferedImageVector.add(capturedImageWorkerResultsEvent_)
        If Me.f_bufferedImageVector.size() > 1 Then
            Me.run()
        End If
        End Sub
    

        Public Overridable Overloads Sub onEvent(ByVal allBinaryEventObject_ As AllBinaryEventObject)
        Me.onCaptureEvent(CType(allBinaryEventObject_, CapturedImageWorkerResultsEvent))
        End Sub
    

        Public Overridable Overloads Sub run()
        Try
            Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, Me.f_commonStrings.f_RUN)
            Me.setRunning(True)
            Dim timeHelper As TimeDelayHelper = New TimeDelayHelper(1000)
            timeHelper.setStartTimeTNT()
            If Me.f_imageComparatorConstraintsInterface.isFrameAllowed(Me.f_index2) Then
                Dim capturedImageWorkerResultsEvent_ As CapturedImageWorkerResultsEvent() = New CapturedImageWorkerResultsEvent((2) - 1) {}
                capturedImageWorkerResultsEvent_(0) = CType(Me.f_bufferedImageVector.[get](0), CapturedImageWorkerResultsEvent)
                capturedImageWorkerResultsEvent_(1) = CType(Me.f_bufferedImageVector.[get](1), CapturedImageWorkerResultsEvent)
                If Me.f_imageComparatorConstraintsInterface.isImageValid(capturedImageWorkerResultsEvent_(0).getBufferedImage()) AndAlso Me.f_imageComparatorConstraintsInterface.isImageValid(capturedImageWorkerResultsEvent_(1).getBufferedImage()) Then
                    Dim imageComparisonResult_ As ImageComparisonResult = Me.f_imageComparator.compare(capturedImageWorkerResultsEvent_(0).getBufferedImage(), capturedImageWorkerResultsEvent_(1).getBufferedImage(), capturedImageWorkerResultsEvent_(0).getFrame(), capturedImageWorkerResultsEvent_(1).getFrame(), 0)
                    Dim frame As Object = capturedImageWorkerResultsEvent_(1).getFrame()
                    Dim imageComparisonResultFrameCacheable_ As ImageComparisonResultFrameCacheable = New ImageComparisonResultFrameCacheable(imageComparisonResult_, frame)
                    ImageComparisonResultCacheSingleton.getInstance().add(imageComparisonResultFrameCacheable_)
                    Me.fireEvent(New ImageComparisonResultsEvent(Me, imageComparisonResult_))
                    Me.f_logUtil.putF(JR.toString(New StringMaker().append("Image Comparison Result: ").append(JR.toString(imageComparisonResult_)).append(" for frame: ").appendlong(frame)), Me, Me.f_commonStrings.f_RUN)
                Else
                    Me.f_logUtil.putF("An Image Was Not Valid: Image Worker Event Processing terminated", Me, Me.f_commonStrings.f_RUN)
                End If
            End If
            Me.f_bufferedImageVector.remove(0)
            Me.f_index2 += 1
            Dim message As String = JR.toString(New StringMaker().append("Frame: ").appendint(Me.f_index2).append(CommonLabels.getInstance().f_ELAPSED).appendlong(timeHelper.getElapsedTNT()))
            Me.f_logUtil.putF(message, Me, Me.f_commonStrings.f_RUN)
            Me.setRunning(False)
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

        Private Sub jimpl_CapturedImageWorkerResultsListener_onCaptureEvent_1(ByVal jp0 As CapturedImageWorkerResultsEvent) Implements CapturedImageWorkerResultsListener.onCaptureEvent
            Me.onCaptureEvent(jp0)
        End Sub

        Private Sub jimpl_EventListenerInterface_onEvent_1(ByVal jp0 As AllBinaryEventObject) Implements EventListenerInterface.onEvent
            Me.onEvent(jp0)
        End Sub
    End Class

End Namespace

