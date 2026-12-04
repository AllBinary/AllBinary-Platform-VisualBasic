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

    Public Class NullPathFindingLayer
        Implements PathFindingLayerInterface
        Public Shared f_NULL_PATH_FINDING_LAYER As NullPathFindingLayer

        Shared Sub New()
            NullPathFindingLayer.f_NULL_PATH_FINDING_LAYER = New NullPathFindingLayer()
        End Sub

        Public Sub New()
        End Sub
    

        Public Overridable Overloads Function getName() As String
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Function getEndGeographicMapCellPositionList() As BasicArrayList
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Function shouldHandleStartSameAsEnd() As Boolean
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Function getGeographicMapCellPositionArea() As GeographicMapCellPositionAreaBase
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Function getHudPaintable() As SelectionHudPaintable
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Sub handleCost(ByVal ownerLayer As PathFindingLayerInterface)
        Throw JR.toThrow(New JRuntimeException())
        End Sub
    

        Public Overridable Overloads Function getParentLayer() As PathFindingLayerInterface
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Function getRTSLayer2LogHelper() As RTSLayer2LogHelper
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Sub setTarget(ByVal targetGameLayer As PathFindingLayerInterface)
        Throw JR.toThrow(New JRuntimeException())
        End Sub
    

        Public Overridable Overloads Sub init(ByVal geographicMapCellHistory_ As GeographicMapCellHistory, ByVal geographicMapCellPositionBasicArrayList As BasicArrayList)
        Throw JR.toThrow(New JRuntimeException())
        End Sub
    

        Public Overridable Overloads Function getMoveOutOfBuildAreaPath(ByVal geographicMapCellPosition_ As GeographicMapCellPosition) As BasicArrayList
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Sub setClosestGeographicMapCellHistory(ByVal pathsList As BasicArrayList)
        Throw JR.toThrow(New JRuntimeException())
        End Sub
    

        Public Overridable Overloads Sub teleportTo(ByVal geographicMapCellPosition_ As GeographicMapCellPosition)
        Throw JR.toThrow(New JRuntimeException())
        End Sub
    

        Public Overridable Overloads Sub setLoad(ByVal resource As Integer)
        Throw JR.toThrow(New JRuntimeException())
        End Sub
    

        Public Overridable Overloads Function getSurroundingGeographicMapCellPositionList() As BasicArrayList
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Function isSelected() As Boolean
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Function shouldAddWaypointFromBuilding() As Boolean
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Function isShowMoreCaptionStates() As Boolean
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Sub trackTo(ByVal reason As String)
        Throw JR.toThrow(New JRuntimeException())
        End Sub
    

        Public Overridable Overloads Sub trackToDXY(ByVal dx As Integer, ByVal dy As Integer)
        Throw JR.toThrow(New JRuntimeException())
        End Sub
    

        Public Overridable Overloads Function buildingChase(ByVal allbinaryLayer_ As AllBinaryLayer, ByVal cellPosition_ As GeographicMapCellPosition) As Boolean
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Function getTrackingEvent() As TrackingEvent
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Sub allStop()
        Throw JR.toThrow(New JRuntimeException())
        End Sub
    

        Public Overridable Overloads Function isWaypointListEmptyOrOnlyTargets() As Boolean
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Function getCurrentGeographicMapCellPosition() As GeographicMapCellPosition
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Function getTopLeftGeographicMapCellPosition() As GeographicMapCellPosition
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Function getCaptionAnimationHelper() As CaptionAnimationHelperBase
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Function getWaypointBehavior() As WaypointBehaviorBase
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Function getWaypointLogHelper() As WaypointLogHelper
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Function getWaypoint2LogHelper() As Waypoint2LogHelper
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Function getWaypointRunnableLogHelper() As WaypointRunnableLogHelper
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Function getGroupInterface() As Group()
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Function isDestroyed() As Boolean
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Function getSourceId() As Integer
        Throw JR.toThrow(New JRuntimeException())
        End Function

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

        Private Function jimpl_NamedInterface_getName_1() As String Implements NamedInterface.getName
            Return Me.getName()
        End Function
    End Class

End Namespace

