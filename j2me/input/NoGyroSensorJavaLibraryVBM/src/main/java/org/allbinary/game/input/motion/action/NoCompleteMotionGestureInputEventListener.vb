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

    Public Class NoCompleteMotionGestureInputEventListener
        Implements CompleteMotionGestureInputEventListenerInterface
        Public Shared f_instance As NoCompleteMotionGestureInputEventListener

        Shared Sub New()
            NoCompleteMotionGestureInputEventListener.f_instance = New NoCompleteMotionGestureInputEventListener()
        End Sub
    

        Public Sub New()
        End Sub
    

        Public Overridable Overloads Sub onEvent(ByVal eventObject As AllBinaryEventObject)
        ForcedLogUtil.log(EventStrings.getInstance().f_PERFORMANCE_MESSAGE, Me)
        End Sub
    

        Public Overridable Overloads Sub onCompleteMotionGestureInputEvent(ByVal completeMotionGestureInputEvent_ As CompleteMotionGestureInputEvent)
        End Sub
    

        Public Shared Overloads Function getInstance() As NoCompleteMotionGestureInputEventListener
        Return NoCompleteMotionGestureInputEventListener.f_instance
        End Function

        Private Sub jimpl_CompleteMotionGestureInputEventListenerInterface_onCompleteMotionGestureInputEvent_1(ByVal jp0 As CompleteMotionGestureInputEvent) Implements CompleteMotionGestureInputEventListenerInterface.onCompleteMotionGestureInputEvent
            Me.onCompleteMotionGestureInputEvent(jp0)
        End Sub

        Private Sub jimpl_EventListenerInterface_onEvent_1(ByVal jp0 As AllBinaryEventObject) Implements EventListenerInterface.onEvent
            Me.onEvent(jp0)
        End Sub
    End Class

End Namespace

