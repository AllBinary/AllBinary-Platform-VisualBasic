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

    Public Interface MotionGestureEventListener
        Inherits BaseMotionGestureEventListener
        Overloads Sub onPressedMotionGestureEvent(ByVal ev As MotionGestureEvent)
        Overloads Sub onUpMotionGestureEvent(ByVal ev As MotionGestureEvent)
        Overloads Sub onDownMotionGestureEvent(ByVal ev As MotionGestureEvent)
        Overloads Sub onLeftMotionGestureEvent(ByVal ev As MotionGestureEvent)
        Overloads Sub onRightMotionGestureEvent(ByVal ev As MotionGestureEvent)
        Overloads Sub onDiagonalDownRightMotionGestureEvent(ByVal ev As MotionGestureEvent)
        Overloads Sub onDiagonalDownLeftMotionGestureEvent(ByVal ev As MotionGestureEvent)
        Overloads Sub onDiagonalUpRightMotionGestureEvent(ByVal ev As MotionGestureEvent)
        Overloads Sub onDiagonalUpLeftMotionGestureEvent(ByVal ev As MotionGestureEvent)
        Overloads Sub released(ByVal ev As MotionGestureEvent)
    End Interface

End Namespace

