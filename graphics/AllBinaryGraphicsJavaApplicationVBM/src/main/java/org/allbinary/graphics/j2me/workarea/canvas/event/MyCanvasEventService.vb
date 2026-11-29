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

    Public Class MyCanvasEventService
        Public Shared f_listenerList As EventListenerList
        Public Shared f_DELETE As String
        Public Shared f_DUPLICATE As String
        Public Shared f_SELECT As String
        Public Shared f_ROTATE As String
        Public Shared f_EXPLODE As String
        Public Shared f_AUTOEXPLODE As String
        Public Shared f_CENTER As String

        Shared Sub New()
            MyCanvasEventService.f_listenerList = New EventListenerList()
            MyCanvasEventService.f_DELETE = "delete"
            MyCanvasEventService.f_DUPLICATE = "duplicate"
            MyCanvasEventService.f_SELECT = "select"
            MyCanvasEventService.f_ROTATE = "rotate"
            MyCanvasEventService.f_EXPLODE = "explode"
            MyCanvasEventService.f_AUTOEXPLODE = "autoExplode"
            MyCanvasEventService.f_CENTER = "center"
        End Sub
    

        Public Sub New()
        End Sub
    

        Public Shared Overloads Sub addListener(ByVal listener As MyCanvasEventListener)
        MyCanvasEventService.f_listenerList.add(CType(CType(JR.getClass(listener), String), String), CType(listener, EventListener))
        End Sub
    

        Public Shared Overloads Sub removeListener(ByVal listener As MyCanvasEventListener)
        MyCanvasEventService.f_listenerList.remove(CType(CType(JR.getClass(listener), String), String), CType(listener, EventListener))
        End Sub
    

        Public Shared Overloads Sub fire(ByVal evt As MyCanvasEvent)
        Dim listeners As Object() = MyCanvasEventService.f_listenerList.getListenerList()
        If True Then
        Dim i As Integer = 0
        Do While i < listeners.Length
            If JR.same(listeners(i), JR.getClass(listeners(i + 1))) Then
                If JString.compareTo(evt.getCommand(), MyCanvasEventService.f_DELETE) = 0 Then
                    Call (CType(listeners(i + 1), MyCanvasEventListener)).delete(evt)
                ElseIf JString.compareTo(evt.getCommand(), MyCanvasEventService.f_DUPLICATE) = 0 Then
                    Call (CType(listeners(i + 1), MyCanvasEventListener)).duplicate(evt)
                ElseIf JString.compareTo(evt.getCommand(), MyCanvasEventService.f_SELECT) = 0 Then
                    Call (CType(listeners(i + 1), MyCanvasEventListener)).[select](evt)
                ElseIf JString.compareTo(evt.getCommand(), MyCanvasEventService.f_ROTATE) = 0 Then
                    Call (CType(listeners(i + 1), MyCanvasEventListener)).rotate(evt)
                ElseIf JString.compareTo(evt.getCommand(), MyCanvasEventService.f_EXPLODE) = 0 Then
                    Call (CType(listeners(i + 1), MyCanvasEventListener)).explode(evt)
                ElseIf JString.compareTo(evt.getCommand(), MyCanvasEventService.f_AUTOEXPLODE) = 0 Then
                    Call (CType(listeners(i + 1), MyCanvasEventListener)).autoExplode(evt)
                ElseIf JString.compareTo(evt.getCommand(), MyCanvasEventService.f_CENTER) = 0 Then
                    Call (CType(listeners(i + 1), MyCanvasEventListener)).center(evt)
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

