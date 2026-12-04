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

    Public Class Waypoint2SelectedLogHelper
        Inherits Waypoint2LogHelper
        Public f_logUtil As LogUtil
        Public f_commonSeps As CommonSeps
        Public f_positionStrings As PositionStrings
        Public f_stringUtil As StringUtil
        Public f_ENEMY_POSSIBLE_TARGET As String
        Public f_CLOSE_RANGE As String
        Public f_SENSOR_RANGE As String
        Public f_ONLY_TARGETS As String
        Public f_SHORTER_THAN_CURRENT_TARGET_DISTANCE As String
        Public f_CURRENT_TARGET_DESTROYED As String
        Public f_CURRENT_TARGET_NOT_AVAILABLE As String
        Public f_PROCESS_POSSIBLE_TARGET As String
        Public Shared f_instanceC As Waypoint2SelectedLogHelper

        Shared Sub New()
            Waypoint2SelectedLogHelper.f_instanceC = New Waypoint2SelectedLogHelper()
        End Sub

        Public Sub New()
            Me.jfields_Waypoint2SelectedLogHelper()
        End Sub

        Private Sub jfields_Waypoint2SelectedLogHelper()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonSeps = CommonSeps.getInstance()
            Me.f_positionStrings = PositionStrings.getInstance()
            Me.f_stringUtil = StringUtil.getInstance()
            Me.f_ENEMY_POSSIBLE_TARGET = " Enemy Possible Target: "
            Me.f_CLOSE_RANGE = "closeRange: "
            Me.f_SENSOR_RANGE = " sensorRange: "
            Me.f_ONLY_TARGETS = " Only Targets: "
            Me.f_SHORTER_THAN_CURRENT_TARGET_DISTANCE = " isShorterThanCurrentTargetDistance: "
            Me.f_CURRENT_TARGET_DESTROYED = " isCurrentTargetDestroyed: "
            Me.f_CURRENT_TARGET_NOT_AVAILABLE = " isCurrentTargetNotAvailable: "
            Me.f_PROCESS_POSSIBLE_TARGET = "selected: processPossibleTarget1"
        End Sub
    

        Public Shared Overloads Function getInstance() As Waypoint2LogHelper
        Return Waypoint2SelectedLogHelper.f_instanceC
        End Function
    

        Public Overloads Overrides Sub initRange(ByVal associatedAdvancedRTSGameLayer As PathFindingLayerInterface, ByVal closeRange As Integer, ByVal sensorRange As Integer)
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append(associatedAdvancedRTSGameLayer.getName())
        stringBuffer.append(Me.f_CLOSE_RANGE)
        stringBuffer.appendint(closeRange)
        stringBuffer.append(Me.f_SENSOR_RANGE)
        stringBuffer.appendint(sensorRange)
        Me.f_logUtil.putF(JR.toString(stringBuffer), Me, "selected: initRange")
        End Sub
    

        Public Overloads Overrides Sub processPossibleTarget(ByVal associatedAdvancedRTSGameLayer As PathFindingLayerInterface, ByVal waypointBehaviorBase_ As WaypointBehaviorBase, ByVal layerInterface_ As PathFindingLayerInterface, ByVal anotherTargetDistance As Integer, ByVal isShorterThanCurrentTargetDistance As Boolean, ByVal isCurrentTargetDestroyed As Boolean)
        If waypointBehaviorBase_.isWaypointListEmptyOrOnlyTargets() AndAlso waypointBehaviorBase_.isInSensorRange(CType(layerInterface_, CollidableDestroyableDamageableLayer), anotherTargetDistance) Then
            Dim stringBuffer As StringMaker = New StringMaker()
            stringBuffer.append(associatedAdvancedRTSGameLayer.getName())
            stringBuffer.append(Me.f_ONLY_TARGETS)
            stringBuffer.appendboolean(waypointBehaviorBase_.isWaypointListEmptyOrOnlyTargets())
            stringBuffer.append(Me.f_SHORTER_THAN_CURRENT_TARGET_DISTANCE)
            stringBuffer.appendboolean(isShorterThanCurrentTargetDistance)
            stringBuffer.append(Me.f_CURRENT_TARGET_DESTROYED)
            stringBuffer.appendboolean(isCurrentTargetDestroyed)
            stringBuffer.append(Me.f_CURRENT_TARGET_NOT_AVAILABLE)
            stringBuffer.appendboolean((waypointBehaviorBase_.getCurrentTargetLayerInterface() Is Nothing))
            Me.f_logUtil.putF(JR.toString(stringBuffer), Me, Me.f_PROCESS_POSSIBLE_TARGET)
        End If
        End Sub
    

        Public Overloads Overrides Sub processSetTarget(ByVal associatedAdvancedRTSGameLayer As PathFindingLayerInterface, ByVal waypointBehaviorBase_ As WaypointBehaviorBase, ByVal layerInterface_ As PathFindingLayerInterface, ByVal anotherTargetDistance As Integer)
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append(associatedAdvancedRTSGameLayer.getName())
        stringBuffer.append(Me.f_commonSeps.f_SPACE)
        stringBuffer.append(waypointBehaviorBase_.getCurrentTargetingStateString())
        stringBuffer.append(Me.f_ENEMY_POSSIBLE_TARGET)
        stringBuffer.append(layerInterface_.getName())
        stringBuffer.append(" anotherTargetDistance: ")
        stringBuffer.appendint(anotherTargetDistance)
        Me.f_logUtil.putF(JR.toString(stringBuffer), Me, "selected: processPossibleTarget2")
        End Sub
    

        Public Overloads Overrides Sub processPossibleTargetCloser(ByVal associatedAdvancedRTSGameLayer As PathFindingLayerInterface, ByVal waypointBehaviorBase_ As WaypointBehaviorBase, ByVal layerInterface_ As PathFindingLayerInterface, ByVal anotherTargetDistance As Integer)
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append(associatedAdvancedRTSGameLayer.getName())
        stringBuffer.append(Me.f_commonSeps.f_SPACE)
        stringBuffer.append(waypointBehaviorBase_.getCurrentTargetingStateString())
        stringBuffer.append(Me.f_ENEMY_POSSIBLE_TARGET)
        stringBuffer.append(layerInterface_.getName())
        stringBuffer.append(" anotherTargetDistance: ")
        stringBuffer.appendint(anotherTargetDistance)
        Me.f_logUtil.putF(JR.toString(stringBuffer), Me, "selected: processPossibleTarget3")
        End Sub
    

        Public Overloads Overrides Sub setTarget(ByVal associatedAdvancedRTSGameLayer As PathFindingLayerInterface, ByVal waypointBehaviorBase_ As WaypointBehaviorBase, ByVal layerInterface_ As PathFindingLayerInterface, ByVal anotherTargetDistance As Integer)
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append(associatedAdvancedRTSGameLayer.getName())
        stringBuffer.append(Me.f_commonSeps.f_SPACE)
        stringBuffer.append(waypointBehaviorBase_.getName())
        stringBuffer.append(" targeting: ")
        stringBuffer.append(layerInterface_.getName())
        stringBuffer.append(" at: ")
        stringBuffer.appendint(anotherTargetDistance)
        stringBuffer.append(" instead of: ")
        stringBuffer.append(waypointBehaviorBase_.getCurrentTargetingStateString())
        Me.f_logUtil.putF(JR.toString(stringBuffer), Me, "selected: setTarget")
        End Sub
    

        Public Overloads Overrides Sub setTargetPath(ByVal associatedAdvancedRTSGameLayer As PathFindingLayerInterface)
        Me.f_logUtil.putF("Target Destroyed", Me, "selected: setTargetPath")
        End Sub
    

        Public Overloads Overrides Sub setTargetPathIgnoreNewPath(ByVal associatedAdvancedRTSGameLayer As PathFindingLayerInterface, ByVal waypointBehaviorBase_ As WaypointBehaviorBase)
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append(associatedAdvancedRTSGameLayer.getName())
        stringBuffer.append(" Set Path To Target: ")
        stringBuffer.append(waypointBehaviorBase_.getCurrentTargetLayerInterface().getName())
        stringBuffer.append(Me.f_commonSeps.f_SPACE)
        stringBuffer.append(Me.f_stringUtil.toString(waypointBehaviorBase_.getCurrentTargetLayerInterface()))
        Me.f_logUtil.putF(JR.toString(stringBuffer), Me, "selected: setTargetPath")
        End Sub
    

        Public Overloads Overrides Sub processWaypoint(ByVal associatedAdvancedRTSGameLayer As PathFindingLayerInterface, ByVal waypointBehaviorBase_ As WaypointBehaviorBase, ByVal targetLayer As PathFindingLayerInterface, ByVal size As Integer)
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append(associatedAdvancedRTSGameLayer.getName())
        stringBuffer.append(" Size: ")
        stringBuffer.appendint(size)
        stringBuffer.append(" Waypoint: ")
        stringBuffer.append(targetLayer.getName())
        stringBuffer.append(" Target: ")
        stringBuffer.append(Me.f_stringUtil.toString(waypointBehaviorBase_.getCurrentTargetLayerInterface()))
        stringBuffer.append(" isTrackingWaypoint: ")
        stringBuffer.appendboolean(waypointBehaviorBase_.isTrackingWaypoint())
        stringBuffer.append(" WaypointOverridesAttacking: ")
        stringBuffer.appendboolean(waypointBehaviorBase_.isWaypointOverridesAttacking())
        Me.f_logUtil.putF(JR.toString(stringBuffer), Me, "selected: processWaypoint")
        End Sub
    

        Public Overloads Overrides Sub processWaypointTracked(ByVal associatedAdvancedRTSGameLayer As PathFindingLayerInterface, ByVal waypointBehaviorBase_ As WaypointBehaviorBase)
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append(associatedAdvancedRTSGameLayer.getName())
        stringBuffer.append(" currentPathGeographicMapCellPosition: ")
        stringBuffer.append(Me.f_stringUtil.toString(waypointBehaviorBase_.getCurrentPathGeographicMapCellPosition()))
        stringBuffer.append(" nextUnvisitedPathGeographicMapCellPosition: ")
        stringBuffer.append(Me.f_stringUtil.toString(waypointBehaviorBase_.getNextUnvisitedPathGeographicMapCellPosition()))
        stringBuffer.append(" Tracked: ")
        stringBuffer.append(Me.f_stringUtil.toString(waypointBehaviorBase_.getCurrentGeographicMapCellHistory().getTracked()))
        Me.f_logUtil.putF(JR.toString(stringBuffer), Me, "selected: processWaypoint")
        End Sub
    

        Public Overloads Overrides Sub processWaypointTrackedVisit(ByVal associatedAdvancedRTSGameLayer As PathFindingLayerInterface, ByVal geographicMapCellPosition_ As GeographicMapCellPosition)
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append(associatedAdvancedRTSGameLayer.getName())
        stringBuffer.append(" Visited: ")
        stringBuffer.append(Me.f_stringUtil.toString(geographicMapCellPosition_))
        Me.f_logUtil.putF(JR.toString(stringBuffer), Me, "selected: processWaypoint")
        End Sub
    

        Public Overloads Overrides Sub processWaypointTrackedWithoutProgress(ByVal associatedAdvancedRTSGameLayer As PathFindingLayerInterface, ByVal reason As String)
        Me.f_logUtil.putF(JR.toString(New StringMaker().append(associatedAdvancedRTSGameLayer.getName()).append(reason)), Me, "turnTo")
        End Sub
    

        Public Overloads Overrides Sub wander(ByVal associatedAdvancedRTSGameLayer As PathFindingLayerInterface)
        Me.f_logUtil.putF(associatedAdvancedRTSGameLayer.getName(), Me, "wander")
        End Sub
    

        Public Overloads Overrides Sub targetDestroyed(ByVal associatedAdvancedRTSGameLayer As PathFindingLayerInterface)
        Me.f_logUtil.putF(JR.toString(New StringMaker().append(associatedAdvancedRTSGameLayer.getName()).append(" Target Destroyed")), Me, "selected: processTargeting")
        End Sub
    

        Public Overloads Overrides Sub processTargeting(ByVal associatedAdvancedRTSGameLayer As PathFindingLayerInterface, ByVal dx As Integer, ByVal dy As Integer)
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append(associatedAdvancedRTSGameLayer.getName())
        stringBuffer.append(Me.f_commonSeps.f_SPACE)
        stringBuffer.append(Me.f_positionStrings.f_DX_LABEL)
        stringBuffer.appendint(dx)
        stringBuffer.append(Me.f_commonSeps.f_SPACE)
        stringBuffer.append(Me.f_positionStrings.f_DY_LABEL)
        stringBuffer.appendint(dy)
        Me.f_logUtil.putF(JR.toString(stringBuffer), Me, "selected: processTargeting")
        End Sub
    

        Public Overloads Overrides Sub processTargetingNonWayPoint(ByVal associatedAdvancedRTSGameLayer As PathFindingLayerInterface, ByVal dx As Integer, ByVal dy As Integer)
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append(associatedAdvancedRTSGameLayer.getName())
        stringBuffer.append(" Targeting Non Waypoint ")
        stringBuffer.append(Me.f_positionStrings.f_DX_LABEL)
        stringBuffer.appendint(dx)
        stringBuffer.append(Me.f_commonSeps.f_SPACE)
        stringBuffer.append(Me.f_positionStrings.f_DY_LABEL)
        stringBuffer.appendint(dy)
        Me.f_logUtil.putF(JR.toString(stringBuffer), Me, "selected: processTargeting")
        End Sub
    

        Public Overloads Overrides Sub removeWaypoint(ByVal associatedAdvancedRTSGameLayer As PathFindingLayerInterface, ByVal unitWaypointBehavior2 As WaypointBehaviorBase, ByVal waypointLayer As PathFindingLayerInterface, ByVal reason As String)
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append(associatedAdvancedRTSGameLayer.getName())
        stringBuffer.append(Me.f_commonSeps.f_SPACE)
        stringBuffer.append(unitWaypointBehavior2.getName())
        stringBuffer.append(" remove: ")
        stringBuffer.append(waypointLayer.getName())
        stringBuffer.append(" because: ")
        stringBuffer.append(reason)
        Me.f_logUtil.putF(JR.toString(stringBuffer), Me, "selected: removeWaypoint")
        End Sub
    

        Public Overloads Overrides Sub removeWaypointList(ByVal associatedAdvancedRTSGameLayer As PathFindingLayerInterface, ByVal unitWaypointBehavior2 As WaypointBehaviorBase, ByVal list As BasicArrayList)
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append(associatedAdvancedRTSGameLayer.getName())
        stringBuffer.append(Me.f_commonSeps.f_SPACE)
        stringBuffer.append(unitWaypointBehavior2.getName())
        stringBuffer.append(" Waypoints: ")
        stringBuffer.append(Me.f_stringUtil.toString(list))
        Me.f_logUtil.putF(JR.toString(stringBuffer), Me, "selected: removeWaypoint")
        End Sub
    

        Public Overloads Overrides Sub removeWaypointClear(ByVal associatedAdvancedRTSGameLayer As PathFindingLayerInterface)
        Me.f_logUtil.putF(JR.toString(New StringMaker().append(associatedAdvancedRTSGameLayer.getName()).append(" Clearing removed waypoint")), Me, "selected: removeWaypoint")
        End Sub
    

        Public Overloads Overrides Sub clearTarget(ByVal associatedAdvancedRTSGameLayer As PathFindingLayerInterface)
        Me.f_logUtil.putF(JR.toString(New StringMaker().append(associatedAdvancedRTSGameLayer.getName()).append(" Cleared Target")), Me, "selected: clearTarget")
        End Sub
    

        Public Overloads Overrides Sub addWaypointFromUser(ByVal associatedAdvancedRTSGameLayer As PathFindingLayerInterface, ByVal advancedRTSGameLayer As PathFindingLayerInterface)
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append(associatedAdvancedRTSGameLayer.getName())
        stringBuffer.append(" Adding Waypoint to Selected: ")
        stringBuffer.append(advancedRTSGameLayer.getName())
        If advancedRTSGameLayer.getParentLayer() IsNot Nothing Then
            stringBuffer.append(" With Parent: ")
            stringBuffer.append(advancedRTSGameLayer.getParentLayer().getName())
        End If
        Me.f_logUtil.putF(JR.toString(stringBuffer), Me, "selected: onWaypointEvent")
        End Sub
    

        Public Overloads Overrides Sub targetMovedSoRetarget(ByVal associatedAdvancedRTSGameLayer As PathFindingLayerInterface)
        Me.f_logUtil.putF(JR.toString(New StringMaker().append(associatedAdvancedRTSGameLayer.getName()).append(" - target moved so retargeting")), Me, "turnTo")
        End Sub
    End Class

End Namespace

