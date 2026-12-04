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

    Public Class MotionInputMappingEventListener
        Implements InputMappingEventListenerInterface

        Public Sub New()
        End Sub
    

        Public Overridable Overloads Sub onEvent(ByVal eventObject As AllBinaryEventObject)
        ForcedLogUtil.log(EventStrings.getInstance().f_PERFORMANCE_MESSAGE, Me)
        End Sub
    

        Public Overridable Overloads Sub onInputMappingEvent(ByVal inputMappingEvent_ As InputMappingEvent)
        GameKeyCompleteMotionGestureInputEventFactory.getInstance().updateAll()
        BasicTouchInputFactory.getInstance().updateAll(inputMappingEvent_.getInputToGameKeyMapping())
        End Sub

        Private Sub jimpl_InputMappingEventListenerInterface_onInputMappingEvent_1(ByVal jp0 As InputMappingEvent) Implements InputMappingEventListenerInterface.onInputMappingEvent
            Me.onInputMappingEvent(jp0)
        End Sub

        Private Sub jimpl_EventListenerInterface_onEvent_1(ByVal jp0 As AllBinaryEventObject) Implements EventListenerInterface.onEvent
            Me.onEvent(jp0)
        End Sub
    End Class

End Namespace

