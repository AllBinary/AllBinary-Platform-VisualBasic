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

    Public Class VirtualKeyboardAPI1
        Inherits VirtualKeyboard
        Implements VirtualKeyboardEventListenerInterface
        Public Shared f_MIN_API As Integer
        Public Shared f_MAX_API As Integer

        Shared Sub New()
            VirtualKeyboardAPI1.f_MIN_API = 1
            VirtualKeyboardAPI1.f_MAX_API = 2
        End Sub
    

        Public Sub New(ByVal activity As Activity)
        End Sub
    

        Public Overloads Overrides Sub onVirtualKeyboardEvent(ByVal virtualKeyboardEvent_ As VirtualKeyboardEvent)
        MyBase.onVirtualKeyboardEvent(virtualKeyboardEvent_)
        End Sub
    

        Public Overloads Overrides Sub onEvent(ByVal eventObject As AllBinaryEventObject)
        MyBase.onEvent(eventObject)
        End Sub

        Private Sub jimpl_VirtualKeyboardEventListenerInterface_onVirtualKeyboardEvent_1(ByVal jp0 As VirtualKeyboardEvent) Implements VirtualKeyboardEventListenerInterface.onVirtualKeyboardEvent
            Me.onVirtualKeyboardEvent(jp0)
        End Sub

        Private Sub jimpl_EventListenerInterface_onEvent_1(ByVal jp0 As AllBinaryEventObject) Implements EventListenerInterface.onEvent
            Me.onEvent(jp0)
        End Sub
    End Class

End Namespace

