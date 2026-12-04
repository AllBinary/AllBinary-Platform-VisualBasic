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

    Public Class PacePatrolAI
        Inherits BasePatrolAI
        Implements TrackingEventListenerInterface
        Public f_trackingList As BasicArrayList
        Public f_firingDistance As Integer
        Public f_isFollowLimitedByTerrain As Boolean

        Private Sub jfields_PacePatrolAI()
            Me.f_isFollowLimitedByTerrain = False
        End Sub
    

        Public Sub New(ByVal hashtable_ As ABHashtable, ByVal ownerLayerInterface As AllBinaryLayer, ByVal gameInput_ As GameInput)
            MyBase.New(hashtable_, ownerLayerInterface, gameInput_)
            Me.jfields_PacePatrolAI()
        
        TrackingEventHandler.getInstance().addListenerInterface(Me)
        Me.f_trackingList = New BasicArrayListD()
        End Sub
    

        Public Overloads Overrides Sub processAI(ByVal allBinaryLayerManager_ As AllBinaryLayerManager)
        Me.update()
        Dim direction_ As Direction = Me.setFiringDirectionForTargetIfInRange()
        Dim directionFactory_ As DirectionFactory = DirectionFactory.getInstance()
        If JR.same(direction_, directionFactory_.f_LEFT) Then
            If (Not JR.same(Me.f_lastKeyDirection, Me.f_keyDirection)) OrElse (Not (Me.f_isFollowLimitedByTerrain)) Then
                MyBase.processKeyAI(Canvas.f_LEFT)
            End If
            Me.f_keyDirection = Canvas.f_LEFT
            Me.f_lastKeyDirection = Me.f_keyDirection
            Me.f_xTotalDistance = 0
            MyBase.processKeyAI(Canvas.f_KEY_NUM1)
        ElseIf JR.same(direction_, directionFactory_.f_RIGHT) Then
            If (Not JR.same(Me.f_lastKeyDirection, Me.f_keyDirection)) OrElse (Not (Me.f_isFollowLimitedByTerrain)) Then
                MyBase.processKeyAI(Canvas.f_RIGHT)
            End If
            Me.f_keyDirection = Canvas.f_RIGHT
            Me.f_lastKeyDirection = Me.f_keyDirection
            Me.f_xTotalDistance = 0
            MyBase.processKeyAI(Canvas.f_KEY_NUM1)
        Else
            MyBase.processKeyAI(Me.f_keyDirection)
        End If
        End Sub
    

        Public Overloads Function setFiringDirectionForTargetIfInRange() As Direction
        Dim directionFactory_ As DirectionFactory = DirectionFactory.getInstance()
        Dim ownerLayerInterface As AllBinaryLayer = Me.getOwnerLayerInterface()
        Dim direction_ As Direction = directionFactory_.f_NOT_BORDERED_WITH
        Dim lastTrackingEvent As TrackingEvent = Nothing
        Dim lastTrackingLayerInterface As LayerInterface = Nothing
        Dim directionCompositeInterface_ As DirectionCompositeInterface = Nothing
        Dim size As Integer = Me.f_trackingList.size()
        If True Then
        Dim index As Integer = 0
        Do While index < size
            lastTrackingEvent = CType(Me.f_trackingList.[get](0), TrackingEvent)
            lastTrackingLayerInterface = lastTrackingEvent.getLayerInterface()
            Dim x As Integer = lastTrackingLayerInterface.getXP()
            Dim y As Integer = lastTrackingLayerInterface.getYP()
            Dim yDistance As Integer = (ownerLayerInterface.getYP() - y) - ownerLayerInterface.getHeight()
            Dim xDistance As Integer = (ownerLayerInterface.getXP() - x) - ownerLayerInterface.getWidth()
            Dim absXDistance As Integer = JMath.abs(xDistance)
            Dim absYDistance As Integer = JMath.abs(yDistance)
            If absYDistance <= 100 Then
                If absXDistance < (Me.getFiringDistance() \ 2) Then
                    directionCompositeInterface_ = CType(Me.getOwnerLayerInterface(), DirectionCompositeInterface)
                    If (xDistance < 0) AndAlso (JR.same(directionCompositeInterface_.getDirection(), directionFactory_.f_RIGHT)) Then
                        direction_ = directionFactory_.f_RIGHT
                    ElseIf (xDistance > 0) AndAlso (JR.same(directionCompositeInterface_.getDirection(), directionFactory_.f_LEFT)) Then
                        direction_ = directionFactory_.f_LEFT
                    End If
                End If
            End If
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        Return direction_
        End Function
    

        Public Overloads Overrides Sub disable()
        End Sub
    

        Public Overridable Overloads Sub onEvent(ByVal eventObject As AllBinaryEventObject)
        ForcedLogUtil.log(EventStrings.getInstance().f_PERFORMANCE_MESSAGE, Me)
        End Sub
    

        Public Overridable Overloads Sub onMovement(ByVal trackingEvent_ As TrackingEvent)
        Me.f_trackingList.clear()
        Me.f_trackingList.add(trackingEvent_)
        End Sub
    

        Public Overridable Overloads Function getFiringDistance() As Integer
        Return Me.f_firingDistance
        End Function
    

        Public Overridable Overloads Sub setFiringDistance(ByVal firingDistance As Integer)
        Me.f_firingDistance = firingDistance
        End Sub

        Private Sub jimpl_TrackingEventListenerInterface_onMovement_1(ByVal jp0 As TrackingEvent) Implements TrackingEventListenerInterface.onMovement
            Me.onMovement(jp0)
        End Sub

        Private Sub jimpl_EventListenerInterface_onEvent_1(ByVal jp0 As AllBinaryEventObject) Implements EventListenerInterface.onEvent
            Me.onEvent(jp0)
        End Sub
    End Class

End Namespace

