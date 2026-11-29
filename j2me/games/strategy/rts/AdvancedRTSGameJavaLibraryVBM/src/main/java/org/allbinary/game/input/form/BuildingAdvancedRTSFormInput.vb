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

    Public Class BuildingAdvancedRTSFormInput
        Inherits BuildingRTSFormInput
        Public f_atLeastOneHouseGameNotificationEvent As GameNotificationEvent
        Public f_BUILD_BUILDING_RTS_LAYER_EVENT As RTSLayerEvent

        Private Sub jfields_BuildingAdvancedRTSFormInput()
            Me.f_BUILD_BUILDING_RTS_LAYER_EVENT = New RTSLayerEvent(NullPathFindingLayer.f_NULL_PATH_FINDING_LAYER)
        End Sub
    

        Public Sub New(ByVal groupInterface As Group(), ByVal isUnitProducer As Boolean)
            MyBase.New(groupInterface, isUnitProducer)
            Me.jfields_BuildingAdvancedRTSFormInput()
        
        Dim basicColorFactory As BasicColorFactory = BasicColorFactory.getInstance()
        Me.f_atLeastOneHouseGameNotificationEvent = New GameNotificationEvent(Me, "Build At Least One House First", SmallIntegerSingletonFactory.getInstance().getAt(2), basicColorFactory.f_WHITE, BooleanFactory.getInstance().f_FALSE)
        End Sub
    

        Public Overloads Overrides Sub setAllBinaryGameLayerManager(ByVal allBinaryGameLayerManager As AllBinaryGameLayerManager)
        MyBase.setAllBinaryGameLayerManager(allBinaryGameLayerManager)
        Dim geographicMapCompositeInterface As GeographicMapCompositeInterface = CType(allBinaryGameLayerManager, GeographicMapCompositeInterface)
        Dim geographicMapInterface As BasicGeographicMap = geographicMapCompositeInterface.getGeographicMapInterface()(0)
        Me.f_atLeastOneHouseGameNotificationEvent.setBasicColorP(geographicMapInterface.getForegroundBasicColor())
        End Sub
    

        Public Overloads Overrides Function isPositionBlocked() As Boolean
        If DropCellPositionHistory.getInstance().isCellPositionWithDrop(Me.getSelectedGeographicCellPosition()) OrElse WaypointCellPositionHistory.getInstance().isCellPositionWithDrop(Me.getSelectedGeographicCellPosition()) Then
            Return True
        Else
            Return False
        End If
        End Function
    

        Public Overloads Overrides Function isBuildAttemptValid(ByVal rtsPlayerLayerInterface As RTSPlayerLayerInterface, ByVal layerInterface As RTSLayer) As Boolean
        Dim advancedRTSPlayerLayerInterface As AdvancedRTSPlayerLayerInterface = CType(rtsPlayerLayerInterface, AdvancedRTSPlayerLayerInterface)
        Dim advancedPlayerOwnedRTSLayers As AdvancedPlayerOwnedRTSLayers = advancedRTSPlayerLayerInterface.getAdvancedPlayerOwnedRTSLayers()
        Dim totalHouses As Integer = advancedPlayerOwnedRTSLayers.getHouseList().size()
        If (totalHouses < 1) AndAlso (JString.indexOf(layerInterface.getName(), " House") < 0) Then
            rtsPlayerLayerInterface.add(ErrorSound.getInstance())
            If Not (rtsPlayerLayerInterface.implmentsArtificialIntelligenceCompositeInterface()) Then
                GameNotificationEventHandler.getInstance().fireEvent(Me.f_atLeastOneHouseGameNotificationEvent)
            End If
            Return False
        End If
        Return MyBase.isBuildAttemptValid(rtsPlayerLayerInterface, layerInterface)
        End Function
    

        Public Overloads Overrides Sub add(ByVal rtsPlayerLayerInterface As RTSPlayerLayerInterface, ByVal layerManager As AllBinaryLayerManager, ByVal layerInterface As RTSLayer)
        Me.f_BUILD_BUILDING_RTS_LAYER_EVENT.setRtsLayer(layerInterface)
        BuildingEventHandler.getInstance().fireEvent(Me.f_BUILD_BUILDING_RTS_LAYER_EVENT)
        If (CType(rtsPlayerLayerInterface, AdvancedRTSPlayerLayerInterface)).isLocalPlayer() Then
            LocalPlayerBuildingEventHandler.getInstance().fireEvent(Me.f_BUILD_BUILDING_RTS_LAYER_EVENT)
        End If
        MyBase.add(rtsPlayerLayerInterface, layerManager, layerInterface)
        End Sub
    End Class

End Namespace

