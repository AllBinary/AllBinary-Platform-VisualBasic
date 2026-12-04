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

    Public Class AdvancedPlayerOwnedRTSLayers
        Inherits PlayerOwnedRTSLayers
        Public f_unitsList As BasicArrayList
        Public f_waypointsList As BasicArrayList
        Public f_buildingList As BasicArrayList
        Public f_baseList As BasicArrayList
        Public f_garrisonList As BasicArrayList
        Public f_houseList As BasicArrayList
        Public f_labList As BasicArrayList
        Public f_factoryList As BasicArrayList

        Public Sub New()
            Me.jfields_AdvancedPlayerOwnedRTSLayers()
        End Sub

        Private Sub jfields_AdvancedPlayerOwnedRTSLayers()
            Me.f_unitsList = New BasicArrayListD()
            Me.f_waypointsList = New BasicArrayListD()
            Me.f_buildingList = New BasicArrayListD()
            Me.f_baseList = New BasicArrayListD()
            Me.f_garrisonList = New BasicArrayListD()
            Me.f_houseList = New BasicArrayListD()
            Me.f_labList = New BasicArrayListD()
            Me.f_factoryList = New BasicArrayListD()
        End Sub
    

        Public Overridable Overloads Sub addUnit(ByVal rtsLayer_ As RTSLayer)
        Me.f_unitsList.add(rtsLayer_)
        Me.f_rtsLayerList.add(rtsLayer_)
        End Sub
    

        Public Overridable Overloads Sub addWaypoint(ByVal rtsLayer_ As RTSLayer)
        Me.f_waypointsList.add(rtsLayer_)
        Me.f_rtsLayerList.add(rtsLayer_)
        End Sub
    

        Public Overridable Overloads Sub addBase(ByVal rtsLayer_ As RTSLayer)
        Me.f_baseList.add(rtsLayer_)
        Me.f_buildingList.add(rtsLayer_)
        Me.f_rtsLayerList.add(rtsLayer_)
        End Sub
    

        Public Overridable Overloads Sub addGarrison(ByVal rtsLayer_ As RTSLayer)
        Me.f_garrisonList.add(rtsLayer_)
        Me.f_buildingList.add(rtsLayer_)
        Me.f_rtsLayerList.add(rtsLayer_)
        End Sub
    

        Public Overridable Overloads Sub addHouse(ByVal rtsLayer_ As RTSLayer)
        Me.f_houseList.add(rtsLayer_)
        Me.f_buildingList.add(rtsLayer_)
        Me.f_rtsLayerList.add(rtsLayer_)
        End Sub
    

        Public Overridable Overloads Sub addLab(ByVal rtsLayer_ As RTSLayer)
        Me.f_labList.add(rtsLayer_)
        Me.f_buildingList.add(rtsLayer_)
        Me.f_rtsLayerList.add(rtsLayer_)
        End Sub
    

        Public Overridable Overloads Sub addFactory(ByVal rtsLayer_ As RTSLayer)
        Me.f_factoryList.add(rtsLayer_)
        Me.f_buildingList.add(rtsLayer_)
        Me.f_rtsLayerList.add(rtsLayer_)
        End Sub
    

        Public Overridable Overloads Sub removeUnit(ByVal gameLayer As AllBinaryGameLayer)
        Me.f_unitsList.remove(gameLayer)
        Me.f_rtsLayerList.remove(gameLayer)
        End Sub
    

        Public Overridable Overloads Sub removeWaypoint(ByVal gameLayer As AllBinaryGameLayer)
        Me.f_waypointsList.remove(gameLayer)
        Me.f_rtsLayerList.remove(gameLayer)
        End Sub
    

        Public Overridable Overloads Function getUnitsList() As BasicArrayList
        Return Me.f_unitsList
        End Function
    

        Public Overridable Overloads Function getWaypointsList() As BasicArrayList
        Return Me.f_waypointsList
        End Function
    

        Public Overridable Overloads Function getBaseList() As BasicArrayList
        Return Me.f_baseList
        End Function
    

        Public Overridable Overloads Function getGarrisonList() As BasicArrayList
        Return Me.f_garrisonList
        End Function
    

        Public Overridable Overloads Function getHouseList() As BasicArrayList
        Return Me.f_houseList
        End Function
    

        Public Overridable Overloads Function getLabList() As BasicArrayList
        Return Me.f_labList
        End Function
    

        Public Overridable Overloads Function getFactoryList() As BasicArrayList
        Return Me.f_factoryList
        End Function
    

        Public Overridable Overloads Function getTotalBuildings() As Integer
        Return (((Me.f_baseList.size() + Me.f_garrisonList.size()) + Me.f_houseList.size()) + Me.f_labList.size()) + Me.f_factoryList.size()
        End Function
    

        Public Overridable Overloads Sub removeBuilding(ByVal layerInterface_ As AllBinaryGameLayer)
        Me.f_buildingList.add(layerInterface_)
        If Me.getBaseList().remove(layerInterface_) Then
            Me.f_rtsLayerList.remove(layerInterface_)
        ElseIf Me.getFactoryList().remove(layerInterface_) Then
            Me.f_rtsLayerList.remove(layerInterface_)
        ElseIf Me.getGarrisonList().remove(layerInterface_) Then
            Me.f_rtsLayerList.remove(layerInterface_)
        ElseIf Me.getLabList().remove(layerInterface_) Then
            Me.f_rtsLayerList.remove(layerInterface_)
        ElseIf Me.getHouseList().remove(layerInterface_) Then
            Me.f_rtsLayerList.remove(layerInterface_)
        End If
        End Sub
    

        Public Overrides Function ToString() As String
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append(MyBase.ToString())
        stringBuffer.append(" Bases: ")
        stringBuffer.appendint(Me.getBaseList().size())
        stringBuffer.append(" Factory: ")
        stringBuffer.appendint(Me.getFactoryList().size())
        stringBuffer.append(" Garrison: ")
        stringBuffer.appendint(Me.getGarrisonList().size())
        stringBuffer.append(" Labs: ")
        stringBuffer.appendint(Me.getLabList().size())
        stringBuffer.append(" Houses: ")
        stringBuffer.appendint(Me.getHouseList().size())
        stringBuffer.append(" Waypoints: ")
        stringBuffer.appendint(Me.getWaypointsList().size())
        stringBuffer.append(" Units: ")
        stringBuffer.appendint(Me.getUnitsList().size())
        Return JR.toString(stringBuffer)
        End Function
    

        Public Overridable Overloads Function getBuildingList() As BasicArrayList
        Return Me.f_buildingList
        End Function
    End Class

End Namespace

