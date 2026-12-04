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

    Public Class VirtualKeyboardAPI3
        Inherits VirtualKeyboard
        Implements VirtualKeyboardEventListenerInterface
        Public f_virtualKeyboard As Boolean
        Public f_activity As Activity
        Public f_showVirtualKeyboardRunnable As Runnable
        Public f_hideVirtualKeyboardRunnable As Runnable
        Public Shared f_MAX_API As Integer
        Public Shared f_MIN_API As Integer

        Shared Sub New()
            VirtualKeyboardAPI3.f_MAX_API = JInteger.f_MAX_VALUE
            VirtualKeyboardAPI3.f_MIN_API = 3
        End Sub
    

        Public Sub New(ByVal activity As Activity)
            MyBase.New()
        
        Me.f_activity = activity
        Me.f_showVirtualKeyboardRunnable = New ShowVirtualKeyboardRunnable(Me.f_activity)
        Me.f_hideVirtualKeyboardRunnable = New HideVirtualKeyboardRunnable(Me.f_activity)
        Dim virtualKeyboardEventHandler_ As VirtualKeyboardEventHandler = VirtualKeyboardEventHandler.getInstance()
        virtualKeyboardEventHandler_.removeAllListeners()
        virtualKeyboardEventHandler_.addListenerInterface(Me)
        End Sub
    

        Public Overloads Overrides Sub onEvent(ByVal eventObject As AllBinaryEventObject)
        ForcedLogUtil.log(EventStrings.getInstance().f_PERFORMANCE_MESSAGE, Me)
        End Sub
    

        Public Overloads Overrides Sub onVirtualKeyboardEvent(ByVal virtualKeyboardEvent_ As VirtualKeyboardEvent)
        Dim isShow As Object = CObj(virtualKeyboardEvent_.getSource())
        If JR.booleanValue(isShow) Then
            Me.showVirtualKeyboard()
        Else
            Me.hideVirtualKeyboard()
        End If
        End Sub
    

        Public Overloads Overrides Sub forceHide()
        Me.hideVirtualKeyboard()
        End Sub
    

        Public Overloads Overrides Sub hide()
        If Me.f_virtualKeyboard Then
            Me.forceHide()
        End If
        End Sub
    

        Public Overloads Sub showVirtualKeyboard()
        Me.f_activity.runOnUiThread(Me.f_showVirtualKeyboardRunnable)
        Me.f_virtualKeyboard = True
        End Sub
    

        Public Overloads Sub hideVirtualKeyboard()
        Me.f_activity.runOnUiThread(Me.f_hideVirtualKeyboardRunnable)
        Me.f_virtualKeyboard = False
        End Sub

        Private Sub jimpl_VirtualKeyboardEventListenerInterface_onVirtualKeyboardEvent_1(ByVal jp0 As VirtualKeyboardEvent) Implements VirtualKeyboardEventListenerInterface.onVirtualKeyboardEvent
            Me.onVirtualKeyboardEvent(jp0)
        End Sub

        Private Sub jimpl_EventListenerInterface_onEvent_1(ByVal jp0 As AllBinaryEventObject) Implements EventListenerInterface.onEvent
            Me.onEvent(jp0)
        End Sub
    End Class

End Namespace

