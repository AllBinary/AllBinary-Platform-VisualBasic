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

    Public Class MyGraphicItemEventService
        Public Shared f_listenerList As EventListenerList
        Public Shared f_DELETE As String
        Public Shared f_DESELECT As String
        Public Shared f_SELECT As String
        Public Shared f_DUPLICATE As String
        Public Shared f_ROTATE As String

        Shared Sub New()
            MyGraphicItemEventService.f_listenerList = New EventListenerList()
            MyGraphicItemEventService.f_DELETE = "delete"
            MyGraphicItemEventService.f_DESELECT = "deselect"
            MyGraphicItemEventService.f_SELECT = "select"
            MyGraphicItemEventService.f_DUPLICATE = "duplicate"
            MyGraphicItemEventService.f_ROTATE = "rotate"
        End Sub
    

        Public Sub New()
        End Sub
    

        Public Shared Overloads Sub addListener(ByVal listener As MyGraphicItemEventListener)
        MyGraphicItemEventService.f_listenerList.add(CType(CType(JR.getClass(listener), String), String), CType(listener, EventListener))
        End Sub
    

        Public Shared Overloads Sub removeListener(ByVal listener As MyGraphicItemEventListener)
        MyGraphicItemEventService.f_listenerList.remove(CType(CType(JR.getClass(listener), String), String), CType(listener, EventListener))
        End Sub
    

        Public Shared Overloads Sub fire(ByVal evt As MyGraphicItemEvent)
        Dim listeners As Object() = MyGraphicItemEventService.f_listenerList.getListenerList()
        If True Then
        Dim i As Integer = 0
        Do While i < listeners.Length
            If JR.same(listeners(i), JR.getClass(listeners(i + 1))) Then
                If JString.compareTo(evt.getCommand(), MyGraphicItemEventService.f_SELECT) = 0 Then
                    Call (CType(listeners(i + 1), MyGraphicItemEventListener)).highlight(evt)
                ElseIf JString.compareTo(evt.getCommand(), MyGraphicItemEventService.f_DESELECT) = 0 Then
                    Call (CType(listeners(i + 1), MyGraphicItemEventListener)).deselect(evt)
                ElseIf JString.compareTo(evt.getCommand(), MyGraphicItemEventService.f_DELETE) = 0 Then
                    Call (CType(listeners(i + 1), MyGraphicItemEventListener)).delete(evt)
                ElseIf JString.compareTo(evt.getCommand(), MyGraphicItemEventService.f_DUPLICATE) = 0 Then
                    Call (CType(listeners(i + 1), MyGraphicItemEventListener)).duplicate(evt)
                ElseIf JString.compareTo(evt.getCommand(), MyGraphicItemEventService.f_ROTATE) = 0 Then
                    Call (CType(listeners(i + 1), MyGraphicItemEventListener)).rotate(evt)
                End If
            End If
        jcontinue1:
            i = i + 2
        Loop
        End If
        jbreak1:
        End Sub
    End Class

End Namespace

