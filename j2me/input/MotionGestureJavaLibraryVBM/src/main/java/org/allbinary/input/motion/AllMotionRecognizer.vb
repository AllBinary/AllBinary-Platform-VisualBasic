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

    Public Class AllMotionRecognizer
        Inherits MotionRecognizer
        Public f_logUtil As LogUtil
        Public f_motionGestureRecognizer As MotionGestureRecognizer
        Public f_touchButtonProcessing As Boolean
        Public f_touchButtonRecognizer As TouchButtonRecognizer
        Public f_id As Integer
        Public f_lastX As Integer
        Public f_lastY As Integer
        Public Shared f_index As Integer
        Public Shared f_pointCircularPool As GPointCircularPool

        Shared Sub New()
            AllMotionRecognizer.f_index = 0
            AllMotionRecognizer.f_pointCircularPool = New GPointCircularPool(40)
        End Sub

        Private Sub jfields_AllMotionRecognizer()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_touchButtonProcessing = False
        End Sub
    

        Public Sub New()
            Me.jfields_AllMotionRecognizer()
        Me.f_id = JR.postInc(AllMotionRecognizer.f_index)
        Me.f_motionGestureRecognizer = New MotionGestureRecognizer(Me.f_id)
        Me.f_touchButtonRecognizer = New TouchButtonRecognizer()
        End Sub
    

        Public Overloads Overrides Sub processStartMotionEvent(ByVal x As Integer, ByVal y As Integer, ByVal deviceId As Integer, ByVal modifiers As Integer)
        If Me.f_touchButtonRecognizer.pressTouchButtonInput(x, y, deviceId) Then
            Me.f_touchButtonProcessing = True
        End If
        If Not (Me.f_touchButtonProcessing) Then
            Dim point As CustomGPoint = CType(AllMotionRecognizer.f_pointCircularPool.getNextInstance(), CustomGPoint)
            point.setX(x)
            point.setY(y)
            Me.f_motionGestureRecognizer.processPressedMotionEvent(point, deviceId, modifiers)
        End If
        End Sub
    

        Public Overloads Overrides Sub processEndMotionEvent(ByVal x As Integer, ByVal y As Integer, ByVal deviceId As Integer, ByVal modifiers As Integer)
        If Me.f_touchButtonRecognizer.releaseTouchButtonInput(x, y, deviceId) Then
        End If
        If Not (Me.f_touchButtonProcessing) Then
            Dim point As CustomGPoint = CType(AllMotionRecognizer.f_pointCircularPool.getNextInstance(), CustomGPoint)
            point.setX(x)
            point.setY(y)
            Me.f_motionGestureRecognizer.processReleasedMotionEvent(point, deviceId, modifiers)
        End If
        If Me.f_touchButtonProcessing Then
            Me.f_touchButtonProcessing = False
        End If
        End Sub
    

        Public Overloads Overrides Sub processDraggedMotionEvent(ByVal x As Integer, ByVal y As Integer, ByVal deviceId As Integer, ByVal modifiers As Integer)
        If Me.f_touchButtonProcessing Then
            Me.f_touchButtonRecognizer.pressTouchButtonInput(x, y, deviceId)
        End If
        If Not (Me.f_touchButtonProcessing) Then
            Dim point As CustomGPoint = CType(AllMotionRecognizer.f_pointCircularPool.getNextInstance(), CustomGPoint)
            point.setX(x)
            point.setY(y)
            Me.f_motionGestureRecognizer.processDraggedMotionEvent(point, deviceId, modifiers)
        End If
        End Sub
    

        Public Overridable Overloads Sub processMovedMotionEvent(ByVal x As Integer, ByVal y As Integer, ByVal deviceId As Integer, ByVal modifiers As Integer)
        If (x <> Me.f_lastX) OrElse (y <> Me.f_lastY) Then
            Me.f_lastX = x
            Me.f_lastY = y
            Dim point As CustomGPoint = CType(AllMotionRecognizer.f_pointCircularPool.getNextInstance(), CustomGPoint)
            point.setX(x)
            point.setY(y)
            Me.f_motionGestureRecognizer.processMovedMotionEvent(point, deviceId, modifiers)
        End If
        End Sub
    

        Public Overridable Overloads Sub processScrolledMotionEvent(ByVal x As Integer, ByVal y As Integer, ByVal deviceId As Integer, ByVal modifiers As Integer)
        Dim point As CustomGPoint = CType(AllMotionRecognizer.f_pointCircularPool.getNextInstance(), CustomGPoint)
        point.setX(x)
        point.setY(y)
        Me.f_motionGestureRecognizer.processScrolledMotionEvent(point, deviceId, modifiers)
        End Sub
    

        Public Overloads Function getMotionGestureRecognizer() As MotionGestureRecognizer
        Return Me.f_motionGestureRecognizer
        End Function
    End Class

End Namespace

