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

    Public Class BuildingLayer
        Inherits AdvancedRTSGameLayer
        Implements RotationAnimationInterfaceCompositeInterface, TrackingEventListenerInterface
        Public f_buildingLevelCost As Integer
        Public f_productivity As Integer
        Public f_efficiency As Integer
        Public f_efficiencyPerLevel As Integer
        Public f_trackingEvent As TrackingEvent
        Public f_damageFloaters As DamageFloaters
        Public f_damageFloatersPaintableInterface As Paintable
        Public f_healthBar As Paintable
        Public f_pathsHashtable As ABHashtable
        Public f_local As Boolean
        Public f_timeDelayHelper As TimeDelayHelper

        Private Sub jfields_BuildingLayer()
            Me.f_timeDelayHelper = New TimeDelayHelper(3000)
        End Sub
    

        Public Shared Overloads Function createSimulated() As BuildingLayer
        Dim nullAnimationInterfaceFactoryInterface As AnimationInterfaceFactoryInterface = NullAnimationFactory.getFactoryInstance()
        Dim nullIndexedAnimationInterfaceFactoryInterface As AnimationInterfaceFactoryInterface = NullIndexedAnimationFactory.getFactoryInstance()
        Return New BuildingLayer(RemoteInfo.f_REMOTE_INFO, SimulatedBuildingPropertiesFactory.getInstance(), AdvancedRTSProperties.createPropertiesSimulated(), GroupFactory.getInstance().f_NULL_GROUP_ARRAY, StringUtil.getInstance().f_EMPTY_STRING, StringUtil.getInstance().f_EMPTY_STRING, Health.f_NULL_HEALTH, NullRTSFormInputFactory.getInstance(), nullAnimationInterfaceFactoryInterface, nullIndexedAnimationInterfaceFactoryInterface, nullAnimationInterfaceFactoryInterface, nullAnimationInterfaceFactoryInterface, nullIndexedAnimationInterfaceFactoryInterface, NullIndexedAnimationFactory.getFactoryInstance(), RectangleFactory.f_SINGLETON, 0, 0)
        End Function
    

        Public Sub New(ByVal remoteInfo_ As RemoteInfo, ByVal buildingPropertiesFactory_ As BuildingPropertiesFactory, ByVal advancedRTSProperties_ As AdvancedRTSProperties, ByVal groupInterface_ As Group(), ByVal rootName As String, ByVal name As String, ByVal healthInterface_ As Health, ByVal rtsFormInput_ As RTSFormInput, ByVal animationInterfaceFactoryInterface_ As AnimationInterfaceFactoryInterface, ByVal emptyAnimationInterfaceFactoryInterface As AnimationInterfaceFactoryInterface, ByVal baseAnimationInterfaceFactoryInterface As AnimationInterfaceFactoryInterface, ByVal buildAnimationInterfaceFactoryInterface As AnimationInterfaceFactoryInterface, ByVal verticleBuildAnimationInterfaceFactoryInterface As AnimationInterfaceFactoryInterface, ByVal proceduralAnimationInterfaceFactoryInterface_ As ProceduralAnimationInterfaceFactoryInterface, ByVal rectangle_ As Rectangle, ByVal x As Integer, ByVal y As Integer)
            MyBase.New(remoteInfo_, NullPathFindingLayer.f_NULL_PATH_FINDING_LAYER, advancedRTSProperties_, groupInterface_, rootName, name, healthInterface_, rtsFormInput_, animationInterfaceFactoryInterface_, emptyAnimationInterfaceFactoryInterface, baseAnimationInterfaceFactoryInterface, buildAnimationInterfaceFactoryInterface, verticleBuildAnimationInterfaceFactoryInterface, proceduralAnimationInterfaceFactoryInterface_, rectangle_, x, y, New TileLayerPositionIntoViewPosition())
            Me.jfields_BuildingLayer()
        
        Me.setCollidableInferface(New CollidableRTSBehavior(True))
        Me.getWaypointBehavior().setWaypoint(New Waypoint(Me, SelectSound.getInstance()))
        Me.f_damageFloaters = buildingPropertiesFactory_.getDamageFloaters(Me)
        Me.f_damageFloatersPaintableInterface = buildingPropertiesFactory_.f_damageFloatersPaintableInterface
        Me.f_healthBar = buildingPropertiesFactory_.getHealthBar(Me)
        Me.f_pathsHashtable = buildingPropertiesFactory_.getHashtable()
        Me.setMaxLevel(30)
        Me.setProductivity(1)
        Me.setEfficiency(Me.calculateEfficiency())
        Me.f_efficiencyPerLevel = buildingPropertiesFactory_.getEfficiencyPerLevel(Me)
        Me.f_efficiency = Me.f_efficiencyPerLevel
        Me.generateMoveOutOfBuildAreaPaths()
        Me.f_trackingEvent = buildingPropertiesFactory_.getTrackingEvent(Me)
        End Sub
    

        Public Overloads Overrides Sub initVisibility(ByVal rtsPlayerLayerInterface_ As RTSPlayerLayerInterface)
        Dim advancedRTSPlayerLayerInterface_ As AdvancedRTSPlayerLayerInterface = CType(rtsPlayerLayerInterface_, AdvancedRTSPlayerLayerInterface)
        If advancedRTSPlayerLayerInterface_.isLocalPlayer() Then
            Me.f_local = True
            Me.addVisibility()
        Else
            Me.f_local = False
        End If
        MyBase.initVisibility(rtsPlayerLayerInterface_)
        End Sub
    

        Public Overloads Overrides Sub construct(ByVal rtsPlayerLayerInterface_ As RTSPlayerLayerInterface)
        MyBase.construct(rtsPlayerLayerInterface_)
        TrackingEventHandler.getInstance().addListenerInterface(Me)
        End Sub
    

        Public Overloads Overrides Sub onMovement(ByVal trackingEvent_ As TrackingEvent)
        Try
            Dim layerInterface_ As AdvancedRTSGameLayer = CType(trackingEvent_.getLayerInterface(), AdvancedRTSGameLayer)
            If Not JR.same(layerInterface_.getGroupInterface()(0), Me.getGroupInterface()(0)) Then
                layerInterface_.onMovementFound(Me.f_trackingEvent)
            End If
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "onMovement", e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overloads Overrides Sub processBuiltTick(ByVal allBinaryLayerManager_ As AllBinaryLayerManager)
        If Me.getHealthInterface().isDamaged() Then
            Me.setAnimationInterface(Me.f_destroyAnimationInterface)
        End If
        If Not (Me.getHealthInterface().isAlive()) Then
            If Me.isReadyForExplosion() Then
                Dim currentFrame As Integer = Me.f_destroyAnimationInterface.getFrame()
                Dim size As Integer = Me.f_destroyAnimationInterface.getSize() - 1
                If (currentFrame = size) AndAlso (Not (Me.f_timeDelayHelper.isTimeTNT())) Then
                    If Not (Me.getHealthInterface().isAlive()) Then
                        Me.setDestroyed(True)
                    End If
                Else
                    Me.f_destroyAnimationInterface.nextFrame()
                End If
            Else
                Me.setAnimationInterface(Me.f_destroyAnimationInterface)
                SecondaryPlayerQueueFactory.getInstance().add(ExplosionBasicSound.getInstance())
                Me.f_shakeListener.onSmallShakeEvent()
                Me.f_vibration.vibrate(Me.f_duration, 0, 0)
                Me.f_timeDelayHelper.setStartTimeTNT()
                Me.setReadyForExplosion(True)
            End If
        Else
            MyBase.processBuiltTick(allBinaryLayerManager_)
        End If
        Me.f_indexedButShouldBeRotationAnimationInterface.nextFrame()
        End Sub
    

        Public Overloads Function calculateEfficiency() As Integer
        Return Me.f_efficiencyPerLevel
        End Function
    

        Public Overloads Overrides Function getCost() As Integer
        Dim total As Long = RTSLayerUtil.getInstance().getCostExponential(CLng((Me.getLevel() * Me.getBuildingLevelCost())))
        Return CInt(total)
        End Function
    

        Public Overloads Overrides Function getDowngradeCost() As Integer
        Dim downgradeCost As Long = RTSLayerUtil.getInstance().getCostExponential(CLng(((Me.getLevel() - 1) * Me.getBuildingLevelCost())))
        Me.f_logUtil.putF("Cost: " & JR.str(downgradeCost), Me, "getDowngradeCost")
        Return ((CInt(downgradeCost)) * 9) \ 10
        End Function
    

        Public Overloads Overrides Function getUpgradeCost() As Integer
        Dim upgradeCost As Long = RTSLayerUtil.getInstance().getCostExponential(CLng(((Me.getLevel() + 1) * Me.getBuildingLevelCost())))
        Return CInt(upgradeCost)
        End Function
    

        Public Overloads Overrides Sub downgrade()
        MyBase.downgrade()
        Me.setProductivity(Me.getProductivity() - 1)
        Me.setEfficiency(Me.getEfficiency() - Me.calculateEfficiency())
        Me.getHealthInterface().setMaxHealth(Me.getHealthInterface().getMaxHealth() - ((Me.getLevel() + 1) * 100))
        End Sub
    

        Public Overloads Overrides Sub upgrade()
        MyBase.upgrade()
        Me.setProductivity(Me.getProductivity() + 1)
        Me.setEfficiency(Me.getEfficiency() + Me.calculateEfficiency())
        Me.getHealthInterface().setMaxHealth(Me.getHealthInterface().getMaxHealth() + (Me.getLevel() * 100))
        End Sub
    

        Public Overloads Function getBuildingLevelCost() As Integer
        Return Me.f_buildingLevelCost
        End Function
    

        Public Overridable Overloads Sub setBuildingLevelCost(ByVal buildingLevelCost As Integer)
        Me.f_buildingLevelCost = buildingLevelCost
        End Sub
    

        Public Overridable Overloads Function getProductivity() As Integer
        Return Me.f_productivity
        End Function
    

        Public Overridable Overloads Sub setProductivity(ByVal productivity As Integer)
        Me.f_productivity = productivity
        End Sub
    

        Public Overridable Overloads Function getEfficiency() As Integer
        Return Me.f_efficiency
        End Function
    

        Public Overridable Overloads Sub setEfficiency(ByVal efficiency As Integer)
        Me.f_efficiency = efficiency
        End Sub
    

        Public Overloads Sub generateMoveOutOfBuildAreaPaths()
        Dim occupyList As BasicArrayList = Me.f_geographicMapCellPositionAreaBase.getOccupyingGeographicMapCellPositionList()
        Dim surroundList As BasicArrayList = Me.f_geographicMapCellPositionAreaBase.getSurroundingGeographicMapCellPositionList()
        Dim NO_DIRECTION As Direction = DirectionFactory.getInstance().f_NO_DIRECTION
        Dim geographicMapDirectionUtil_ As GeographicMapDirectionUtil = GeographicMapDirectionUtil.getInstance()
        Dim pathsList As BasicArrayList = Nothing
        Dim occupyGeographicMapCellPosition As GeographicMapCellPosition = Nothing
        Dim surroundGeographicMapCellPosition As GeographicMapCellPosition = Nothing
        Dim list As BasicArrayList = Nothing
        If True Then
        Dim index2 As Integer = occupyList.size() - 1
        Do While index2 >= 0
            pathsList = New BasicArrayListD()
            occupyGeographicMapCellPosition = CType(occupyList.[get](index2), GeographicMapCellPosition)
            If True Then
            Dim index As Integer = surroundList.size() - 1
            Do While index >= 0
                surroundGeographicMapCellPosition = CType(surroundList.[get](index), GeographicMapCellPosition)
                If Not JR.same(geographicMapDirectionUtil_.getEightDirectionFromCellPositionToAdjacentCellPosition(surroundGeographicMapCellPosition, occupyGeographicMapCellPosition), NO_DIRECTION) Then
                    list = New BasicArrayListS(1)
                    list.add(surroundGeographicMapCellPosition)
                    pathsList.add(list)
                End If
            jcontinue2:
                index -= 1
            Loop
            End If
            jbreak2:
            Me.f_pathsHashtable.put(occupyGeographicMapCellPosition, pathsList)
        jcontinue1:
            index2 -= 1
        Loop
        End If
        jbreak1:
        End Sub
    

        Public Overloads Overrides Function getMoveOutOfBuildAreaPath(ByVal geographicMapCellPosition_ As GeographicMapCellPosition) As BasicArrayList
        Dim pathsList As BasicArrayList = CType(Me.f_pathsHashtable.[get](geographicMapCellPosition_), BasicArrayList)
        Return pathsList
        End Function
    

        Public Overloads Overrides Function getEndGeographicMapCellPositionList() As BasicArrayList
        Return Me.f_geographicMapCellPositionAreaBase.getSurroundingGeographicMapCellPositionList()
        End Function
    

        Public Overloads Overrides Function shouldHandleStartSameAsEnd() As Boolean
        Return False
        End Function
    

        Public Overloads Overrides Sub paint(ByVal graphics_ As Graphics)
        If Me.isVisible() Then
            MyBase.paint(graphics_)
            Me.f_damageFloatersPaintableInterface.paint(graphics_)
            Me.f_healthBar.paint(graphics_)
        End If
        End Sub
    

        Public Overloads Overrides Sub damage(ByVal damage_ As Integer, ByVal damageType As Integer)
        MyBase.damage(damage_, damageType)
        Me.f_damageFloaters.add(damage_)
        If damage_ > 0 Then
        Me.getHealthInterface().damage(damage_)
        End If
        End Sub
    

        Public Overloads Overrides Function getDamage(ByVal damageType As Integer) As Integer
        Return 0
        End Function
    

        Public Overridable Overloads Sub addVisibility()
        Dim geographicMapCellPositionArea As GeographicMapCellPositionAreaBase = Me.f_geographicMapCellPositionAreaBase
        Dim occupyList As BasicArrayList = geographicMapCellPositionArea.getOccupyingGeographicMapCellPositionList()
        VisibleCellPositionsSingleton.getInstance().addStationaryCellPositions(occupyList)
        Dim surroundList As BasicArrayList = geographicMapCellPositionArea.getSurroundingGeographicMapCellPositionList()
        VisibleCellPositionsSingleton.getInstance().addStationaryCellPositions(surroundList)
        End Sub
    

        Public Overridable Overloads Sub removeVisibility()
        Dim occupyList As BasicArrayList = Me.f_geographicMapCellPositionAreaBase.getOccupyingGeographicMapCellPositionList()
        VisibleCellPositionsSingleton.getInstance().removeStationaryCellPositions(occupyList)
        Dim surroundList As BasicArrayList = Me.f_geographicMapCellPositionAreaBase.getSurroundingGeographicMapCellPositionList()
        VisibleCellPositionsSingleton.getInstance().removeStationaryCellPositions(surroundList)
        End Sub
    

        Public Overloads Overrides Sub setDestroyed(ByVal destroyed As Boolean)
        MyBase.setDestroyed(destroyed)
        If Me.isDestroyed() Then
            DropCellPositionHistory.getInstance().removeAll(Me)
            TrackingEventHandler.getInstance().removeListener(Me)
            If Me.f_local Then
                Me.removeVisibility()
            End If
            If Not (Me.getHealthInterface().isAlive()) Then
                Dim damage As Integer = Me.getHealthInterface().getMaxHealth()
                If damage > 10 Then
                    SecondaryPlayerQueueFactory.getInstance().add(ExplosionBasicSound.getInstance())
                    If damage < 100 Then
                        Me.f_shakeListener.onSmallShakeEvent()
                        Me.f_vibration.vibrate(Me.f_duration, 0, 0)
                    ElseIf damage < 1000 Then
                        Me.f_shakeListener.onMediumShakeEvent()
                        Me.f_vibration.vibrate(Me.f_duration * 2, 0, 0)
                    ElseIf damage < 3000 Then
                        Me.f_shakeListener.onLargeShakeEvent()
                        Me.f_vibration.vibrate(Me.f_duration * 4, 0, 0)
                    End If
                End If
            End If
        End If
        End Sub
    

        Public Overloads Overrides Function createHudPaintable() As SelectionHudPaintable
        Dim buildingInfoHudPaintable_ As BuildingInfoHudPaintable = BuildingInfoHudPaintable.getInstance()
        buildingInfoHudPaintable_.setBasicColorP(Me.f_allBinaryGameLayerManagerP.getForegroundBasicColor())
        buildingInfoHudPaintable_.setRtsLayer(Me)
        Return buildingInfoHudPaintable_
        End Function
    

        Public Overloads Overrides Function getHudPaintable() As SelectionHudPaintable
        Dim buildingInfoHudPaintable_ As BuildingInfoHudPaintable = BuildingInfoHudPaintable.getInstance()
        Return buildingInfoHudPaintable_
        End Function
    

        Public Overloads Overrides Function [getType]() As Integer
        Return BuildingLayer.getStaticType()
        End Function
    

        Public Shared Overloads Function getStaticType() As Integer
        Return 2
        End Function
    

        Public Overloads Overrides Function getRotationAnimationInterface() As RotationAnimation
        Return MyBase.getRotationAnimationInterface()
        End Function
    

        Public Overloads Overrides Sub setFrame(ByVal index As Integer)
        MyBase.setFrame(index)
        End Sub

        Private Function jimpl_RotationAnimationInterfaceCompositeInterface_getRotationAnimationInterface_1() As RotationAnimation Implements RotationAnimationInterfaceCompositeInterface.getRotationAnimationInterface
            Return Me.getRotationAnimationInterface()
        End Function

        Private Sub jimpl_RotationAnimationInterfaceCompositeInterface_setFrame_2(ByVal jp0 As Integer) Implements RotationAnimationInterfaceCompositeInterface.setFrame
            Me.setFrame(jp0)
        End Sub

        Private Sub jimpl_TrackingEventListenerInterface_onMovement_1(ByVal jp0 As TrackingEvent) Implements TrackingEventListenerInterface.onMovement
            Me.onMovement(jp0)
        End Sub

        Private Sub jimpl_EventListenerInterface_onEvent_1(ByVal jp0 As AllBinaryEventObject) Implements EventListenerInterface.onEvent
            Me.onEvent(jp0)
        End Sub
    End Class

End Namespace

