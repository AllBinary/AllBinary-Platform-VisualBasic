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

    Public Class GestureOnlyMotionRecognizer
        Inherits MotionRecognizer
        Public f_motionGestureRecognizer As MotionGestureRecognizer
        Public f_id As Integer
        Public Shared f_index As Integer
        Public Shared f_pointCircularPool As GPointCircularPool

        Shared Sub New()
            GestureOnlyMotionRecognizer.f_index = 0
            GestureOnlyMotionRecognizer.f_pointCircularPool = New GPointCircularPool(40)
        End Sub
    

        Public Sub New()
        Me.f_id = JR.postInc(GestureOnlyMotionRecognizer.f_index)
        Me.f_motionGestureRecognizer = New MotionGestureRecognizer(Me.f_id)
        End Sub
    

        Public Overloads Overrides Sub processStartMotionEvent(ByVal x As Integer, ByVal y As Integer, ByVal deviceId As Integer, ByVal modifiers As Integer)
        Dim point As CustomGPoint = CType(GestureOnlyMotionRecognizer.f_pointCircularPool.getNextInstance(), CustomGPoint)
        point.setX(x)
        point.setY(y)
        Me.f_motionGestureRecognizer.processPressedMotionEvent(point, deviceId, modifiers)
        End Sub
    

        Public Overloads Overrides Sub processEndMotionEvent(ByVal x As Integer, ByVal y As Integer, ByVal deviceId As Integer, ByVal modifiers As Integer)
        Dim point As CustomGPoint = CType(GestureOnlyMotionRecognizer.f_pointCircularPool.getNextInstance(), CustomGPoint)
        point.setX(x)
        point.setY(y)
        Me.f_motionGestureRecognizer.processReleasedMotionEvent(point, deviceId, modifiers)
        End Sub
    

        Public Overloads Overrides Sub processDraggedMotionEvent(ByVal x As Integer, ByVal y As Integer, ByVal deviceId As Integer, ByVal modifiers As Integer)
        Dim point As CustomGPoint = CType(GestureOnlyMotionRecognizer.f_pointCircularPool.getNextInstance(), CustomGPoint)
        point.setX(x)
        point.setY(y)
        Me.f_motionGestureRecognizer.processDraggedMotionEvent(point, deviceId, modifiers)
        End Sub
    End Class

End Namespace

