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

    Public Class BuildingEventHandler
        Inherits BasicEventHandler
        Public Shared f_eventHandler As BuildingEventHandler

        Shared Sub New()
            BuildingEventHandler.f_eventHandler = New BuildingEventHandler()
        End Sub
    

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance() As BuildingEventHandler
        Return BuildingEventHandler.f_eventHandler
        End Function
    

        Public Overloads Overrides Sub process(ByVal eventObject As AllBinaryEventObject, ByVal eventListenerInterface_ As EventListenerInterface)
        Dim buildingEventListenerInterface_ As BuildingEventListenerInterface = (CType(eventListenerInterface_, BuildingEventListenerInterface))
        buildingEventListenerInterface_.onBuildingEvent(CType(eventObject, RTSLayerEvent))
        End Sub
    End Class

End Namespace

