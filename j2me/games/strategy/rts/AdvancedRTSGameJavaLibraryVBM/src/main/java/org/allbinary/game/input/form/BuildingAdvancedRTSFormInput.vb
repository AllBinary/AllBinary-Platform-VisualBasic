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
    

        Public Sub New(ByVal groupInterface_ As Group(), ByVal isUnitProducer As Boolean)
            MyBase.New(groupInterface_, isUnitProducer)
            Me.jfields_BuildingAdvancedRTSFormInput()
        
        Dim basicColorFactory_ As BasicColorFactory = BasicColorFactory.getInstance()
        Me.f_atLeastOneHouseGameNotificationEvent = New GameNotificationEvent(Me, "Build At Least One House First", SmallIntegerSingletonFactory.getInstance().getAt(2), basicColorFactory_.f_WHITE, BooleanFactory.getInstance().f_FALSE)
        End Sub
    

        Public Overloads Overrides Sub setAllBinaryGameLayerManager(ByVal allBinaryGameLayerManager_ As AllBinaryGameLayerManager)
        MyBase.setAllBinaryGameLayerManager(allBinaryGameLayerManager_)
        Dim geographicMapCompositeInterface_ As GeographicMapCompositeInterface = CType(allBinaryGameLayerManager_, GeographicMapCompositeInterface)
        Dim geographicMapInterface_ As BasicGeographicMap = geographicMapCompositeInterface_.getGeographicMapInterface()(0)
        Me.f_atLeastOneHouseGameNotificationEvent.setBasicColorP(geographicMapInterface_.getForegroundBasicColor())
        End Sub
    

        Public Overloads Overrides Function isPositionBlocked() As Boolean
        If DropCellPositionHistory.getInstance().isCellPositionWithDrop(Me.getSelectedGeographicCellPosition()) OrElse WaypointCellPositionHistory.getInstance().isCellPositionWithDrop(Me.getSelectedGeographicCellPosition()) Then
            Return True
        Else
            Return False
        End If
        End Function
    

        Public Overloads Overrides Function isBuildAttemptValid(ByVal rtsPlayerLayerInterface_ As RTSPlayerLayerInterface, ByVal layerInterface_ As RTSLayer) As Boolean
        Dim advancedRTSPlayerLayerInterface_ As AdvancedRTSPlayerLayerInterface = CType(rtsPlayerLayerInterface_, AdvancedRTSPlayerLayerInterface)
        Dim advancedPlayerOwnedRTSLayers_ As AdvancedPlayerOwnedRTSLayers = advancedRTSPlayerLayerInterface_.getAdvancedPlayerOwnedRTSLayers()
        Dim totalHouses As Integer = advancedPlayerOwnedRTSLayers_.getHouseList().size()
        If (totalHouses < 1) AndAlso (JString.indexOf(layerInterface_.getName(), " House") < 0) Then
            rtsPlayerLayerInterface_.add(ErrorSound.getInstance())
            If Not (rtsPlayerLayerInterface_.implmentsArtificialIntelligenceCompositeInterface()) Then
                GameNotificationEventHandler.getInstance().fireEvent(Me.f_atLeastOneHouseGameNotificationEvent)
            End If
            Return False
        End If
        Return MyBase.isBuildAttemptValid(rtsPlayerLayerInterface_, layerInterface_)
        End Function
    

        Public Overloads Overrides Sub add(ByVal rtsPlayerLayerInterface_ As RTSPlayerLayerInterface, ByVal layerManager_ As AllBinaryLayerManager, ByVal layerInterface_ As RTSLayer)
        Me.f_BUILD_BUILDING_RTS_LAYER_EVENT.setRtsLayer(layerInterface_)
        BuildingEventHandler.getInstance().fireEvent(Me.f_BUILD_BUILDING_RTS_LAYER_EVENT)
        If (CType(rtsPlayerLayerInterface_, AdvancedRTSPlayerLayerInterface)).isLocalPlayer() Then
            LocalPlayerBuildingEventHandler.getInstance().fireEvent(Me.f_BUILD_BUILDING_RTS_LAYER_EVENT)
        End If
        MyBase.add(rtsPlayerLayerInterface_, layerManager_, layerInterface_)
        End Sub
    End Class

End Namespace

