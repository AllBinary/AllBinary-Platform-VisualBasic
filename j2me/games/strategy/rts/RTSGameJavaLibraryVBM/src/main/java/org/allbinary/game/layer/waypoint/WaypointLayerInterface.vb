' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2022 AllBinary 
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

    Public Interface WaypointLayerInterface
        Overloads Sub init(ByVal geographicMapCellHistory_ As GeographicMapCellHistory, ByVal geographicMapCellPositionBasicArrayList As BasicArrayList)
        Overloads Function getMoveOutOfBuildAreaPath(ByVal geographicMapCellPosition_ As GeographicMapCellPosition) As BasicArrayList
        Overloads Sub setClosestGeographicMapCellHistory(ByVal pathsList As BasicArrayList)
        Overloads Sub teleportTo(ByVal geographicMapCellPosition_ As GeographicMapCellPosition)
        Overloads Sub setLoad(ByVal resource As Integer)
        Overloads Function getSurroundingGeographicMapCellPositionList() As BasicArrayList
        Overloads Function isSelected() As Boolean
        Overloads Function shouldAddWaypointFromBuilding() As Boolean
        Overloads Function isShowMoreCaptionStates() As Boolean
        Overloads Sub trackTo(ByVal reason As String)
        Overloads Sub trackToDXY(ByVal dx As Integer, ByVal dy As Integer)
        Overloads Function buildingChase(ByVal allbinaryLayer_ As AllBinaryLayer, ByVal cellPosition_ As GeographicMapCellPosition) As Boolean
        Overloads Function getTrackingEvent() As TrackingEvent
        Overloads Sub allStop()
        Overloads Function isWaypointListEmptyOrOnlyTargets() As Boolean
        Overloads Function getCurrentGeographicMapCellPosition() As GeographicMapCellPosition
        Overloads Function getTopLeftGeographicMapCellPosition() As GeographicMapCellPosition
        Overloads Function getCaptionAnimationHelper() As CaptionAnimationHelperBase
        Overloads Function getWaypointBehavior() As WaypointBehaviorBase
        Overloads Function getWaypointLogHelper() As WaypointLogHelper
        Overloads Function getWaypoint2LogHelper() As Waypoint2LogHelper
        Overloads Function getWaypointRunnableLogHelper() As WaypointRunnableLogHelper
    End Interface

End Namespace

