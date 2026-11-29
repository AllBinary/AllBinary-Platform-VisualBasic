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

    Public Class BuildingPropertiesFactory
        Public f_damageFloatersPaintableInterface As Paintable
        Public Shared f_instance As BuildingPropertiesFactory

        Shared Sub New()
            BuildingPropertiesFactory.f_instance = New BuildingPropertiesFactory()
        End Sub

        Public Sub New()
            Me.jfields_BuildingPropertiesFactory()
        End Sub

        Private Sub jfields_BuildingPropertiesFactory()
            Me.f_damageFloatersPaintableInterface = NullPaintable.getInstance()
        End Sub
    

        Public Shared Overloads Function getInstance() As BuildingPropertiesFactory
        Return BuildingPropertiesFactory.f_instance
        End Function
    

        Public Overridable Overloads Function getEfficiencyPerLevel(ByVal buildingLayer As BuildingLayer) As Integer
        Return (10000 \ buildingLayer.getMaxLevel()) + (10000 Mod buildingLayer.getMaxLevel())
        End Function
    

        Public Overridable Overloads Function getDamageFloaters(ByVal buildingLayer As BuildingLayer) As DamageFloaters
        Dim damageFloaters As DamageFloaters = DamageFloaters.getInstance()
        If Features.getInstance().isFeature(GameFeatureFactory.getInstance().f_DAMAGE_FLOATERS) Then
            damageFloaters = New PtsDamageFloaters(buildingLayer)
            Me.f_damageFloatersPaintableInterface = damageFloaters
        Else
            damageFloaters = New DamageFloaters()
        End If
        Return damageFloaters
        End Function
    

        Public Overridable Overloads Function getHealthBar(ByVal buildingLayer As BuildingLayer) As Paintable
        Dim healthBar As Paintable = NullPaintable.getInstance()
        If Features.getInstance().isFeature(GameFeatureFactory.getInstance().f_HEALTH_BARS) Then
            healthBar = New HealthBar(buildingLayer, buildingLayer.getHealthInterface(), New HealthBarTwodAnimation(CType(buildingLayer, AllBinaryLayer), BasicHudFactory.getInstance().f_BOTTOMLEFT), -1)
        End If
        Return healthBar
        End Function
    

        Public Overridable Overloads Function getHashtable() As ABHashtable
        Return StdUtil.getInstance().createHashtable()
        End Function
    

        Public Overridable Overloads Function getTrackingEvent(ByVal buildingLayer As BuildingLayer) As TrackingEvent
        Return New TrackingEvent(buildingLayer)
        End Function
    End Class

End Namespace

