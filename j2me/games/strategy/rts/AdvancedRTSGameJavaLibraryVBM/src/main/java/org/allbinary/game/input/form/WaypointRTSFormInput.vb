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

    Public Class WaypointRTSFormInput
        Inherits RTSFormInput
        Public f_WAYPOINT_EVENT As RTSLayerEvent
        Public f_dragToSpotGameNotificationEvent As GameNotificationEvent
        Public f_spotTakenGameNotificationEvent As GameNotificationEvent
        Public f_buildingCollisionGameNotificationEvent As GameNotificationEvent
        Public f_roadCollisionGameNotificationEvent As GameNotificationEvent
        Public f_newWaypointGameNotificationEvent As GameNotificationEvent
        Public f_noMoneyGameNotificationEvent As GameNotificationEvent
        Public f_isPrimaryWaypointCreator As Boolean
        Public f_stickyAssociatedRtsLayer As PathFindingLayerInterface

        Private Sub jfields_WaypointRTSFormInput()
            Me.f_WAYPOINT_EVENT = New RTSLayerEvent(NullRTSLayer.f_NULL_RTS_LAYER)
            Me.f_stickyAssociatedRtsLayer = NullPathFindingLayer.f_NULL_PATH_FINDING_LAYER
        End Sub
    

        Public Sub New(ByVal groupInterface As Group(), ByVal isPrimaryWaypointCreator As Boolean)
            MyBase.New(groupInterface)
            Me.jfields_WaypointRTSFormInput()
        
        Me.f_isPrimaryWaypointCreator = isPrimaryWaypointCreator
        Dim smallIntegerSingletonFactory As SmallIntegerSingletonFactory = SmallIntegerSingletonFactory.getInstance()
        Dim basicColorFactory As BasicColorFactory = BasicColorFactory.getInstance()
        Me.f_dragToSpotGameNotificationEvent = New GameNotificationEvent(Me, RTSGameStrings.getInstance().f_DRAG_TO_SPOT, smallIntegerSingletonFactory.getAt(2), basicColorFactory.f_WHITE, BooleanFactory.getInstance().f_FALSE)
        Me.f_spotTakenGameNotificationEvent = New GameNotificationEvent(Me, RTSGameStrings.getInstance().f_SPOT_TAKEN, smallIntegerSingletonFactory.getAt(2), basicColorFactory.f_WHITE, BooleanFactory.getInstance().f_FALSE)
        Me.f_buildingCollisionGameNotificationEvent = New GameNotificationEvent(Me, RTSGameStrings.getInstance().f_BUILDING_COLLISION, smallIntegerSingletonFactory.getAt(2), basicColorFactory.f_WHITE, BooleanFactory.getInstance().f_FALSE)
        Me.f_roadCollisionGameNotificationEvent = New GameNotificationEvent(Me, RTSGameStrings.getInstance().f_ROAD_COLLISION, smallIntegerSingletonFactory.getAt(2), basicColorFactory.f_WHITE, BooleanFactory.getInstance().f_FALSE)
        Me.f_newWaypointGameNotificationEvent = New GameNotificationEvent(Me, RTSGameStrings.getInstance().f_NEW_WAYPOINT, smallIntegerSingletonFactory.getAt(2), basicColorFactory.f_WHITE, BooleanFactory.getInstance().f_FALSE)
        Me.f_noMoneyGameNotificationEvent = New GameNotificationEvent(Me, RTSGameStrings.getInstance().f_NO_MONEY, smallIntegerSingletonFactory.getAt(2), basicColorFactory.f_WHITE, BooleanFactory.getInstance().f_FALSE)
        End Sub
    

        Public Overloads Overrides Sub setAllBinaryGameLayerManager(ByVal allBinaryGameLayerManager As AllBinaryGameLayerManager)
        MyBase.setAllBinaryGameLayerManager(allBinaryGameLayerManager)
        Dim geographicMapCompositeInterface As GeographicMapCompositeInterface = CType(allBinaryGameLayerManager, GeographicMapCompositeInterface)
        Dim geographicMapInterface As BasicGeographicMap = geographicMapCompositeInterface.getGeographicMapInterface()(0)
        Me.f_dragToSpotGameNotificationEvent.setBasicColorP(geographicMapInterface.getForegroundBasicColor())
        Me.f_spotTakenGameNotificationEvent.setBasicColorP(geographicMapInterface.getForegroundBasicColor())
        Me.f_buildingCollisionGameNotificationEvent.setBasicColorP(geographicMapInterface.getForegroundBasicColor())
        Me.f_roadCollisionGameNotificationEvent.setBasicColorP(geographicMapInterface.getForegroundBasicColor())
        Me.f_newWaypointGameNotificationEvent.setBasicColorP(geographicMapInterface.getForegroundBasicColor())
        Me.f_noMoneyGameNotificationEvent.setBasicColorP(geographicMapInterface.getForegroundBasicColor())
        End Sub
    

        Public Overloads Overrides Sub processAtPoint(ByVal associatedRtsLayer As CollidableDestroyableDamageableLayer, ByVal rtsPlayerLayerInterface As RTSPlayerLayerInterface, ByVal layerManager As AllBinaryLayerManager, ByVal point As GPoint)
        MyBase.process(layerManager)
        If Me.isStickyItemSelected() OrElse (JR.same(associatedRtsLayer, CollidableDestroyableDamageableLayer.getNullInstance())) Then
            If Me.isStickyItemSelected() AndAlso (JR.same(associatedRtsLayer, CollidableDestroyableDamageableLayer.getNullInstance())) Then
                Dim geographicMapCompositeInterface As GeographicMapCompositeInterface = CType(layerManager, GeographicMapCompositeInterface)
                Dim geographicMapInterface As BasicGeographicMap = geographicMapCompositeInterface.getGeographicMapInterface()(0)
                Dim allBinaryTiledLayer As AllBinaryTiledLayer = geographicMapInterface.getAllBinaryTiledLayer()
                Dim x As Integer = point.getX() + allBinaryTiledLayer.getXP()
                Dim y As Integer = point.getY() + allBinaryTiledLayer.getYP()
                Dim geographicMapCellPosition As GeographicMapCellPosition = geographicMapInterface.getCellPositionAtXY(x, y)
                Me.processCellPosition(rtsPlayerLayerInterface, layerManager, geographicMapCellPosition)
            Else
                If Not (rtsPlayerLayerInterface.implmentsArtificialIntelligenceCompositeInterface()) Then
                    GameNotificationEventHandler.getInstance().fireEvent(Me.f_dragToSpotGameNotificationEvent)
                End If
            End If
        Else
            If Not (rtsPlayerLayerInterface.implmentsArtificialIntelligenceCompositeInterface()) Then
                GameNotificationEventHandler.getInstance().fireEvent(Me.f_spotTakenGameNotificationEvent)
            End If
        End If
        End Sub
    

        Public Overloads Sub processCellPosition(ByVal rtsPlayerLayerInterface As RTSPlayerLayerInterface, ByVal layerManager As AllBinaryLayerManager, ByVal geographicMapCellPosition As GeographicMapCellPosition)
        Dim itemIndex As Integer = Me.getSelectedStickyItemIndex()
        If Me.f_newUnconstructedRTSLayerInterfaceArray(itemIndex) = CollidableDestroyableDamageableLayer.getNullInstance() Then
            Me.f_newUnconstructedRTSLayerInterfaceArray(itemIndex) = Me.getInstance(layerManager, Me.getSelectedStickyItem(), geographicMapCellPosition)
        Else
            Dim cellPoint As GPoint = geographicMapCellPosition.getPoint()
            Dim rtsLayer As RTSLayer = CType(Me.f_newUnconstructedRTSLayerInterfaceArray(itemIndex), RTSLayer)
            rtsLayer.setPosition(cellPoint.getX(), cellPoint.getY(), rtsLayer.getZP())
            Dim geographicMapCompositeInterface As GeographicMapCompositeInterface = CType(rtsLayer.f_allBinaryGameLayerManagerP, GeographicMapCompositeInterface)
            Dim geographicMapInterface As BasicGeographicMap = geographicMapCompositeInterface.getGeographicMapInterface()(0)
            rtsLayer.f_geographicMapCellPositionAreaBase.update(geographicMapInterface)
        End If
        Me.attemptBuild(rtsPlayerLayerInterface, layerManager, CType(Me.f_newUnconstructedRTSLayerInterfaceArray(itemIndex), RTSLayer), itemIndex)
        End Sub
    

        Public Overloads Overrides Sub processStickyGameSpecific(ByVal associatedRtsLayer As CollidableDestroyableDamageableLayer, ByVal rtsPlayerLayerInterface As RTSPlayerLayerInterface, ByVal layerManager As AllBinaryLayerManager, ByVal item As ABCustomItem, ByVal index As Integer)
        Me.f_logUtil.putF("Set Sticking Item: " & JR.str(item), Me, "processSticky")
        Me.setSelectedStickyItem(item)
        Me.setSelectedStickyItemIndex(index)
        Me.setStickyItemSelected(True)
        Me.f_stickyAssociatedRtsLayer = CType(associatedRtsLayer, RTSLayer)
        Me.getHashtable().put(Layer.f_ID, associatedRtsLayer)
        End Sub
    

        Public Overridable Overloads Function attemptBuild(ByVal rtsPlayerLayerInterface As RTSPlayerLayerInterface, ByVal layerManager As AllBinaryLayerManager, ByVal layerInterface As RTSLayer, ByVal itemIndex As Integer) As Boolean
        Me.f_logUtil.putF("Layer: " & JR.str(layerInterface), Me, "attemptBuild")
        If layerInterface Is Nothing Then
            Me.f_logUtil.put("Layer was null", Me, "attemptBuild", New JException())
            Return False
        End If
        Dim geographicMapCellPositionArea As GeographicMapCellPositionAreaBase = layerInterface.f_geographicMapCellPositionAreaBase
        Dim list As BasicArrayList = geographicMapCellPositionArea.getOccupyingGeographicMapCellPositionList()
        If DropCellPositionHistory.getInstance().anyCellPositionWithDrop(list) OrElse WaypointCellPositionHistory.getInstance().anyCellPositionWithDrop(list) Then
            rtsPlayerLayerInterface.add(ErrorSound.getInstance())
            If Not (rtsPlayerLayerInterface.implmentsArtificialIntelligenceCompositeInterface()) Then
                GameNotificationEventHandler.getInstance().fireEvent(Me.f_buildingCollisionGameNotificationEvent)
            End If
            Return False
        End If
        Dim geographicMapCompositeInterface As GeographicMapCompositeInterface = CType(layerManager, GeographicMapCompositeInterface)
        Dim geographicMapInterface As BasicGeographicMap = geographicMapCompositeInterface.getGeographicMapInterface()(0)
        Dim raceTrackGeographicMapCellTypeFactory As RaceTrackGeographicMapCellTypeFactory = CType(geographicMapInterface.getGeographicMapCellTypeFactory(), RaceTrackGeographicMapCellTypeFactory)
        Dim geographicMapCellType As GeographicMapCellType = Nothing
        If True Then
        Dim index As Integer = list.size()
        Do While (JR.preDec(index)) >= 0
            geographicMapCellType = geographicMapInterface.getCellTypeAt(CType(list.[get](index), GeographicMapCellPosition))
            If raceTrackGeographicMapCellTypeFactory.isPath(geographicMapCellType) Then
                rtsPlayerLayerInterface.add(ErrorSound.getInstance())
                If Not (rtsPlayerLayerInterface.implmentsArtificialIntelligenceCompositeInterface()) Then
                    GameNotificationEventHandler.getInstance().fireEvent(Me.f_roadCollisionGameNotificationEvent)
                End If
                Return False
            End If
        jcontinue1:
        Loop
        End If
        jbreak1:
        Dim cost As Integer = layerInterface.getCost()
        Dim capital As Capital = rtsPlayerLayerInterface.getCapital()
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append("Trying to Build: ")
        stringBuffer.append(layerInterface.getName())
        stringBuffer.append(" for: $")
        stringBuffer.appendint(cost)
        stringBuffer.append(" with ")
        stringBuffer.appendint(capital.getTotalMoney())
        Me.f_logUtil.putF(JR.toString(stringBuffer), Me, "attemptBuild")
        If cost <= capital.getTotalMoney() Then
            layerInterface.construct(rtsPlayerLayerInterface)
            Me.f_newUnconstructedRTSLayerInterfaceArray(itemIndex) = CollidableDestroyableDamageableLayer.getNullInstance()
            capital.removeMoney(cost)
            WaypointCellPositionHistory.getInstance().addList(list, layerInterface)
            Dim geographicMapCellPosition As GeographicMapCellPosition = geographicMapInterface.getCellPositionAtXY(layerInterface.getXP(), layerInterface.getYP())
            Dim waypointLayer As WaypointLayer = CType(layerInterface, WaypointLayer)
            Me.addWayPoint(waypointLayer)
            Dim rtsPlayerGameInput As RTSPlayerGameInput = CType(rtsPlayerLayerInterface.getPlayerGameInput(), RTSPlayerGameInput)
            rtsPlayerGameInput.setSelectedRTSLayer(layerInterface, geographicMapCellPosition)
            Dim advancedRTSPlayerLayerInterface As AdvancedRTSPlayerLayerInterface = CType(rtsPlayerLayerInterface, AdvancedRTSPlayerLayerInterface)
            advancedRTSPlayerLayerInterface.getAdvancedPlayerOwnedRTSLayers().addWaypoint(layerInterface)
            layerManager.append(layerInterface)
            Dim waypointAvancedRTSGameLayer As AdvancedRTSGameLayer = CType(waypointLayer, AdvancedRTSGameLayer)
            rtsPlayerLayerInterface.add(waypointAvancedRTSGameLayer.getWaypointBehavior().getWaypoint().getSound())
            If Not (rtsPlayerLayerInterface.implmentsArtificialIntelligenceCompositeInterface()) Then
                GameNotificationEventHandler.getInstance().fireEvent(Me.f_newWaypointGameNotificationEvent)
            End If
            Return True
        Else
            rtsPlayerLayerInterface.add(ErrorSound.getInstance())
            If Not (rtsPlayerLayerInterface.implmentsArtificialIntelligenceCompositeInterface()) Then
                GameNotificationEventHandler.getInstance().fireEvent(Me.f_noMoneyGameNotificationEvent)
            End If
            Return False
        End If
        End Function
    

        Public Overloads Sub addWayPoint(ByVal layerInterface As WaypointLayer)
        Dim stickyAssociatedAdvandedRtsLayer As AdvancedRTSGameLayer = CType(Me.f_stickyAssociatedRtsLayer, AdvancedRTSGameLayer)
        Dim list As BasicArrayList = stickyAssociatedAdvandedRtsLayer.getWaypointBehavior().getOwnedWaypointList()
        RTSLayerUtil.getInstance().destroyAndClear(list)
        list.add(layerInterface)
        If Me.f_isPrimaryWaypointCreator Then
            PrimaryWaypointHelper.getInstance().setWaypointLayer(layerInterface)
        End If
        Me.f_WAYPOINT_EVENT.setRtsLayer(layerInterface)
        WaypointEventHandlerFactory.getInstance(layerInterface.getGroupInterface()(0)).fireEvent(Me.f_WAYPOINT_EVENT)
        End Sub
    End Class

End Namespace

