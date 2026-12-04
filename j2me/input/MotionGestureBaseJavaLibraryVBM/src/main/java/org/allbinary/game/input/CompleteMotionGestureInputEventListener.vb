' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

Namespace AllBinary

    Public Class CompleteMotionGestureInputEventListener
        Implements CompleteMotionGestureInputEventListenerInterface

        Public Sub New()
        End Sub
    

        Public Overridable Overloads Sub onEvent(ByVal eventObject As AllBinaryEventObject)
        End Sub
    

        Public Overridable Overloads Sub onCompleteMotionGestureInputEvent(ByVal completeMotionGestureInputEvent_ As CompleteMotionGestureInputEvent)
        End Sub

        Private Sub jimpl_CompleteMotionGestureInputEventListenerInterface_onCompleteMotionGestureInputEvent_1(ByVal jp0 As CompleteMotionGestureInputEvent) Implements CompleteMotionGestureInputEventListenerInterface.onCompleteMotionGestureInputEvent
            Me.onCompleteMotionGestureInputEvent(jp0)
        End Sub

        Private Sub jimpl_EventListenerInterface_onEvent_1(ByVal jp0 As AllBinaryEventObject) Implements EventListenerInterface.onEvent
            Me.onEvent(jp0)
        End Sub
    End Class

End Namespace

