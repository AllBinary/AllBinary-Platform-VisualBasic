' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

'
' AllBinary Open License Version 1
' Copyright (c) 2011 AllBinary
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

    Public Class DiveAndDirectionalTrackingAI
        Inherits BasicAI
        Implements TrackingEventListenerInterface, DestroyedEventListenerInterface
        Public f_mathUtil As MathUtil
        Public f_directionFactory As DirectionFactory
        Public f_gameTickTimeDelayHelper As GameTickTimeDelayHelper
        Public f_timeDelayHelper As TimeDelayHelper
        Public f_list As BasicArrayList
        Public f_directionalInterface As DirectionalInterface
        Public f_velocityInterface As BasicVelocityProperties
        Public f_directionToKeyMap As Integer()
        Public f_initialDropped As Boolean
        Public f_diveP As Boolean
        Public f_directionOfTarget As Direction
        Public f_MIN_DISTANCE As Integer
        Public f_lastTrackingLayerInterface As AllBinaryLayer
        Public f_artificialIntelligenceInterface As ArtificialIntelligenceInterface
        Public f_aiVistor As Visitor
        Public f_lastDirection As Direction

        Private Sub jfields_DiveAndDirectionalTrackingAI()
            Me.f_mathUtil = MathUtil.getInstance()
            Me.f_directionFactory = DirectionFactory.getInstance()
            Me.f_gameTickTimeDelayHelper = GameTickTimeDelayHelperFactory.getInstance()
            Me.f_timeDelayHelper = New TimeDelayHelper(500)
            Me.f_list = New BasicArrayListD()
            Me.f_directionToKeyMap = New Integer() {Canvas.f_LEFT, Canvas.f_DOWN, Canvas.f_UP, Canvas.f_RIGHT}
            Me.f_directionOfTarget = Direction.getInstance(0)
            Me.f_MIN_DISTANCE = 40
            Me.f_lastTrackingLayerInterface = AllBinaryLayer.f_NULL_ALLBINARY_LAYER
            Me.f_lastDirection = DirectionFactory.getInstance().f_NO_DIRECTION
        End Sub
    

        Public Sub New(ByVal ownerLayerInterface As AllBinaryLayer, ByVal artificialIntelligenceInterface_ As ArtificialIntelligenceInterface, ByVal gameInput_ As GameInput, ByVal visitor_ As Visitor)
            MyBase.New(ownerLayerInterface, gameInput_)
            Me.jfields_DiveAndDirectionalTrackingAI()
        
        Me.f_aiVistor = visitor_
        Me.f_artificialIntelligenceInterface = artificialIntelligenceInterface_
        Dim directionalCompositeInterface_ As DirectionalCompositeInterface = CType(Me.getOwnerLayerInterface(), DirectionalCompositeInterface)
        Me.f_directionalInterface = directionalCompositeInterface_.getDirectionalInterface()
        Dim velocityInterfaceCompositeInterface_ As VelocityInterfaceCompositeInterface = CType(Me.getOwnerLayerInterface(), VelocityInterfaceCompositeInterface)
        Me.f_velocityInterface = velocityInterfaceCompositeInterface_.getVelocityProperties()
        DestroyedEventHandler.getInstance().addListenerInterface(Me)
        Me.init()
        End Sub
    

        Public Overloads Overrides Sub processAI(ByVal allBinaryLayerManager_ As AllBinaryLayerManager)
        If Me.isBeyondTarget() Then
            Me.init()
            Me.f_velocityInterface.zero()
        End If
        If Not (Me.f_diveP) Then
            Me.target(allBinaryLayerManager_)
        Else
            Me.dive()
            Me.attack()
        End If
        Me.f_list.clear()
        End Sub
    

        Public Overloads Sub init()
        Me.f_diveP = False
        Me.f_directionOfTarget = DirectionFactory.getInstance().f_NOT_BORDERED_WITH
        TrackingEventHandler.getInstance().addListenerInterface(Me)
        End Sub
    

        Public Overloads Sub target(ByVal allBinaryLayerManager_ As AllBinaryLayerManager)
        If Me.f_list.size() = 0 Then
            Return
        End If
        Dim lastTrackingEvent As TrackingEvent = CType(Me.f_list.removeAt(0), TrackingEvent)
        Me.f_lastTrackingLayerInterface = lastTrackingEvent.getLayerInterface()
        Dim layerInterface_ As AllBinaryLayer = Me.f_lastTrackingLayerInterface
        Dim ownerLayerInterface As AllBinaryLayer = Me.getOwnerLayerInterface()
        Dim groupArray As Group() = layerInterface_.getGroupInterface()
        Dim ownerGroupArray As Group() = ownerLayerInterface.getGroupInterface()
        If JR.same(groupArray, ownerGroupArray) Then
            Return
        End If
        Dim x As Integer = Me.f_lastTrackingLayerInterface.getXP()
        Dim y As Integer = Me.f_lastTrackingLayerInterface.getYP()
        Dim yDistance As Integer = (ownerLayerInterface.getYP() - y) - ownerLayerInterface.getHeight()
        Dim xDistance As Integer = (ownerLayerInterface.getXP() - x) - ownerLayerInterface.getWidth()
        Dim directionFactory_ As DirectionFactory = DirectionFactory.getInstance()
        If Me.f_mathUtil.abs(yDistance) > Me.f_mathUtil.abs(xDistance) Then
            If yDistance > Me.f_MIN_DISTANCE Then
                Me.f_directionOfTarget = directionFactory_.f_UP
            ElseIf yDistance < (-(Me.f_MIN_DISTANCE)) Then
                Me.f_directionOfTarget = directionFactory_.f_DOWN
            End If
        Else
            If xDistance > Me.f_MIN_DISTANCE Then
                Me.f_directionOfTarget = directionFactory_.f_LEFT
            ElseIf xDistance < (-(Me.f_MIN_DISTANCE)) Then
                Me.f_directionOfTarget = directionFactory_.f_RIGHT
            End If
        End If
        If (Not (Me.f_initialDropped)) AndAlso (Not JR.same(Me.f_directionOfTarget, directionFactory_.f_NOT_BORDERED_WITH)) Then
            Me.drop()
        End If
        If Me.f_initialDropped Then
            If (JR.same(Me.f_directionOfTarget, directionFactory_.f_UP)) OrElse (JR.same(Me.f_directionOfTarget, directionFactory_.f_DOWN)) Then
                Me.verticalTargeting(x)
            ElseIf (JR.same(Me.f_directionOfTarget, directionFactory_.f_LEFT)) OrElse (JR.same(Me.f_directionOfTarget, directionFactory_.f_RIGHT)) Then
                Me.horizontalTargeting(y)
            Else
                Me.f_artificialIntelligenceInterface.processAI(allBinaryLayerManager_)
            End If
        End If
        End Sub
    

        Public Overloads Sub verticalTargeting(ByVal x As Integer)
        Dim ownerLayerInterface As AllBinaryLayer = Me.getOwnerLayerInterface()
        If ownerLayerInterface.getXP() < x Then
            Me.moveRight()
        End If
        If ownerLayerInterface.getXP() > x Then
            Me.moveLeft()
        End If
        If (ownerLayerInterface.getXP() > (x - 3)) AndAlso (ownerLayerInterface.getXP() < (x + 3)) Then
            Me.setDive()
        End If
        End Sub
    

        Public Overloads Sub horizontalTargeting(ByVal y As Integer)
        Dim ownerLayerInterface As AllBinaryLayer = Me.getOwnerLayerInterface()
        If ownerLayerInterface.getYP() < y Then
            Me.moveDown()
        End If
        If ownerLayerInterface.getYP() > y Then
            Me.moveUp()
        End If
        If (ownerLayerInterface.getYP() > (y - 3)) AndAlso (ownerLayerInterface.getYP() < (y + 3)) Then
            Me.setDive()
        End If
        End Sub
    

        Public Overloads Sub setDive()
        Me.f_diveP = True
        Me.f_velocityInterface.zero()
        TrackingEventHandler.getInstance().removeListener(Me)
        End Sub
    

        Public Overloads Sub moveRight()
        Me.setLastDirection(Me.f_directionFactory.f_RIGHT)
        Me.f_directionalInterface.setFrameByDirection(Me.f_lastDirection)
        Me.f_aiVistor.visit(Me)
        End Sub
    

        Public Overloads Sub moveLeft()
        Me.setLastDirection(Me.f_directionFactory.f_LEFT)
        Me.f_directionalInterface.setFrameByDirection(Me.f_lastDirection)
        Me.f_aiVistor.visit(Me)
        End Sub
    

        Public Overloads Sub moveDown()
        Me.setLastDirection(Me.f_directionFactory.f_DOWN)
        Me.f_directionalInterface.setFrameByDirection(Me.f_lastDirection)
        Me.f_aiVistor.visit(Me)
        End Sub
    

        Public Overloads Sub moveUp()
        Me.setLastDirection(Me.f_directionFactory.f_UP)
        Me.f_directionalInterface.setFrameByDirection(Me.f_lastDirection)
        Me.f_aiVistor.visit(Me)
        End Sub
    

        Public Overloads Sub dive()
        Me.f_directionalInterface.setFrameByDirection(Me.f_directionOfTarget)
        Me.f_aiVistor.visit(Me)
        End Sub
    

        Public Overloads Sub attack()
        MyBase.processKeyAI(Canvas.f_KEY_NUM1)
        End Sub
    

        Public Overloads Sub drop()
        If Me.f_timeDelayHelper.isTime(Me.f_gameTickTimeDelayHelper.f_startTime) Then
            Me.f_initialDropped = True
            Me.f_aiVistor.visit(Me)
        End If
        End Sub
    

        Public Overloads Function isBeyondTarget() As Boolean
        If JR.same(Me.f_directionOfTarget, Me.f_directionFactory.f_DOWN) Then
            If Me.getOwnerLayerInterface().getYP() > (Me.f_lastTrackingLayerInterface.getYP() + Me.f_MIN_DISTANCE) Then
                Return True
            Else
                Return False
            End If
        ElseIf JR.same(Me.f_directionOfTarget, Me.f_directionFactory.f_UP) Then
            If Me.getOwnerLayerInterface().getYP() < (Me.f_lastTrackingLayerInterface.getYP() + Me.f_MIN_DISTANCE) Then
                Return True
            Else
                Return False
            End If
        ElseIf JR.same(Me.f_directionOfTarget, Me.f_directionFactory.f_RIGHT) Then
            If Me.getOwnerLayerInterface().getXP() > (Me.f_lastTrackingLayerInterface.getXP() + Me.f_MIN_DISTANCE) Then
                Return True
            Else
                Return False
            End If
        ElseIf JR.same(Me.f_directionOfTarget, Me.f_directionFactory.f_LEFT) Then
            If Me.getOwnerLayerInterface().getXP() < (Me.f_lastTrackingLayerInterface.getXP() + Me.f_MIN_DISTANCE) Then
                Return True
            Else
                Return False
            End If
        Else
            Return False
        End If
        End Function
    

        Public Overridable Overloads Sub onEvent(ByVal eventObject As AllBinaryEventObject)
        ForcedLogUtil.log(EventStrings.getInstance().f_PERFORMANCE_MESSAGE, Me)
        End Sub
    

        Public Overridable Overloads Sub onMovement(ByVal trackingEvent_ As TrackingEvent)
        Me.f_list.add(trackingEvent_)
        End Sub
    

        Public Overridable Overloads Sub onDestroyed(ByVal destroyedEvent_ As DestroyedEvent)
        If JR.same(Me.getOwnerLayerInterface(), destroyedEvent_.getLayerInterface()) Then
            TrackingEventHandler.getInstance().removeListener(Me)
            DestroyedEventHandler.getInstance().removeListener(Me)
        End If
        End Sub
    

        Public Overridable Overloads Sub setLastDirection(ByVal lastDirection As Direction)
        Me.f_lastDirection = lastDirection
        Dim value As Integer = Me.getLastDirection().getValue()
        If value < 4 Then
            MyBase.setLastKey(Me.f_directionToKeyMap(value))
        End If
        End Sub
    

        Public Overloads Overrides Sub setLastKey(ByVal lastKey As Integer)
        MyBase.setLastKey(lastKey)
        If Me.getLastKey() = Canvas.f_LEFT Then
            Me.f_lastDirection = DirectionFactory.getInstance().f_LEFT
        ElseIf Me.getLastKey() = Canvas.f_DOWN Then
            Me.f_lastDirection = DirectionFactory.getInstance().f_DOWN
        ElseIf Me.getLastKey() = Canvas.f_UP Then
            Me.f_lastDirection = DirectionFactory.getInstance().f_UP
        ElseIf Me.getLastKey() = Canvas.f_RIGHT Then
            Me.f_lastDirection = DirectionFactory.getInstance().f_RIGHT
        End If
        End Sub
    

        Public Overridable Overloads Function getLastDirection() As Direction
        Return Me.f_lastDirection
        End Function
    

        Public Overrides Function ToString() As String
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append(MyBase.ToString())
        stringBuffer.append(" LastDirection: ")
        stringBuffer.append(StringUtil.getInstance().toString(Me.getLastDirection()))
        Return JR.toString(stringBuffer)
        End Function

        Private Sub jimpl_TrackingEventListenerInterface_onMovement_1(ByVal jp0 As TrackingEvent) Implements TrackingEventListenerInterface.onMovement
            Me.onMovement(jp0)
        End Sub

        Private Sub jimpl_DestroyedEventListenerInterface_onDestroyed_1(ByVal jp0 As DestroyedEvent) Implements DestroyedEventListenerInterface.onDestroyed
            Me.onDestroyed(jp0)
        End Sub

        Private Sub jimpl_EventListenerInterface_onEvent_1(ByVal jp0 As AllBinaryEventObject) Implements EventListenerInterface.onEvent
            Me.onEvent(jp0)
        End Sub
    End Class

End Namespace

