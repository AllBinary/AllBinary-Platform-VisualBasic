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

    Public Class MotionGestureRecognizer
        Public f_logUtil As LogUtil
        Public f_j2seMath As J2SEMath
        Public f_origin As GPoint
        Public f_previous As GPoint
        Public f_intermediate As GPoint
        Public f_line As Line
        Public f_motionGesturesHandler As BasicMotionGesturesHandler
        Public f_movedMotionGesturesHandler As BasicEventHandler
        Public f_scrolledMotionGesturesHandler As BasicEventHandler
        Public f_motionEventCircularPool As MotionEventCircularPool

        Private Sub jfields_MotionGestureRecognizer()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_j2seMath = J2SEMath.getInstance()
            Me.f_origin = PointFactory.getInstance().f_ZERO_ZERO
            Me.f_previous = Me.f_origin
            Me.f_intermediate = Me.f_origin
            Me.f_line = New Line(Me.f_origin, Me.f_origin)
        End Sub
    

        Public Sub New(ByVal id_ As Integer)
            Me.jfields_MotionGestureRecognizer()
        Me.f_motionEventCircularPool = MotionEventCircularPool.createPool(id_)
        Dim motionGesturesHandler As BasicEventHandler = New BasicEventHandler()
        Dim movedMotionGesturesHandler_ As BasicEventHandler = motionGesturesHandler
        Dim scrolledMotionGesturesHandler_ As BasicEventHandler = motionGesturesHandler
        Try
            motionGesturesHandler = BasicMotionGesturesHandler.getInstance()
            movedMotionGesturesHandler_ = MovedMotionGesturesHandler.getInstance()
            scrolledMotionGesturesHandler_ = ScrolledMotionGesturesHandler.getInstance()
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
            Me.f_logUtil.put(commonStrings_.f_EXCEPTION, Me, commonStrings_.f_CONSTRUCTOR, e)
            Else
                Throw
            End If
        End Try
        Me.f_motionGesturesHandler = CType(motionGesturesHandler, BasicMotionGesturesHandler)
        Me.f_movedMotionGesturesHandler = movedMotionGesturesHandler_
        Me.f_scrolledMotionGesturesHandler = scrolledMotionGesturesHandler_
        End Sub
    

        Public Overridable Overloads Function processPressedMotionEvent(ByVal current As GPoint, ByVal deviceId As Integer, ByVal button As Integer) As Boolean
        Me.f_intermediate = Me.f_origin
        Me.f_previous = Me.f_origin
        Dim [event] As MotionGestureEvent = Me.f_motionEventCircularPool.getInstance(TouchMotionGestureFactory.getInstance().f_PRESSED)
        [event].setPreviousPoint(Me.f_previous)
        [event].setCurrentPoint(current)
        Me.f_motionGesturesHandler.fireEvent([event])
        Return True
        End Function
    

        Public Overridable Overloads Function processReleasedMotionEvent(ByVal current As GPoint, ByVal deviceId As Integer, ByVal button As Integer) As Boolean
        Dim [event] As MotionGestureEvent = Me.f_motionEventCircularPool.getInstance(TouchMotionGestureFactory.getInstance().f_RELEASED)
        [event].setPreviousPoint(Me.f_previous)
        [event].setCurrentPoint(current)
        Me.f_motionGesturesHandler.fireEvent([event])
        Return True
        End Function
    

        Public Overridable Overloads Sub processDraggedMotionEvent(ByVal current As GPoint, ByVal deviceId As Integer, ByVal buttonMask As Integer)
        If (JR.same(Me.f_previous, Me.f_origin)) OrElse (JR.same(Me.f_intermediate, Me.f_origin)) Then
            Me.f_previous = current
            Me.f_intermediate = current
            Return
        End If
        Me.f_line.setP1(Me.f_previous)
        Me.f_line.setP2(current)
        Dim minimumMotionGesture As Integer = MotionGestureConfigurationFactory.getInstance().getMinimumMotionGesture()
        If (Me.f_j2seMath.abs(CSng(Me.f_line.getDeltaX())) < minimumMotionGesture) AndAlso (Me.f_j2seMath.abs(CSng(Me.f_line.getDeltaY())) < minimumMotionGesture) Then
            Me.f_intermediate = current
            Return
        End If
        Dim gradient As Double = Me.f_line.getGradient()
        Dim absGradient As Double = CDbl(Me.f_j2seMath.abs(CSng(gradient)))
        Dim conf As MotionGestureConfiguration = MotionGestureConfigurationFactory.getInstance()
        Dim touchMotionGestureFactory_ As TouchMotionGestureFactory = TouchMotionGestureFactory.getInstance()
        Dim newMotionGesture As MotionGestureInput = touchMotionGestureFactory_.f_NO_MOTION
        Dim diagonalToleranceHigher As Double = 12.0R
        Dim diagonalToleranceLower As Double = 12.0R
        If conf.isDiagonalMotionGestureAllowed() Then
            diagonalToleranceHigher = CDbl((90 - conf.getDiagonalTolerance()))
            diagonalToleranceLower = CDbl(conf.getDiagonalTolerance())
        End If
        If absGradient > JMath.tan(JMath.toRadians(diagonalToleranceHigher)) Then
            If Me.f_line.getDeltaY() > 0 Then
                newMotionGesture = touchMotionGestureFactory_.f_UP
            Else
                newMotionGesture = touchMotionGestureFactory_.f_DOWN
            End If
        Else
            If absGradient < JMath.tan(JMath.toRadians(diagonalToleranceLower)) Then
                If Me.f_line.getDeltaX() > 0 Then
                    newMotionGesture = touchMotionGestureFactory_.f_LEFT
                Else
                    newMotionGesture = touchMotionGestureFactory_.f_RIGHT
                End If
            Else
                If gradient > 0 Then
                    If Me.f_line.getDeltaX() > 0 Then
                        newMotionGesture = touchMotionGestureFactory_.f_DIAGONAL_UP_LEFT
                    Else
                        newMotionGesture = touchMotionGestureFactory_.f_DIAGONAL_DOWN_RIGHT
                    End If
                Else
                    If Me.f_line.getDeltaX() > 0 Then
                        newMotionGesture = touchMotionGestureFactory_.f_DIAGONAL_DOWN_LEFT
                    Else
                        newMotionGesture = touchMotionGestureFactory_.f_DIAGONAL_UP_RIGHT
                    End If
                End If
            End If
        End If
        Me.f_previous = current
        Me.f_intermediate = current
        Dim [event] As MotionGestureEvent = Me.f_motionEventCircularPool.getInstance(newMotionGesture)
        [event].setPreviousPoint(Me.f_previous)
        [event].setCurrentPoint(current)
        Me.f_motionGesturesHandler.fireEvent([event])
        Return
        End Sub
    

        Public Overridable Overloads Function processMovedMotionEvent(ByVal current As GPoint, ByVal deviceId As Integer, ByVal button As Integer) As Boolean
        Dim [event] As MotionGestureEvent = Me.f_motionEventCircularPool.getInstance(TouchMotionGestureFactory.getInstance().f_NO_MOTION)
        [event].setPreviousPoint(Me.f_previous)
        [event].setCurrentPoint(current)
        Me.f_movedMotionGesturesHandler.fireEvent([event])
        Return True
        End Function
    

        Public Overridable Overloads Function processScrolledMotionEvent(ByVal current As GPoint, ByVal deviceId As Integer, ByVal button As Integer) As Boolean
        Dim touchMotionGestureFactory_ As TouchMotionGestureFactory = TouchMotionGestureFactory.getInstance()
        Dim newMotionGesture As MotionGestureInput = touchMotionGestureFactory_.f_NO_MOTION
        If button > 0 Then
            newMotionGesture = touchMotionGestureFactory_.f_SCROLL_UP
        ElseIf button < 0 Then
            newMotionGesture = touchMotionGestureFactory_.f_SCROLL_DOWN
        End If
        Dim [event] As MotionGestureEvent = Me.f_motionEventCircularPool.getInstance(newMotionGesture)
        [event].setPreviousPoint(Me.f_previous)
        [event].setCurrentPoint(current)
        Me.f_scrolledMotionGesturesHandler.fireEvent([event])
        Return True
        End Function
    

        Public Overridable Overloads Function getMotionGesturesHandler() As BasicMotionGesturesHandler
        Return Me.f_motionGesturesHandler
        End Function
    End Class

End Namespace

