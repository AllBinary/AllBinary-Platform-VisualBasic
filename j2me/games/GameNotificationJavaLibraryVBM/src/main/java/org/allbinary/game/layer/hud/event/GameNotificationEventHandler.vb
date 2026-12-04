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

    Public Class GameNotificationEventHandler
        Inherits BasicEventHandler
        Public f_enabled As Boolean
        Public Shared f_instance As GameNotificationEventHandler

        Shared Sub New()
            GameNotificationEventHandler.f_instance = New GameNotificationEventHandler()
        End Sub

        Private Sub jfields_GameNotificationEventHandler()
            Me.f_enabled = True
        End Sub
    

        Public Sub New()
            Me.jfields_GameNotificationEventHandler()
        End Sub
    

        Public Overloads Overrides Sub removeAllListeners()
        Dim eventListenerInterface_ As EventListenerInterface = NullEventListener.f_NULL_EVENT_LISTENER
        Dim list As BasicArrayList = Me.f_eventListenerInterfaceList
        If list.size() > 0 Then
            eventListenerInterface_ = CType(list.f_objectArray(0), EventListenerInterface)
        End If
        MyBase.removeAllListeners()
        If Not JR.same(eventListenerInterface_, NullEventListener.f_NULL_EVENT_LISTENER) Then
            Me.addListenerInterface(eventListenerInterface_)
        End If
        End Sub
    

        Public Shared Overloads Function getInstance() As GameNotificationEventHandler
        Return GameNotificationEventHandler.f_instance
        End Function
    

        Public Overloads Overrides Sub process(ByVal eventObject As AllBinaryEventObject, ByVal eventListenerInterface_ As EventListenerInterface)
        If Not (Me.f_enabled) Then
            Return
        End If
        Dim gameNotificationListenerInterface_ As GameNotificationListenerInterface = CType(eventListenerInterface_, GameNotificationListenerInterface)
        gameNotificationListenerInterface_.onGameNotificationEvent(CType(eventObject, GameNotificationEvent))
        End Sub
    End Class

End Namespace

