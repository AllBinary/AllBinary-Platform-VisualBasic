' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2002 AllBinary 
'  
' By agreeing to this license you and any business entity you represent are 
' legally bound to the AllBinary Open License Version 1 legal agreement. 
'  
' You may obtain the AllBinary Open License Version 1 legal agreement from 
' AllBinary or the root directory of AllBinary's AllBinary Platform repository. 
'  
' Created By: Travis Berthelot  
Namespace AllBinary

    Public Class WaypointEventHandler
        Inherits BasicEventHandler
    

        Public Sub New()
        End Sub
    

        Public Overloads Overrides Sub process(ByVal eventObject As AllBinaryEventObject, ByVal eventListenerInterface_ As EventListenerInterface)
        Dim waypointEventListenerInterface_ As WaypointEventListenerInterface = (CType(eventListenerInterface_, WaypointEventListenerInterface))
        waypointEventListenerInterface_.onWaypointEvent(CType(eventObject, RTSLayerEvent))
        End Sub
    End Class

End Namespace

