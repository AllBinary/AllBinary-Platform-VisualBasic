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
    

        Public Sub New(ByVal groupInterface_ As Group(), ByVal isPrimaryWaypointCreator As Boolean)
            MyBase.New(groupInterface_)
            Me.jfields_WaypointRTSFormInput()
        
        Me.f_isPrimaryWaypointCreator = isPrimaryWaypointCreator
        Dim smallIntegerSingletonFactory_ As SmallIntegerSingletonFactory = SmallIntegerSingletonFactory.getInstance()
        Dim basicColorFactory_ As BasicColorFactory = BasicColorFactory.getInstance()
        Me.f_dragToSpotGameNotificationEvent = New GameNotificationEvent(Me, RTSGameStrings.getInstance().f_DRAG_TO_SPOT, smallIntegerSingletonFactory_.getAt(2), basicColorFactory_.f_WHITE, BooleanFactory.getInstance().f_FALSE)
        Me.f_spotTakenGameNotificationEvent = New GameNotificationEvent(Me, RTSGameStrings.getInstance().f_SPOT_TAKEN, smallIntegerSingletonFactory_.getAt(2), basicColorFactory_.f_WHITE, BooleanFactory.getInstance().f_FALSE)
        Me.f_buildingCollisionGameNotificationEvent = New GameNotificationEvent(Me, RTSGameStrings.getInstance().f_BUILDING_COLLISION, smallIntegerSingletonFactory_.getAt(2), basicColorFactory_.f_WHITE, BooleanFactory.getInstance().f_FALSE)
        Me.f_roadCollisionGameNotificationEvent = New GameNotificationEvent(Me, RTSGameStrings.getInstance().f_ROAD_COLLISION, smallIntegerSingletonFactory_.getAt(2), basicColorFactory_.f_WHITE, BooleanFactory.getInstance().f_FALSE)
        Me.f_newWaypointGameNotificationEvent = New GameNotificationEvent(Me, RTSGameStrings.getInstance().f_NEW_WAYPOINT, smallIntegerSingletonFactory_.getAt(2), basicColorFactory_.f_WHITE, BooleanFactory.getInstance().f_FALSE)
        Me.f_noMoneyGameNotificationEvent = New GameNotificationEvent(Me, RTSGameStrings.getInstance().f_NO_MONEY, smallIntegerSingletonFactory_.getAt(2), basicColorFactory_.f_WHITE, BooleanFactory.getInstance().f_FALSE)
        End Sub
    

        Public Overloads Overrides Sub setAllBinaryGameLayerManager(ByVal allBinaryGameLayerManager_ As AllBinaryGameLayerManager)
        MyBase.setAllBinaryGameLayerManager(allBinaryGameLayerManager_)
        Dim geographicMapCompositeInterface_ As GeographicMapCompositeInterface = CType(allBinaryGameLayerManager_, GeographicMapCompositeInterface)
        Dim geographicMapInterface_ As BasicGeographicMap = geographicMapCompositeInterface_.getGeographicMapInterface()(0)
        Me.f_dragToSpotGameNotificationEvent.setBasicColorP(geographicMapInterface_.getForegroundBasicColor())
        Me.f_spotTakenGameNotificationEvent.setBasicColorP(geographicMapInterface_.getForegroundBasicColor())
        Me.f_buildingCollisionGameNotificationEvent.setBasicColorP(geographicMapInterface_.getForegroundBasicColor())
        Me.f_roadCollisionGameNotificationEvent.setBasicColorP(geographicMapInterface_.getForegroundBasicColor())
        Me.f_newWaypointGameNotificationEvent.setBasicColorP(geographicMapInterface_.getForegroundBasicColor())
        Me.f_noMoneyGameNotificationEvent.setBasicColorP(geographicMapInterface_.getForegroundBasicColor())
        End Sub
    

        Public Overloads Overrides Sub processAtPoint(ByVal associatedRtsLayer As CollidableDestroyableDamageableLayer, ByVal rtsPlayerLayerInterface_ As RTSPlayerLayerInterface, ByVal layerManager_ As AllBinaryLayerManager, ByVal point As GPoint)
        MyBase.process(layerManager_)
        If Me.isStickyItemSelected() OrElse (JR.same(associatedRtsLayer, CollidableDestroyableDamageableLayer.getNullInstance())) Then
            If Me.isStickyItemSelected() AndAlso (JR.same(associatedRtsLayer, CollidableDestroyableDamageableLayer.getNullInstance())) Then
                Dim geographicMapCompositeInterface_ As GeographicMapCompositeInterface = CType(layerManager_, GeographicMapCompositeInterface)
                Dim geographicMapInterface_ As BasicGeographicMap = geographicMapCompositeInterface_.getGeographicMapInterface()(0)
                Dim allBinaryTiledLayer_ As AllBinaryTiledLayer = geographicMapInterface_.getAllBinaryTiledLayer()
                Dim x As Integer = point.getX() + allBinaryTiledLayer_.getXP()
                Dim y As Integer = point.getY() + allBinaryTiledLayer_.getYP()
                Dim geographicMapCellPosition_ As GeographicMapCellPosition = geographicMapInterface_.getCellPositionAtXY(x, y)
                Me.processCellPosition(rtsPlayerLayerInterface_, layerManager_, geographicMapCellPosition_)
            Else
                If Not (rtsPlayerLayerInterface_.implmentsArtificialIntelligenceCompositeInterface()) Then
                    GameNotificationEventHandler.getInstance().fireEvent(Me.f_dragToSpotGameNotificationEvent)
                End If
            End If
        Else
            If Not (rtsPlayerLayerInterface_.implmentsArtificialIntelligenceCompositeInterface()) Then
                GameNotificationEventHandler.getInstance().fireEvent(Me.f_spotTakenGameNotificationEvent)
            End If
        End If
        End Sub
    

        Public Overloads Sub processCellPosition(ByVal rtsPlayerLayerInterface_ As RTSPlayerLayerInterface, ByVal layerManager_ As AllBinaryLayerManager, ByVal geographicMapCellPosition_ As GeographicMapCellPosition)
        Dim itemIndex As Integer = Me.getSelectedStickyItemIndex()
        If JR.same(Me.f_newUnconstructedRTSLayerInterfaceArray(itemIndex), CollidableDestroyableDamageableLayer.getNullInstance()) Then
            Me.f_newUnconstructedRTSLayerInterfaceArray(itemIndex) = Me.getInstance(layerManager_, Me.getSelectedStickyItem(), geographicMapCellPosition_)
        Else
            Dim cellPoint As GPoint = geographicMapCellPosition_.getPoint()
            Dim rtsLayer_ As RTSLayer = CType(Me.f_newUnconstructedRTSLayerInterfaceArray(itemIndex), RTSLayer)
            rtsLayer_.setPosition(cellPoint.getX(), cellPoint.getY(), rtsLayer_.getZP())
            Dim geographicMapCompositeInterface_ As GeographicMapCompositeInterface = CType(rtsLayer_.f_allBinaryGameLayerManagerP, GeographicMapCompositeInterface)
            Dim geographicMapInterface_ As BasicGeographicMap = geographicMapCompositeInterface_.getGeographicMapInterface()(0)
            rtsLayer_.f_geographicMapCellPositionAreaBase.update(geographicMapInterface_)
        End If
        Me.attemptBuild(rtsPlayerLayerInterface_, layerManager_, CType(Me.f_newUnconstructedRTSLayerInterfaceArray(itemIndex), RTSLayer), itemIndex)
        End Sub
    

        Public Overloads Overrides Sub processStickyGameSpecific(ByVal associatedRtsLayer As CollidableDestroyableDamageableLayer, ByVal rtsPlayerLayerInterface_ As RTSPlayerLayerInterface, ByVal layerManager_ As AllBinaryLayerManager, ByVal item As ABCustomItem, ByVal index As Integer)
        Me.f_logUtil.putF("Set Sticking Item: " & JR.str(item), Me, "processSticky")
        Me.setSelectedStickyItem(item)
        Me.setSelectedStickyItemIndex(index)
        Me.setStickyItemSelected(True)
        Me.f_stickyAssociatedRtsLayer = CType(associatedRtsLayer, RTSLayer)
        Me.getHashtable().put(Layer.f_ID, associatedRtsLayer)
        End Sub
    

        Public Overridable Overloads Function attemptBuild(ByVal rtsPlayerLayerInterface_ As RTSPlayerLayerInterface, ByVal layerManager_ As AllBinaryLayerManager, ByVal layerInterface_ As RTSLayer, ByVal itemIndex As Integer) As Boolean
        Me.f_logUtil.putF("Layer: " & JR.str(layerInterface_), Me, "attemptBuild")
        If layerInterface_ Is Nothing Then
            Me.f_logUtil.put("Layer was null", Me, "attemptBuild", New JException())
            Return False
        End If
        Dim geographicMapCellPositionArea As GeographicMapCellPositionAreaBase = layerInterface_.f_geographicMapCellPositionAreaBase
        Dim list As BasicArrayList = geographicMapCellPositionArea.getOccupyingGeographicMapCellPositionList()
        If DropCellPositionHistory.getInstance().anyCellPositionWithDrop(list) OrElse WaypointCellPositionHistory.getInstance().anyCellPositionWithDrop(list) Then
            rtsPlayerLayerInterface_.add(ErrorSound.getInstance())
            If Not (rtsPlayerLayerInterface_.implmentsArtificialIntelligenceCompositeInterface()) Then
                GameNotificationEventHandler.getInstance().fireEvent(Me.f_buildingCollisionGameNotificationEvent)
            End If
            Return False
        End If
        Dim geographicMapCompositeInterface_ As GeographicMapCompositeInterface = CType(layerManager_, GeographicMapCompositeInterface)
        Dim geographicMapInterface_ As BasicGeographicMap = geographicMapCompositeInterface_.getGeographicMapInterface()(0)
        Dim raceTrackGeographicMapCellTypeFactory_ As RaceTrackGeographicMapCellTypeFactory = CType(geographicMapInterface_.getGeographicMapCellTypeFactory(), RaceTrackGeographicMapCellTypeFactory)
        Dim geographicMapCellType_ As GeographicMapCellType = Nothing
        If True Then
        Dim index As Integer = list.size()
        Do While (JR.preDec(index)) >= 0
            geographicMapCellType_ = geographicMapInterface_.getCellTypeAt(CType(list.[get](index), GeographicMapCellPosition))
            If raceTrackGeographicMapCellTypeFactory_.isPath(geographicMapCellType_) Then
                rtsPlayerLayerInterface_.add(ErrorSound.getInstance())
                If Not (rtsPlayerLayerInterface_.implmentsArtificialIntelligenceCompositeInterface()) Then
                    GameNotificationEventHandler.getInstance().fireEvent(Me.f_roadCollisionGameNotificationEvent)
                End If
                Return False
            End If
        jcontinue1:
        Loop
        End If
        jbreak1:
        Dim cost As Integer = layerInterface_.getCost()
        Dim capital_ As Capital = rtsPlayerLayerInterface_.getCapital()
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append("Trying to Build: ")
        stringBuffer.append(layerInterface_.getName())
        stringBuffer.append(" for: $")
        stringBuffer.appendint(cost)
        stringBuffer.append(" with ")
        stringBuffer.appendint(capital_.getTotalMoney())
        Me.f_logUtil.putF(JR.toString(stringBuffer), Me, "attemptBuild")
        If cost <= capital_.getTotalMoney() Then
            layerInterface_.construct(rtsPlayerLayerInterface_)
            Me.f_newUnconstructedRTSLayerInterfaceArray(itemIndex) = CollidableDestroyableDamageableLayer.getNullInstance()
            capital_.removeMoney(cost)
            WaypointCellPositionHistory.getInstance().addList(list, layerInterface_)
            Dim geographicMapCellPosition_ As GeographicMapCellPosition = geographicMapInterface_.getCellPositionAtXY(layerInterface_.getXP(), layerInterface_.getYP())
            Dim waypointLayer_ As WaypointLayer = CType(layerInterface_, WaypointLayer)
            Me.addWayPoint(waypointLayer_)
            Dim rtsPlayerGameInput_ As RTSPlayerGameInput = CType(rtsPlayerLayerInterface_.getPlayerGameInput(), RTSPlayerGameInput)
            rtsPlayerGameInput_.setSelectedRTSLayer(layerInterface_, geographicMapCellPosition_)
            Dim advancedRTSPlayerLayerInterface_ As AdvancedRTSPlayerLayerInterface = CType(rtsPlayerLayerInterface_, AdvancedRTSPlayerLayerInterface)
            advancedRTSPlayerLayerInterface_.getAdvancedPlayerOwnedRTSLayers().addWaypoint(layerInterface_)
            layerManager_.append(layerInterface_)
            Dim waypointAvancedRTSGameLayer As AdvancedRTSGameLayer = CType(waypointLayer_, AdvancedRTSGameLayer)
            rtsPlayerLayerInterface_.add(waypointAvancedRTSGameLayer.getWaypointBehavior().getWaypoint().getSound())
            If Not (rtsPlayerLayerInterface_.implmentsArtificialIntelligenceCompositeInterface()) Then
                GameNotificationEventHandler.getInstance().fireEvent(Me.f_newWaypointGameNotificationEvent)
            End If
            Return True
        Else
            rtsPlayerLayerInterface_.add(ErrorSound.getInstance())
            If Not (rtsPlayerLayerInterface_.implmentsArtificialIntelligenceCompositeInterface()) Then
                GameNotificationEventHandler.getInstance().fireEvent(Me.f_noMoneyGameNotificationEvent)
            End If
            Return False
        End If
        End Function
    

        Public Overloads Sub addWayPoint(ByVal layerInterface_ As WaypointLayer)
        Dim stickyAssociatedAdvandedRtsLayer As AdvancedRTSGameLayer = CType(Me.f_stickyAssociatedRtsLayer, AdvancedRTSGameLayer)
        Dim list As BasicArrayList = stickyAssociatedAdvandedRtsLayer.getWaypointBehavior().getOwnedWaypointList()
        RTSLayerUtil.getInstance().destroyAndClear(list)
        list.add(layerInterface_)
        If Me.f_isPrimaryWaypointCreator Then
            PrimaryWaypointHelper.getInstance().setWaypointLayer(layerInterface_)
        End If
        Me.f_WAYPOINT_EVENT.setRtsLayer(layerInterface_)
        WaypointEventHandlerFactory.getInstance(layerInterface_.getGroupInterface()(0)).fireEvent(Me.f_WAYPOINT_EVENT)
        End Sub
    End Class

End Namespace

