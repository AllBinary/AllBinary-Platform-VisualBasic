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

    Public Class MotionRectanglesWorker
        Inherits BasicEventHandler
        Implements ImageComparisonResultsListener
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_imageComparisonInfoVector As BasicArrayList
        Public f_motionRectangleConstraintsInterface As MotionRectangleConstraintsInterface
        Public f_index As Long
        Public f_running As Boolean

        Private Sub jfields_MotionRectanglesWorker()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
            Me.f_imageComparisonInfoVector = New BasicArrayListD()
        End Sub
    

        Public Sub New(ByVal motionRectangleConstraintsInterface_ As MotionRectangleConstraintsInterface)
            Me.jfields_MotionRectanglesWorker()
        Me.f_motionRectangleConstraintsInterface = motionRectangleConstraintsInterface_
        End Sub
    

        Public Overridable Overloads Sub onImageComparisonResultsEvent(ByVal imageComparisonResultsEvent_ As ImageComparisonResultsEvent)
        Me.f_imageComparisonInfoVector.add(imageComparisonResultsEvent_)
        Me.run()
        End Sub
    

        Public Overridable Overloads Sub onEvent(ByVal allBinaryEventObject_ As AllBinaryEventObject)
        Me.onImageComparisonResultsEvent(CType(allBinaryEventObject_, ImageComparisonResultsEvent))
        End Sub
    

        Public Overridable Overloads Function isRunning() As Boolean
        Return Me.f_running
        End Function
    

        Public Overridable Overloads Sub setRunning(ByVal running As Boolean)
        Me.f_running = running
        End Sub
    

        Public Overridable Overloads Sub run()
        Try
            Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, Me.f_commonStrings.f_RUN)
            Me.setRunning(True)
            Dim timeHelper As TimeDelayHelper = New TimeDelayHelper(1000)
            timeHelper.setStartTimeTNT()
            Dim imageComparisonResultsEvent_ As ImageComparisonResultsEvent = CType(Me.f_imageComparisonInfoVector.[get](0), ImageComparisonResultsEvent)
            Dim imageComparisonInfo As ImageComparisonResult = CType(imageComparisonResultsEvent_.getImageComparisonResult(), ImageComparisonResult)
            Me.f_logUtil.putF(JR.toString(imageComparisonInfo), Me, Me.f_commonStrings.f_RUN)
            Dim allMotionRectangles_ As AllMotionRectangles = New AllMotionRectangles(imageComparisonInfo)
            AllMotionRectanglesResultsCacheSingleton.getInstance().add(New MotionRectanglesResultsFrameCacheable(allMotionRectangles_, imageComparisonInfo.getFrameTwo()))
            Dim consolidatedMotionRectangles As ConsolidateMotionRectangles = New ConsolidateMotionRectangles(allMotionRectangles_)
            ConsolidatedMotionRectanglesResultsCacheSingleton.getInstance().add(New MotionRectanglesResultsFrameCacheable(consolidatedMotionRectangles, imageComparisonInfo.getFrameTwo()))
            Dim constrainedMotionRectangles_ As ConstrainedMotionRectangles = New ConstrainedMotionRectangles(Me.f_motionRectangleConstraintsInterface, consolidatedMotionRectangles)
            constrainedMotionRectangles_.applyMotionRectangleConstraints(consolidatedMotionRectangles)
            ConstrainedMotionRectanglesResultsCacheSingleton.getInstance().add(New MotionRectanglesResultsFrameCacheable(constrainedMotionRectangles_, imageComparisonInfo.getFrameTwo()))
            Me.fireEvent(New MotionRectanglesResultsEvent(Me, imageComparisonInfo.getFrameTwo(), CType(constrainedMotionRectangles_, MotionRectangles)))
            Me.f_imageComparisonInfoVector.remove(imageComparisonResultsEvent_)
            Me.f_index += 1L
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

        Private Sub jimpl_ImageComparisonResultsListener_onImageComparisonResultsEvent_1(ByVal jp0 As ImageComparisonResultsEvent) Implements ImageComparisonResultsListener.onImageComparisonResultsEvent
            Me.onImageComparisonResultsEvent(jp0)
        End Sub

        Private Sub jimpl_EventListenerInterface_onEvent_1(ByVal jp0 As AllBinaryEventObject) Implements EventListenerInterface.onEvent
            Me.onEvent(jp0)
        End Sub
    End Class

End Namespace

