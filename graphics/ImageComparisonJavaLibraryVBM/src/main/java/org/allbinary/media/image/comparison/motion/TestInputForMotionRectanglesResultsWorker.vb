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

    Public Class TestInputForMotionRectanglesResultsWorker
        Implements MotionRectanglesResultsListener
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_index As Long
        Public f_running As Boolean
        Public f_motionRectanglesVector As BasicArrayList

        Private Sub jfields_TestInputForMotionRectanglesResultsWorker()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
        End Sub
    

        Public Sub New()
            Me.jfields_TestInputForMotionRectanglesResultsWorker()
        Me.f_motionRectanglesVector = New BasicArrayListD()
        End Sub
    

        Public Overridable Overloads Function getMotionRectanglesVector() As BasicArrayList
        Return Me.f_motionRectanglesVector
        End Function
    

        Public Overridable Overloads Sub onMotionRectanglesImageComparisonResultsEvent(ByVal motionRectanglesImageComparisonResultsEvent As MotionRectanglesResultsEvent)
        Me.getMotionRectanglesVector().add(motionRectanglesImageComparisonResultsEvent.getMotionRectangles())
        Me.run()
        End Sub
    

        Public Overridable Overloads Sub onEvent(ByVal allBinaryEventObject_ As AllBinaryEventObject)
        Me.onMotionRectanglesImageComparisonResultsEvent(CType(allBinaryEventObject_, MotionRectanglesResultsEvent))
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
            Dim motionRectangles_ As MotionRectangles = CType(Me.getMotionRectanglesVector().[get](0), MotionRectangles)
            Dim motionRectangleVector As BasicArrayList = motionRectangles_.getVector()
            If motionRectangleVector.size() > 0 Then
                Dim rectangle_ As Rectangle = CType(motionRectangleVector.[get](0), Rectangle)
                Dim robotHashtable As ABHashtable = InputRobotFactory.getInstance().[get]()
                Dim inputTypeNameArray As Object() = robotHashtable.keySet().toArray()
                Dim size As Integer = inputTypeNameArray.Length
                If True Then
                Dim index As Integer = 0
                Do While index < size
                    Dim inputTypeNameString As String = CType(inputTypeNameArray(index), String)
                    Dim inputRobotInterface_ As InputRobotInterface = CType(robotHashtable.[get](inputTypeNameString), InputRobotInterface)
                    inputRobotInterface_.mouseMoveToTarget(rectangle_)
                    If JString.compareTo(inputRobotInterface_.getName(), TempInputRobotNames.f_DX_NAME) = 0 Then
                        inputRobotInterface_.mousePress(InputEvent.f_BUTTON1_MASK)
                        Thread.sleep(300)
                        inputRobotInterface_.mouseRelease(InputEvent.f_BUTTON1_MASK)
                        inputRobotInterface_.mousePress(InputEvent.f_BUTTON2_MASK)
                        Thread.sleep(300)
                        inputRobotInterface_.mouseRelease(InputEvent.f_BUTTON2_MASK)
                        inputRobotInterface_.mousePress(InputEvent.f_BUTTON3_MASK)
                        Thread.sleep(300)
                        inputRobotInterface_.mouseRelease(InputEvent.f_BUTTON3_MASK)
                        inputRobotInterface_.keyPress(KeyEvent.f_VK_1)
                        Thread.sleep(300)
                        inputRobotInterface_.keyRelease(KeyEvent.f_VK_1)
                        inputRobotInterface_.keyPress(KeyEvent.f_VK_2)
                        Thread.sleep(300)
                        inputRobotInterface_.keyRelease(KeyEvent.f_VK_2)
                        inputRobotInterface_.keyPress(KeyEvent.f_VK_3)
                        Thread.sleep(300)
                        inputRobotInterface_.keyRelease(KeyEvent.f_VK_3)
                        inputRobotInterface_.keyPress(KeyEvent.f_VK_4)
                        Thread.sleep(300)
                        inputRobotInterface_.keyRelease(KeyEvent.f_VK_4)
                        inputRobotInterface_.keyPress(KeyEvent.f_VK_F1)
                        Thread.sleep(300)
                        inputRobotInterface_.keyRelease(KeyEvent.f_VK_F1)
                    End If
                jcontinue1:
                    index += 1
                Loop
                End If
                jbreak1:
            End If
            Me.f_index += 1L
            Me.getMotionRectanglesVector().remove(motionRectangles_)
            Me.f_logUtil.putF(JR.str(CommonLabels.getInstance().f_ELAPSED) & JR.str(timeHelper.getElapsedTNT()), Me, Me.f_commonStrings.f_RUN)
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

        Private Sub jimpl_MotionRectanglesResultsListener_onMotionRectanglesImageComparisonResultsEvent_1(ByVal jp0 As MotionRectanglesResultsEvent) Implements MotionRectanglesResultsListener.onMotionRectanglesImageComparisonResultsEvent
            Me.onMotionRectanglesImageComparisonResultsEvent(jp0)
        End Sub

        Private Sub jimpl_EventListenerInterface_onEvent_1(ByVal jp0 As AllBinaryEventObject) Implements EventListenerInterface.onEvent
            Me.onEvent(jp0)
        End Sub
    End Class

End Namespace

