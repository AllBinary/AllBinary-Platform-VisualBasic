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

    Public Class MirrorMotionGestureEventUtil
        Public f_motionEventCircularPool As MotionEventCircularPool
        Public Shared f_instance As MirrorMotionGestureEventUtil

        Shared Sub New()
            MirrorMotionGestureEventUtil.f_instance = New MirrorMotionGestureEventUtil()
        End Sub
    

        Public Sub New()
        Me.f_motionEventCircularPool = MotionEventCircularPool.createPool(JInteger.f_MAX_VALUE)
        End Sub
    

        Public Overridable Overloads Function mirrorVerticle(ByVal motionGestureEvent_ As MotionGestureEvent, ByVal halfWidth As Integer) As MotionGestureEvent
        Dim [event] As MotionGestureEvent = Me.f_motionEventCircularPool.getInstance(motionGestureEvent_.getMotionGesture())
        Dim previousNewX As Integer = Me.getNewX(motionGestureEvent_.getPreviousPoint().getX(), halfWidth)
        Dim currentNewX As Integer = Me.getNewX(motionGestureEvent_.getCurrentPoint().getX(), halfWidth)
        Dim pointFactory_ As PointFactory = PointFactory.getInstance()
        Dim mirroredPreviousPoint As GPoint = pointFactory_.createXY(previousNewX, motionGestureEvent_.getPreviousPoint().getY())
        Dim mirroredCurrentPoint As GPoint = pointFactory_.createXY(currentNewX, motionGestureEvent_.getCurrentPoint().getY())
        [event].setPreviousPoint(mirroredPreviousPoint)
        [event].setCurrentPoint(mirroredCurrentPoint)
        Return [event]
        End Function
    

        Public Overridable Overloads Function getNewX(ByVal x As Integer, ByVal halfWidth As Integer) As Integer
        Dim newX As Integer = 0
        If x > halfWidth Then
            newX = halfWidth - (x - halfWidth)
        Else
            newX = halfWidth + (halfWidth - x)
        End If
        Return newX
        End Function
    

        Public Shared Overloads Function getInstance() As MirrorMotionGestureEventUtil
        Return MirrorMotionGestureEventUtil.f_instance
        End Function
    End Class

End Namespace

