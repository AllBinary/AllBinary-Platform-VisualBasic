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

    Public Class MotionEventCircularPool
        Public f_MIN As Integer
        Public f_eventPool As AllBinaryEventCircularPool

        Private Sub jfields_MotionEventCircularPool()
            Me.f_MIN = TouchMotionGestureFactory.getInstance().f_LAST_MOTION.getId()
            Me.f_eventPool = New AllBinaryEventCircularPool((InputFactory.getInstance().f_MAX - 1) - Me.f_MIN)
        End Sub
    

        Public Shared Overloads Function createPool(ByVal id As Integer) As MotionEventCircularPool
        Return New MotionEventCircularPool(id)
        End Function
    

        Public Sub New(ByVal id As Integer)
            Me.jfields_MotionEventCircularPool()
        Me.f_eventPool.initAllBinaryEventCircularPool(New MotionEventFactory(Me.f_eventPool, id))
        End Sub
    

        Public Overridable Overloads Function getInstance(ByVal motionGestureInput As MotionGestureInput) As MotionGestureEvent
        Return CType(Me.f_eventPool.getInstance(motionGestureInput.getId() - Me.f_MIN), MotionGestureEvent)
        End Function
    End Class

End Namespace

