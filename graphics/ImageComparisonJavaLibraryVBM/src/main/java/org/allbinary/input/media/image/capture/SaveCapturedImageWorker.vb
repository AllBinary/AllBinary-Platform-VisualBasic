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

    Public Class SaveCapturedImageWorker
        Inherits BasicEventHandler
        Implements CapturedImageWorkerResultsListener
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_running As Boolean
        Public f_capturedImageWorkerResultsEventVector As BasicArrayList

        Private Sub jfields_SaveCapturedImageWorker()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
            Me.f_capturedImageWorkerResultsEventVector = New BasicArrayListD()
        End Sub
    

        Public Sub New()
            Me.jfields_SaveCapturedImageWorker()
        End Sub
    

        Public Overridable Overloads Function isRunning() As Boolean
        Return Me.f_running
        End Function
    

        Public Overridable Overloads Sub setRunning(ByVal running As Boolean)
        Me.f_running = running
        End Sub
    

        Public Overridable Overloads Sub onCaptureEvent(ByVal capturedImageEvent As CapturedImageWorkerResultsEvent)
        Me.f_capturedImageWorkerResultsEventVector.add(capturedImageEvent)
        Me.run()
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
            Dim capturedImageWorkerResultsEvent_ As CapturedImageWorkerResultsEvent = (CType(Me.f_capturedImageWorkerResultsEventVector.[get](0), CapturedImageWorkerResultsEvent))
            Dim screenBufferedImage As BufferedImage = capturedImageWorkerResultsEvent_.getBufferedImage()
            Call New CapturedImageInputOutput().save(screenBufferedImage, capturedImageWorkerResultsEvent_.getFrame())
            Me.f_capturedImageWorkerResultsEventVector.remove(capturedImageWorkerResultsEvent_)
            Me.f_logUtil.putF(JR.str(CommonLabels.getInstance().f_ELAPSED) & JR.str(timeHelper.getElapsedTNT()), Me, Me.f_commonStrings.f_RUN)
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

