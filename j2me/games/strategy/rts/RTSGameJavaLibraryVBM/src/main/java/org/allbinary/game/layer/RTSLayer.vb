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

    Public Class RTSLayer
        Inherits MultiPlayerGameLayer
        Implements TickableInterface, GameInputInterface, GameKeyEventSourceInterface, RTSInterface, PathFindingLayerInterface
        Public f_debug As Boolean
        Public f_showMoreCaptionStates As Boolean
        Public f_inputProcessorArray As GameInputProcessor()
        Public f_rtsLayer2LogHelper As RTSLayer2LogHelper
        Public f_waypointLogHelperP As WaypointLogHelper
        Public f_waypoint2LogHelperP As Waypoint2LogHelper
        Public f_waypointRunnableLogHelperP As WaypointRunnableLogHelper
        Public f_rtsFormInput As RTSFormInput
        Public f_verticleBuildAnimationInterface As IndexedAnimation
        Public f_rangeAnimation As Animation
        Public f_initRangeAnimation As Animation
        Public f_sensorRangeAnimation As Animation
        Public f_initSensorRangeAnimation As Animation
        Public f_baseAnimationInterface As Animation
        Public f_buildFrameTimeHelper As TimeDelayHelper
        Public f_buildAnimationInterface As Animation
        Public f_animationInterface As Animation
        Public f_initAnimationInterface As IndexedAnimation
        Public f_indexedButShouldBeRotationAnimationInterface As IndexedAnimation
        Public f_emptyAnimationInterface As IndexedAnimation
        Public f_destroyAnimationInterface As IndexedAnimation
        Public f_fireTimeHelper As TimeDelayHelper
        Public f_rootName As String
        Public f_hashtable As ABHashtable
        Public f_BUILD_VALUE As Integer
        Public f_geographicMapCellPositionAreaBase As GeographicMapCellPositionAreaBase
        Public f_healthInterface As Health
        Public f_level As Integer
        Public f_maxLevel As Integer
        Public f_hackVerticleBuild As Integer
        Public f_slightAngle As Integer
        Public f_percentCompleteP As Integer
        Public f_destroyed As Boolean
        Public f_selected As Boolean
        Public f_rtsLayerUtil As RTSLayerUtil
        Public f_layerDistanceUtil As LayerDistanceUtil
        Public Const f_id As Integer = 0
        Public Const f_MAIN_INDEX As Integer = 0
        Public Const f_SECONDARY_INDEX As Integer = 1

        Private Sub jfields_RTSLayer()
            Me.f_debug = True
            Me.f_showMoreCaptionStates = Me.f_debug
            Me.f_inputProcessorArray = New GameInputProcessor((InputFactory.getInstance().f_MAX) - 1) {}
            Me.f_rtsLayer2LogHelper = RTSLayer2LogHelper.getInstance()
            Me.f_waypointLogHelperP = WaypointLogHelper.getInstance()
            Me.f_waypoint2LogHelperP = Waypoint2LogHelper.getInstance()
            Me.f_waypointRunnableLogHelperP = WaypointRunnableLogHelper.getInstance()
            Me.f_buildFrameTimeHelper = New TimeDelayHelper(50)
            Me.f_fireTimeHelper = New TimeDelayHelper(700)
            Me.f_hashtable = StdUtil.getInstance().createHashtable()
            Me.f_BUILD_VALUE = 63
            Me.f_healthInterface = Health.f_NULL_HEALTH
            Me.f_level = 1
            Me.f_maxLevel = 1
            Me.f_hackVerticleBuild = Me.f_BUILD_VALUE
            Me.f_slightAngle = 0
            Me.f_destroyed = False
            Me.f_selected = False
            Me.f_rtsLayerUtil = RTSLayerUtil.getInstance()
            Me.f_layerDistanceUtil = LayerDistanceUtil.getInstance()
        End Sub
    

        Public Shared Overloads Function createSimulatedInstance(ByVal remoteInfo_ As RemoteInfo) As RTSLayer
        Dim nullAnimationInterfaceFactoryInterface As AnimationInterfaceFactoryInterface = NullAnimationFactory.getFactoryInstance()
        Dim nullIndexedAnimationInterfaceFactoryInterface As AnimationInterfaceFactoryInterface = NullIndexedAnimationFactory.getFactoryInstance()
        Return New RTSLayer(RemoteInfo.f_REMOTE_INFO, GroupFactory.getInstance().f_NULL_GROUP_ARRAY, StringUtil.getInstance().f_EMPTY_STRING, StringUtil.getInstance().f_EMPTY_STRING, Health.f_NULL_HEALTH, NullRTSFormInputFactory.getInstance(), nullAnimationInterfaceFactoryInterface, nullIndexedAnimationInterfaceFactoryInterface, nullAnimationInterfaceFactoryInterface, nullAnimationInterfaceFactoryInterface, nullIndexedAnimationInterfaceFactoryInterface, NullIndexedAnimationFactory.getFactoryInstance(), RectangleFactory.f_SINGLETON, 0, 0, New TileLayerPositionIntoViewPosition())
        End Function
    

        Public Sub New(ByVal remoteInfo_ As RemoteInfo, ByVal groupInterface_ As Group(), ByVal rootName As String, ByVal name As String, ByVal healthInterface_ As Health, ByVal rtsFormInput_ As RTSFormInput, ByVal animationInterfaceFactoryInterface_ As AnimationInterfaceFactoryInterface, ByVal emptyAnimationInterfaceFactoryInterface As AnimationInterfaceFactoryInterface, ByVal baseAnimationInterfaceFactoryInterface As AnimationInterfaceFactoryInterface, ByVal buildAnimationInterfaceFactoryInterface As AnimationInterfaceFactoryInterface, ByVal verticleBuildAnimationInterfaceFactoryInterface As AnimationInterfaceFactoryInterface, ByVal proceduralAnimationInterfaceFactoryInterface_ As ProceduralAnimationInterfaceFactoryInterface, ByVal rectangle_ As Rectangle, ByVal x As Integer, ByVal y As Integer, ByVal viewPosition_ As ViewPositionBase)
            MyBase.New(remoteInfo_, groupInterface_, name, rectangle_, viewPosition_)
            Me.jfields_RTSLayer()
        
        Me.initInputProcessors()
        Me.f_rootName = rootName
        Me.f_healthInterface = healthInterface_
        Me.f_rtsFormInput = rtsFormInput_
        Me.setPosition(x, y, Me.f_z)
        Me.f_verticleBuildAnimationInterface = CType(verticleBuildAnimationInterfaceFactoryInterface.getInstance(0), IndexedAnimation)
        Me.f_buildAnimationInterface = buildAnimationInterfaceFactoryInterface.getInstance(0)
        Me.f_baseAnimationInterface = baseAnimationInterfaceFactoryInterface.getInstance(0)
        Me.f_emptyAnimationInterface = CType(emptyAnimationInterfaceFactoryInterface.getInstance(0), IndexedAnimation)
        Me.f_indexedButShouldBeRotationAnimationInterface = CType(animationInterfaceFactoryInterface_.getInstance(0), IndexedAnimation)
        Me.f_initAnimationInterface = Me.f_indexedButShouldBeRotationAnimationInterface
        Me.f_destroyAnimationInterface = CType(proceduralAnimationInterfaceFactoryInterface_.getInstanceAnimation(Me.f_indexedButShouldBeRotationAnimationInterface), IndexedAnimation)
        Dim animation_ As Animation = NullAnimationFactory.getFactoryInstance().getInstance(0)
        Me.f_rangeAnimation = animation_
        Me.f_initRangeAnimation = animation_
        Me.f_sensorRangeAnimation = animation_
        Me.f_initSensorRangeAnimation = animation_
        Me.f_animationInterface = Me.f_initAnimationInterface
        Me.f_geographicMapCellPositionAreaBase = New GeographicMapCellPositionArea(Me)
        End Sub
    

        Public Overloads Overrides Sub setAllBinaryGameLayerManager(ByVal allBinaryGameLayerManager_ As AllBinaryGameLayerManager)
        MyBase.setAllBinaryGameLayerManager(allBinaryGameLayerManager_)
        Dim geographicMapCompositeInterface_ As GeographicMapCompositeInterface = CType(Me.f_allBinaryGameLayerManagerP, GeographicMapCompositeInterface)
        Dim geographicMapInterface_ As BasicGeographicMap = geographicMapCompositeInterface_.getGeographicMapInterface()(0)
        Dim tiledLayer As AllBinaryTiledLayer = geographicMapInterface_.getAllBinaryTiledLayer()
        Dim viewPosition2 As TileLayerPositionIntoViewPosition = CType(Me.getViewPosition(), TileLayerPositionIntoViewPosition)
        viewPosition2.setTiledLayer(tiledLayer)
        Me.updateWaypointBehavior(geographicMapInterface_)
        End Sub
    

        Public Overridable Overloads Sub updateWaypointBehavior(ByVal geographicMapInterface_ As BasicGeographicMap)
        Me.f_geographicMapCellPositionAreaBase.update(geographicMapInterface_)
        End Sub
    

        Public Overridable Overloads Sub construct(ByVal rtsPlayerLayerInterface_ As RTSPlayerLayerInterface)
        ViewPositionEventHandler.getInstance().addListener(CType(Me, AllBinaryLayer))
        Me.f_animationInterface = Me.f_buildAnimationInterface
        Me.f_hackVerticleBuild = 0
        End Sub
    

        Public Overridable Overloads Sub [select]()
        Me.f_rangeAnimation = Me.f_initRangeAnimation
        Me.f_sensorRangeAnimation = Me.f_initSensorRangeAnimation
        Me.setSelected(True)
        End Sub
    

        Public Overridable Overloads Sub deselect()
        Dim animation_ As Animation = NullAnimationFactory.getFactoryInstance().getInstance(0)
        Me.f_rangeAnimation = animation_
        Me.f_sensorRangeAnimation = animation_
        Me.setSelected(False)
        End Sub
    

        Public Overridable Overloads Sub setSelected(ByVal selected As Boolean)
        Me.f_selected = selected
        End Sub
    

        Public Overridable Overloads Function isSelected() As Boolean
        Return Me.f_selected
        End Function
    

        Public Overridable Overloads Function getPercentComplete() As Integer
        Return Me.f_percentCompleteP
        End Function
    

        Public Overridable Overloads Function getScrollSelectionForm() As ScrollSelectionForm
        Return ScrollSelectionForm.getNullScrollSelectionForm()
        End Function
    

        Public Overridable Overloads Sub initInputProcessors()
        GameInputProcessorUtil.init(Me.f_inputProcessorArray)
        End Sub
    

        Public Overridable Overloads Sub processBuiltTick(ByVal allBinaryLayerManager_ As AllBinaryLayerManager)
        Me.f_animationInterface = Me.f_indexedButShouldBeRotationAnimationInterface
        End Sub
    

        Public Overloads Overrides Sub processTick(ByVal allBinaryLayerManager_ As AllBinaryLayerManager)
        Try
            If Me.isCompleted() Then
                Me.processBuiltTick(allBinaryLayerManager_)
            Else
                Me.build()
            End If
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "processTick", e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overloads Overrides Sub processInput(ByVal layerManager_ As AllBinaryLayerManager)
        End Sub
    

        Public Overridable Overloads Sub reload()
        End Sub
    

        Public Overridable Overloads Sub onMovement(ByVal trackingEvent_ As TrackingEvent)
        End Sub
    

        Public Overridable Overloads Sub onMovementFound(ByVal trackingEvent_ As TrackingEvent)
        End Sub
    

        Public Overloads Overrides Sub paint(ByVal graphics_ As Graphics)
        MyBase.paintFirst(graphics_)
        Dim viewPosition_ As ViewPositionBase = Me.getViewPosition()
        Dim viewX As Integer = viewPosition_.getX()
        Dim viewY As Integer = viewPosition_.getY()
        Me.getAnimationInterface().paintXY(graphics_, viewX, viewY)
        End Sub
    

        Public Overloads Overrides Sub damage(ByVal damage_ As Integer, ByVal damageType As Integer)
        End Sub
    

        Public Overridable Overloads Function getSourceId() As Integer
        Return RTSLayer.f_id
        End Function
    

        Public Overridable Overloads Sub downgrade()
        Me.f_rtsLayerUtil.downgrade(Me)
        End Sub
    

        Public Overridable Overloads Sub upgrade()
        Me.f_rtsLayerUtil.upgrade(Me)
        End Sub
    

        Public Overridable Overloads Function isCompleted() As Boolean
        If Me.f_hackVerticleBuild < Me.f_BUILD_VALUE Then
            Return False
        Else
            Return True
        End If
        End Function
    

        Public Overloads Sub build()
        If Me.f_buildFrameTimeHelper.isTimeTNT() Then
            Me.f_animationInterface = Me.f_buildAnimationInterface
            Me.f_verticleBuildAnimationInterface.nextFrame()
            Me.f_hackVerticleBuild += 1
        End If
        Me.f_percentCompleteP = (100 * Me.f_hackVerticleBuild) \ Me.f_BUILD_VALUE
        Me.getHudPaintable().updateInfo()
        End Sub
    

        Public Overridable Overloads Function isSelfUpgradeable() As Boolean
        Return True
        End Function
    

        Public Overridable Overloads Function getCost() As Integer
        Return Me.f_rtsLayerUtil.getCost(Me)
        End Function
    

        Public Overridable Overloads Function getDowngradeCost() As Integer
        Return Me.f_rtsLayerUtil.getDowngradeCost(Me)
        End Function
    

        Public Overridable Overloads Function getUpgradeCost() As Integer
        Return Me.f_rtsLayerUtil.getUpgradeCost(Me)
        End Function
    

        Public Overridable Overloads Function isUpgradeable() As Boolean
        If Me.getLevel() < Me.getMaxLevel() Then
            Return True
        Else
            Return False
        End If
        End Function
    

        Public Overridable Overloads Function isDowngradeable() As Boolean
        If Me.getLevel() > 1 Then
            Return True
        Else
            Return False
        End If
        End Function
    

        Public Overridable Overloads Function getLevel() As Integer
        Return Me.f_level
        End Function
    

        Public Overridable Overloads Sub setLevel(ByVal level As Integer)
        Me.f_level = level
        End Sub
    

        Public Overridable Overloads Function getVerticleBuildAnimationInterface() As Animation
        Return Me.f_verticleBuildAnimationInterface
        End Function
    

        Public Overridable Overloads Function getAnimationInterface() As Animation
        Return Me.f_animationInterface
        End Function
    

        Public Overridable Overloads Sub setAnimationInterface(ByVal animationInterface_ As Animation)
        Me.f_animationInterface = animationInterface_
        End Sub
    

        Public Overridable Overloads Sub setTarget(ByVal targetGameLayer As PathFindingLayerInterface)
        Dim anotherTargetDistance As Integer = Me.f_layerDistanceUtil.getDistance(CType(Me, AllBinaryLayer), CType(targetGameLayer, AllBinaryLayer))
        Dim waypointBehaviorBase_ As WaypointBehaviorBase = Me.getWaypointBehavior()
        waypointBehaviorBase_.setTargetWithDistance(CType(targetGameLayer, PathFindingLayerInterface), anotherTargetDistance)
        End Sub
    

        Public Overridable Overloads Function createHudPaintable() As SelectionHudPaintable
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Function getHudPaintable() As SelectionHudPaintable
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Function getMaxLevel() As Integer
        Return Me.f_maxLevel
        End Function
    

        Public Overridable Overloads Sub setMaxLevel(ByVal maxLevel As Integer)
        Me.f_maxLevel = maxLevel
        End Sub
    

        Public Overridable Overloads Function getHealthInterface() As Health
        Return Me.f_healthInterface
        End Function
    

        Public Overridable Overloads Sub setHealthInterface(ByVal healthInterface_ As Health)
        Me.f_healthInterface = healthInterface_
        End Sub
    

        Public Overridable Overloads Function getRTSFormInput() As RTSFormInput
        Return Me.f_rtsFormInput
        End Function
    

        Public Overloads Overrides Function isDestroyed() As Boolean
        Return Me.f_destroyed
        End Function
    

        Public Overridable Overloads Sub setDestroyed(ByVal destroyed As Boolean)
        Me.f_destroyed = destroyed
        If Me.isDestroyed() Then
            DestroyedLayerProcessor.getInstance().add(Me)
            ViewPositionEventHandler.getInstance().removeListener(Me)
        End If
        End Sub
    

        Public Overridable Overloads Function getEndGeographicMapCellPositionList() As BasicArrayList
        Return Me.f_geographicMapCellPositionAreaBase.getOccupyingGeographicMapCellPositionList()
        End Function
    

        Public Overridable Overloads Function getGeographicMapCellPositionArea() As GeographicMapCellPositionAreaBase
        Return Me.f_geographicMapCellPositionAreaBase
        End Function
    

        Public Overridable Overloads Function shouldHandleStartSameAsEnd() As Boolean
        Return True
        End Function
    

        Public Overridable Overloads Sub handleCost(ByVal ownerLayer As PathFindingLayerInterface)
        End Sub
    

        Public Overridable Overloads Function getWaypointBehavior() As WaypointBehaviorBase
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Function getParentLayer() As PathFindingLayerInterface
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Function getRTSLayer2LogHelper() As RTSLayer2LogHelper
        Return Me.f_rtsLayer2LogHelper
        End Function
    

        Public Overridable Overloads Function getWaypointLogHelper() As WaypointLogHelper
        Return Me.f_waypointLogHelperP
        End Function
    

        Public Overridable Overloads Function getWaypoint2LogHelper() As Waypoint2LogHelper
        Return Me.f_waypoint2LogHelperP
        End Function
    

        Public Overridable Overloads Function getWaypointRunnableLogHelper() As WaypointRunnableLogHelper
        Return Me.f_waypointRunnableLogHelperP
        End Function
    

        Public Overridable Overloads Function shouldAddWaypointFromBuilding() As Boolean
        Return False
        End Function
    

        Public Overridable Overloads Function getCaptionAnimationHelper() As CaptionAnimationHelperBase
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Function isShowMoreCaptionStates() As Boolean
        Return Me.f_showMoreCaptionStates
        End Function
    

        Public Overridable Overloads Sub init(ByVal geographicMapCellHistory_ As GeographicMapCellHistory, ByVal geographicMapCellPositionBasicArrayList As BasicArrayList)
        End Sub
    

        Public Overridable Overloads Function getCurrentGeographicMapCellPosition() As GeographicMapCellPosition
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Function getTopLeftGeographicMapCellPosition() As GeographicMapCellPosition
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Function getMoveOutOfBuildAreaPath(ByVal geographicMapCellPosition_ As GeographicMapCellPosition) As BasicArrayList
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Sub setClosestGeographicMapCellHistory(ByVal pathsList As BasicArrayList)
        End Sub
    

        Public Overridable Overloads Sub teleportTo(ByVal geographicMapCellPosition_ As GeographicMapCellPosition)
        End Sub
    

        Public Overridable Overloads Sub setLoad(ByVal resource As Integer)
        End Sub
    

        Public Overridable Overloads Function getSurroundingGeographicMapCellPositionList() As BasicArrayList
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Sub trackTo(ByVal reason As String)
        End Sub
    

        Public Overridable Overloads Sub trackToDXY(ByVal dx As Integer, ByVal dy As Integer)
        End Sub
    

        Public Overridable Overloads Function isWaypointListEmptyOrOnlyTargets() As Boolean
        Return False
        End Function
    

        Public Overridable Overloads Function getTrackingEvent() As TrackingEvent
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Function buildingChase(ByVal allbinaryLayer_ As AllBinaryLayer, ByVal cellPosition_ As GeographicMapCellPosition) As Boolean
        Return False
        End Function
    

        Public Overridable Overloads Sub allStop()
        End Sub
    

        Public Shared Overloads Function getMinStaticType() As Integer
        Return 1
        End Function
    

        Public Shared Overloads Function getMaxStaticType() As Integer
        Return 4
        End Function
    

        Public Shared Overloads Function isRTSLayer(ByVal layerInterface_ As AllBinaryLayer) As Boolean
        If (layerInterface_.[getType]() >= RTSLayer.getMinStaticType()) AndAlso (layerInterface_.[getType]() <= RTSLayer.getMaxStaticType()) Then
            Return True
        End If
        Return False
        End Function
    

        Public Overloads Overrides Function implmentsTickableInterface() As Boolean
        Return True
        End Function
    

        Public Overloads Overrides Function implmentsGameInputInterface() As Boolean
        Return True
        End Function
    

        Public Overridable Overloads Function getRootName() As String
        Return Me.f_rootName
        End Function
    

        Public Overridable Overloads Function getRotationAnimationInterface() As RotationAnimation
        Return CType(Me.f_indexedButShouldBeRotationAnimationInterface, RotationAnimation)
        End Function
    

        Public Overridable Overloads Sub setFrame(ByVal index As Integer)
        Me.getRotationAnimationInterface().setFrame(index)
        End Sub
    

        Public Overridable Overloads Sub setRotationAnimationInterface(ByVal rotationAnimationInterface_ As RotationAnimation)
        Me.f_indexedButShouldBeRotationAnimationInterface = rotationAnimationInterface_
        End Sub

        Private Sub jimpl_TickableInterface_processTick_1(ByVal jp0 As AllBinaryLayerManager) Implements TickableInterface.processTick
            Me.processTick(jp0)
        End Sub

        Private Sub jimpl_GameInputInterface_processInput_1(ByVal jp0 As AllBinaryLayerManager) Implements GameInputInterface.processInput
            Me.processInput(jp0)
        End Sub

        Private Sub jimpl_GameInputInterface_initInputProcessors_2() Implements GameInputInterface.initInputProcessors
            Me.initInputProcessors()
        End Sub

        Private Function jimpl_GameKeyEventSourceInterface_getSourceId_1() As Integer Implements GameKeyEventSourceInterface.getSourceId
            Return Me.getSourceId()
        End Function

        Private Function jimpl_RTSInterface_isSelfUpgradeable_1() As Boolean Implements RTSInterface.isSelfUpgradeable
            Return Me.isSelfUpgradeable()
        End Function

        Private Function jimpl_RTSInterface_isCompleted_2() As Boolean Implements RTSInterface.isCompleted
            Return Me.isCompleted()
        End Function

        Private Function jimpl_RTSInterface_getPercentComplete_3() As Integer Implements RTSInterface.getPercentComplete
            Return Me.getPercentComplete()
        End Function

        Private Function jimpl_RTSInterface_getLevel_4() As Integer Implements RTSInterface.getLevel
            Return Me.getLevel()
        End Function

        Private Function jimpl_RTSInterface_getMaxLevel_5() As Integer Implements RTSInterface.getMaxLevel
            Return Me.getMaxLevel()
        End Function

        Private Function jimpl_RTSInterface_getCost_6() As Integer Implements RTSInterface.getCost
            Return Me.getCost()
        End Function

        Private Sub jimpl_RTSInterface_downgrade_7() Implements RTSInterface.downgrade
            Me.downgrade()
        End Sub

        Private Function jimpl_RTSInterface_getDowngradeCost_8() As Integer Implements RTSInterface.getDowngradeCost
            Return Me.getDowngradeCost()
        End Function

        Private Function jimpl_RTSInterface_isDowngradeable_9() As Boolean Implements RTSInterface.isDowngradeable
            Return Me.isDowngradeable()
        End Function

        Private Function jimpl_RTSInterface_getUpgradeCost_10() As Integer Implements RTSInterface.getUpgradeCost
            Return Me.getUpgradeCost()
        End Function

        Private Function jimpl_RTSInterface_isUpgradeable_11() As Boolean Implements RTSInterface.isUpgradeable
            Return Me.isUpgradeable()
        End Function

        Private Sub jimpl_RTSInterface_upgrade_12() Implements RTSInterface.upgrade
            Me.upgrade()
        End Sub

        Private Function jimpl_PathFindingLayerInterface_getEndGeographicMapCellPositionList_1() As BasicArrayList Implements PathFindingLayerInterface.getEndGeographicMapCellPositionList
            Return Me.getEndGeographicMapCellPositionList()
        End Function

        Private Function jimpl_PathFindingLayerInterface_shouldHandleStartSameAsEnd_2() As Boolean Implements PathFindingLayerInterface.shouldHandleStartSameAsEnd
            Return Me.shouldHandleStartSameAsEnd()
        End Function

        Private Function jimpl_PathFindingLayerInterface_getGeographicMapCellPositionArea_3() As GeographicMapCellPositionAreaBase Implements PathFindingLayerInterface.getGeographicMapCellPositionArea
            Return Me.getGeographicMapCellPositionArea()
        End Function

        Private Function jimpl_PathFindingLayerInterface_getHudPaintable_4() As SelectionHudPaintable Implements PathFindingLayerInterface.getHudPaintable
            Return Me.getHudPaintable()
        End Function

        Private Sub jimpl_PathFindingLayerInterface_handleCost_5(ByVal jp0 As PathFindingLayerInterface) Implements PathFindingLayerInterface.handleCost
            Me.handleCost(jp0)
        End Sub

        Private Function jimpl_PathFindingLayerInterface_getParentLayer_6() As PathFindingLayerInterface Implements PathFindingLayerInterface.getParentLayer
            Return Me.getParentLayer()
        End Function

        Private Function jimpl_PathFindingLayerInterface_getRTSLayer2LogHelper_7() As RTSLayer2LogHelper Implements PathFindingLayerInterface.getRTSLayer2LogHelper
            Return Me.getRTSLayer2LogHelper()
        End Function

        Private Sub jimpl_PathFindingLayerInterface_setTarget_8(ByVal jp0 As PathFindingLayerInterface) Implements PathFindingLayerInterface.setTarget
            Me.setTarget(jp0)
        End Sub

        Private Function jimpl_NamedInterface_getName_1() As String Implements NamedInterface.getName
            Return Me.getName()
        End Function

        Private Sub jimpl_WaypointLayerInterface_init_1(ByVal jp0 As GeographicMapCellHistory, ByVal jp1 As BasicArrayList) Implements WaypointLayerInterface.init
            Me.init(jp0, jp1)
        End Sub

        Private Function jimpl_WaypointLayerInterface_getMoveOutOfBuildAreaPath_2(ByVal jp0 As GeographicMapCellPosition) As BasicArrayList Implements WaypointLayerInterface.getMoveOutOfBuildAreaPath
            Return Me.getMoveOutOfBuildAreaPath(jp0)
        End Function

        Private Sub jimpl_WaypointLayerInterface_setClosestGeographicMapCellHistory_3(ByVal jp0 As BasicArrayList) Implements WaypointLayerInterface.setClosestGeographicMapCellHistory
            Me.setClosestGeographicMapCellHistory(jp0)
        End Sub

        Private Sub jimpl_WaypointLayerInterface_teleportTo_4(ByVal jp0 As GeographicMapCellPosition) Implements WaypointLayerInterface.teleportTo
            Me.teleportTo(jp0)
        End Sub

        Private Sub jimpl_WaypointLayerInterface_setLoad_5(ByVal jp0 As Integer) Implements WaypointLayerInterface.setLoad
            Me.setLoad(jp0)
        End Sub

        Private Function jimpl_WaypointLayerInterface_getSurroundingGeographicMapCellPositionList_6() As BasicArrayList Implements WaypointLayerInterface.getSurroundingGeographicMapCellPositionList
            Return Me.getSurroundingGeographicMapCellPositionList()
        End Function

        Private Function jimpl_WaypointLayerInterface_isSelected_7() As Boolean Implements WaypointLayerInterface.isSelected
            Return Me.isSelected()
        End Function

        Private Function jimpl_WaypointLayerInterface_shouldAddWaypointFromBuilding_8() As Boolean Implements WaypointLayerInterface.shouldAddWaypointFromBuilding
            Return Me.shouldAddWaypointFromBuilding()
        End Function

        Private Function jimpl_WaypointLayerInterface_isShowMoreCaptionStates_9() As Boolean Implements WaypointLayerInterface.isShowMoreCaptionStates
            Return Me.isShowMoreCaptionStates()
        End Function

        Private Sub jimpl_WaypointLayerInterface_trackTo_10(ByVal jp0 As String) Implements WaypointLayerInterface.trackTo
            Me.trackTo(jp0)
        End Sub

        Private Sub jimpl_WaypointLayerInterface_trackToDXY_11(ByVal jp0 As Integer, ByVal jp1 As Integer) Implements WaypointLayerInterface.trackToDXY
            Me.trackToDXY(jp0, jp1)
        End Sub

        Private Function jimpl_WaypointLayerInterface_buildingChase_12(ByVal jp0 As AllBinaryLayer, ByVal jp1 As GeographicMapCellPosition) As Boolean Implements WaypointLayerInterface.buildingChase
            Return Me.buildingChase(jp0, jp1)
        End Function

        Private Function jimpl_WaypointLayerInterface_getTrackingEvent_13() As TrackingEvent Implements WaypointLayerInterface.getTrackingEvent
            Return Me.getTrackingEvent()
        End Function

        Private Sub jimpl_WaypointLayerInterface_allStop_14() Implements WaypointLayerInterface.allStop
            Me.allStop()
        End Sub

        Private Function jimpl_WaypointLayerInterface_isWaypointListEmptyOrOnlyTargets_15() As Boolean Implements WaypointLayerInterface.isWaypointListEmptyOrOnlyTargets
            Return Me.isWaypointListEmptyOrOnlyTargets()
        End Function

        Private Function jimpl_WaypointLayerInterface_getCurrentGeographicMapCellPosition_16() As GeographicMapCellPosition Implements WaypointLayerInterface.getCurrentGeographicMapCellPosition
            Return Me.getCurrentGeographicMapCellPosition()
        End Function

        Private Function jimpl_WaypointLayerInterface_getTopLeftGeographicMapCellPosition_17() As GeographicMapCellPosition Implements WaypointLayerInterface.getTopLeftGeographicMapCellPosition
            Return Me.getTopLeftGeographicMapCellPosition()
        End Function

        Private Function jimpl_WaypointLayerInterface_getCaptionAnimationHelper_18() As CaptionAnimationHelperBase Implements WaypointLayerInterface.getCaptionAnimationHelper
            Return Me.getCaptionAnimationHelper()
        End Function

        Private Function jimpl_WaypointLayerInterface_getWaypointBehavior_19() As WaypointBehaviorBase Implements WaypointLayerInterface.getWaypointBehavior
            Return Me.getWaypointBehavior()
        End Function

        Private Function jimpl_WaypointLayerInterface_getWaypointLogHelper_20() As WaypointLogHelper Implements WaypointLayerInterface.getWaypointLogHelper
            Return Me.getWaypointLogHelper()
        End Function

        Private Function jimpl_WaypointLayerInterface_getWaypoint2LogHelper_21() As Waypoint2LogHelper Implements WaypointLayerInterface.getWaypoint2LogHelper
            Return Me.getWaypoint2LogHelper()
        End Function

        Private Function jimpl_WaypointLayerInterface_getWaypointRunnableLogHelper_22() As WaypointRunnableLogHelper Implements WaypointLayerInterface.getWaypointRunnableLogHelper
            Return Me.getWaypointRunnableLogHelper()
        End Function

        Private Function jimpl_GroupInterfaceCompositeInterface_getGroupInterface_1() As Group() Implements GroupInterfaceCompositeInterface.getGroupInterface
            Return Me.getGroupInterface()
        End Function

        Private Function jimpl_DestroyableInterface_isDestroyed_1() As Boolean Implements DestroyableInterface.isDestroyed
            Return Me.isDestroyed()
        End Function
    End Class

End Namespace

