' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2006 AllBinary 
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

    Public Class WaypointEventHandlerFactory
        Public Shared f_eventHandlerArray As WaypointEventHandler()

        Shared Sub New()
            WaypointEventHandlerFactory.f_eventHandlerArray = New WaypointEventHandler() {New WaypointEventHandler(), New WaypointEventHandler(), New WaypointEventHandler(), New WaypointEventHandler(), New WaypointEventHandler(), New WaypointEventHandler(), New WaypointEventHandler(), New WaypointEventHandler(), New WaypointEventHandler(), New WaypointEventHandler()}
        End Sub

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance(ByVal groupInterface_ As Group) As WaypointEventHandler
        Dim groupId As Integer = CInt(groupInterface_.getGroupId())
        Return WaypointEventHandlerFactory.f_eventHandlerArray(groupId)
        End Function
    

        Public Shared Overloads Sub removeAll()
        If True Then
        Dim index As Integer = WaypointEventHandlerFactory.f_eventHandlerArray.Length - 1
        Do While index >= 0
            WaypointEventHandlerFactory.f_eventHandlerArray(index).removeAllListeners()
        jcontinue1:
            index -= 1
        Loop
        End If
        jbreak1:
        End Sub
    End Class

End Namespace

