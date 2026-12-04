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

    Public Class WaypointBehaviorBase
        Implements TickableInterface
        Public f_ownedWaypointList As BasicArrayList
        Public f_waypointOverridesAttacking As Boolean
        Public f_waypoint As WaypointBase
        Public f_steeringVisitorList As BasicArrayList

        Private Sub jfields_WaypointBehaviorBase()
            Me.f_waypointOverridesAttacking = True
            Me.f_waypoint = WaypointBase.f_NULL_WAYPOINT_BASE
            Me.f_steeringVisitorList = New BasicArrayListD()
        End Sub
    

        Public Sub New()
            Me.jfields_WaypointBehaviorBase()
        Me.f_ownedWaypointList = New BasicArrayListS(1)
        End Sub
    

        Public Overridable Overloads Function getName() As String
        Return JR.getClass(Me)
        End Function
    

        Public Overridable Overloads Function isRunning() As Boolean
        Return False
        End Function
    

        Public Overridable Overloads Sub processTick(ByVal allBinaryLayerManager_ As AllBinaryLayerManager)
        End Sub
    

        Public Overridable Overloads Function getOwnedWaypointList() As BasicArrayList
        Return Me.f_ownedWaypointList
        End Function
    

        Public Overridable Overloads Function getWaypoint() As WaypointBase
        Return Me.f_waypoint
        End Function
    

        Public Overridable Overloads Sub setWaypoint(ByVal waypoint As WaypointBase)
        Me.f_waypoint = waypoint
        End Sub
    

        Public Overridable Overloads Function getSteeringVisitorList() As BasicArrayList
        Return Me.f_steeringVisitorList
        End Function
    

        Public Overridable Overloads Function getMovementLogicAsString() As String
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Function isWaypointListEmptyOrOnlyTargets() As Boolean
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Function isInSensorRange(ByVal layerInterface_ As CollidableDestroyableDamageableLayer, ByVal targetDistance As Integer) As Boolean
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Function getCurrentTargetLayerInterface() As CollidableDestroyableDamageableLayer
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Function getCurrentTargetingStateString() As String
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Function isTrackingWaypoint() As Boolean
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Function getCurrentPathGeographicMapCellPosition() As GeographicMapCellPosition
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Function getCurrentGeographicMapCellHistory() As GeographicMapCellHistory
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Function isWaypointOverridesAttacking() As Boolean
        Return Me.f_waypointOverridesAttacking
        End Function
    

        Public Overridable Overloads Function getNextUnvisitedPathGeographicMapCellPosition() As GeographicMapCellPosition
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Function needToMove() As Boolean
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Sub setWaypointPathsList(ByVal waypointPathsList As BasicArrayList)
        Throw JR.toThrow(New JRuntimeException())
        End Sub
    

        Public Overridable Overloads Function getWaypointPathsList() As BasicArrayList
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Sub setTarget(ByVal layerInterface_ As PathFindingLayerInterface)
        Throw JR.toThrow(New JRuntimeException())
        End Sub
    

        Public Overridable Overloads Sub setTargetWithDistance(ByVal layerInterface_ As PathFindingLayerInterface, ByVal anotherTargetDistance As Integer)
        Throw JR.toThrow(New JRuntimeException())
        End Sub
    

        Public Overridable Overloads Sub clearTarget()
        Throw JR.toThrow(New JRuntimeException())
        End Sub
    

        Public Overridable Overloads Sub updatePathOnTargetMove(ByVal reason As String)
        End Sub

        Private Sub jimpl_TickableInterface_processTick_1(ByVal jp0 As AllBinaryLayerManager) Implements TickableInterface.processTick
            Me.processTick(jp0)
        End Sub

        Private Function jimpl_NamedInterface_getName_1() As String Implements NamedInterface.getName
            Return Me.getName()
        End Function
    End Class

End Namespace

