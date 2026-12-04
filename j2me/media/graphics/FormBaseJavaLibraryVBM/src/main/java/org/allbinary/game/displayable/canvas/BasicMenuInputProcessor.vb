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

    Public Class BasicMenuInputProcessor
        Inherits PlayerGameInput
        Implements BaseMotionGestureEventListener
        Public f_motionGestureEventList As BasicArrayList
        Public f_canvas As Canvas

        Private Sub jfields_BasicMenuInputProcessor()
            Me.f_motionGestureEventList = New BasicArrayListD()
            Me.f_canvas = NullCanvas.f_NULL_CANVAS
        End Sub
    

        Public Sub New(ByVal gameKeyEventList As BasicArrayList, ByVal playerInputId As Integer, ByVal gameCanvas As Canvas)
            MyBase.New(gameKeyEventList, New BasicArrayListD(), playerInputId)
            Me.jfields_BasicMenuInputProcessor()
        
        Me.f_canvas = gameCanvas
        End Sub
    

        Public Overridable Overloads Sub onMotionGestureEvent(ByVal motionGestureEvent_ As MotionGestureEvent)
        Me.f_motionGestureEventList.add(motionGestureEvent_)
        End Sub
    

        Public Overridable Overloads Sub onScrolledMotionGestureEvent(ByVal motionGestureEvent_ As MotionGestureEvent)
        End Sub
    

        Public Overloads Sub setCanvas(ByVal canvas_ As MyCanvas)
        Me.f_canvas = canvas_
        End Sub
    

        Public Overridable Overloads Function getCanvas() As MyCanvas
        Return CType(Me.f_canvas, MyCanvas)
        End Function
    

        Public Overridable Overloads Function processInputList() As Integer
        Return -1
        End Function

        Private Sub jimpl_BaseMotionGestureEventListener_onMotionGestureEvent_1(ByVal jp0 As MotionGestureEvent) Implements BaseMotionGestureEventListener.onMotionGestureEvent
            Me.onMotionGestureEvent(jp0)
        End Sub

        Private Sub jimpl_BaseMotionGestureEventListener_onScrolledMotionGestureEvent_2(ByVal jp0 As MotionGestureEvent) Implements BaseMotionGestureEventListener.onScrolledMotionGestureEvent
            Me.onScrolledMotionGestureEvent(jp0)
        End Sub

        Private Sub jimpl_EventListenerInterface_onEvent_1(ByVal jp0 As AllBinaryEventObject) Implements EventListenerInterface.onEvent
            Me.onEvent(jp0)
        End Sub
    End Class

End Namespace

