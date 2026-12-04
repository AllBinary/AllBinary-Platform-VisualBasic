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

    Public Class NullRTSLayer
        Inherits NullPathFindingLayer
        Implements RTSPlayerLayerInterface
        Public Shared f_NULL_RTS_LAYER As NullRTSLayer

        Shared Sub New()
            NullRTSLayer.f_NULL_RTS_LAYER = New NullRTSLayer()
        End Sub

        Public Sub New()
        End Sub
    

        Public Overloads Overrides Function getName() As String
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Sub processInput(ByVal layerManager_ As AllBinaryLayerManager)
        Throw JR.toThrow(New JRuntimeException())
        End Sub
    

        Public Overridable Overloads Sub initInputProcessors()
        Throw JR.toThrow(New JRuntimeException())
        End Sub
    

        Public Overridable Overloads Function getGameNotificationHud() As GameNotificationHud
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Function getCurrentScrollSelectionForm() As ScrollSelectionForm
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Sub setCurrentScrollSelectionForm(ByVal currentScrollSelectionForm As ScrollSelectionForm)
        Throw JR.toThrow(New JRuntimeException())
        End Sub
    

        Public Overridable Overloads Function getBuildingScrollSelectionForm() As ScrollSelectionForm
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Function getPlayerGameInput() As PlayerGameInput
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Sub onEvent(ByVal eventObject As AllBinaryEventObject)
        Throw JR.toThrow(New JRuntimeException())
        End Sub
    

        Public Overridable Overloads Sub onDestroyed(ByVal destroyedEvent_ As DestroyedEvent)
        Throw JR.toThrow(New JRuntimeException())
        End Sub
    

        Public Overridable Overloads Sub processTick(ByVal allBinaryLayerManager_ As AllBinaryLayerManager)
        Throw JR.toThrow(New JRuntimeException())
        End Sub
    

        Public Overridable Overloads Function getCapital() As Capital
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Function getRTSFormInput() As RTSFormInput
        Return NullRTSFormInputFactory.getInstance()
        End Function
    

        Public Overridable Overloads Sub add(ByVal sound_ As Sound)
        Throw JR.toThrow(New JRuntimeException())
        End Sub
    

        Public Overridable Overloads Function getPlayerOwnedRTSLayers() As PlayerOwnedRTSLayers
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Function implmentsArtificialIntelligenceCompositeInterface() As Boolean
        Throw JR.toThrow(New JRuntimeException())
        End Function

        Private Function jimpl_RTSPlayerLayerInterface_getCapital_1() As Capital Implements RTSPlayerLayerInterface.getCapital
            Return Me.getCapital()
        End Function

        Private Function jimpl_RTSPlayerLayerInterface_getRTSFormInput_2() As RTSFormInput Implements RTSPlayerLayerInterface.getRTSFormInput
            Return Me.getRTSFormInput()
        End Function

        Private Sub jimpl_RTSPlayerLayerInterface_add_3(ByVal jp0 As Sound) Implements RTSPlayerLayerInterface.add
            Me.add(jp0)
        End Sub

        Private Function jimpl_RTSPlayerLayerInterface_getPlayerOwnedRTSLayers_4() As PlayerOwnedRTSLayers Implements RTSPlayerLayerInterface.getPlayerOwnedRTSLayers
            Return Me.getPlayerOwnedRTSLayers()
        End Function

        Private Function jimpl_RTSPlayerLayerInterface_implmentsArtificialIntelligenceCompositeInterface_5() As Boolean Implements RTSPlayerLayerInterface.implmentsArtificialIntelligenceCompositeInterface
            Return Me.implmentsArtificialIntelligenceCompositeInterface()
        End Function

        Private Function jimpl_GameNotificationHudCompositeInterface_getGameNotificationHud_1() As GameNotificationHud Implements GameNotificationHudCompositeInterface.getGameNotificationHud
            Return Me.getGameNotificationHud()
        End Function

        Private Function jimpl_BuildMenuCompositeInterface_getCurrentScrollSelectionForm_1() As ScrollSelectionForm Implements BuildMenuCompositeInterface.getCurrentScrollSelectionForm
            Return Me.getCurrentScrollSelectionForm()
        End Function

        Private Sub jimpl_BuildMenuCompositeInterface_setCurrentScrollSelectionForm_2(ByVal jp0 As ScrollSelectionForm) Implements BuildMenuCompositeInterface.setCurrentScrollSelectionForm
            Me.setCurrentScrollSelectionForm(jp0)
        End Sub

        Private Function jimpl_BuildMenuCompositeInterface_getBuildingScrollSelectionForm_3() As ScrollSelectionForm Implements BuildMenuCompositeInterface.getBuildingScrollSelectionForm
            Return Me.getBuildingScrollSelectionForm()
        End Function

        Private Function jimpl_PlayerGameInputCompositeInterface_getPlayerGameInput_1() As PlayerGameInput Implements PlayerGameInputCompositeInterface.getPlayerGameInput
            Return Me.getPlayerGameInput()
        End Function

        Private Sub jimpl_DestroyedEventListenerInterface_onDestroyed_1(ByVal jp0 As DestroyedEvent) Implements DestroyedEventListenerInterface.onDestroyed
            Me.onDestroyed(jp0)
        End Sub

        Private Sub jimpl_TickableInterface_processTick_1(ByVal jp0 As AllBinaryLayerManager) Implements TickableInterface.processTick
            Me.processTick(jp0)
        End Sub

        Private Function jimpl_PathFindingLayerInterface_getEndGeographicMapCellPositionList_1() As BasicArrayList Implements PathFindingLayerInterface.getEndGeographicMapCellPositionList
            Return Me.getEndGeographicMapCellPositionList()
        End Function

        Private Function jimpl_PathFindingLayerInterface_shouldHandleStartSameAsEnd_2() As Boolean Implements PathFindingLayerInterface.shouldHandleStartSameAsEnd
            Return Me.shouldHandleStartSameAsEnd()
        End Function

        Private Function jimpl_PathFindingLayerInterface_getGeographicMapCellPositionArea_3() As GeographicMapCellPositionAreaBase Implements PathFindingLayerInterface.getGeographicMapCellPositionArea
            Return Me.getGeographicMapCellPositionArea()
        End Function

        Private Function jimpl_PathFindingLayerInterface_getHudPaintable_4() As SelectionHudPaintable Implements PathFindingLayerInterface.getHudPaintable
            Return Me.getHudPaintable()
        End Function

        Private Sub jimpl_PathFindingLayerInterface_handleCost_5(ByVal jp0 As PathFindingLayerInterface) Implements PathFindingLayerInterface.handleCost
            Me.handleCost(jp0)
        End Sub

        Private Function jimpl_PathFindingLayerInterface_getParentLayer_6() As PathFindingLayerInterface Implements PathFindingLayerInterface.getParentLayer
            Return Me.getParentLayer()
        End Function

        Private Function jimpl_PathFindingLayerInterface_getRTSLayer2LogHelper_7() As RTSLayer2LogHelper Implements PathFindingLayerInterface.getRTSLayer2LogHelper
            Return Me.getRTSLayer2LogHelper()
        End Function

        Private Sub jimpl_PathFindingLayerInterface_setTarget_8(ByVal jp0 As PathFindingLayerInterface) Implements PathFindingLayerInterface.setTarget
            Me.setTarget(jp0)
        End Sub

        Private Sub jimpl_GameInputInterface_processInput_1(ByVal jp0 As AllBinaryLayerManager) Implements GameInputInterface.processInput
            Me.processInput(jp0)
        End Sub

        Private Sub jimpl_GameInputInterface_initInputProcessors_2() Implements GameInputInterface.initInputProcessors
            Me.initInputProcessors()
        End Sub

        Private Sub jimpl_EventListenerInterface_onEvent_1(ByVal jp0 As AllBinaryEventObject) Implements EventListenerInterface.onEvent
            Me.onEvent(jp0)
        End Sub

        Private Function jimpl_NamedInterface_getName_1() As String Implements NamedInterface.getName
            Return Me.getName()
        End Function

        Private Sub jimpl_WaypointLayerInterface_init_1(ByVal jp0 As GeographicMapCellHistory, ByVal jp1 As BasicArrayList) Implements WaypointLayerInterface.init
            Me.init(jp0, jp1)
        End Sub

        Private Function jimpl_WaypointLayerInterface_getMoveOutOfBuildAreaPath_2(ByVal jp0 As GeographicMapCellPosition) As BasicArrayList Implements WaypointLayerInterface.getMoveOutOfBuildAreaPath
            Return Me.getMoveOutOfBuildAreaPath(jp0)
        End Function

        Private Sub jimpl_WaypointLayerInterface_setClosestGeographicMapCellHistory_3(ByVal jp0 As BasicArrayList) Implements WaypointLayerInterface.setClosestGeographicMapCellHistory
            Me.setClosestGeographicMapCellHistory(jp0)
        End Sub

        Private Sub jimpl_WaypointLayerInterface_teleportTo_4(ByVal jp0 As GeographicMapCellPosition) Implements WaypointLayerInterface.teleportTo
            Me.teleportTo(jp0)
        End Sub

        Private Sub jimpl_WaypointLayerInterface_setLoad_5(ByVal jp0 As Integer) Implements WaypointLayerInterface.setLoad
            Me.setLoad(jp0)
        End Sub

        Private Function jimpl_WaypointLayerInterface_getSurroundingGeographicMapCellPositionList_6() As BasicArrayList Implements WaypointLayerInterface.getSurroundingGeographicMapCellPositionList
            Return Me.getSurroundingGeographicMapCellPositionList()
        End Function

        Private Function jimpl_WaypointLayerInterface_isSelected_7() As Boolean Implements WaypointLayerInterface.isSelected
            Return Me.isSelected()
        End Function

        Private Function jimpl_WaypointLayerInterface_shouldAddWaypointFromBuilding_8() As Boolean Implements WaypointLayerInterface.shouldAddWaypointFromBuilding
            Return Me.shouldAddWaypointFromBuilding()
        End Function

        Private Function jimpl_WaypointLayerInterface_isShowMoreCaptionStates_9() As Boolean Implements WaypointLayerInterface.isShowMoreCaptionStates
            Return Me.isShowMoreCaptionStates()
        End Function

        Private Sub jimpl_WaypointLayerInterface_trackTo_10(ByVal jp0 As String) Implements WaypointLayerInterface.trackTo
            Me.trackTo(jp0)
        End Sub

        Private Sub jimpl_WaypointLayerInterface_trackToDXY_11(ByVal jp0 As Integer, ByVal jp1 As Integer) Implements WaypointLayerInterface.trackToDXY
            Me.trackToDXY(jp0, jp1)
        End Sub

        Private Function jimpl_WaypointLayerInterface_buildingChase_12(ByVal jp0 As AllBinaryLayer, ByVal jp1 As GeographicMapCellPosition) As Boolean Implements WaypointLayerInterface.buildingChase
            Return Me.buildingChase(jp0, jp1)
        End Function

        Private Function jimpl_WaypointLayerInterface_getTrackingEvent_13() As TrackingEvent Implements WaypointLayerInterface.getTrackingEvent
            Return Me.getTrackingEvent()
        End Function

        Private Sub jimpl_WaypointLayerInterface_allStop_14() Implements WaypointLayerInterface.allStop
            Me.allStop()
        End Sub

        Private Function jimpl_WaypointLayerInterface_isWaypointListEmptyOrOnlyTargets_15() As Boolean Implements WaypointLayerInterface.isWaypointListEmptyOrOnlyTargets
            Return Me.isWaypointListEmptyOrOnlyTargets()
        End Function

        Private Function jimpl_WaypointLayerInterface_getCurrentGeographicMapCellPosition_16() As GeographicMapCellPosition Implements WaypointLayerInterface.getCurrentGeographicMapCellPosition
            Return Me.getCurrentGeographicMapCellPosition()
        End Function

        Private Function jimpl_WaypointLayerInterface_getTopLeftGeographicMapCellPosition_17() As GeographicMapCellPosition Implements WaypointLayerInterface.getTopLeftGeographicMapCellPosition
            Return Me.getTopLeftGeographicMapCellPosition()
        End Function

        Private Function jimpl_WaypointLayerInterface_getCaptionAnimationHelper_18() As CaptionAnimationHelperBase Implements WaypointLayerInterface.getCaptionAnimationHelper
            Return Me.getCaptionAnimationHelper()
        End Function

        Private Function jimpl_WaypointLayerInterface_getWaypointBehavior_19() As WaypointBehaviorBase Implements WaypointLayerInterface.getWaypointBehavior
            Return Me.getWaypointBehavior()
        End Function

        Private Function jimpl_WaypointLayerInterface_getWaypointLogHelper_20() As WaypointLogHelper Implements WaypointLayerInterface.getWaypointLogHelper
            Return Me.getWaypointLogHelper()
        End Function

        Private Function jimpl_WaypointLayerInterface_getWaypoint2LogHelper_21() As Waypoint2LogHelper Implements WaypointLayerInterface.getWaypoint2LogHelper
            Return Me.getWaypoint2LogHelper()
        End Function

        Private Function jimpl_WaypointLayerInterface_getWaypointRunnableLogHelper_22() As WaypointRunnableLogHelper Implements WaypointLayerInterface.getWaypointRunnableLogHelper
            Return Me.getWaypointRunnableLogHelper()
        End Function

        Private Function jimpl_GameKeyEventSourceInterface_getSourceId_1() As Integer Implements GameKeyEventSourceInterface.getSourceId
            Return Me.getSourceId()
        End Function

        Private Function jimpl_GroupInterfaceCompositeInterface_getGroupInterface_1() As Group() Implements GroupInterfaceCompositeInterface.getGroupInterface
            Return Me.getGroupInterface()
        End Function

        Private Function jimpl_DestroyableInterface_isDestroyed_1() As Boolean Implements DestroyableInterface.isDestroyed
            Return Me.isDestroyed()
        End Function
    End Class

End Namespace

