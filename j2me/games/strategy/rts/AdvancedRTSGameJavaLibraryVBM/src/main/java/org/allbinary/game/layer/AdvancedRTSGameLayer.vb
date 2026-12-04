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

    Public Class AdvancedRTSGameLayer
        Inherits RTSLayer
        Implements DestroyedEventListenerInterface
        Public f_shakeListener As ShakeAnimationListener
        Public f_vibration As AllBinaryVibrationME
        Public f_duration As Integer
        Public f_parentLayer As PathFindingLayerInterface
        Public f_waypointBehaviorBase As TickableInterface

        Private Sub jfields_AdvancedRTSGameLayer()
            Me.f_parentLayer = NullPathFindingLayer.f_NULL_PATH_FINDING_LAYER
            Me.f_waypointBehaviorBase = NullTickable.getInstance()
        End Sub
    

        Public Shared Overloads Function createSimulated() As AdvancedRTSGameLayer
        Dim nullAnimationInterfaceFactoryInterface As AnimationInterfaceFactoryInterface = NullAnimationFactory.getFactoryInstance()
        Dim nullIndexedAnimationInterfaceFactoryInterface As AnimationInterfaceFactoryInterface = NullIndexedAnimationFactory.getFactoryInstance()
        Return New AdvancedRTSGameLayer(RemoteInfo.f_REMOTE_INFO, NullPathFindingLayer.f_NULL_PATH_FINDING_LAYER, AdvancedRTSProperties.createPropertiesSimulated(), GroupFactory.getInstance().f_NULL_GROUP_ARRAY, StringUtil.getInstance().f_EMPTY_STRING, StringUtil.getInstance().f_EMPTY_STRING, Health.f_NULL_HEALTH, NullRTSFormInputFactory.getInstance(), nullAnimationInterfaceFactoryInterface, nullIndexedAnimationInterfaceFactoryInterface, nullAnimationInterfaceFactoryInterface, nullAnimationInterfaceFactoryInterface, nullIndexedAnimationInterfaceFactoryInterface, NullIndexedAnimationFactory.getFactoryInstance(), RectangleFactory.f_SINGLETON, 0, 0, New TileLayerPositionIntoViewPosition())
        End Function
    

        Public Sub New(ByVal remoteInfo_ As RemoteInfo, ByVal parentLayer As PathFindingLayerInterface, ByVal advancedRTSProperties_ As AdvancedRTSProperties, ByVal groupInterface_ As Group(), ByVal rootName As String, ByVal name As String, ByVal healthInterface_ As Health, ByVal rtsFormInput_ As RTSFormInput, ByVal animationInterfaceFactoryInterface_ As AnimationInterfaceFactoryInterface, ByVal emptyAnimationInterfaceFactoryInterface As AnimationInterfaceFactoryInterface, ByVal baseAnimationInterfaceFactoryInterface As AnimationInterfaceFactoryInterface, ByVal buildAnimationInterfaceFactoryInterface As AnimationInterfaceFactoryInterface, ByVal verticleBuildAnimationInterfaceFactoryInterface As AnimationInterfaceFactoryInterface, ByVal proceduralAnimationInterfaceFactoryInterface_ As ProceduralAnimationInterfaceFactoryInterface, ByVal rectangle_ As Rectangle, ByVal x As Integer, ByVal y As Integer, ByVal viewPosition_ As ViewPositionBase)
            MyBase.New(remoteInfo_, groupInterface_, rootName, name, healthInterface_, rtsFormInput_, animationInterfaceFactoryInterface_, emptyAnimationInterfaceFactoryInterface, baseAnimationInterfaceFactoryInterface, buildAnimationInterfaceFactoryInterface, verticleBuildAnimationInterfaceFactoryInterface, proceduralAnimationInterfaceFactoryInterface_, rectangle_, x, y, viewPosition_)
            Me.jfields_AdvancedRTSGameLayer()
        
        Me.setVisible(False)
        Me.setWaypointBehavior(New WaypointBehaviorBase())
        Me.f_shakeListener = advancedRTSProperties_.f_shakeListener
        Me.f_vibration = advancedRTSProperties_.f_vibration
        Me.f_duration = advancedRTSProperties_.f_duration
        Me.setParentLayer(parentLayer)
        End Sub
    

        Public Overloads Overrides Sub updateWaypointBehavior(ByVal geographicMapInterface_ As BasicGeographicMap)
        MyBase.updateWaypointBehavior(geographicMapInterface_)
        Me.getWaypointBehavior().getWaypoint().setAllBinaryGameLayerManager(Me.f_allBinaryGameLayerManagerP)
        End Sub
    

        Public Overridable Overloads Sub initVisibility(ByVal rtsPlayerLayerInterface_ As RTSPlayerLayerInterface)
        Dim advancedRTSPlayerLayerInterface_ As AdvancedRTSPlayerLayerInterface = CType(rtsPlayerLayerInterface_, AdvancedRTSPlayerLayerInterface)
        If advancedRTSPlayerLayerInterface_.isLocalPlayer() OrElse (JR.same(advancedRTSPlayerLayerInterface_.getGameType(), GameTypeFactory.getInstance().f_BOT)) Then
            Me.setVisible(True)
        Else
            Me.setVisible(False)
        End If
        End Sub
    

        Public Overloads Overrides Sub construct(ByVal rtsPlayerLayerInterface_ As RTSPlayerLayerInterface)
        MyBase.construct(rtsPlayerLayerInterface_)
        Me.initVisibility(rtsPlayerLayerInterface_)
        BuildingEventHandler.getInstance().addListenerInterface(Me.getWaypointBehavior().getWaypoint())
        End Sub
    

        Public Overloads Overrides Sub setDestroyed(ByVal destroyed As Boolean)
        MyBase.setDestroyed(destroyed)
        If Me.isDestroyed() Then
            BuildingEventHandler.getInstance().removeListener(Me.getWaypointBehavior().getWaypoint())
            BuildingEventHandler.getInstance().removeListener(Me)
            DestroyedEventHandler.getInstance().addListener(Me)
            RTSLayerUtil.getInstance().destroyAndClear(Me.getWaypointBehavior().getOwnedWaypointList())
        End If
        End Sub
    

        Public Overloads Overrides Function getParentLayer() As PathFindingLayerInterface
        Return Me.f_parentLayer
        End Function
    

        Public Overridable Overloads Sub setParentLayer(ByVal parentLayer As PathFindingLayerInterface)
        Me.f_parentLayer = parentLayer
        End Sub
    

        Public Overloads Overrides Function getWaypointBehavior() As WaypointBehaviorBase
        Return CType(Me.f_waypointBehaviorBase, WaypointBehaviorBase)
        End Function
    

        Public Overridable Overloads Sub setWaypointBehavior(ByVal unitWaypointHelper As WaypointBehaviorBase)
        Me.f_waypointBehaviorBase = unitWaypointHelper
        End Sub
    

        Public Overloads Overrides Function getWaypointLogHelper() As WaypointLogHelper
        Return Me.f_waypointLogHelperP
        End Function
    

        Public Overloads Overrides Function getWaypoint2LogHelper() As Waypoint2LogHelper
        Return Me.f_waypoint2LogHelperP
        End Function
    

        Public Overloads Overrides Function getWaypointRunnableLogHelper() As WaypointRunnableLogHelper
        Return Me.f_waypointRunnableLogHelperP
        End Function
    

        Public Overloads Overrides Function shouldAddWaypointFromBuilding() As Boolean
        If Not JR.same(Me.f_parentLayer, NullPathFindingLayer.f_NULL_PATH_FINDING_LAYER) Then
            Dim parentAdvancedRTSGameLayer As AdvancedRTSGameLayer = CType(Me.f_parentLayer, AdvancedRTSGameLayer)
            If parentAdvancedRTSGameLayer.[getType]() <> 1 Then
                Return True
            End If
        End If
        Return False
        End Function
    

        Public Overloads Overrides Function isWaypointListEmptyOrOnlyTargets() As Boolean
        If Me.[getType]() <> 1 Then
            Return True
        End If
        Return False
        End Function
    

        Public Overloads Overrides Function buildingChase(ByVal allbinaryLayer_ As AllBinaryLayer, ByVal cellPosition_ As GeographicMapCellPosition) As Boolean
        Dim geographicMapCellPosition_ As GeographicMapCellPosition = Me.getCurrentGeographicMapCellPosition()
        Dim buildingDirection As Direction = GeographicMapDirectionUtil.getInstance().getDirectionFromCellPositionToAdjacentCellPosition(geographicMapCellPosition_, cellPosition_)
        Dim angleInfo_ As AngleInfo = Me.getRotationAnimationInterface().getAngleInfoP()
        Dim angle As Integer = FrameUtil.getInstance().adjustAngleToFrameAngle(CInt(angleInfo_.getAngle()) + 90)
        Dim gameKeyEventFactory_ As GameKeyEventFactory = GameKeyEventFactory.getInstance()
        If JR.same(buildingDirection, DirectionFactory.getInstance().f_UP) Then
            Me.f_rtsLayer2LogHelper.buildingAbove(Me)
            If (angle > 180) AndAlso (angle < 360) Then
                Me.f_rtsLayer2LogHelper.buildingChaseLeft(Me, angle)
                Me.getGameKeyEventList().add(gameKeyEventFactory_.getInstanceForKey(Me, Canvas.f_LEFT))
                If angle <= 190 Then
                    Return True
                End If
            Else
                Me.f_rtsLayer2LogHelper.buildingChaseRight(Me, angle)
                Me.getGameKeyEventList().add(gameKeyEventFactory_.getInstanceForKey(Me, Canvas.f_RIGHT))
                If angle >= 170 Then
                    Return True
                End If
            End If
        ElseIf JR.same(buildingDirection, DirectionFactory.getInstance().f_DOWN) Then
            Me.f_rtsLayer2LogHelper.buildingDown(Me)
            If (angle > 180) AndAlso (angle < 360) Then
                Me.f_rtsLayer2LogHelper.buildingChaseLeft(Me, angle)
                Me.getGameKeyEventList().add(gameKeyEventFactory_.getInstanceForKey(Me, Canvas.f_RIGHT))
                If angle > 315 Then
                    Return True
                End If
            Else
                Me.f_rtsLayer2LogHelper.buildingChaseRight(Me, angle)
                Me.getGameKeyEventList().add(gameKeyEventFactory_.getInstanceForKey(Me, Canvas.f_LEFT))
                If angle < 45 Then
                    Return True
                End If
            End If
        ElseIf JR.same(buildingDirection, DirectionFactory.getInstance().f_LEFT) Then
            Me.f_rtsLayer2LogHelper.buildingLeft()
            If (angle > 90) AndAlso (angle < 270) Then
                Me.f_rtsLayer2LogHelper.buildingChaseDown(Me, angle)
                Me.getGameKeyEventList().add(gameKeyEventFactory_.getInstanceForKey(Me, Canvas.f_LEFT))
                If angle < 135 Then
                    Return True
                End If
            Else
                Me.f_rtsLayer2LogHelper.buildingChaseUp(Me, angle)
                Me.getGameKeyEventList().add(gameKeyEventFactory_.getInstanceForKey(Me, Canvas.f_RIGHT))
                If angle > 45 Then
                    Return True
                End If
            End If
        ElseIf JR.same(buildingDirection, DirectionFactory.getInstance().f_RIGHT) Then
            Me.f_rtsLayer2LogHelper.buildingRight()
            If (angle > 90) AndAlso (angle < 270) Then
                Me.f_rtsLayer2LogHelper.buildingChaseDown(Me, angle)
                Me.getGameKeyEventList().add(gameKeyEventFactory_.getInstanceForKey(Me, Canvas.f_RIGHT))
                If angle > 225 Then
                    Return True
                End If
            Else
                Me.f_rtsLayer2LogHelper.buildingChaseUp(Me, angle)
                Me.getGameKeyEventList().add(gameKeyEventFactory_.getInstanceForKey(Me, Canvas.f_LEFT))
                If (angle < 315) AndAlso (angle > 180) Then
                    Return True
                End If
            End If
        Else
            Return True
        End If
        Return False
        End Function
    

        Public Overloads Overrides Function getSurroundingGeographicMapCellPositionList() As BasicArrayList
        Dim geographicMapCompositeInterface_ As GeographicMapCompositeInterface = CType(Me.f_allBinaryGameLayerManagerP, GeographicMapCompositeInterface)
        Dim geographicMapInterface_ As BasicGeographicMap = geographicMapCompositeInterface_.getGeographicMapInterface()(0)
        Me.f_geographicMapCellPositionAreaBase.update(geographicMapInterface_)
        Return Me.f_geographicMapCellPositionAreaBase.getSurroundingGeographicMapCellPositionList()
        End Function
    

        Public Overloads Overrides Sub setSelected(ByVal selected As Boolean)
        MyBase.setSelected(selected)
        If Me.f_debug Then
            If selected Then
                Me.f_waypointLogHelperP = WaypointSelectedLogHelper.getInstance()
                Me.f_waypoint2LogHelperP = Waypoint2SelectedLogHelper.getInstance()
                Me.f_waypointRunnableLogHelperP = WaypointRunnableSelectedLogHelper.getInstance()
            Else
                Me.f_waypointLogHelperP = WaypointLogHelper.getInstance()
                Me.f_waypoint2LogHelperP = Waypoint2LogHelper.getInstance()
                Me.f_waypointRunnableLogHelperP = WaypointRunnableLogHelper.getInstance()
            End If
        End If
        End Sub
    

        Public Overloads Overrides Sub onDestroyed(ByVal destroyedEvent_ As DestroyedEvent)
        Try
            Dim layerInterface_ As AllBinaryLayer = destroyedEvent_.getLayerInterface()
            If JR.same(layerInterface_, Me) Then
                DestroyedEventHandler.getInstance().removeListener(Me)
                Dim waypoint As WaypointBase = CType(Me.getWaypointBehavior().getWaypoint(), WaypointBase)
                waypoint.reset()
            End If
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "onDestroyed", e)
            Else
                Throw
            End If
        End Try
        End Sub

        Private Sub jimpl_DestroyedEventListenerInterface_onDestroyed_1(ByVal jp0 As DestroyedEvent) Implements DestroyedEventListenerInterface.onDestroyed
            Me.onDestroyed(jp0)
        End Sub

        Private Sub jimpl_EventListenerInterface_onEvent_1(ByVal jp0 As AllBinaryEventObject) Implements EventListenerInterface.onEvent
            Me.onEvent(jp0)
        End Sub
    End Class

End Namespace

