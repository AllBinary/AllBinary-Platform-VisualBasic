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

    Public Class UnitLayer
        Inherits AdvancedRTSGameLayer
        Implements BuildingEventListenerInterface, TrackingEventListenerInterface
        Public f_basicColorFactory As BasicColorFactory
        Public f_groupCommonFactory As GroupCommonFactory
        Public f_layerPartialCellPositionsUtil As LayerPartialCellPositionsUtil
        Public f_layerDistanceUtil As LayerDistanceUtil
        Public f_angleFactory As AngleFactory
        Public f_cellPositionFactory As CellPositionFactory
        Public f_maxResourceLoad As Short
        Public f_vehicleProperties As VehicleProperties
        Public f_accelerationBasicDecimal As BasicDecimal
        Public f_decelerationBasicDecimal As BasicDecimal
        Public f_trackingEvent As TrackingEvent
        Public f_damageFloaters As DamageFloaters
        Public f_damageFloatersPaintableInterface As Paintable
        Public f_healthBar As Paintable
        Public f_moveSoundInterface As Sound
        Public f_initResourceAnimation As RotationAnimation
        Public f_resourceAnimation As IndexedAnimation
        Public f_initPathAnimation As PathAnimation
        Public f_pathAnimation As Animation
        Public f_captionAnimationHelper As CaptionAnimationHelperBase
        Public f_decalAnimation As RotationAnimation
        Public f_waypointLayerInterfaceFactoryInterface As LayerInterfaceFactoryInterface
        Public f_resourceLoad As Integer
        Public f_weaponRange As Integer
        Public f_rtsLogHelper As RTSLayerLogHelper
        Public f_rotationAnimationInterfaceP As RotationAnimation
        Public f_movementAngle As NamedAngle
        Public f_steeringInsideGeographicMapCellPosition As GeographicMapCellPosition
        Public f_sensorGeographicMapCellPositionList As BasicArrayList
        Public f_CAPITAL_EVENT As CapitalEvent
        Public Shared f_partialPositionList As BasicArrayList
        Public Const f_SENSOR_RANGE_MULTIPLIER As Integer = 6
        Public Const f_MOVE As String = "Moving"

        Shared Sub New()
            UnitLayer.f_partialPositionList = New BasicArrayListS(4)
        End Sub

        Private Sub jfields_UnitLayer()
            Me.f_basicColorFactory = BasicColorFactory.getInstance()
            Me.f_groupCommonFactory = GroupCommonFactory.getInstance()
            Me.f_layerPartialCellPositionsUtil = LayerPartialCellPositionsUtil.getInstance()
            Me.f_layerDistanceUtil = LayerDistanceUtil.getInstance()
            Me.f_angleFactory = AngleFactory.getInstance()
            Me.f_cellPositionFactory = CellPositionFactory.getInstance()
            Me.f_accelerationBasicDecimal = New BasicDecimal(1600)
            Me.f_decelerationBasicDecimal = New BasicDecimal(-1000)
            Me.f_resourceAnimation = CType(NullIndexedAnimationFactory.getFactoryInstance().getInstance(0), IndexedAnimation)
            Me.f_pathAnimation = NullAnimationFactory.getFactoryInstance().getInstance(0)
            Me.f_captionAnimationHelper = New CaptionAnimationHelper(FeaturedAnimationInterfaceFactoryInterfaceFactory.getInstance().[get](LayerCaptionResources.getInstance().f_RESOURCE).getInstance(0), -23, -25, 6, 0)
            Me.f_resourceLoad = 0
            Me.f_rtsLogHelper = RTSLayerLogHelper.getInstance()
            Me.f_movementAngle = Me.f_angleFactory.f_NOT_ANGLE
            Me.f_steeringInsideGeographicMapCellPosition = SimpleGeographicMapCellPositionFactory.f_NULL_GEOGRAPHIC_MAP_CELL_POSITION
            Me.f_sensorGeographicMapCellPositionList = New BasicArrayListD()
            Me.f_CAPITAL_EVENT = New CapitalEvent(Me)
        End Sub
    

        Public Sub New(ByVal remoteInfo_ As RemoteInfo, ByVal parentLayer As PathFindingLayerInterface, ByVal advancedRTSProperties_ As AdvancedRTSProperties, ByVal groupInterface_ As Group(), ByVal rootName As String, ByVal name As String, ByVal vehicleProperties_ As VehicleProperties, ByVal healthInterface_ As Health, ByVal maxResourceLoad As Object, ByVal moveSoundInterface As Sound, ByVal waypointLayerInterfaceFactoryInterface As LayerInterfaceFactoryInterface, ByVal animationInterfaceFactoryInterface_ As AnimationInterfaceFactoryInterface, ByVal emptyAnimationInterfaceFactoryInterface As AnimationInterfaceFactoryInterface, ByVal baseAnimationInterfaceFactoryInterface As AnimationInterfaceFactoryInterface, ByVal buildAnimationInterfaceFactoryInterface As AnimationInterfaceFactoryInterface, ByVal verticleBuildAnimationInterfaceFactoryInterface As AnimationInterfaceFactoryInterface, ByVal decalAnimationInterfaceFactoryInterface As AnimationInterfaceFactoryInterface, ByVal resourceAnimationInterfaceFactoryInterface As AnimationInterfaceFactoryInterface, ByVal proceduralAnimationInterfaceFactoryInterface_ As ProceduralAnimationInterfaceFactoryInterface, ByVal rectangle_ As Rectangle, ByVal direction_ As Direction, ByVal x As Integer, ByVal y As Integer, ByVal z As Integer, ByVal viewPosition As ViewPositionBase)
            MyBase.New(remoteInfo_, parentLayer, advancedRTSProperties_, groupInterface_, rootName, name, healthInterface_, New WaypointRTSFormInput(groupInterface_, True), animationInterfaceFactoryInterface_, emptyAnimationInterfaceFactoryInterface, baseAnimationInterfaceFactoryInterface, buildAnimationInterfaceFactoryInterface, verticleBuildAnimationInterfaceFactoryInterface, proceduralAnimationInterfaceFactoryInterface_, rectangle_, x, y, viewPosition)
            Me.jfields_UnitLayer()
        
        Me.setCollidableInferface(New CollidableUnitBehavior(True))
        Me.f_waypointLayerInterfaceFactoryInterface = waypointLayerInterfaceFactoryInterface
        Me.f_maxResourceLoad = JR.shortValue(maxResourceLoad)
        Me.f_moveSoundInterface = moveSoundInterface
        If Features.getInstance().isFeature(GameFeatureFactory.getInstance().f_DAMAGE_FLOATERS) Then
            Me.f_damageFloaters = New PtsDamageFloaters(Me)
            Me.f_damageFloatersPaintableInterface = Me.f_damageFloaters
        Else
            Me.f_damageFloatersPaintableInterface = NullPaintable.getInstance()
            Me.f_damageFloaters = New DamageFloaters()
        End If
        If Features.getInstance().isFeature(GameFeatureFactory.getInstance().f_HEALTH_BARS) Then
            Me.f_healthBar = New HealthBar(Me, Me.getHealthInterface(), New HealthBarTwodAnimation(CType(Me, AllBinaryLayer), BasicHudFactory.getInstance().f_BOTTOMLEFT), -1)
        Else
            Me.f_healthBar = NullPaintable.getInstance()
        End If
        Me.f_decalAnimation = CType(decalAnimationInterfaceFactoryInterface.getInstance(0), RotationAnimation)
        Me.f_initResourceAnimation = CType(resourceAnimationInterfaceFactoryInterface.getInstance(0), RotationAnimation)
        Me.f_initResourceAnimation.setFrameByDirection(direction_)
        Me.f_decalAnimation.setFrameByDirection(direction_)
        Me.f_rotationAnimationInterfaceP = CType(Me.f_indexedButShouldBeRotationAnimationInterface, RotationAnimation)
        Me.f_rotationAnimationInterfaceP.setFrameByDirection(direction_)
        Me.setMaxLevel(12)
        Me.f_vehicleProperties = vehicleProperties_
        Me.f_trackingEvent = New TrackingEvent(Me)
        Me.f_initPathAnimation = New PathAnimation(Me, LinePathRelativeAnimation.getInstance())
        End Sub
    

        Public Overloads Overrides Sub setAllBinaryGameLayerManager(ByVal allBinaryGameLayerManager_ As AllBinaryGameLayerManager)
        MyBase.setAllBinaryGameLayerManager(allBinaryGameLayerManager_)
        Me.f_initPathAnimation.setAllBinaryGameLayerManager(allBinaryGameLayerManager_)
        End Sub
    

        Public Overloads Overrides Sub updateWaypointBehavior(ByVal geographicMapInterface_ As BasicGeographicMap)
        Dim hashtable_ As ABHashtable = StdUtil.getInstance().createHashtable()
        hashtable_.put(Me.f_groupCommonFactory.f_ID, Me.getGroupInterface())
        hashtable_.put(Layer.f_ID, Me)
        hashtable_.put(AllBinaryGameLayerManager.f_ID, Me.f_allBinaryGameLayerManagerP)
        Me.setWaypointBehavior(New UnitWaypointBehavior2(Me, CType(Me.f_waypointLayerInterfaceFactoryInterface.getNextInstance(hashtable_, Me.f_x, Me.f_y, Me.f_z), AdvancedRTSGameLayer)))
        Dim features_ As Features = Features.getInstance()
        Dim waypoint As WaypointBase = If(J2MEUtil.isHTML(), New MultipassNoCacheWaypoint(Me, AttackSound.getInstance()), New NoCacheWaypoint(Me, AttackSound.getInstance()))
        Me.getWaypointBehavior().setWaypoint(waypoint)
        MyBase.updateWaypointBehavior(geographicMapInterface_)
        Me.initRangeHack()
        End Sub
    

        Public Overloads Overrides Sub construct(ByVal rtsPlayerLayerInterface_ As RTSPlayerLayerInterface)
        MyBase.construct(rtsPlayerLayerInterface_)
        TrackingEventHandler.getInstance().addListenerInterface(Me)
        WaypointEventHandlerFactory.getInstance(Me.getGroupInterface()(0)).addListenerInterface(Me.getUnitWaypointBehavior())
        BuildingEventHandler.getInstance().addListenerInterface(Me)
        Me.getUnitWaypointBehavior().setCurrentPathGeographicMapCellPosition(Me.getCurrentGeographicMapCellPosition())
        Me.updateSensorGeographicMapCellPositionList()
        Me.getUnitWaypointBehavior().setLastPathGeographicMapCellPosition(Me.getUnitWaypointBehavior().getCurrentPathGeographicMapCellPosition())
        End Sub
    

        Public Overridable Overloads Sub updateSensorGeographicMapCellPositionList()
        If VisibleCellPositionsSingleton.getInstance().shouldProcess() Then
            Dim currentGeographicMapCellPosition As GeographicMapCellPosition = Me.getCurrentGeographicMapCellPosition()
            Me.f_sensorGeographicMapCellPositionList.clear()
            Me.f_sensorGeographicMapCellPositionList.add(currentGeographicMapCellPosition)
            Dim sensorRange As Integer = Me.f_weaponRange * UnitLayer.f_SENSOR_RANGE_MULTIPLIER
            Dim geographicMapCompositeInterface_ As GeographicMapCompositeInterface = CType(Me.f_allBinaryGameLayerManagerP, GeographicMapCompositeInterface)
            Dim geographicMapInterface_ As BasicGeographicMap = geographicMapCompositeInterface_.getGeographicMapInterface()(0)
            Dim tiledLayer As AllBinaryTiledLayer = geographicMapInterface_.getAllBinaryTiledLayer()
            Dim totalCells As Integer = (sensorRange \ tiledLayer.getCellHeight()) \ 2
            Dim geographicMapCellPositionFactory As BasicGeographicMapCellPositionFactory = geographicMapInterface_.getGeographicMapCellPositionFactory()
            Dim column As Integer = currentGeographicMapCellPosition.getColumn()
            Dim row As Integer = currentGeographicMapCellPosition.getRow()
            Dim lastColumn As Integer = column + totalCells
            Dim lastRow As Integer = row + totalCells
            If lastColumn > tiledLayer.getColumns() Then
                lastColumn = tiledLayer.getColumns()
            End If
            If lastRow > tiledLayer.getRows() Then
                lastRow = tiledLayer.getRows()
            End If
            Dim firstColumn As Integer = column - totalCells
            Dim firstRow As Integer = row - totalCells
            If firstColumn < 0 Then
                firstColumn = 0
            End If
            If firstRow < 0 Then
                firstRow = 0
            End If
            If True Then
            Dim index As Integer = lastColumn - 1
            Do While index >= firstColumn
                If True Then
                Dim index2 As Integer = lastRow - 1
                Do While index2 >= firstRow
                    Dim geographicMapCellPosition_ As GeographicMapCellPosition = geographicMapCellPositionFactory.getAt(index, index2)
                    If Not (Me.f_sensorGeographicMapCellPositionList.contains(geographicMapCellPosition_)) Then
                        Me.f_sensorGeographicMapCellPositionList.add(geographicMapCellPosition_)
                    End If
                jcontinue2:
                    index2 -= 1
                Loop
                End If
                jbreak2:
            jcontinue1:
                index -= 1
            Loop
            End If
            jbreak1:
        End If
        End Sub
    

        Public Overridable Overloads Function getSensorGeographicMapCellPositionList() As BasicArrayList
        Return Me.f_sensorGeographicMapCellPositionList
        End Function
    

        Public Overloads Overrides Sub [select]()
        Me.f_pathAnimation = Me.f_initPathAnimation
        MyBase.[select]()
        End Sub
    

        Public Overloads Overrides Sub deselect()
        Me.f_pathAnimation = NullAnimationFactory.getFactoryInstance().getInstance(0)
        MyBase.deselect()
        End Sub
    

        Public Overloads Overrides Sub setSelected(ByVal selected As Boolean)
        MyBase.setSelected(selected)
        If selected Then
            If Me.f_debug Then
                Me.f_rtsLogHelper = RTSLayerSelectedLogHelper.getInstance()
            End If
            Me.f_rtsLayer2LogHelper = RTSLayer2SelectedLogHelper.getInstance()
        Else
            If Me.f_debug Then
                Me.f_rtsLogHelper = RTSLayerLogHelper.getInstance()
            End If
            Me.f_rtsLayer2LogHelper = RTSLayer2LogHelper.getInstance()
        End If
        End Sub
    

        Public Overloads Overrides Sub setClosestGeographicMapCellHistory(ByVal pathsList As BasicArrayList)
        Me.f_rtsLogHelper.setClosestGeographicMapCellHistory(Me, pathsList)
        Dim closestIndex As Integer = -1
        Dim shortestDistance As Integer = JInteger.f_MAX_VALUE
        Dim currentDistance As Integer = JInteger.f_MAX_VALUE
        If True Then
        Dim index As Integer = pathsList.size() - 1
        Do While index >= 0
            Dim geographicMapCellPositionBasicArrayList As BasicArrayList = CType(pathsList.[get](index), BasicArrayList)
            Dim geographicMapCellPosition_ As GeographicMapCellPosition = CType(geographicMapCellPositionBasicArrayList.[get](geographicMapCellPositionBasicArrayList.size() - 1), GeographicMapCellPosition)
            currentDistance = Me.f_layerDistanceUtil.getDistanceAt(Me, geographicMapCellPosition_.getMidPoint())
            If currentDistance < shortestDistance Then
                shortestDistance = currentDistance
                closestIndex = index
            End If
        jcontinue3:
            index -= 1
        Loop
        End If
        jbreak3:
        If closestIndex >= 0 Then
            Dim geographicMapCellPositionBasicArrayList As BasicArrayList = CType(pathsList.[get](closestIndex), BasicArrayList)
            Dim geographicMapCellPosition_ As GeographicMapCellPosition = CType(geographicMapCellPositionBasicArrayList.[get](0), GeographicMapCellPosition)
            Me.teleportTo(geographicMapCellPosition_)
        End If
        End Sub
    

        Public Overloads Overrides Sub init(ByVal geographicMapCellHistory_ As GeographicMapCellHistory, ByVal geographicMapCellPositionBasicArrayList As BasicArrayList)
        geographicMapCellHistory_.trackAll(geographicMapCellPositionBasicArrayList)
        End Sub
    

        Public Overloads Overrides Sub onMovement(ByVal trackingEvent_ As TrackingEvent)
        Try
            Dim layerInterface_ As AdvancedRTSGameLayer = CType(trackingEvent_.getLayerInterface(), AdvancedRTSGameLayer)
            If Not JR.same(layerInterface_.getGroupInterface()(0), Me.getGroupInterface()(0)) Then
                Me.getUnitWaypointBehavior().getPossibleTargetList().add(layerInterface_)
                layerInterface_.onMovementFound(Me.getTrackingEvent())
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
    

        Public Overloads Overrides Sub onMovementFound(ByVal trackingEvent_ As TrackingEvent)
        Dim layerInterface_ As AdvancedRTSGameLayer = CType(trackingEvent_.getLayerInterface(), AdvancedRTSGameLayer)
        If Not JR.same(layerInterface_.getGroupInterface()(0), Me.getGroupInterface()(0)) Then
            Me.getUnitWaypointBehavior().getPossibleTargetList().add(layerInterface_)
        End If
        End Sub
    

        Public Overridable Overloads Sub initRangeHack()
        Dim basicWeaponPart_ As BasicWeaponPart = CType(Me.getPartInterfaceArray()(0), BasicWeaponPart)
        Dim weaponProperties_ As WeaponProperties = basicWeaponPart_.getWeaponProperties()
        Me.f_weaponRange = weaponProperties_.getRange()
        Me.f_initRangeAnimation = AdjustedCircleAnimation.createW(Me.f_weaponRange, Me.f_weaponRange, Me.getWidth(), Me.f_basicColorFactory.f_GREEN)
        Dim sensorRange As Integer = Me.f_weaponRange * UnitLayer.f_SENSOR_RANGE_MULTIPLIER
        Me.f_initSensorRangeAnimation = AdjustedCircleAnimation.createW(sensorRange, sensorRange, Me.getWidth(), Me.f_basicColorFactory.f_RED)
        Me.getUnitWaypointBehavior().initRange(Me.f_weaponRange)
        Me.f_fireTimeHelper.f_delay = (CInt(weaponProperties_.getReloadTime()))
        End Sub
    

        Public Overloads Overrides Sub processBuiltTick(ByVal allBinaryLayerManager_ As AllBinaryLayerManager)
        If Not (Me.getHealthInterface().isAlive()) Then
            If Me.isReadyForExplosion() Then
                Dim currentFrame As Integer = Me.f_destroyAnimationInterface.getFrame()
                Dim size As Integer = Me.f_destroyAnimationInterface.getSize() - 1
                If currentFrame = size Then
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
                Me.setReadyForExplosion(True)
            End If
        Else
            MyBase.processBuiltTick(allBinaryLayerManager_)
        End If
        Me.f_captionAnimationHelper.tick()
        Me.getUnitWaypointBehavior().processTick(allBinaryLayerManager_)
        End Sub
    

        Public Overloads Overrides Sub teleportTo(ByVal geographicMapCellPosition_ As GeographicMapCellPosition)
        Dim point As GPoint = geographicMapCellPosition_.getMidPoint()
        Me.setPosition(point.getX() - Me.getHalfWidth(), point.getY() - Me.getHalfHeight(), Me.f_z)
        End Sub
    

        Public Overloads Overrides Function getCurrentGeographicMapCellPosition() As GeographicMapCellPosition
        Dim geographicMapCompositeInterface_ As GeographicMapCompositeInterface = CType(Me.f_allBinaryGameLayerManagerP, GeographicMapCompositeInterface)
        Dim geographicMapInterface_ As BasicGeographicMap = geographicMapCompositeInterface_.getGeographicMapInterface()(0)
        Dim geographicMapCellPosition_ As GeographicMapCellPosition = geographicMapInterface_.getCellPositionAtXY(Me.f_x + Me.getHalfWidth(), Me.f_y + Me.getHalfHeight())
        Dim raceTrackGeographicMap_ As RaceTrackGeographicMap = CType(geographicMapInterface_, RaceTrackGeographicMap)
        If Not (raceTrackGeographicMap_.isValid(geographicMapCellPosition_)) Then
            Throw JR.toThrow(New JException("Position is not really on the map: " & JR.str(geographicMapCellPosition_)))
        End If
        Return geographicMapCellPosition_
        End Function
    

        Public Overloads Overrides Sub fire(ByVal layerManager_ As AllBinaryLayerManager, ByVal gameKeyEvent_ As GameKeyEvent)
        If Me.f_fireTimeHelper.isTimeTNT() Then
            Me.fireAll(layerManager_)
        Else
            Me.reload()
        End If
        End Sub
    

        Public Overloads Overrides Sub left()
        Me.f_initResourceAnimation.previousRotation()
        Me.f_decalAnimation.previousRotation()
        Me.f_rotationAnimationInterfaceP.previousRotation()
        End Sub
    

        Public Overloads Overrides Sub right()
        Me.f_initResourceAnimation.nextRotation()
        Me.f_decalAnimation.nextRotation()
        Me.f_rotationAnimationInterfaceP.nextRotation()
        End Sub
    

        Public Overloads Overrides Sub down()
        Dim velocityProperties_ As VelocityProperties = Me.getVehicleProperties().getVelocityProperties()
        If Not (velocityProperties_.isOverXYMaxForwardVelocity()) Then
            Me.accelerate(Me.f_decelerationBasicDecimal)
        End If
        End Sub
    

        Public Overloads Overrides Sub up()
        Dim velocityProperties_ As VelocityProperties = Me.getVehicleProperties().getVelocityProperties()
        If Not (velocityProperties_.isOverXYMaxForwardVelocity()) Then
            Me.accelerate(Me.f_accelerationBasicDecimal)
        End If
        End Sub
    

        Public Overloads Overrides Sub initInputProcessors()
        Me.f_inputProcessorArray(Canvas.f_RIGHT) = New SpecialRightGameInputProcessor(Me)
        Me.f_inputProcessorArray(Canvas.f_LEFT) = New SpecialLeftGameInputProcessor(Me)
        Me.f_inputProcessorArray(Canvas.f_KEY_NUM0) = New SpecialFireGameInputProcessor(Me)
        Me.f_inputProcessorArray(Canvas.f_KEY_POUND) = Me.f_inputProcessorArray(Canvas.f_KEY_NUM0)
        Me.f_inputProcessorArray(Canvas.f_DOWN) = New SpecialDownGameInputProcessor(Me)
        Me.f_inputProcessorArray(Canvas.f_UP) = New SpecialUpGameInputProcessor(Me)
        MyBase.initInputProcessors()
        End Sub
    

        Public Overloads Overrides Sub processInput(ByVal layerManager_ As AllBinaryLayerManager)
        Dim list As BasicArrayList = Me.getGameKeyEventList()
        Dim size As Integer = list.size()
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Dim anyType As Object = list.[get](index)
            Dim key As Integer = GameKeyEventUtil.getKey(anyType)
            Me.f_inputProcessorArray(key).processEvent(layerManager_, GameKeyEvent.f_NONE)
        jcontinue4:
            index += 1
        Loop
        End If
        jbreak4:
        list.clear()
        Me.groundFriction()
        Me.move()
        End Sub
    

        Public Overridable Overloads Sub accelerate(ByVal accelerate_ As BasicDecimal)
        Me.getVehicleProperties().getVelocityProperties().addVelocityi(accelerate_.getUnscaled(), CInt(Me.f_rotationAnimationInterfaceP.getAngleInfoP().getAngle()), 90)
        End Sub
    

        Public Overridable Overloads Sub fireAll(ByVal layerManager_ As AllBinaryLayerManager)
        Dim angleInfo_ As AngleInfo = Me.f_rotationAnimationInterfaceP.getAngleInfoP()
        Dim angle_ As Integer = CInt((CInt(angleInfo_.getAngle()) + Me.f_slightAngle))
        Me.f_hashtable.put(SmallIntegerSingletonFactory.getInstance().getAt(1), SmallIntegerSingletonFactory.getInstance().getAt(CInt(AngleFactory.getInstance().getAt(angle_).getValue())))
        Dim salvoInterface_ As SalvoInterface = CType(Me.getPartInterfaceArray()(0), SalvoInterface)
        salvoInterface_.process(layerManager_, CShort(angle_), CShort(90))
        End Sub
    

        Public Overloads Overrides Sub downgrade()
        If Me.getLevel() > 1 Then
            MyBase.downgrade()
        End If
        End Sub
    

        Public Overloads Overrides Sub upgrade()
        MyBase.upgrade()
        Me.initRangeHack()
        End Sub
    

        Public Overridable Overloads Sub groundFriction()
        Dim vehicleFrictionProperties_ As VehicleFrictionProperties = Me.getVehicleProperties().getVehicleFrictionProperties()
        Me.getVehicleProperties().getVehicleFrictionProperties().friction(Me.getVehicleProperties().getVelocityProperties(), vehicleFrictionProperties_.getTireFrictionNominator())
        End Sub
    

        Public Overloads Overrides Sub trackTo(ByVal reason As String)
        Dim waypointBehaviorBase_ As WaypointBehaviorBase = CType(Me.f_waypointBehaviorBase, WaypointBehaviorBase)
        Dim nextUnvisitedPathGeographicMapCellPosition As GeographicMapCellPosition = waypointBehaviorBase_.getNextUnvisitedPathGeographicMapCellPosition()
        Dim point As GPoint = nextUnvisitedPathGeographicMapCellPosition.getMidPoint()
        Dim dx As Integer = (Me.getXP() + Me.getHalfWidth()) - point.getX()
        Dim dy As Integer = (Me.getYP() + Me.getHalfHeight()) - point.getY()
        Me.f_rtsLogHelper.trackTo(Me, nextUnvisitedPathGeographicMapCellPosition, dx, dy, reason)
        Me.trackToDXY(dx, dy)
        End Sub
    

        Public Overloads Overrides Sub trackToDXY(ByVal dx As Integer, ByVal dy As Integer)
        Dim angleOfTarget As Integer = 0
        Me.trackToDXYTargetAngle(dx, dy, angleOfTarget)
        End Sub
    

        Public Overloads Function turnTo(ByVal dx As Integer, ByVal dy As Integer, ByVal targetAngle As Integer) As Boolean
        Dim waypointBehaviorBase_ As WaypointBehaviorBase = CType(Me.f_waypointBehaviorBase, WaypointBehaviorBase)
        Dim nextUnvisitedPathGeographicMapCellPosition As GeographicMapCellPosition = waypointBehaviorBase_.getNextUnvisitedPathGeographicMapCellPosition()
        Dim evading As Boolean = False
        If JR.same(Me.getUnitWaypointBehavior().getSensorAction(), SensorActionFactory.getInstance().f_EVADE) Then
            Me.f_rtsLogHelper.evade(Me)
            evading = True
            targetAngle = targetAngle + 180
        End If
        Dim angleInfo_ As AngleInfo = Me.f_rotationAnimationInterfaceP.getAngleInfoP()
        Dim angle_ As Integer = FrameUtil.getInstance().adjustAngleToFrameAngle(CInt(angleInfo_.getAngle()) - 270)
        Me.f_rtsLogHelper.turnTo(Me, dx, dy, angleInfo_, angle_, Me.f_movementAngle, evading, targetAngle)
        Dim gameKeyEventFactory_ As GameKeyEventFactory = GameKeyEventFactory.getInstance()
        If (dx = 0) AndAlso (dy = 0) Then
            Me.f_rtsLogHelper.doneMoving(Me)
            Return True
        ElseIf (CInt(Me.f_movementAngle.getValue())) = angle_ Then
            If (dx > 0) AndAlso (JR.same(Me.f_movementAngle, Me.f_angleFactory.f_LEFT)) Then
                Me.f_rtsLogHelper.movingLeft(Me)
                Return False
            End If
            If (dx < 0) AndAlso (JR.same(Me.f_movementAngle, Me.f_angleFactory.f_RIGHT)) Then
                Me.f_rtsLogHelper.movingRight(Me)
                Return False
            End If
            If (dy > 0) AndAlso (JR.same(Me.f_movementAngle, Me.f_angleFactory.f_UP)) Then
                Me.f_rtsLogHelper.movingUp(Me)
                Return False
            End If
            If (dy < 0) AndAlso (JR.same(Me.f_movementAngle, Me.f_angleFactory.f_DOWN)) Then
                Me.f_rtsLogHelper.movingDown(Me)
                Return False
            End If
            Me.f_rtsLogHelper.currentMoveEnded(Me)
            If (JR.same(Me.f_movementAngle, Me.f_angleFactory.f_LEFT)) OrElse (JR.same(Me.f_movementAngle, Me.f_angleFactory.f_RIGHT)) Then
                Me.handleDeltalY(dx, dy)
            ElseIf (JR.same(Me.f_movementAngle, Me.f_angleFactory.f_UP)) OrElse (JR.same(Me.f_movementAngle, Me.f_angleFactory.f_DOWN)) Then
                Me.handleDeltalX(dx, dy)
            End If
            Return True
        Else
            If Not JR.same(nextUnvisitedPathGeographicMapCellPosition, SimpleGeographicMapCellPositionFactory.f_NULL_GEOGRAPHIC_MAP_CELL_POSITION) Then
                If Not JR.same(Me.f_steeringInsideGeographicMapCellPosition, nextUnvisitedPathGeographicMapCellPosition) Then
                    If (JMath.abs(dx) > JMath.abs(dy)) AndAlso (dy <> 0) Then
                        Me.handleDeltalY(dx, dy)
                    ElseIf dx <> 0 Then
                        Me.handleDeltalX(dx, dy)
                    Else
                        Me.handleDeltalY(dx, dy)
                    End If
                End If
                Dim deltaAngle2 As Integer = Me.f_movementAngle.getValue() - angle_
                If deltaAngle2 > 0 Then
                    Me.f_rtsLogHelper.rotateRight(Me)
                    Me.getGameKeyEventList().add(gameKeyEventFactory_.getInstanceForKey(Me, Canvas.f_RIGHT))
                Else
                    Me.f_rtsLogHelper.rotateLeft(Me)
                    Me.getGameKeyEventList().add(gameKeyEventFactory_.getInstanceForKey(Me, Canvas.f_LEFT))
                End If
                Return True
            Else
                Me.f_rtsLogHelper.noRotation(Me)
            End If
            Return False
        End If
        End Function
    

        Public Overloads Sub handleDeltalX(ByVal dx As Integer, ByVal dy As Integer)
        Dim waypointBehaviorBase_ As WaypointBehaviorBase = CType(Me.f_waypointBehaviorBase, WaypointBehaviorBase)
        Dim nextUnvisitedPathGeographicMapCellPosition As GeographicMapCellPosition = waypointBehaviorBase_.getNextUnvisitedPathGeographicMapCellPosition()
        If dx > 0 Then
            Me.f_movementAngle = Me.f_angleFactory.f_LEFT
            Me.f_steeringInsideGeographicMapCellPosition = nextUnvisitedPathGeographicMapCellPosition
        Else
            Me.f_movementAngle = Me.f_angleFactory.f_RIGHT
            Me.f_steeringInsideGeographicMapCellPosition = nextUnvisitedPathGeographicMapCellPosition
        End If
        Me.f_rtsLogHelper.handle(Me, Me.f_movementAngle)
        End Sub
    

        Public Overloads Sub handleDeltalY(ByVal dx As Integer, ByVal dy As Integer)
        Dim waypointBehaviorBase_ As WaypointBehaviorBase = CType(Me.f_waypointBehaviorBase, WaypointBehaviorBase)
        Dim nextUnvisitedPathGeographicMapCellPosition As GeographicMapCellPosition = waypointBehaviorBase_.getNextUnvisitedPathGeographicMapCellPosition()
        If dy > 0 Then
            Me.f_movementAngle = Me.f_angleFactory.f_UP
            Me.f_steeringInsideGeographicMapCellPosition = nextUnvisitedPathGeographicMapCellPosition
        Else
            Me.f_movementAngle = Me.f_angleFactory.f_DOWN
            Me.f_steeringInsideGeographicMapCellPosition = nextUnvisitedPathGeographicMapCellPosition
        End If
        Me.f_rtsLogHelper.handle(Me, Me.f_movementAngle)
        End Sub
    

        Public Overloads Sub trackToDXYTargetAngle(ByVal dx As Integer, ByVal dy As Integer, ByVal targetAngle As Integer)
        Dim list As BasicArrayList = Me.getUnitWaypointBehavior().getSteeringVisitorList()
        If list.size() > 0 Then
            If True Then
            Dim index As Integer = list.size() - 1
            Do While index >= 0
                Dim steeringVisitor_ As SteeringVisitor = CType(list.[get](index), SteeringVisitor)
                Dim anyType As Object = steeringVisitor_.visit(Me)
                If anyType Is Nothing Then
                    list.removeAt(index)
                End If
            jcontinue5:
                index -= 1
            Loop
            End If
            jbreak5:
            Me.fireOrMove()
        ElseIf Not (Me.turnTo(dx, dy, targetAngle)) Then
            Me.fireOrMove()
        End If
        End Sub
    

        Public Overridable Overloads Sub fireOrMove()
        Dim gameKeyEventFactory_ As GameKeyEventFactory = GameKeyEventFactory.getInstance()
        If Me.getUnitWaypointBehavior().needToMove() Then
            Me.f_rtsLayer2LogHelper.steeringUp(Me)
            If Me.f_showMoreCaptionStates AndAlso (Not (Me.f_captionAnimationHelper.isShowing())) Then
                Me.f_captionAnimationHelper.update(UnitLayer.f_MOVE, Me.f_basicColorFactory.f_GREEN)
            End If
            Me.getGameKeyEventList().add(gameKeyEventFactory_.getInstanceForKey(Me, Canvas.f_UP))
        Else
            Me.f_captionAnimationHelper.update(CommonPhoneStrings.getInstance().f_FIRE, Me.f_basicColorFactory.f_RED)
            Me.f_rtsLayer2LogHelper.steeringFireOrStop(Me)
            Me.allStop()
            Me.getGameKeyEventList().add(gameKeyEventFactory_.getInstanceForKey(Me, Canvas.f_KEY_NUM0))
            TrackingEventHandler.getInstance().fireEvent(Me.getTrackingEvent())
        End If
        End Sub
    

        Public Overloads Overrides Sub move()
        Try
            Dim velocityProperties_ As VelocityProperties = Me.getVehicleProperties().getVelocityProperties()
            Dim velocityXScaled As Long = CLng(velocityProperties_.getVelocityXBasicDecimalP().getScaled())
            Dim velocityYScaled As Long = CLng(velocityProperties_.getVelocityYBasicDecimalP().getScaled())
            Me.getUnitWaypointBehavior().move()
            If (velocityXScaled <> 0L) OrElse (velocityYScaled <> 0L) Then
                Me.getUnitWaypointBehavior().setMoving(True)
                Dim geographicMapCompositeInterface_ As GeographicMapCompositeInterface = CType(Me.f_allBinaryGameLayerManagerP, GeographicMapCompositeInterface)
                Dim geographicMapInterface_ As BasicGeographicMap = geographicMapCompositeInterface_.getGeographicMapInterface()(0)
                Me.f_layerPartialCellPositionsUtil.getAllDXY(geographicMapInterface_, Me, CInt(velocityXScaled), CInt(velocityYScaled), UnitLayer.getPartialpositionlist())
                Dim cellPosition_ As GeographicMapCellPosition = CType(DropCellPositionHistory.getInstance().getCellPositionWithDrop(UnitLayer.getPartialpositionlist()), GeographicMapCellPosition)
                If JR.same(cellPosition_, Me.f_cellPositionFactory.f_NONE) Then
                    Dim tiledLayer As AllBinaryTiledLayer = geographicMapInterface_.getAllBinaryTiledLayer()
                    Dim tiledLayerUtil_ As TiledLayerUtil = TiledLayerUtil.getInstance()
                    Dim x As Integer = Me.f_x + (CInt(velocityXScaled))
                    Dim y As Integer = Me.f_y + (CInt(velocityYScaled))
                    x = tiledLayerUtil_.keepOnMapX(tiledLayer, x, Me.getWidth())
                    y = tiledLayerUtil_.keepOnMapY(tiledLayer, y, Me.getHeight())
                    Me.setPosition(x, y, Me.f_z)
                Else
                    Dim allbinaryLayer_ As AllBinaryLayer = DropCellPositionHistory.getInstance().getLayerInterface(cellPosition_)
                    Me.getUnitWaypointBehavior().setMovingFromStopped(False)
                    Me.getUnitWaypointBehavior().addBuildingChase(allbinaryLayer_, cellPosition_)
                End If
            End If
            If Me.getUnitWaypointBehavior().isMoving() Then
                TrackingEventHandler.getInstance().fireEvent(Me.getTrackingEvent())
            Else
                Me.getUnitWaypointBehavior().setMovingFromStopped(False)
            End If
            If Me.getUnitWaypointBehavior().isMovingFromStopped() AndAlso Me.isVisible() Then
                SecondaryPlayerQueueFactory.getInstance().add(Me.f_moveSoundInterface)
            End If
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "move", e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overloads Overrides Sub allStop()
        Dim velocityProperties_ As VelocityProperties = Me.getVehicleProperties().getVelocityProperties()
        velocityProperties_.getVelocityXBasicDecimalP().setint(0)
        velocityProperties_.getVelocityYBasicDecimalP().setint(0)
        End Sub
    

        Public Overloads Overrides Sub paint(ByVal graphics_ As Graphics)
        If Me.isVisible() Then
            MyBase.paint(graphics_)
            Dim viewPosition As ViewPositionBase = Me.getViewPosition()
            Dim viewX As Integer = viewPosition.getX()
            Dim viewY As Integer = viewPosition.getY()
            Me.f_decalAnimation.paintXY(graphics_, viewX, viewY)
            Me.f_rangeAnimation.paintXY(graphics_, viewX, viewY)
            Me.f_sensorRangeAnimation.paintXY(graphics_, viewX, viewY)
            Me.f_damageFloatersPaintableInterface.paint(graphics_)
            Me.f_healthBar.paint(graphics_)
            Me.f_captionAnimationHelper.paintXY(graphics_, viewX, viewY)
            Me.f_pathAnimation.paintXY(graphics_, viewX, viewY)
            Me.f_resourceAnimation.paintXY(graphics_, viewX, viewY)
        End If
        End Sub
    

        Public Overridable Overloads Sub onBuildingEvent(ByVal [event] As RTSLayerEvent)
        Dim buildingLayer_ As BuildingLayer = CType([event].getRtsLayer(), BuildingLayer)
        Me.getUnitWaypointBehavior().moveAwayFromBuilding(buildingLayer_)
        End Sub
    

        Public Overridable Overloads Function getVehicleProperties() As VehicleProperties
        Return Me.f_vehicleProperties
        End Function
    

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
    

        Public Overloads Overrides Sub setDestroyed(ByVal destroyed As Boolean)
        Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, "setDestroyed")
        MyBase.setDestroyed(destroyed)
        If Me.isDestroyed() Then
            WaypointEventHandlerFactory.getInstance(Me.getGroupInterface()(0)).removeListener(Me.getUnitWaypointBehavior())
            TrackingEventHandler.getInstance().removeListener(Me)
            BuildingEventHandler.getInstance().removeListener(Me)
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
    

        Public Overridable Overloads Function getLoad() As Integer
        Return Me.f_resourceLoad
        End Function
    

        Public Overridable Overloads Sub clearResourceAnimation()
        Me.f_resourceAnimation = CType(NullIndexedAnimationFactory.getFactoryInstance().getInstance(0), IndexedAnimation)
        End Sub
    

        Public Overloads Overrides Sub setLoad(ByVal resource As Integer)
        If resource > 0 Then
            Me.f_resourceAnimation = Me.f_initResourceAnimation
        Else
            Me.clearResourceAnimation()
        End If
        Me.f_resourceLoad = resource
        End Sub
    

        Public Overridable Overloads Sub addLoad(ByVal resource As Integer)
        Me.f_resourceLoad = Me.f_resourceLoad + resource
        End Sub
    

        Public Overloads Overrides Sub handleCost(ByVal ownerLayer As PathFindingLayerInterface)
        If Me.getLoad() > 0 Then
            Me.f_CAPITAL_EVENT.setValue(Me.getLoad())
            CapitalEventHandlerFactory.getInstance(ownerLayer.getGroupInterface()(0)).fireEvent(Me.f_CAPITAL_EVENT)
            Me.setLoad(0)
        End If
        End Sub
    

        Public Overloads Overrides Function createHudPaintable() As SelectionHudPaintable
        Dim rtsLayerHudPaintable_ As RTSLayerHudPaintable = RTSLayerHudPaintable.getInstance()
        rtsLayerHudPaintable_.setBasicColorP(Me.f_allBinaryGameLayerManagerP.getForegroundBasicColor())
        rtsLayerHudPaintable_.setRtsLayer(Me)
        Return rtsLayerHudPaintable_
        End Function
    

        Public Overloads Overrides Function getHudPaintable() As SelectionHudPaintable
        Dim rtsLayerHudPaintable_ As RTSLayerHudPaintable = RTSLayerHudPaintable.getInstance()
        Return rtsLayerHudPaintable_
        End Function
    

        Public Overloads Overrides Function [getType]() As Integer
        Return 1
        End Function
    

        Public Shared Overloads Function getStaticType() As Integer
        Return 1
        End Function
    

        Public Overridable Overloads Function getUnitWaypointBehavior() As UnitWaypointBehavior
        Return CType(Me.getWaypointBehavior(), UnitWaypointBehavior)
        End Function
    

        Public Overloads Overrides Function getTrackingEvent() As TrackingEvent
        Return Me.f_trackingEvent
        End Function
    

        Public Overloads Overrides Function getCaptionAnimationHelper() As CaptionAnimationHelperBase
        Return Me.f_captionAnimationHelper
        End Function
    

        Public Overloads Overrides Function isSelfUpgradeable() As Boolean
        Return False
        End Function
    

        Public Overridable Overloads Function getMaxResourceLoad() As Short
        Return Me.f_maxResourceLoad
        End Function
    

        Public Shared Overloads Function getPartialpositionlist() As BasicArrayList
        Return UnitLayer.f_partialPositionList
        End Function

        Private Sub jimpl_BuildingEventListenerInterface_onBuildingEvent_1(ByVal jp0 As RTSLayerEvent) Implements BuildingEventListenerInterface.onBuildingEvent
            Me.onBuildingEvent(jp0)
        End Sub

        Private Sub jimpl_TrackingEventListenerInterface_onMovement_1(ByVal jp0 As TrackingEvent) Implements TrackingEventListenerInterface.onMovement
            Me.onMovement(jp0)
        End Sub

        Private Sub jimpl_EventListenerInterface_onEvent_1(ByVal jp0 As AllBinaryEventObject) Implements EventListenerInterface.onEvent
            Me.onEvent(jp0)
        End Sub
    End Class

End Namespace

