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
    

        Public Overridable Overloads Function getEfficiencyPerLevel(ByVal buildingLayer_ As BuildingLayer) As Integer
        Return (10000 \ buildingLayer_.getMaxLevel()) + (10000 Mod buildingLayer_.getMaxLevel())
        End Function
    

        Public Overridable Overloads Function getDamageFloaters(ByVal buildingLayer_ As BuildingLayer) As DamageFloaters
        Dim damageFloaters_ As DamageFloaters = DamageFloaters.getInstance()
        If Features.getInstance().isFeature(GameFeatureFactory.getInstance().f_DAMAGE_FLOATERS) Then
            damageFloaters_ = New PtsDamageFloaters(buildingLayer_)
            Me.f_damageFloatersPaintableInterface = damageFloaters_
        Else
            damageFloaters_ = New DamageFloaters()
        End If
        Return damageFloaters_
        End Function
    

        Public Overridable Overloads Function getHealthBar(ByVal buildingLayer_ As BuildingLayer) As Paintable
        Dim healthBar_ As Paintable = NullPaintable.getInstance()
        If Features.getInstance().isFeature(GameFeatureFactory.getInstance().f_HEALTH_BARS) Then
            healthBar_ = New HealthBar(buildingLayer_, buildingLayer_.getHealthInterface(), New HealthBarTwodAnimation(CType(buildingLayer_, AllBinaryLayer), BasicHudFactory.getInstance().f_BOTTOMLEFT), -1)
        End If
        Return healthBar_
        End Function
    

        Public Overridable Overloads Function getHashtable() As ABHashtable
        Return StdUtil.getInstance().createHashtable()
        End Function
    

        Public Overridable Overloads Function getTrackingEvent(ByVal buildingLayer_ As BuildingLayer) As TrackingEvent
        Return New TrackingEvent(buildingLayer_)
        End Function
    End Class

End Namespace

