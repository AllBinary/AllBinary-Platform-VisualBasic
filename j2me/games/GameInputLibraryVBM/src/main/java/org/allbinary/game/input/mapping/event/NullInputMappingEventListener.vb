' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2025 AllBinary 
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

    Public Class NullInputMappingEventListener
        Implements InputMappingEventListenerInterface
        Public Shared f_NULL_INPUT_MAPPING_EVENT_LISTENER As NullInputMappingEventListener

        Shared Sub New()
            NullInputMappingEventListener.f_NULL_INPUT_MAPPING_EVENT_LISTENER = New NullInputMappingEventListener()
        End Sub

        Public Sub New()
        End Sub
    

        Public Overridable Overloads Sub onInputMappingEvent(ByVal inputMappingEvent_ As InputMappingEvent)
        End Sub
    

        Public Overridable Overloads Sub onEvent(ByVal eventObject As AllBinaryEventObject)
        End Sub

        Private Sub jimpl_InputMappingEventListenerInterface_onInputMappingEvent_1(ByVal jp0 As InputMappingEvent) Implements InputMappingEventListenerInterface.onInputMappingEvent
            Me.onInputMappingEvent(jp0)
        End Sub

        Private Sub jimpl_EventListenerInterface_onEvent_1(ByVal jp0 As AllBinaryEventObject) Implements EventListenerInterface.onEvent
            Me.onEvent(jp0)
        End Sub
    End Class

End Namespace

