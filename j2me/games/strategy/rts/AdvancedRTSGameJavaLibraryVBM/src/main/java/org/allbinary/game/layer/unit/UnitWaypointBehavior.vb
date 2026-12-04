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

    Public Class UnitWaypointBehavior
        Inherits WaypointBehaviorBase
        Implements WaypointEventListenerInterface
        Public f_commonSeps As CommonSeps
        Public f_unitWaypointStrings As UnitWaypointStrings
        Public f_longWeaponRange As Integer
        Public f_sensorAction As SensorAction
        Public f_completeTimeDelayHelper As TimeDelayHelper
        Public f_currentGeographicMapCellHistoryP As GeographicMapCellHistory
        Public f_lastPathGeographicMapCellPosition As GeographicMapCellPosition
        Public f_currentPathGeographicMapCellPosition As GeographicMapCellPosition
        Public f_FAKE_WAYPOINT_LAYER As CollidableDestroyableDamageableLayer
        Public f_targetList As BasicArrayList
        Public f_possibleTargetList As BasicArrayList
        Public f_associatedAdvancedRTSGameLayer As UnitLayer
        Public f_moving As Boolean
        Public f_movingFromStopped As Boolean
        Public f_waypointPathsListP As BasicArrayList
        Public f_currentTargetDistance As Integer
        Public f_currentTargetLayerInterfaceP As CollidableDestroyableDamageableLayer
        Public f_trackingWaypoint As Boolean
        Public f_repeatedToLong As TimeDelayHelper

        Private Sub jfields_UnitWaypointBehavior()
            Me.f_commonSeps = CommonSeps.getInstance()
            Me.f_unitWaypointStrings = UnitWaypointStrings.getInstance()
            Me.f_longWeaponRange = 0
            Me.f_sensorAction = SensorActionFactory.getInstance().f_ATTACK
            Me.f_lastPathGeographicMapCellPosition = SimpleGeographicMapCellPositionFactory.f_NULL_GEOGRAPHIC_MAP_CELL_POSITION
            Me.f_currentPathGeographicMapCellPosition = SimpleGeographicMapCellPositionFactory.f_NULL_GEOGRAPHIC_MAP_CELL_POSITION
            Me.f_moving = False
            Me.f_movingFromStopped = False
            Me.f_waypointPathsListP = BasicArrayListUtil.getInstance().getImmutableInstance()
            Me.f_currentTargetDistance = JInteger.f_MAX_VALUE
            Me.f_currentTargetLayerInterfaceP = CollidableDestroyableDamageableLayer.getNullInstance()
            Me.f_repeatedToLong = New TimeDelayHelper(22000)
        End Sub
    

        Public Sub New(ByVal associatedAdvancedRTSGameLayer As UnitLayer, ByVal fakeWaypoint As CollidableDestroyableDamageableLayer)
            Me.jfields_UnitWaypointBehavior()
        Me.f_associatedAdvancedRTSGameLayer = associatedAdvancedRTSGameLayer
        Me.f_completeTimeDelayHelper = New TimeDelayHelper(30000)
        Me.f_targetList = New BasicArrayListD()
        Me.f_possibleTargetList = New BasicArrayListD()
        Me.setWaypointPathsList(BasicArrayListUtil.getInstance().getImmutableInstance())
        Me.f_currentGeographicMapCellHistoryP = New GeographicMapCellHistory()
        Me.f_FAKE_WAYPOINT_LAYER = fakeWaypoint
        End Sub
    

        Public Overridable Overloads Sub initRange(ByVal weaponRange As Integer)
        Me.f_longWeaponRange = weaponRange \ 2
        End Sub
    

        Public Overridable Overloads Sub onEvent(ByVal eventObject As AllBinaryEventObject)
        ForcedLogUtil.log(EventStrings.getInstance().f_PERFORMANCE_MESSAGE, Me)
        End Sub
    

        Public Overridable Overloads Sub onWaypointEvent(ByVal [event] As RTSLayerEvent)
        Dim advancedRTSGameLayer_ As AdvancedRTSGameLayer = CType([event].getRtsLayer(), AdvancedRTSGameLayer)
        Me.f_associatedAdvancedRTSGameLayer.f_waypointLogHelperP.onWaypointEvent(Me.f_associatedAdvancedRTSGameLayer, advancedRTSGameLayer_)
        If Me.f_associatedAdvancedRTSGameLayer.isSelected() Then
            Me.addWaypointFromUser(advancedRTSGameLayer_)
        ElseIf advancedRTSGameLayer_.shouldAddWaypointFromBuilding() Then
            Me.addWaypointFromBuilding(advancedRTSGameLayer_)
        End If
        End Sub
    

        Public Overridable Overloads Sub addWaypointFromUser(ByVal advancedRTSGameLayer_ As AdvancedRTSGameLayer)
        End Sub
    

        Public Overloads Sub addWaypointFromBuilding(ByVal advancedRTSGameLayer_ As AdvancedRTSGameLayer)
        If (JR.same(advancedRTSGameLayer_, PrimaryWaypointHelper.getInstance().getWaypointLayer())) OrElse (JR.same(advancedRTSGameLayer_.getParentLayer(), Me.f_associatedAdvancedRTSGameLayer.getParentLayer())) Then
            If Not (Me.f_targetList.contains(advancedRTSGameLayer_)) Then
                Me.f_associatedAdvancedRTSGameLayer.f_waypointLogHelperP.addWaypointFromBuilding(Me.f_associatedAdvancedRTSGameLayer, advancedRTSGameLayer_)
                If advancedRTSGameLayer_.isDestroyed() Then
                    Throw JR.toThrow(New JException("Trying to add a dead: " & JR.str(advancedRTSGameLayer_)))
                End If
                Me.f_targetList.add(advancedRTSGameLayer_)
                Me.f_associatedAdvancedRTSGameLayer.f_waypointLogHelperP.addWaypointFromBuildingList(Me.f_associatedAdvancedRTSGameLayer, advancedRTSGameLayer_, Me.f_targetList)
            End If
        End If
        End Sub
    

        Public Overloads Overrides Function isWaypointListEmptyOrOnlyTargets() As Boolean
        Return False
        End Function
    

        Public Overridable Overloads Function insertWaypoint(ByVal index As Integer, ByVal rtsLayer_ As CollidableDestroyableDamageableLayer) As Boolean
        If Me.canInsertWaypoint(index, rtsLayer_) Then
            Me.f_associatedAdvancedRTSGameLayer.f_waypointLogHelperP.insertWaypoint(Me.f_associatedAdvancedRTSGameLayer, index, rtsLayer_, Me.getName())
            If rtsLayer_.isDestroyed() Then
                Throw JR.toThrow(New JException("Trying to add a dead: " & JR.str(rtsLayer_)))
            End If
            Me.f_targetList.addAt(index, rtsLayer_)
            Me.f_associatedAdvancedRTSGameLayer.f_waypointLogHelperP.insertWaypointList(Me.f_associatedAdvancedRTSGameLayer, index, rtsLayer_, Me.getName(), Me.f_targetList)
            Return True
        End If
        Return False
        End Function
    

        Public Overridable Overloads Sub move()
        If Me.isMoving() Then
            Me.setMovingFromStopped(False)
        Else
            Me.setMovingFromStopped(True)
        End If
        Me.setMoving(False)
        End Sub
    

        Public Overridable Overloads Sub setRandomGeographicMapCellHistory(ByVal pathsList As BasicArrayList)
        Dim size As Integer = pathsList.size()
        Me.f_associatedAdvancedRTSGameLayer.f_waypointLogHelperP.setRandomGeographicMapCellHistoryList(Me.f_associatedAdvancedRTSGameLayer, pathsList)
        If size > 0 Then
            Dim geographicMapCellPositionBasicArrayList As BasicArrayList = CType(BasicArrayListUtil.getInstance().getRandom(pathsList), BasicArrayList)
            Me.setGeographicMapCellHistoryPath(geographicMapCellPositionBasicArrayList)
        End If
        End Sub
    

        Public Overridable Overloads Sub setGeographicMapCellHistoryPath(ByVal geographicMapCellPositionBasicArrayList As BasicArrayList)
        Me.f_lastPathGeographicMapCellPosition = SimpleGeographicMapCellPositionFactory.f_NULL_GEOGRAPHIC_MAP_CELL_POSITION
        If Me.f_associatedAdvancedRTSGameLayer.f_showMoreCaptionStates Then
            Me.f_associatedAdvancedRTSGameLayer.getCaptionAnimationHelper().update(Me.f_unitWaypointStrings.f_PATHING, BasicColorFactory.getInstance().f_GREEN)
        End If
        Me.f_currentGeographicMapCellHistoryP.init()
        Me.f_associatedAdvancedRTSGameLayer.init(Me.f_currentGeographicMapCellHistoryP, geographicMapCellPositionBasicArrayList)
        Me.setTrackingWaypoint(True)
        Me.getCompleteTimeDelayHelper().setStartTimeTNT()
        End Sub
    

        Public Overridable Overloads Function canInsertWaypoint(ByVal index As Integer, ByVal rtsLayer_ As CollidableDestroyableDamageableLayer) As Boolean
        If Me.f_targetList.size() > 4 Then
        ElseIf Me.f_targetList.contains(rtsLayer_) Then
        Else
            Return True
        End If
        Return False
        End Function
    

        Public Overridable Overloads Sub addBuildingChase(ByVal allbinaryLayer_ As AllBinaryLayer, ByVal cellPosition_ As GeographicMapCellPosition)
        End Sub
    

        Public Overridable Overloads Sub moveAwayFromBuilding(ByVal buildingLayer_ As BuildingLayer)
        Dim geographicMapCellPosition_ As GeographicMapCellPosition = Me.f_associatedAdvancedRTSGameLayer.getCurrentGeographicMapCellPosition()
        Dim list As BasicArrayList = buildingLayer_.f_geographicMapCellPositionAreaBase.getOccupyingGeographicMapCellPositionList()
        If list.contains(geographicMapCellPosition_) Then
            If Me.insertWaypoint(0, Me.f_FAKE_WAYPOINT_LAYER) Then
                Me.f_associatedAdvancedRTSGameLayer.f_waypointLogHelperP.moveAwayFromBuilding(Me.f_associatedAdvancedRTSGameLayer)
                Me.setCurrentTargetLayerInterface(CType(Me.f_FAKE_WAYPOINT_LAYER, CollidableDestroyableDamageableLayer))
                Dim pathsList As BasicArrayList = buildingLayer_.getMoveOutOfBuildAreaPath(geographicMapCellPosition_)
                Me.f_associatedAdvancedRTSGameLayer.setClosestGeographicMapCellHistory(pathsList)
            End If
        End If
        End Sub
    

        Public Overloads Overrides Function needToMove() As Boolean
        Me.f_associatedAdvancedRTSGameLayer.f_waypointLogHelperP.needToMove(Me.f_associatedAdvancedRTSGameLayer, Me)
        If (Me.isTrackingWaypoint() OrElse (JR.same(Me.f_sensorAction, SensorActionFactory.getInstance().f_EVADE))) OrElse ((Not JR.same(Me.f_currentTargetLayerInterfaceP, CollidableDestroyableDamageableLayer.getNullInstance())) AndAlso (Me.getCurrentTargetDistance() >= (Me.f_longWeaponRange + Me.f_currentTargetLayerInterfaceP.getHalfHeight()))) Then
            Me.f_repeatedToLong.setStartTimeTNT()
            Return True
        End If
        If Me.f_repeatedToLong.isTimeTNT() Then
            Dim message As String = "Repeating too long: " & JR.str(Me.getMovementLogicAsString())
            ForcedLogUtil.log(message, Me.f_associatedAdvancedRTSGameLayer)
        End If
        Return False
        End Function
    

        Public Overloads Overrides Function getMovementLogicAsString() As String
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append("isTrackingWaypoint: ")
        stringBuffer.appendboolean(Me.isTrackingWaypoint())
        stringBuffer.append(" sensorAction: ")
        stringBuffer.append(Me.f_sensorAction.f_name)
        stringBuffer.append(" getCurrentTargetLayerInterface: ")
        stringBuffer.append(StringUtil.getInstance().toString(Me.f_currentTargetLayerInterfaceP))
        If Not JR.same(Me.f_currentTargetLayerInterfaceP, CollidableDestroyableDamageableLayer.getNullInstance()) Then
            stringBuffer.append(" Target Range: ")
            stringBuffer.appendint(Me.getCurrentTargetDistance())
            stringBuffer.append(" >= ")
            stringBuffer.appendint(Me.f_longWeaponRange + Me.f_currentTargetLayerInterfaceP.getHalfHeight())
        End If
        Return JR.toString(stringBuffer)
        End Function
    

        Public Overridable Overloads Function isMovingFromStopped() As Boolean
        Return Me.f_movingFromStopped
        End Function
    

        Public Overridable Overloads Sub setMovingFromStopped(ByVal movingFromStopped As Boolean)
        Me.f_movingFromStopped = movingFromStopped
        End Sub
    

        Public Overloads Overrides Sub setWaypointPathsList(ByVal waypointPathsList As BasicArrayList)
        Me.f_waypointPathsListP = waypointPathsList
        End Sub
    

        Public Overloads Overrides Function getWaypointPathsList() As BasicArrayList
        Return Me.f_waypointPathsListP
        End Function
    

        Public Overridable Overloads Function isMoving() As Boolean
        Return Me.f_moving
        End Function
    

        Public Overridable Overloads Sub setMoving(ByVal moving As Boolean)
        Me.f_moving = moving
        End Sub
    

        Public Overloads Overrides Function isTrackingWaypoint() As Boolean
        Return Me.f_trackingWaypoint
        End Function
    

        Public Overridable Overloads Function getPossibleTargetList() As BasicArrayList
        Return Me.f_possibleTargetList
        End Function
    

        Public Overridable Overloads Sub setLastPathGeographicMapCellPosition(ByVal lastPathGeographicMapCellPosition As GeographicMapCellPosition)
        Me.f_lastPathGeographicMapCellPosition = lastPathGeographicMapCellPosition
        End Sub
    

        Public Overridable Overloads Function getLastPathGeographicMapCellPosition() As GeographicMapCellPosition
        Return Me.f_lastPathGeographicMapCellPosition
        End Function
    

        Public Overridable Overloads Sub setCurrentPathGeographicMapCellPosition(ByVal currentPathGeographicMapCellPosition As GeographicMapCellPosition)
        Me.f_currentPathGeographicMapCellPosition = currentPathGeographicMapCellPosition
        End Sub
    

        Public Overloads Overrides Function getCurrentPathGeographicMapCellPosition() As GeographicMapCellPosition
        Return Me.f_currentPathGeographicMapCellPosition
        End Function
    

        Public Overridable Overloads Sub setSensorAction(ByVal sensorAction_ As SensorAction)
        Me.f_sensorAction = sensorAction_
        End Sub
    

        Public Overridable Overloads Function getSensorAction() As SensorAction
        Return Me.f_sensorAction
        End Function
    

        Public Overridable Overloads Sub setCurrentTargetLayerInterface(ByVal currentTargetLayerInterface As CollidableDestroyableDamageableLayer)
        Me.f_currentTargetLayerInterfaceP = currentTargetLayerInterface
        End Sub
    

        Public Overloads Overrides Function getCurrentTargetLayerInterface() As CollidableDestroyableDamageableLayer
        Return Me.f_currentTargetLayerInterfaceP
        End Function
    

        Public Overridable Overloads Sub setCurrentTargetDistance(ByVal currentTargetDistance As Integer)
        Me.f_currentTargetDistance = currentTargetDistance
        End Sub
    

        Public Overridable Overloads Function getCurrentTargetDistance() As Integer
        Return Me.f_currentTargetDistance
        End Function
    

        Public Overridable Overloads Function getCompleteTimeDelayHelper() As TimeDelayHelper
        Return Me.f_completeTimeDelayHelper
        End Function
    

        Public Overloads Overrides Function getCurrentGeographicMapCellHistory() As GeographicMapCellHistory
        Return Me.f_currentGeographicMapCellHistoryP
        End Function
    

        Public Overridable Overloads Sub setTrackingWaypoint(ByVal trackingWaypoint As Boolean)
        Me.f_trackingWaypoint = trackingWaypoint
        End Sub

        Private Sub jimpl_WaypointEventListenerInterface_onWaypointEvent_1(ByVal jp0 As RTSLayerEvent) Implements WaypointEventListenerInterface.onWaypointEvent
            Me.onWaypointEvent(jp0)
        End Sub

        Private Sub jimpl_EventListenerInterface_onEvent_1(ByVal jp0 As AllBinaryEventObject) Implements EventListenerInterface.onEvent
            Me.onEvent(jp0)
        End Sub
    End Class

End Namespace

