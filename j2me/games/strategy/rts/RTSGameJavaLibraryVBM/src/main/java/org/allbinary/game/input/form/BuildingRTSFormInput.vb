' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2003 AllBinary 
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

    Public Class BuildingRTSFormInput
        Inherits RTSFormInput
        Public f_isUnitProducer As Boolean
        Public f_buildOnPathGameNotificationEvent As GameNotificationEvent
        Public f_spotTakenGameNotificationEvent As GameNotificationEvent
        Public f_selectBuildSpotGameNotificationEvent As GameNotificationEvent
        Public f_roadCollisionGameNotificationEvent As GameNotificationEvent
        Public f_noMoneyGameNotificationEvent As GameNotificationEvent
        Public f_buildingCollisionGameNotificationEvent As GameNotificationEvent
        Public f_structureToCloseCollisionGameNotificationEvent As GameNotificationEvent
        Public f_buildingGameNotificationEvent As GameNotificationEvent
        Public f_mapEdgeGameNotificationEvent As GameNotificationEvent
        Public f_dropCellPositionHistory As DropCellPositionHistory

        Private Sub jfields_BuildingRTSFormInput()
            Me.f_dropCellPositionHistory = DropCellPositionHistory.getInstance()
        End Sub
    

        Public Sub New(ByVal groupInterface_ As Group(), ByVal isUnitProducer As Boolean)
            MyBase.New(groupInterface_)
            Me.jfields_BuildingRTSFormInput()
        
        Me.f_isUnitProducer = isUnitProducer
        Dim smallIntegerSingletonFactory_ As SmallIntegerSingletonFactory = SmallIntegerSingletonFactory.getInstance()
        Dim basicColorFactory_ As BasicColorFactory = BasicColorFactory.getInstance()
        Me.f_buildOnPathGameNotificationEvent = New GameNotificationEvent(Me, RTSGameStrings.getInstance().f_BUILD_ON_PATH, smallIntegerSingletonFactory_.getAt(2), basicColorFactory_.f_PINK, BooleanFactory.getInstance().f_FALSE)
        Me.f_spotTakenGameNotificationEvent = New GameNotificationEvent(Me, RTSGameStrings.getInstance().f_SPOT_TAKEN, smallIntegerSingletonFactory_.getAt(2), basicColorFactory_.f_PINK, BooleanFactory.getInstance().f_FALSE)
        Me.f_selectBuildSpotGameNotificationEvent = New GameNotificationEvent(Me, RTSGameStrings.getInstance().f_SELECT_BUILD_SPOT, smallIntegerSingletonFactory_.getAt(2), basicColorFactory_.f_PINK, BooleanFactory.getInstance().f_FALSE)
        Me.f_roadCollisionGameNotificationEvent = New GameNotificationEvent(Me, RTSGameStrings.getInstance().f_ROAD_COLLISION, smallIntegerSingletonFactory_.getAt(2), basicColorFactory_.f_PINK, BooleanFactory.getInstance().f_FALSE)
        Me.f_noMoneyGameNotificationEvent = New GameNotificationEvent(Me, RTSGameStrings.getInstance().f_NO_MONEY, smallIntegerSingletonFactory_.getAt(2), basicColorFactory_.f_PINK, BooleanFactory.getInstance().f_FALSE)
        Me.f_buildingCollisionGameNotificationEvent = New GameNotificationEvent(Me, RTSGameStrings.getInstance().f_BUILDING_COLLISION, smallIntegerSingletonFactory_.getAt(2), basicColorFactory_.f_PINK, BooleanFactory.getInstance().f_FALSE)
        Me.f_structureToCloseCollisionGameNotificationEvent = New GameNotificationEvent(Me, RTSGameStrings.getInstance().f_STRUCTURE_TO_CLOSE, smallIntegerSingletonFactory_.getAt(2), basicColorFactory_.f_PINK, BooleanFactory.getInstance().f_FALSE)
        Me.f_buildingGameNotificationEvent = New GameNotificationEvent(Me, RTSGameStrings.getInstance().f_BUILDING, smallIntegerSingletonFactory_.getAt(2), basicColorFactory_.f_PINK, BooleanFactory.getInstance().f_FALSE)
        Me.f_mapEdgeGameNotificationEvent = New GameNotificationEvent(Me, RTSGameStrings.getInstance().f_MAP_EDGE, smallIntegerSingletonFactory_.getAt(2), basicColorFactory_.f_PINK, BooleanFactory.getInstance().f_FALSE)
        End Sub
    

        Public Overloads Overrides Sub setAllBinaryGameLayerManager(ByVal allBinaryGameLayerManager_ As AllBinaryGameLayerManager)
        MyBase.setAllBinaryGameLayerManager(allBinaryGameLayerManager_)
        Dim geographicMapCompositeInterface_ As GeographicMapCompositeInterface = CType(allBinaryGameLayerManager_, GeographicMapCompositeInterface)
        Dim geographicMapInterface_ As BasicGeographicMap = geographicMapCompositeInterface_.getGeographicMapInterface()(0)
        Me.f_buildOnPathGameNotificationEvent.setBasicColorP(geographicMapInterface_.getForegroundBasicColor())
        Me.f_spotTakenGameNotificationEvent.setBasicColorP(geographicMapInterface_.getForegroundBasicColor())
        Me.f_selectBuildSpotGameNotificationEvent.setBasicColorP(geographicMapInterface_.getForegroundBasicColor())
        Me.f_roadCollisionGameNotificationEvent.setBasicColorP(geographicMapInterface_.getForegroundBasicColor())
        Me.f_noMoneyGameNotificationEvent.setBasicColorP(geographicMapInterface_.getForegroundBasicColor())
        Me.f_buildingCollisionGameNotificationEvent.setBasicColorP(geographicMapInterface_.getForegroundBasicColor())
        Me.f_structureToCloseCollisionGameNotificationEvent.setBasicColorP(geographicMapInterface_.getForegroundBasicColor())
        Me.f_buildingGameNotificationEvent.setBasicColorP(geographicMapInterface_.getForegroundBasicColor())
        Me.f_mapEdgeGameNotificationEvent.setBasicColorP(geographicMapInterface_.getForegroundBasicColor())
        End Sub
    

        Public Overloads Overrides Sub processGameSpecific(ByVal associatedRtsLayer As CollidableDestroyableDamageableLayer, ByVal rtsPlayerLayerInterface_ As RTSPlayerLayerInterface, ByVal layerManager_ As AllBinaryLayerManager, ByVal item As ABCustomItem, ByVal itemIndex As Integer)
        MyBase.process(layerManager_)
        Me.buildFromMotionInput(rtsPlayerLayerInterface_, layerManager_, item, itemIndex)
        End Sub
    

        Public Overridable Overloads Function isPositionBlocked() As Boolean
        Return Me.f_dropCellPositionHistory.isCellPositionWithDrop(Me.getSelectedGeographicCellPosition())
        End Function
    

        Public Overloads Function isDemoLocked(ByVal item As ABCustomItem) As Boolean
        Dim factoryItem As LayerInterfaceFactoryImageItem = CType(item, LayerInterfaceFactoryImageItem)
        Dim layerInterfaceFactoryInterface_ As DemoLockedWithCostLayerInterfaceFactoryInterface = CType(factoryItem.getLayerInterfaceFactoryInterface(), DemoLockedWithCostLayerInterfaceFactoryInterface)
        If LockedUtil.getInstance().isLocked() AndAlso layerInterfaceFactoryInterface_.isDemoLocked() Then
            Return True
        Else
            Return False
        End If
        End Function
    

        Public Overridable Overloads Sub buildFromMotionInput(ByVal rtsPlayerLayerInterface_ As RTSPlayerLayerInterface, ByVal layerManager_ As AllBinaryLayerManager, ByVal item As ABCustomItem, ByVal itemIndex As Integer)
        Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
        Me.f_logUtil.putF(commonStrings_.f_START, Me, "buildFromMotionInput")
        If layerManager_ Is Nothing Then
            Throw JR.toThrow(New JRuntimeException())
        End If
        Dim geographicMapCompositeInterface_ As GeographicMapCompositeInterface = CType(layerManager_, GeographicMapCompositeInterface)
        Dim geographicMapInterface_ As BasicGeographicMap = geographicMapCompositeInterface_.getGeographicMapInterface()(0)
        If Me.isDemoLocked(item) Then
            rtsPlayerLayerInterface_.add(ErrorSound.getInstance())
            LockedFeatureNotificationUtil.getInstance().fireWithColor(geographicMapInterface_.getForegroundBasicColor())
            Return
        End If
        Dim geographicMapCellPosition_ As GeographicMapCellPosition = Me.getSelectedGeographicCellPosition()
        If Not JR.same(geographicMapCellPosition_, SimpleGeographicMapCellPositionFactory.f_NULL_GEOGRAPHIC_MAP_CELL_POSITION) Then
            If Not (Me.isPositionBlocked()) Then
                Dim geographicMapCellType_ As GeographicMapCellType = geographicMapInterface_.getCellTypeAt(geographicMapCellPosition_)
                Dim raceTrackGeographicMapCellTypeFactory_ As RaceTrackGeographicMapCellTypeFactory = CType(geographicMapInterface_.getGeographicMapCellTypeFactory(), RaceTrackGeographicMapCellTypeFactory)
                If Not (raceTrackGeographicMapCellTypeFactory_.isPath(geographicMapCellType_)) Then
                    If JR.same(Me.f_newUnconstructedRTSLayerInterfaceArray(itemIndex), CollidableDestroyableDamageableLayer.getNullInstance()) Then
                        Me.f_newUnconstructedRTSLayerInterfaceArray(itemIndex) = Me.getInstance(layerManager_, item, geographicMapCellPosition_)
                    Else
                        Dim positionedLayer As RTSLayer = CType(Me.f_newUnconstructedRTSLayerInterfaceArray(itemIndex), RTSLayer)
                        Dim cellPoint As GPoint = geographicMapCellPosition_.getPoint()
                        positionedLayer.setPosition(cellPoint.getX(), cellPoint.getY(), cellPoint.getZ())
                        positionedLayer.f_geographicMapCellPositionAreaBase.update(geographicMapInterface_)
                    End If
                    Dim rtsLayer_ As RTSLayer = CType(Me.f_newUnconstructedRTSLayerInterfaceArray(itemIndex), RTSLayer)
                    Me.attemptBuild(rtsPlayerLayerInterface_, layerManager_, rtsLayer_, itemIndex)
                Else
                    rtsPlayerLayerInterface_.add(ErrorSound.getInstance())
                    If Not (rtsPlayerLayerInterface_.implmentsArtificialIntelligenceCompositeInterface()) Then
                        GameNotificationEventHandler.getInstance().fireEvent(Me.f_buildOnPathGameNotificationEvent)
                    End If
                End If
            Else
                rtsPlayerLayerInterface_.add(ErrorSound.getInstance())
                If Not (rtsPlayerLayerInterface_.implmentsArtificialIntelligenceCompositeInterface()) Then
                    GameNotificationEventHandler.getInstance().fireEvent(Me.f_spotTakenGameNotificationEvent)
                End If
            End If
        Else
            rtsPlayerLayerInterface_.add(ErrorSound.getInstance())
            If Not (rtsPlayerLayerInterface_.implmentsArtificialIntelligenceCompositeInterface()) Then
                GameNotificationEventHandler.getInstance().fireEvent(Me.f_selectBuildSpotGameNotificationEvent)
            End If
        End If
        End Sub
    

        Public Overridable Overloads Function attemptBuild(ByVal rtsPlayerLayerInterface_ As RTSPlayerLayerInterface, ByVal layerManager_ As AllBinaryLayerManager, ByVal layerInterface_ As RTSLayer, ByVal itemIndex As Integer) As Boolean
        Me.f_logUtil.putF(JR.toString(New StringMaker().append("Layer: ").append(StringUtil.getInstance().toString(layerInterface_))), Me, "attemptBuild")
        Dim geographicMapCellPositionArea As GeographicMapCellPositionAreaBase = layerInterface_.f_geographicMapCellPositionAreaBase
        Dim occupyList As BasicArrayList = geographicMapCellPositionArea.getOccupyingGeographicMapCellPositionList()
        If Not (Me.isBuildAttemptValid(rtsPlayerLayerInterface_, layerInterface_)) Then
            Return False
        End If
        Dim geographicMapCellType_ As GeographicMapCellType = Nothing
        If True Then
        Dim index As Integer = occupyList.size() - 1
        Do While index >= 0
            Dim geographicMapCompositeInterface_ As GeographicMapCompositeInterface = CType(layerManager_, GeographicMapCompositeInterface)
            Dim geographicMapInterface_ As BasicGeographicMap = geographicMapCompositeInterface_.getGeographicMapInterface()(0)
            geographicMapCellType_ = geographicMapInterface_.getCellTypeAt(CType(occupyList.[get](index), GeographicMapCellPosition))
            Dim raceTrackGeographicMapCellTypeFactory_ As RaceTrackGeographicMapCellTypeFactory = CType(geographicMapInterface_.getGeographicMapCellTypeFactory(), RaceTrackGeographicMapCellTypeFactory)
            If raceTrackGeographicMapCellTypeFactory_.isPath(geographicMapCellType_) Then
                rtsPlayerLayerInterface_.add(ErrorSound.getInstance())
                If Not (rtsPlayerLayerInterface_.implmentsArtificialIntelligenceCompositeInterface()) Then
                    GameNotificationEventHandler.getInstance().fireEvent(Me.f_roadCollisionGameNotificationEvent)
                End If
                Return False
            End If
        jcontinue1:
            index -= 1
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
            Me.add(rtsPlayerLayerInterface_, layerManager_, layerInterface_)
            Return True
        Else
            rtsPlayerLayerInterface_.add(ErrorSound.getInstance())
            If Not (rtsPlayerLayerInterface_.implmentsArtificialIntelligenceCompositeInterface()) Then
                GameNotificationEventHandler.getInstance().fireEvent(Me.f_noMoneyGameNotificationEvent)
            End If
            Return False
        End If
        End Function
    

        Public Overridable Overloads Function isBuildAttemptValid(ByVal rtsPlayerLayerInterface_ As RTSPlayerLayerInterface, ByVal layerInterface_ As RTSLayer) As Boolean
        Dim geographicMapCellPositionArea As GeographicMapCellPositionAreaBase = layerInterface_.f_geographicMapCellPositionAreaBase
        Dim occupyList As BasicArrayList = geographicMapCellPositionArea.getOccupyingGeographicMapCellPositionList()
        If Me.f_dropCellPositionHistory.anyCellPositionWithDrop(occupyList) Then
            rtsPlayerLayerInterface_.add(ErrorSound.getInstance())
            If Not (rtsPlayerLayerInterface_.implmentsArtificialIntelligenceCompositeInterface()) Then
                GameNotificationEventHandler.getInstance().fireEvent(Me.f_buildingCollisionGameNotificationEvent)
            End If
            Return False
        End If
        If Me.f_isUnitProducer AndAlso Me.f_dropCellPositionHistory.anyCellPositionWithDrop(geographicMapCellPositionArea.getSurroundingGeographicMapCellPositionList()) Then
            rtsPlayerLayerInterface_.add(ErrorSound.getInstance())
            If Not (rtsPlayerLayerInterface_.implmentsArtificialIntelligenceCompositeInterface()) Then
                GameNotificationEventHandler.getInstance().fireEvent(Me.f_structureToCloseCollisionGameNotificationEvent)
            End If
            Return False
        Else
            If Me.isSurroundingCellsOffMap(layerInterface_) Then
                rtsPlayerLayerInterface_.add(ErrorSound.getInstance())
                If Not (rtsPlayerLayerInterface_.implmentsArtificialIntelligenceCompositeInterface()) Then
                    GameNotificationEventHandler.getInstance().fireEvent(Me.f_mapEdgeGameNotificationEvent)
                End If
                Return False
            End If
        End If
        Return True
        End Function
    

        Public Overridable Overloads Sub add(ByVal rtsPlayerLayerInterface_ As RTSPlayerLayerInterface, ByVal layerManager_ As AllBinaryLayerManager, ByVal layerInterface_ As RTSLayer)
        Dim geographicMapCellPositionArea As GeographicMapCellPositionAreaBase = layerInterface_.f_geographicMapCellPositionAreaBase
        Dim occupyList As BasicArrayList = geographicMapCellPositionArea.getOccupyingGeographicMapCellPositionList()
        Me.f_dropCellPositionHistory.addAll(occupyList, layerInterface_)
        Dim rtsPlayerGameInput_ As RTSPlayerGameInput = CType(rtsPlayerLayerInterface_.getPlayerGameInput(), RTSPlayerGameInput)
        rtsPlayerGameInput_.setSelectedRTSLayer(layerInterface_, Me.getSelectedGeographicCellPosition())
        layerManager_.append(layerInterface_)
        rtsPlayerLayerInterface_.add(BuildingSound.getInstance())
        If Not (rtsPlayerLayerInterface_.implmentsArtificialIntelligenceCompositeInterface()) Then
            GameNotificationEventHandler.getInstance().fireEvent(Me.f_buildingGameNotificationEvent)
        End If
        End Sub
    

        Public Overloads Function isSurroundingCellsOffMap(ByVal layerInterface_ As RTSLayer) As Boolean
        Dim geographicMapCellPositionArea As GeographicMapCellPositionAreaBase = layerInterface_.f_geographicMapCellPositionAreaBase
        Dim occupyList As BasicArrayList = geographicMapCellPositionArea.getOccupyingGeographicMapCellPositionList()
        Dim surroundList As BasicArrayList = geographicMapCellPositionArea.getSurroundingGeographicMapCellPositionList()
        Dim occupySize As Integer = occupyList.size()
        Dim surroundSize As Integer = surroundList.size()
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append("occupySize: ")
        stringBuffer.appendint(occupySize)
        stringBuffer.append(" surroundSize: ")
        stringBuffer.appendint(surroundSize)
        stringBuffer.append(" surroundList: ")
        stringBuffer.append(StringUtil.getInstance().toString(surroundList))
        Me.f_logUtil.putF(JR.toString(stringBuffer), Me, "isSurroundingCellsOffMap")
        Dim isSurroundOffMap As Boolean = False
        If (occupySize = 1) AndAlso (surroundSize <> 8) Then
            isSurroundOffMap = True
        ElseIf (occupySize = 4) AndAlso (surroundSize <> 12) Then
            isSurroundOffMap = True
        End If
        If (occupySize = 0) OrElse isSurroundOffMap Then
            Return True
        Else
            Return False
        End If
        End Function
    End Class

End Namespace

