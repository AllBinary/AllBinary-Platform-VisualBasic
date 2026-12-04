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

    Public Class SimulatedBuildingPropertiesFactory
        Inherits BuildingPropertiesFactory
        Public Shared f_instanceC As SimulatedBuildingPropertiesFactory

        Shared Sub New()
            SimulatedBuildingPropertiesFactory.f_instanceC = New SimulatedBuildingPropertiesFactory()
        End Sub

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance() As SimulatedBuildingPropertiesFactory
        Return SimulatedBuildingPropertiesFactory.f_instanceC
        End Function
    

        Public Overloads Overrides Function getEfficiencyPerLevel(ByVal buildingLayer_ As BuildingLayer) As Integer
        Return 0
        End Function
    

        Public Overloads Overrides Function getDamageFloaters(ByVal buildingLayer_ As BuildingLayer) As DamageFloaters
        Dim damageFloaters_ As DamageFloaters = DamageFloaters.getInstance()
        Me.f_damageFloatersPaintableInterface = damageFloaters_
        Return damageFloaters_
        End Function
    

        Public Overloads Overrides Function getHealthBar(ByVal buildingLayer_ As BuildingLayer) As Paintable
        Return NullPaintable.getInstance()
        End Function
    

        Public Overloads Overrides Function getHashtable() As ABHashtable
        Return StdUtil.getInstance().f_NULL_TABLE
        End Function
    

        Public Overloads Overrides Function getTrackingEvent(ByVal buildingLayer_ As BuildingLayer) As TrackingEvent
        Return New TrackingEvent(TrackingEventHandler.getInstance())
        End Function
    End Class

End Namespace

