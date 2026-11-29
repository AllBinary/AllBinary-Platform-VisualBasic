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

    Public Class UnitWaypointBehavior2
        Inherits UnitWaypointBehavior
        Public f_logUtil As LogUtil
        Public f_unitWaypointStrings As UnitWaypointStrings
        Public f_basicColorFactory As BasicColorFactory
        Public f_layerDistanceUtil As LayerDistanceUtil
        Public f_pathFindingThreadPool As ThreadPool
        Public f_progressTimeDelayHelper As TimeDelayHelper
        Public f_wanderPathsList As BasicArrayList
        Public f_waypointPathRunnable As WaypointPathRunnableBase
        Public f_sensorRange As Integer
        Public f_closeRange As Integer
        Public f_nextUnvisitedPathGeographicMapCellPosition As GeographicMapCellPosition
        Public f_afterNextUnvisitedPathGeographicMapCellPosition As GeographicMapCellPosition
        Public f_waitingOnTargetPath As Boolean
        Public f_waitingOnWaypointPath As Boolean
        Public f_targetWithoutCachedPathLayerInterface As CollidableDestroyableDamageableLayer
        Public f_buildingSteeringVisitor As BuildingSteeringVisitor
        Public Shared f_runningWaypointPathList As BasicArrayList
        Public Const f_TARGET_DISTANCE As String = "Target Distance"
        Public Const f_TARGET_LAYER As String = "Target Layer"

        Shared Sub New()
            UnitWaypointBehavior2.f_runningWaypointPathList = New BasicArrayListD()
        End Sub

        Private Sub jfields_UnitWaypointBehavior2()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_unitWaypointStrings = UnitWaypointStrings.getInstance()
            Me.f_basicColorFactory = BasicColorFactory.getInstance()
            Me.f_layerDistanceUtil = LayerDistanceUtil.getInstance()
            Me.f_pathFindingThreadPool = PathFindingThreadPool.getInstance()
            Me.f_sensorRange = 0
            Me.f_closeRange = 0
            Me.f_nextUnvisitedPathGeographicMapCellPosition = SimpleGeographicMapCellPositionFactory.f_NULL_GEOGRAPHIC_MAP_CELL_POSITION
            Me.f_afterNextUnvisitedPathGeographicMapCellPosition = SimpleGeographicMapCellPositionFactory.f_NULL_GEOGRAPHIC_MAP_CELL_POSITION
            Me.f_targetWithoutCachedPathLayerInterface = CollidableDestroyableDamageableLayer.getNullInstance()
            Me.f_buildingSteeringVisitor = New BuildingSteeringVisitor()
        End Sub
    

        Public Sub New(ByVal ownerAdvancedRTSGameLayer As UnitLayer, ByVal fakeWaypoint As AdvancedRTSGameLayer)
            MyBase.New(ownerAdvancedRTSGameLayer, fakeWaypoint)
            Me.jfields_UnitWaypointBehavior2()
        
        Me.f_progressTimeDelayHelper = New TimeDelayHelper(5000)
        Me.f_wanderPathsList = New BasicArrayListD()
        Dim features As Features = Features.getInstance()
        Me.f_waypointPathRunnable = If(J2MEUtil.isHTML(), New MultipassWaypointPathRunnable(), New WaypointPathRunnable())
        End Sub
    

        Public Overloads Overrides Sub initRange(ByVal weaponRange As Integer)
        MyBase.initRange(weaponRange)
        Me.f_closeRange = weaponRange
        Me.f_sensorRange = weaponRange * 4
        Me.f_associatedAdvancedRTSGameLayer.f_waypoint2LogHelperP.initRange(Me.f_associatedAdvancedRTSGameLayer, Me.f_closeRange, Me.f_sensorRange)
        End Sub
    

        Public Overloads Overrides Function getNextUnvisitedPathGeographicMapCellPosition() As GeographicMapCellPosition
        Return Me.f_nextUnvisitedPathGeographicMapCellPosition
        End Function
    

        Public Overloads Overrides Function isRunning() As Boolean
        If Me.f_waypointPathRunnable.isRunning() Then
            Return True
        Else
            Return False
        End If
        End Function
    

        Public Overloads Overrides Sub processTick(ByVal allBinaryLayerManager As AllBinaryLayerManager)
        If Me.f_waypointPathRunnable.isRunning() Then
            If Not JR.same(Me.f_waypointPathsListP, UnitWaypointBehavior2.f_runningWaypointPathList) Then
                Me.f_waypointPathRunnable.setRunning(False)
                If Me.f_waitingOnTargetPath Then
                    Me.setTargetPath()
                ElseIf Me.f_waitingOnWaypointPath Then
                    Me.setWaypointPath(CType(Me.f_waypointPathRunnable.getTargetLayer(), AdvancedRTSGameLayer))
                Else
                    Throw JR.toThrow(New JException("Should not happen"))
                End If
            Else
                Return
            End If
        End If
        Me.processTargetList()
        If Not (Me.f_waypointPathRunnable.isRunning()) Then
            Me.processWaypoint()
        Else
            Return
        End If
        If Not (Me.f_waypointPathRunnable.isRunning()) Then
            Me.processTargeting()
        Else
            Return
        End If
        If Not (Me.f_waypointPathRunnable.isRunning()) Then
            Me.teleportIfNoProgress()
        Else
            Return
        End If
        End Sub
    

        Public Overloads Sub onEnemyMovement(ByVal layerInterface As AdvancedRTSGameLayer)
        Dim anotherTargetDistance As Integer = Me.f_layerDistanceUtil.getDistance(Me.f_associatedAdvancedRTSGameLayer, layerInterface)
        If JR.same(layerInterface, Me.f_currentTargetLayerInterfaceP) Then
            Me.setCurrentTargetDistance(anotherTargetDistance)
        Else
            Me.processPossibleTarget(layerInterface, anotherTargetDistance)
        End If
        End Sub
    

        Public Overloads Sub processPossibleTarget(ByVal layerInterface As AdvancedRTSGameLayer, ByVal anotherTargetDistance As Integer)
        Dim isShorterThanCurrentTargetDistance As Boolean = Me.getCurrentTargetDistance() > anotherTargetDistance
        Dim isCurrentTargetDestroyed As Boolean = (Not JR.same(Me.f_currentTargetLayerInterfaceP, CollidableDestroyableDamageableLayer.getNullInstance())) AndAlso Me.f_currentTargetLayerInterfaceP.isDestroyed()
        Me.f_associatedAdvancedRTSGameLayer.f_waypoint2LogHelperP.processPossibleTarget(Me.f_associatedAdvancedRTSGameLayer, Me, layerInterface, anotherTargetDistance, isShorterThanCurrentTargetDistance, isCurrentTargetDestroyed)
        If (Me.isWaypointListEmptyOrOnlyTargets() AndAlso Me.isInSensorRange(layerInterface, anotherTargetDistance)) AndAlso (isShorterThanCurrentTargetDistance OrElse isCurrentTargetDestroyed) Then
            Me.f_associatedAdvancedRTSGameLayer.f_waypoint2LogHelperP.processSetTarget(Me.f_associatedAdvancedRTSGameLayer, Me, layerInterface, anotherTargetDistance)
            Me.setTarget(layerInterface, anotherTargetDistance)
        ElseIf Me.isCloseRange(layerInterface, anotherTargetDistance) AndAlso (isShorterThanCurrentTargetDistance OrElse isCurrentTargetDestroyed) Then
            Me.f_associatedAdvancedRTSGameLayer.f_waypoint2LogHelperP.processPossibleTargetCloser(Me.f_associatedAdvancedRTSGameLayer, Me, layerInterface, anotherTargetDistance)
            Me.setTarget(layerInterface, anotherTargetDistance)
        End If
        End Sub
    

        Public Overloads Sub teleportIfNoProgress()
        If Me.isTrackingWaypoint() OrElse Me.f_associatedAdvancedRTSGameLayer.getParentLayer().isDestroyed() Then
            If Me.f_progressTimeDelayHelper.isTimeTNT() AndAlso (Not JR.same(Me.f_nextUnvisitedPathGeographicMapCellPosition, SimpleGeographicMapCellPositionFactory.f_NULL_GEOGRAPHIC_MAP_CELL_POSITION)) Then
                Me.f_associatedAdvancedRTSGameLayer.teleportTo(Me.f_nextUnvisitedPathGeographicMapCellPosition)
            End If
            If Me.getCompleteTimeDelayHelper().isTimeTNT() Then
                Dim geographicMapCellPosition As GeographicMapCellPosition = CType(Me.f_currentGeographicMapCellHistoryP.getTracked().[get](Me.f_currentGeographicMapCellHistoryP.getSize() - 1), GeographicMapCellPosition)
                Me.f_associatedAdvancedRTSGameLayer.teleportTo(geographicMapCellPosition)
            End If
        End If
        End Sub
    

        Public Overloads Sub setTarget(ByVal layerInterface As AdvancedRTSGameLayer, ByVal anotherTargetDistance As Integer)
        Me.f_associatedAdvancedRTSGameLayer.f_waypoint2LogHelperP.setTarget(Me.f_associatedAdvancedRTSGameLayer, Me, layerInterface, anotherTargetDistance)
        Me.f_associatedAdvancedRTSGameLayer.getCaptionAnimationHelper().update(Me.f_unitWaypointStrings.f_TARGET, BasicColorFactory.getInstance().f_GREEN)
        Me.f_associatedAdvancedRTSGameLayer.setLoad(0)
        Me.setCurrentTargetDistance(anotherTargetDistance)
        Me.setCurrentTargetLayerInterface(layerInterface)
        Me.setTrackingWaypoint(False)
        Me.f_targetList.clear()
        If (Not (Me.isCloseRange(layerInterface, anotherTargetDistance))) AndAlso Me.canInsertWaypoint(0, Me.f_currentTargetLayerInterfaceP) Then
            Dim geographicMapCellPosition As GeographicMapCellPosition = Me.f_associatedAdvancedRTSGameLayer.getCurrentGeographicMapCellPosition()
            Dim pathFindingLayerInterface As PathFindingLayerInterface = (CType(Me.f_currentTargetLayerInterfaceP, PathFindingLayerInterface))
            Dim waypoint As WaypointBase = pathFindingLayerInterface.getWaypointBehavior().getWaypoint()
            Dim list As BasicArrayList = waypoint.getPathsListFromCacheOnly(geographicMapCellPosition)
            Me.setWaypointPathsList(list)
            If Me.f_waypointPathsListP Is Nothing Then
                Me.f_targetWithoutCachedPathLayerInterface = Me.f_currentTargetLayerInterfaceP
            ElseIf Me.f_waypointPathsListP.size() <> 0 Then
                Me.setTargetPath()
            End If
        End If
        End Sub
    

        Public Overloads Sub setTargetPath()
        If Not JR.same(Me.f_currentTargetLayerInterfaceP, CollidableDestroyableDamageableLayer.getNullInstance()) Then
            If Me.f_currentTargetLayerInterfaceP.isDestroyed() Then
                Me.f_associatedAdvancedRTSGameLayer.f_waypoint2LogHelperP.setTargetPath(Me.f_associatedAdvancedRTSGameLayer)
                Me.f_associatedAdvancedRTSGameLayer.getCaptionAnimationHelper().update(Me.f_unitWaypointStrings.f_KILL, Me.f_basicColorFactory.f_ORANGE)
                Me.clearTarget()
                Return
            End If
            If JR.same(Me.f_currentTargetLayerInterfaceP, Me.f_waypointPathRunnable.getTargetLayer()) Then
                Me.f_associatedAdvancedRTSGameLayer.f_waypoint2LogHelperP.setTargetPathIgnoreNewPath(Me.f_associatedAdvancedRTSGameLayer, Me)
                Me.insertWaypoint(0, Me.f_currentTargetLayerInterfaceP)
                Me.setRandomGeographicMapCellHistory(Me.f_waypointPathsListP)
            End If
        End If
        End Sub
    

        Public Overloads Overrides Sub setGeographicMapCellHistoryPath(ByVal geographicMapCellPositionBasicArrayList As BasicArrayList)
        Me.setCurrentPathGeographicMapCellPosition(SimpleGeographicMapCellPositionFactory.f_NULL_GEOGRAPHIC_MAP_CELL_POSITION)
        Me.f_nextUnvisitedPathGeographicMapCellPosition = SimpleGeographicMapCellPositionFactory.f_NULL_GEOGRAPHIC_MAP_CELL_POSITION
        MyBase.setGeographicMapCellHistoryPath(geographicMapCellPositionBasicArrayList)
        End Sub
    

        Public Overloads Sub processWaypoint()
        Dim size As Integer = Me.f_targetList.size()
        If size > 0 Then
            Dim targetLayer As AdvancedRTSGameLayer = CType(Me.f_targetList.[get](0), AdvancedRTSGameLayer)
            Me.f_associatedAdvancedRTSGameLayer.f_waypoint2LogHelperP.processWaypoint(Me.f_associatedAdvancedRTSGameLayer, Me, targetLayer, size)
            If targetLayer.isDestroyed() Then
                Me.f_associatedAdvancedRTSGameLayer.getCaptionAnimationHelper().update(Me.f_unitWaypointStrings.f_WAYPOINT_DESTROYED_SHORT, Me.f_basicColorFactory.f_YELLOW)
                Me.removeWaypoint(targetLayer, Me.f_unitWaypointStrings.f_WAYPOINT_DESTROYED)
            Else
                Dim geographicMapCellPosition As GeographicMapCellPosition = Me.f_associatedAdvancedRTSGameLayer.getCurrentGeographicMapCellPosition()
                If Me.isTrackingWaypoint() Then
                    Me.f_associatedAdvancedRTSGameLayer.f_waypoint2LogHelperP.processWaypointTracked(Me.f_associatedAdvancedRTSGameLayer, Me)
                    If Me.visitIfAtMidPoint(geographicMapCellPosition) Then
                        Me.f_associatedAdvancedRTSGameLayer.f_waypoint2LogHelperP.processWaypointTrackedVisit(Me.f_associatedAdvancedRTSGameLayer, geographicMapCellPosition)
                    End If
                    If Me.f_currentGeographicMapCellHistoryP.isAllVisited2() AndAlso (Not JR.same(Me.f_currentTargetLayerInterfaceP, CollidableDestroyableDamageableLayer.getNullInstance())) Then
                        Dim oldWaypointLayer As AdvancedRTSGameLayer = CType(Me.f_currentTargetLayerInterfaceP, AdvancedRTSGameLayer)
                        oldWaypointLayer.getWaypointBehavior().getWaypoint().visit(Me.f_associatedAdvancedRTSGameLayer)
                        Me.f_associatedAdvancedRTSGameLayer.getCaptionAnimationHelper().update(Me.f_unitWaypointStrings.f_ALL_VISITED_SHORT, Me.f_basicColorFactory.f_GREEN)
                        Me.removeWaypoint(CType(Me.f_currentTargetLayerInterfaceP, AdvancedRTSGameLayer), Me.f_unitWaypointStrings.f_ALL_VISITED)
                    End If
                ElseIf (Me.f_currentTargetLayerInterfaceP Is Nothing) OrElse Me.f_waypointOverridesAttacking Then
                    Dim list As BasicArrayList = targetLayer.getWaypointBehavior().getWaypoint().getPathsListFromCacheOnly(geographicMapCellPosition)
                    Me.setWaypointPathsList(list)
                    If Me.f_waypointPathsListP Is Nothing Then
                        Me.f_waitingOnWaypointPath = True
                        Me.f_associatedAdvancedRTSGameLayer.getCaptionAnimationHelper().update(Me.f_unitWaypointStrings.f_THINKING, Me.f_basicColorFactory.f_GREEN)
                        Me.runWaypointPathTask(targetLayer)
                        Return
                    End If
                    Me.setWaypointPath(targetLayer)
                End If
            End If
        End If
        End Sub
    

        Public Overloads Sub wander()
        If Me.f_currentGeographicMapCellHistoryP.isAllVisited2() Then
            Me.f_associatedAdvancedRTSGameLayer.f_waypoint2LogHelperP.wander(Me.f_associatedAdvancedRTSGameLayer)
            Me.f_associatedAdvancedRTSGameLayer.getCaptionAnimationHelper().update(Me.f_unitWaypointStrings.f_WANDERING, Me.f_basicColorFactory.f_RED)
            Me.f_wanderPathsList.clear()
            Me.f_wanderPathsList.add(Me.f_associatedAdvancedRTSGameLayer.getSurroundingGeographicMapCellPositionList())
            Me.setRandomGeographicMapCellHistory(Me.f_wanderPathsList)
        End If
        Me.visitIfAtMidPoint(Me.getCurrentPathGeographicMapCellPosition())
        Me.updateCurrentPathGeographicMapCellPosition()
        Me.f_associatedAdvancedRTSGameLayer.trackTo(Me.f_unitWaypointStrings.f_NEXT_PATH_NODE)
        End Sub
    

        Public Overloads Function visitIfAtMidPoint(ByVal geographicMapCellPosition As GeographicMapCellPosition) As Boolean
        Dim unitLayer As UnitLayer = Me.f_associatedAdvancedRTSGameLayer
        If (Not JR.same(geographicMapCellPosition, SimpleGeographicMapCellPositionFactory.f_NULL_GEOGRAPHIC_MAP_CELL_POSITION)) AndAlso (JR.same(Me.f_nextUnvisitedPathGeographicMapCellPosition, geographicMapCellPosition)) Then
            Dim point As GPoint = geographicMapCellPosition.getMidPoint()
            Dim afterNextPoint As GPoint = Me.f_afterNextUnvisitedPathGeographicMapCellPosition.getMidPoint()
            Dim beyondMidPoint As Boolean = True
            If geographicMapCellPosition.getColumn() = Me.f_afterNextUnvisitedPathGeographicMapCellPosition.getColumn() Then
            ElseIf point.getX() < afterNextPoint.getX() Then
                If (unitLayer.getXP() + unitLayer.getHalfWidth()) < point.getX() Then
                    beyondMidPoint = False
                End If
            Else
                If (unitLayer.getXP() + unitLayer.getHalfWidth()) > point.getX() Then
                    beyondMidPoint = False
                End If
            End If
            If geographicMapCellPosition.getRow() = Me.f_afterNextUnvisitedPathGeographicMapCellPosition.getRow() Then
            ElseIf point.getY() < afterNextPoint.getY() Then
                If (unitLayer.getYP() + unitLayer.getHalfHeight()) < point.getY() Then
                    beyondMidPoint = False
                End If
            Else
                If (unitLayer.getYP() + unitLayer.getHalfHeight()) > point.getY() Then
                    beyondMidPoint = False
                End If
            End If
            If beyondMidPoint Then
                Return Me.f_currentGeographicMapCellHistoryP.visit(geographicMapCellPosition)
            End If
        End If
        Return False
        End Function
    

        Public Overloads Sub processTargetList()
        Me.f_targetWithoutCachedPathLayerInterface = CollidableDestroyableDamageableLayer.getNullInstance()
        If True Then
        Dim index As Integer = Me.getPossibleTargetList().size() - 1
        Do While index >= 0
            Dim layerInterface As AdvancedRTSGameLayer = CType(Me.getPossibleTargetList().[get](index), AdvancedRTSGameLayer)
            If layerInterface.isDestroyed() Then
                Me.getPossibleTargetList().remove(layerInterface)
            Else
                Me.onEnemyMovement(layerInterface)
            End If
        jcontinue1:
            index -= 1
        Loop
        End If
        jbreak1:
        If Not JR.same(Me.f_targetWithoutCachedPathLayerInterface, CollidableDestroyableDamageableLayer.getNullInstance()) Then
            Me.f_waitingOnTargetPath = True
            Me.f_associatedAdvancedRTSGameLayer.getCaptionAnimationHelper().update(Me.f_unitWaypointStrings.f_THINKING_ABOUT_TARGET, Me.f_basicColorFactory.f_GREEN)
            Me.runWaypointPathTask(CType(Me.f_currentTargetLayerInterfaceP, AdvancedRTSGameLayer))
        End If
        Me.getPossibleTargetList().clear()
        End Sub
    

        Public Overloads Sub processTargeting()
        If (Not JR.same(Me.f_currentTargetLayerInterfaceP, CollidableDestroyableDamageableLayer.getNullInstance())) AndAlso (Me.isInSensorRange(Me.f_currentTargetLayerInterfaceP, Me.getCurrentTargetDistance()) OrElse Me.isTrackingWaypoint()) Then
            If Me.f_currentTargetLayerInterfaceP.isDestroyed() Then
                Me.f_associatedAdvancedRTSGameLayer.f_waypoint2LogHelperP.targetDestroyed(Me.f_associatedAdvancedRTSGameLayer)
                Me.f_associatedAdvancedRTSGameLayer.getCaptionAnimationHelper().update(Me.f_unitWaypointStrings.f_KILL, Me.f_basicColorFactory.f_ORANGE)
                Me.clearTarget()
                Return
            End If
            Dim dx As Integer = 0
            Dim dy As Integer = 0
            If Me.isTrackingWaypoint() Then
                Me.updateCurrentPathGeographicMapCellPosition()
                Dim point As GPoint = Me.f_nextUnvisitedPathGeographicMapCellPosition.getMidPoint()
                dx = (Me.f_associatedAdvancedRTSGameLayer.getXP() + Me.f_associatedAdvancedRTSGameLayer.getHalfWidth()) - point.getX()
                dy = (Me.f_associatedAdvancedRTSGameLayer.getYP() + Me.f_associatedAdvancedRTSGameLayer.getHalfHeight()) - point.getY()
                Me.f_associatedAdvancedRTSGameLayer.f_waypoint2LogHelperP.processTargeting(Me.f_associatedAdvancedRTSGameLayer, dx, dy)
            Else
                Me.f_associatedAdvancedRTSGameLayer.f_waypoint2LogHelperP.processTargetingNonWayPoint(Me.f_associatedAdvancedRTSGameLayer, dx, dy)
                dx = (Me.f_associatedAdvancedRTSGameLayer.getXP() + Me.f_associatedAdvancedRTSGameLayer.getHalfWidth()) - (Me.f_currentTargetLayerInterfaceP.getXP() + Me.f_currentTargetLayerInterfaceP.getHalfWidth())
                dy = (Me.f_associatedAdvancedRTSGameLayer.getYP() + Me.f_associatedAdvancedRTSGameLayer.getHalfHeight()) - (Me.f_currentTargetLayerInterfaceP.getYP() + Me.f_currentTargetLayerInterfaceP.getHalfHeight())
            End If
            Me.f_associatedAdvancedRTSGameLayer.trackToDXY(dx, dy)
        Else
            If Me.f_associatedAdvancedRTSGameLayer.getParentLayer().isDestroyed() Then
                Me.wander()
            Else
                If Me.f_associatedAdvancedRTSGameLayer.f_showMoreCaptionStates Then
                    Me.f_associatedAdvancedRTSGameLayer.getCaptionAnimationHelper().update(Me.f_unitWaypointStrings.f_STOP, Me.f_basicColorFactory.f_YELLOW)
                End If
                Me.f_associatedAdvancedRTSGameLayer.allStop()
            End If
        End If
        End Sub
    

        Public Overloads Sub updateCurrentPathGeographicMapCellPosition()
        Me.setLastPathGeographicMapCellPosition(Me.getCurrentPathGeographicMapCellPosition())
        Me.setCurrentPathGeographicMapCellPosition(Me.f_nextUnvisitedPathGeographicMapCellPosition)
        Me.f_nextUnvisitedPathGeographicMapCellPosition = Me.f_currentGeographicMapCellHistoryP.getFirstUnvisited()
        Me.f_afterNextUnvisitedPathGeographicMapCellPosition = Me.f_currentGeographicMapCellHistoryP.getAfterIfNotLast(Me.f_nextUnvisitedPathGeographicMapCellPosition)
        If Not JR.same(Me.getCurrentPathGeographicMapCellPosition(), Me.f_nextUnvisitedPathGeographicMapCellPosition) Then
            Me.f_progressTimeDelayHelper.setStartTimeTNT()
        End If
        End Sub
    

        Public Overloads Sub setWaypointPath(ByVal waypointLayer As AdvancedRTSGameLayer)
        If Me.f_waypointPathsListP.size() <> 0 Then
            Me.setCurrentTargetLayerInterface(waypointLayer)
            Dim MAX As Integer = JInteger.f_MAX_VALUE
            Me.setCurrentTargetDistance(MAX)
            Me.setRandomGeographicMapCellHistory(Me.f_waypointPathsListP)
        Else
            waypointLayer.getWaypointBehavior().getWaypoint().visit(Me.f_associatedAdvancedRTSGameLayer)
            Me.f_associatedAdvancedRTSGameLayer.getCaptionAnimationHelper().update(Me.f_unitWaypointStrings.f_ALREADY_THERE_SHORT, Me.f_basicColorFactory.f_YELLOW)
            Me.removeWaypoint(waypointLayer, Me.f_unitWaypointStrings.f_ALREADY_THERE)
        End If
        End Sub
    

        Public Overloads Sub runWaypointPathTask(ByVal waypointLayer As AdvancedRTSGameLayer)
        Me.setWaypointPathsList(UnitWaypointBehavior2.f_runningWaypointPathList)
        If Me.f_waypointPathRunnable.isRunning() Then
            Throw JR.toThrow(New JException("Should never be running here"))
        End If
        Me.f_waypointPathRunnable.setRunning(True)
        Me.f_waypointPathRunnable.setUnitLayer(Me.f_associatedAdvancedRTSGameLayer)
        Me.f_waypointPathRunnable.setTargetLayer(waypointLayer)
        Me.f_pathFindingThreadPool.runTask(Me.f_waypointPathRunnable)
        End Sub
    

        Public Overloads Sub removeWaypoint(ByVal waypointLayer As RTSLayer, ByVal reason As String)
        Me.f_associatedAdvancedRTSGameLayer.f_waypoint2LogHelperP.removeWaypoint(Me.f_associatedAdvancedRTSGameLayer, Me, waypointLayer, reason)
        Me.f_targetList.remove(waypointLayer)
        Me.f_associatedAdvancedRTSGameLayer.f_waypoint2LogHelperP.removeWaypointList(Me.f_associatedAdvancedRTSGameLayer, Me, Me.f_targetList)
        If JR.same(Me.f_currentTargetLayerInterfaceP, waypointLayer) Then
            Me.f_associatedAdvancedRTSGameLayer.f_waypoint2LogHelperP.removeWaypointClear(Me.f_associatedAdvancedRTSGameLayer)
            Me.clearTarget()
        End If
        End Sub
    

        Public Overloads Overrides Sub clearTarget()
        Me.f_associatedAdvancedRTSGameLayer.f_waypoint2LogHelperP.clearTarget(Me.f_associatedAdvancedRTSGameLayer)
        Me.setCurrentTargetLayerInterface(CollidableDestroyableDamageableLayer.getNullInstance())
        Me.setTrackingWaypoint(False)
        Dim MAX As Integer = JInteger.f_MAX_VALUE
        Me.setCurrentTargetDistance(MAX)
        TrackingEventHandler.getInstance().fireEvent(Me.f_associatedAdvancedRTSGameLayer.getTrackingEvent())
        End Sub
    

        Public Overloads Overrides Function isWaypointListEmptyOrOnlyTargets() As Boolean
        Dim list As BasicArrayList = Me.f_targetList
        If list.size() = 0 Then
            Return True
        End If
        If True Then
        Dim index As Integer = list.size() - 1
        Do While index >= 0
            Dim layerInterface As AdvancedRTSGameLayer = CType(list.[get](index), AdvancedRTSGameLayer)
            If layerInterface.isWaypointListEmptyOrOnlyTargets() Then
                Return False
            End If
        jcontinue2:
            index -= 1
        Loop
        End If
        jbreak2:
        Return True
        End Function
    

        Public Overloads Function isCloseRange(ByVal layerInterface As AdvancedRTSGameLayer, ByVal targetDistance As Integer) As Boolean
        Return targetDistance < (Me.f_closeRange + layerInterface.getHalfHeight())
        End Function
    

        Public Overloads Overrides Function isInSensorRange(ByVal layerInterface As CollidableDestroyableDamageableLayer, ByVal targetDistance As Integer) As Boolean
        Return targetDistance < (Me.f_sensorRange + layerInterface.getHalfHeight())
        End Function
    

        Public Overloads Overrides Function getCurrentTargetingStateString() As String
        Dim stringBuffer As StringMaker = New StringMaker()
        If Not JR.same(Me.f_currentTargetLayerInterfaceP, CollidableDestroyableDamageableLayer.getNullInstance()) Then
            stringBuffer.append(UnitWaypointBehavior2.f_TARGET_LAYER)
            stringBuffer.append(Me.f_commonSeps.f_SPACE)
            stringBuffer.append(Me.f_currentTargetLayerInterfaceP.getName())
            stringBuffer.append(" with ")
            stringBuffer.append(UnitWaypointBehavior2.f_TARGET_DISTANCE)
            stringBuffer.append(Me.f_commonSeps.f_SPACE)
            stringBuffer.appendint(Me.getCurrentTargetDistance())
        End If
        Return JR.toString(stringBuffer)
        End Function
    

        Public Overloads Overrides Sub addWaypointFromUser(ByVal advancedRTSGameLayer As AdvancedRTSGameLayer)
        If advancedRTSGameLayer.isDestroyed() Then
            Throw JR.toThrow(New JException("Trying to add a dead: " & JR.str(advancedRTSGameLayer)))
        End If
        Me.f_associatedAdvancedRTSGameLayer.f_waypoint2LogHelperP.addWaypointFromUser(Me.f_associatedAdvancedRTSGameLayer, advancedRTSGameLayer)
        Me.f_targetList.clear()
        Me.f_targetList.add(advancedRTSGameLayer)
        Me.clearTarget()
        End Sub
    

        Public Overloads Overrides Sub addBuildingChase(ByVal allbinaryLayer As AllBinaryLayer, ByVal cellPosition As GeographicMapCellPosition)
        If Not (Me.f_buildingSteeringVisitor.getList().contains(allbinaryLayer)) Then
            Me.f_buildingSteeringVisitor.getList().add(allbinaryLayer)
            Me.f_buildingSteeringVisitor.getPositionList().add(cellPosition)
        End If
        If Not (Me.getSteeringVisitorList().contains(Me.f_buildingSteeringVisitor)) Then
            Me.getSteeringVisitorList().add(Me.f_buildingSteeringVisitor)
        End If
        End Sub
    

        Public Overloads Function buildingChase(ByVal allbinaryLayer As AllBinaryLayer, ByVal cellPosition As GeographicMapCellPosition) As Boolean
        Return Me.f_associatedAdvancedRTSGameLayer.buildingChase(allbinaryLayer, cellPosition)
        End Function
    End Class

    Public Class BuildingSteeringVisitor
        Inherits SteeringVisitor
        Public f_positionList As BasicArrayList

        Public Sub New()
            Me.jfields_BuildingSteeringVisitor()
        End Sub

        Private Sub jfields_BuildingSteeringVisitor()
            Me.f_positionList = New BasicArrayListD()
        End Sub
        

        Public Overridable Overloads Function visit(ByVal anyType As Object) As Object
            Dim logUtil As LogUtil = LogUtil.getInstance()
            Try
                If Me.getList().size() > 0 Then
                    Dim allbinaryLayer As AllBinaryLayer = CType(Me.getList().[get](0), AllBinaryLayer)
                    Dim cellPosition As GeographicMapCellPosition = CType(Me.getPositionList().[get](0), GeographicMapCellPosition)
                    Dim clear As Boolean = Me.buildingChase(allbinaryLayer, cellPosition)
                    If clear Then
                        Me.getList().clear()
                        Me.f_positionList.clear()
                        Return NullUtil.getInstance().f_NULL_OBJECT
                    End If
                    Return BooleanFactory.getInstance().f_FALSE
                End If
                Return NullUtil.getInstance().f_NULL_OBJECT
            Catch jex1 As System.Exception
                Dim jt1 As Object = JR.throwable(jex1)
                If TypeOf jt1 Is JException Then
                    Dim e As JException = jt1
                Dim commonStrings As CommonStrings = CommonStrings.getInstance()
                logUtil.put(commonStrings.f_EXCEPTION, Me, "visit", e)
                Return NullUtil.getInstance().f_NULL_OBJECT
                Else
                    Throw
                End If
            End Try
        End Function
        

        Public Overridable Overloads Function getPositionList() As BasicArrayList
            Return Me.f_positionList
        End Function
    End Class

End Namespace

