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

    Public Class Waypoint
        Inherits WaypointBase
        Implements BuildingEventListenerInterface
        Public f_logUtil As LogUtil
        Public f_basicArrayListUtil As BasicArrayListUtil
        Public f_ownerLayer As PathFindingLayerInterface
        Public f_endList As BasicArrayList
        Public f_paths As BasicArrayList()()

        Private Sub jfields_Waypoint()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_basicArrayListUtil = BasicArrayListUtil.getInstance()
            Me.f_endList = Me.f_basicArrayListUtil.getImmutableInstance()
            Me.f_paths = Me.f_basicArrayListUtil.f_NULL_ARRAY_OF_ARRAY
        End Sub
    

        Public Sub New(ByVal ownerLayer As PathFindingLayerInterface, ByVal sound As Sound)
            MyBase.New(sound)
            Me.jfields_Waypoint()
        
        Me.f_ownerLayer = ownerLayer
        End Sub
    

        Public Overloads Overrides Sub setAllBinaryGameLayerManager(ByVal allBinaryGameLayerManager As AllBinaryGameLayerManager)
        MyBase.setAllBinaryGameLayerManager(allBinaryGameLayerManager)
        Dim geographicMapCompositeInterface As GeographicMapCompositeInterface = CType(allBinaryGameLayerManager, GeographicMapCompositeInterface)
        Dim geographicMapInterface As BasicGeographicMap = geographicMapCompositeInterface.getGeographicMapInterface()(0)
        Dim tiledLayer As AllBinaryTiledLayer = geographicMapInterface.getAllBinaryTiledLayer()
        If Not JR.same(Me.f_paths, Me.f_basicArrayListUtil.f_NULL_ARRAY_OF_ARRAY) Then
            Throw JR.toThrow(New JRuntimeException())
        End If
        Me.f_endList = Me.f_ownerLayer.getEndGeographicMapCellPositionList()
        Me.f_paths = JR.newArray2(Of BasicArrayList)(tiledLayer.getColumns(), tiledLayer.getRows())
        Me.clearPaths()
        End Sub
    

        Public Overridable Overloads Sub releaseCachedPaths()
        If True Then
        Dim columnIndex As Integer = Me.f_paths.Length
        Do While (JR.preDec(columnIndex)) >= 0
            If True Then
            Dim rowIndex As Integer = Me.f_paths.Length
            Do While (JR.preDec(rowIndex)) >= 0
                Dim pathsList As BasicArrayList = Me.f_paths(columnIndex)(rowIndex)
                If Not JR.same(pathsList, Me.f_basicArrayListUtil.getImmutableInstance()) Then
                    BasicGeographicMapExtractedPathsCacheFactory.getInstance().release(pathsList)
                End If
            jcontinue2:
            Loop
            End If
            jbreak2:
        jcontinue1:
        Loop
        End If
        jbreak1:
        End Sub
    

        Public Overloads Overrides Function getPathsListFromCacheOnly(ByVal geographicMapCellPosition As GeographicMapCellPosition) As BasicArrayList
        Return Me.f_paths(geographicMapCellPosition.getColumn())(geographicMapCellPosition.getRow())
        End Function
    

        Public Overloads Overrides Function getPathsListRunnable(ByVal geographicMapCellPosition As GeographicMapCellPosition) As BasicArrayList
        Dim pathsList As BasicArrayList = Me.f_paths(geographicMapCellPosition.getColumn())(geographicMapCellPosition.getRow())
        If JR.same(pathsList, Me.f_basicArrayListUtil.getImmutableInstance()) Then
            pathsList = Me.createPaths(geographicMapCellPosition)
            Me.f_paths(geographicMapCellPosition.getColumn())(geographicMapCellPosition.getRow()) = pathsList
        End If
        Return pathsList
        End Function
    

        Public Overridable Overloads Function getEndGeographicMapCellPosition(ByVal startGeographicMapCellPosition As GeographicMapCellPosition) As GeographicMapCellPosition
        Dim endGeographicMapCellPosition As GeographicMapCellPosition = CType(Me.f_basicArrayListUtil.getRandom(Me.f_endList), GeographicMapCellPosition)
        If JR.same(startGeographicMapCellPosition, endGeographicMapCellPosition) Then
            If True Then
            Dim index As Integer = Me.f_endList.size() - 1
            Do While index >= 0
                endGeographicMapCellPosition = CType(Me.f_endList.[get](index), GeographicMapCellPosition)
                If Not JR.same(startGeographicMapCellPosition, endGeographicMapCellPosition) Then
                    GoTo jbreak3
                End If
            jcontinue3:
                index -= 1
            Loop
            End If
            jbreak3:
        End If
        Return endGeographicMapCellPosition
        End Function
    

        Public Overloads Function createPaths(ByVal startGeographicMapCellPosition As GeographicMapCellPosition) As BasicArrayList
        If Me.f_endList.size() = 0 Then
            Return Me.f_basicArrayListUtil.getImmutableInstance()
        End If
        Dim endGeographicMapCellPosition As GeographicMapCellPosition = Me.getEndGeographicMapCellPosition(startGeographicMapCellPosition)
        If endGeographicMapCellPosition Is Nothing Then
            Return Me.f_basicArrayListUtil.getImmutableInstance()
        End If
        If JR.same(startGeographicMapCellPosition, endGeographicMapCellPosition) Then
            If Me.f_ownerLayer.shouldHandleStartSameAsEnd() Then
                Return Me.f_basicArrayListUtil.getImmutableInstance()
            Else
                Throw JR.toThrow(New JException("Start should not be End: " & JR.str(Me.f_endList.size())))
            End If
        End If
        Dim geographicMapCompositeInterface As GeographicMapCompositeInterface = CType(Me.f_allBinaryGameLayerManagerP, GeographicMapCompositeInterface)
        Dim geographicMapInterface As BasicGeographicMap = geographicMapCompositeInterface.getGeographicMapInterface()(0)
        Dim raceTrackGeographicMap As RaceTrackGeographicMap = CType(geographicMapInterface, RaceTrackGeographicMap)
        Dim raceTrackGeographicMapCellTypeFactory As GeographicMapCellTypeFactory = raceTrackGeographicMap.getGeographicMapCellTypeFactory()
        Dim customMapGenerator As CustomMapGenerator = CType(raceTrackGeographicMap.getCustomMapGenerator(), CustomMapGenerator)
        customMapGenerator.copyMapIntoCustomMap()
        Dim customMapArray As Integer()() = customMapGenerator.getCustomMapArray()
        customMapArray(startGeographicMapCellPosition.getRow())(startGeographicMapCellPosition.getColumn()) = raceTrackGeographicMapCellTypeFactory.getStartType()
        customMapArray(endGeographicMapCellPosition.getRow())(endGeographicMapCellPosition.getColumn()) = raceTrackGeographicMapCellTypeFactory.getEndType()
        Dim pathFindingInfo As PathFindingInfo = PathFindingInfoFactory.getInstance().getInstancePathFindingInfo(raceTrackGeographicMap, customMapArray)
        Dim list As BasicArrayList = PathGenerator.getInstance().getInstanceNoCache(geographicMapInterface, pathFindingInfo, 2)
        If list.size() < 1 Then
            Throw JR.toThrow(New JException("Path may have been cleared by clearing caching"))
        End If
        Return list
        End Function
    

        Public Overloads Overrides Sub onEvent(ByVal eventObject As AllBinaryEventObject)
        ForcedLogUtil.log(EventStrings.getInstance().f_PERFORMANCE_MESSAGE, Me)
        End Sub
    

        Public Overridable Overloads Sub onBuildingEvent(ByVal [event] As RTSLayerEvent)
        Me.clearPaths()
        End Sub
    

        Public Overloads Sub clearPaths()
        If True Then
        Dim columnIndex As Integer = Me.f_paths.Length
        Do While (JR.preDec(columnIndex)) >= 0
            If True Then
            Dim rowIndex As Integer = Me.f_paths.Length
            Do While (JR.preDec(rowIndex)) >= 0
                Me.f_paths(columnIndex)(rowIndex) = Me.f_basicArrayListUtil.getImmutableInstance()
            jcontinue5:
            Loop
            End If
            jbreak5:
        jcontinue4:
        Loop
        End If
        jbreak4:
        End Sub
    

        Public Overloads Overrides Sub reset()
        Me.getConnectedWaypointList().clear()
        Me.releaseCachedPaths()
        End Sub
    

        Public Overloads Overrides Sub visit(ByVal unitLayer As PathFindingLayerInterface)
        If unitLayer.getGroupInterface()(0) <> Me.f_ownerLayer.getGroupInterface()(0) Then
            Return
        End If
        Dim size As Integer = Me.getConnectedWaypointList().size()
        If size > 0 Then
            Dim unitWaypointBehavior As UnitWaypointBehavior = CType(unitLayer.getWaypointBehavior(), UnitWaypointBehavior)
            Do While Me.getConnectedWaypointList().size() > 0
                Dim rtsLayer As CollidableDestroyableDamageableLayer = CType(Me.getConnectedWaypointList().[get](0), CollidableDestroyableDamageableLayer)
                If rtsLayer.isDestroyed() Then
                    Me.getConnectedWaypointList().remove(rtsLayer)
                Else
                    unitLayer.handleCost(Me.f_ownerLayer)
                    unitWaypointBehavior.insertWaypoint(0, rtsLayer)
                    GoTo jbreak6
                End If
            jcontinue6:
            Loop
            jbreak6:
        End If
        End Sub

        Private Sub jimpl_BuildingEventListenerInterface_onBuildingEvent_1(ByVal jp0 As RTSLayerEvent) Implements BuildingEventListenerInterface.onBuildingEvent
            Me.onBuildingEvent(jp0)
        End Sub

        Private Sub jimpl_EventListenerInterface_onEvent_1(ByVal jp0 As AllBinaryEventObject) Implements EventListenerInterface.onEvent
            Me.onEvent(jp0)
        End Sub
    End Class

End Namespace

