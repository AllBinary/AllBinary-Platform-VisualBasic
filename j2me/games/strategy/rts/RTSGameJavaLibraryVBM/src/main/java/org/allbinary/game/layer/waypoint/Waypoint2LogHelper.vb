' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2022 AllBinary 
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

    Public Class Waypoint2LogHelper
        Public Shared f_instance As Waypoint2LogHelper

        Shared Sub New()
            Waypoint2LogHelper.f_instance = New Waypoint2LogHelper()
        End Sub

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance() As Waypoint2LogHelper
        Return Waypoint2LogHelper.f_instance
        End Function
    

        Public Overridable Overloads Sub initRange(ByVal associatedAdvancedRTSGameLayer As PathFindingLayerInterface, ByVal closeRange As Integer, ByVal sensorRange As Integer)
        End Sub
    

        Public Overridable Overloads Sub processPossibleTarget(ByVal associatedAdvancedRTSGameLayer As PathFindingLayerInterface, ByVal unitWaypointBehavior2 As WaypointBehaviorBase, ByVal layerInterface_ As PathFindingLayerInterface, ByVal anotherTargetDistance As Integer, ByVal isShorterThanCurrentTargetDistance As Boolean, ByVal isCurrentTargetDestroyed As Boolean)
        End Sub
    

        Public Overridable Overloads Sub processSetTarget(ByVal associatedAdvancedRTSGameLayer As PathFindingLayerInterface, ByVal unitWaypointBehavior2 As WaypointBehaviorBase, ByVal layerInterface_ As PathFindingLayerInterface, ByVal anotherTargetDistance As Integer)
        End Sub
    

        Public Overridable Overloads Sub processPossibleTargetCloser(ByVal associatedAdvancedRTSGameLayer As PathFindingLayerInterface, ByVal unitWaypointBehavior2 As WaypointBehaviorBase, ByVal layerInterface_ As PathFindingLayerInterface, ByVal anotherTargetDistance As Integer)
        End Sub
    

        Public Overridable Overloads Sub setTarget(ByVal associatedAdvancedRTSGameLayer As PathFindingLayerInterface, ByVal unitWaypointBehavior2 As WaypointBehaviorBase, ByVal layerInterface_ As PathFindingLayerInterface, ByVal anotherTargetDistance As Integer)
        End Sub
    

        Public Overridable Overloads Sub setTargetPath(ByVal associatedAdvancedRTSGameLayer As PathFindingLayerInterface)
        End Sub
    

        Public Overridable Overloads Sub setTargetPathIgnoreNewPath(ByVal associatedAdvancedRTSGameLayer As PathFindingLayerInterface, ByVal unitWaypointBehavior2 As WaypointBehaviorBase)
        End Sub
    

        Public Overridable Overloads Sub processWaypoint(ByVal associatedAdvancedRTSGameLayer As PathFindingLayerInterface, ByVal unitWaypointBehavior2 As WaypointBehaviorBase, ByVal targetLayer As PathFindingLayerInterface, ByVal size As Integer)
        End Sub
    

        Public Overridable Overloads Sub processWaypointTracked(ByVal associatedAdvancedRTSGameLayer As PathFindingLayerInterface, ByVal unitWaypointBehavior2 As WaypointBehaviorBase)
        End Sub
    

        Public Overridable Overloads Sub processWaypointTrackedVisit(ByVal associatedAdvancedRTSGameLayer As PathFindingLayerInterface, ByVal geographicMapCellPosition_ As GeographicMapCellPosition)
        End Sub
    

        Public Overridable Overloads Sub processWaypointTrackedWithoutProgress(ByVal associatedAdvancedRTSGameLayer As PathFindingLayerInterface, ByVal reason As String)
        End Sub
    

        Public Overridable Overloads Sub wander(ByVal associatedAdvancedRTSGameLayer As PathFindingLayerInterface)
        End Sub
    

        Public Overridable Overloads Sub targetDestroyed(ByVal associatedAdvancedRTSGameLayer As PathFindingLayerInterface)
        End Sub
    

        Public Overridable Overloads Sub processTargeting(ByVal associatedAdvancedRTSGameLayer As PathFindingLayerInterface, ByVal dx As Integer, ByVal dy As Integer)
        End Sub
    

        Public Overridable Overloads Sub processTargetingNonWayPoint(ByVal associatedAdvancedRTSGameLayer As PathFindingLayerInterface, ByVal dx As Integer, ByVal dy As Integer)
        End Sub
    

        Public Overridable Overloads Sub removeWaypoint(ByVal associatedAdvancedRTSGameLayer As PathFindingLayerInterface, ByVal unitWaypointBehavior2 As WaypointBehaviorBase, ByVal waypointLayer As PathFindingLayerInterface, ByVal reason As String)
        End Sub
    

        Public Overridable Overloads Sub removeWaypointList(ByVal associatedAdvancedRTSGameLayer As PathFindingLayerInterface, ByVal unitWaypointBehavior2 As WaypointBehaviorBase, ByVal list As BasicArrayList)
        End Sub
    

        Public Overridable Overloads Sub removeWaypointClear(ByVal associatedAdvancedRTSGameLayer As PathFindingLayerInterface)
        End Sub
    

        Public Overridable Overloads Sub clearTarget(ByVal associatedAdvancedRTSGameLayer As PathFindingLayerInterface)
        End Sub
    

        Public Overridable Overloads Sub addWaypointFromUser(ByVal associatedAdvancedRTSGameLayer As PathFindingLayerInterface, ByVal advancedRTSGameLayer As PathFindingLayerInterface)
        End Sub
    

        Public Overridable Overloads Sub targetMovedSoRetarget(ByVal associatedAdvancedRTSGameLayer As PathFindingLayerInterface)
        End Sub
    End Class

End Namespace

