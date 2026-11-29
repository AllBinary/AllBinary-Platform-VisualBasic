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

    Public Class MultipassNoCacheWaypoint
        Inherits WaypointBase
        Implements BuildingEventListenerInterface
        Public f_logUtil As LogUtil
        Public f_ownerLayer As PathFindingLayerInterface

        Private Sub jfields_MultipassNoCacheWaypoint()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New(ByVal ownerLayer As PathFindingLayerInterface, ByVal sound As Sound)
            MyBase.New(sound)
            Me.jfields_MultipassNoCacheWaypoint()
        
        Me.f_ownerLayer = ownerLayer
        End Sub
    

        Public Overloads Overrides Sub setAllBinaryGameLayerManager(ByVal allBinaryGameLayerManager As AllBinaryGameLayerManager)
        MyBase.setAllBinaryGameLayerManager(allBinaryGameLayerManager)
        End Sub
    

        Public Overridable Overloads Sub releaseCachedPaths()
        End Sub
    

        Public Overloads Overrides Function getPathFindingInfo(ByVal geographicMapCellPosition As GeographicMapCellPosition) As PathFindingInfo
        Dim startGeographicMapCellPosition As GeographicMapCellPosition = geographicMapCellPosition
        Dim endGeographicMapCellPosition As GeographicMapCellPosition = Me.getEndGeographicMapCellPosition(startGeographicMapCellPosition)
        If endGeographicMapCellPosition Is Nothing Then
            Return PathFindingInfo.f_NULL_PATH_FINDING_INFO
        End If
        If JR.same(startGeographicMapCellPosition, endGeographicMapCellPosition) Then
            If Me.f_ownerLayer.shouldHandleStartSameAsEnd() Then
                Return PathFindingInfo.f_NULL_PATH_FINDING_INFO
            Else
                Throw JR.toThrow(New JException("Start should not be End: " & JR.str(endGeographicMapCellPosition)))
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
        Return pathFindingInfo
        End Function
    

        Public Overloads Overrides Function getPathsList(ByVal geographicMapCellPosition As GeographicMapCellPosition, ByVal pathFindingInfo As PathFindingInfo, ByVal multipassState As MultipassState) As BasicArrayList
        Try
            If pathFindingInfo Is Nothing Then
                Me.f_logUtil.putF("pathFindingInfo: " & JR.str(pathFindingInfo), Me, "getPathsList")
                Return BasicArrayListUtil.getInstance().getImmutableInstance()
            End If
            Dim geographicMapCompositeInterface As GeographicMapCompositeInterface = CType(Me.f_allBinaryGameLayerManagerP, GeographicMapCompositeInterface)
            Dim geographicMapInterface As BasicGeographicMap = geographicMapCompositeInterface.getGeographicMapInterface()(0)
            Dim list As BasicArrayList = PathGenerator.getInstance().createN(geographicMapInterface, pathFindingInfo, 2, multipassState)
            If (list IsNot Nothing) AndAlso (Not JR.same(list, BasicArrayListUtil.getInstance().getImmutableInstance())) Then
                If list.size() < 1 Then
                    Throw JR.toThrow(New JException("Path may have been cleared by clearing caching"))
                End If
                Return list
            End If
            Return BasicArrayListUtil.getInstance().getImmutableInstance()
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Dim commonStrings As CommonStrings = CommonStrings.getInstance()
            Me.f_logUtil.put(commonStrings.f_EXCEPTION, Me, "getPathsList", e)
            Return BasicArrayListUtil.getInstance().getImmutableInstance()
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Function getEndGeographicMapCellPosition(ByVal startGeographicMapCellPosition As GeographicMapCellPosition) As GeographicMapCellPosition
        Dim endList As BasicArrayList = Me.f_ownerLayer.getEndGeographicMapCellPositionList()
        Dim endGeographicMapCellPosition As GeographicMapCellPosition = CType(BasicArrayListUtil.getInstance().getRandom(endList), GeographicMapCellPosition)
        If JR.same(startGeographicMapCellPosition, endGeographicMapCellPosition) Then
            If True Then
            Dim index As Integer = endList.size() - 1
            Do While index >= 0
                endGeographicMapCellPosition = CType(endList.[get](index), GeographicMapCellPosition)
                If Not JR.same(startGeographicMapCellPosition, endGeographicMapCellPosition) Then
                    GoTo jbreak1
                End If
            jcontinue1:
                index -= 1
            Loop
            End If
            jbreak1:
        End If
        Return endGeographicMapCellPosition
        End Function
    

        Public Overloads Overrides Sub onEvent(ByVal eventObject As AllBinaryEventObject)
        ForcedLogUtil.log(EventStrings.getInstance().f_PERFORMANCE_MESSAGE, Me)
        End Sub
    

        Public Overridable Overloads Sub onBuildingEvent(ByVal [event] As RTSLayerEvent)
        End Sub
    

        Public Overloads Overrides Sub reset()
        Me.getConnectedWaypointList().clear()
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
                    GoTo jbreak2
                End If
            jcontinue2:
            Loop
            jbreak2:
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

