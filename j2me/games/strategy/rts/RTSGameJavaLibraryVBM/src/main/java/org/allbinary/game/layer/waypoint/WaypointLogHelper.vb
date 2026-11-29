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

    Public Class WaypointLogHelper
        Public Shared f_instance As WaypointLogHelper

        Shared Sub New()
            WaypointLogHelper.f_instance = New WaypointLogHelper()
        End Sub

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance() As WaypointLogHelper
        Return WaypointLogHelper.f_instance
        End Function
    

        Public Overridable Overloads Sub onWaypointEvent(ByVal associatedAdvancedRTSGameLayer As PathFindingLayerInterface, ByVal advancedRTSGameLayer As PathFindingLayerInterface)
        End Sub
    

        Public Overridable Overloads Sub addWaypointFromBuilding(ByVal associatedAdvancedRTSGameLayer As PathFindingLayerInterface, ByVal advancedRTSGameLayer As PathFindingLayerInterface)
        End Sub
    

        Public Overridable Overloads Sub addWaypointFromBuildingList(ByVal associatedAdvancedRTSGameLayer As PathFindingLayerInterface, ByVal advancedRTSGameLayer As PathFindingLayerInterface, ByVal list As BasicArrayList)
        End Sub
    

        Public Overridable Overloads Sub insertWaypoint(ByVal associatedAdvancedRTSGameLayer As PathFindingLayerInterface, ByVal index As Integer, ByVal rtsLayer As CollidableDestroyableDamageableLayer, ByVal waypointName As String)
        End Sub
    

        Public Overridable Overloads Sub insertWaypointList(ByVal associatedAdvancedRTSGameLayer As PathFindingLayerInterface, ByVal index As Integer, ByVal rtsLayer As CollidableDestroyableDamageableLayer, ByVal waypointName As String, ByVal list As BasicArrayList)
        End Sub
    

        Public Overridable Overloads Sub setRandomGeographicMapCellHistoryList(ByVal associatedAdvancedRTSGameLayer As PathFindingLayerInterface, ByVal pathsList As BasicArrayList)
        End Sub
    

        Public Overridable Overloads Sub moveAwayFromBuilding(ByVal associatedAdvancedRTSGameLayer As PathFindingLayerInterface)
        End Sub
    

        Public Overridable Overloads Sub needToMove(ByVal associatedAdvancedRTSGameLayer As PathFindingLayerInterface, ByVal unitWaypointBehavior As WaypointBehaviorBase)
        End Sub
    

        Public Overridable Overloads Sub setRandomGeographicMapCellHistory(ByVal associatedAdvancedRTSGameLayer As PathFindingLayerInterface)
        End Sub
    

        Public Overridable Overloads Sub setCurrentPathGeographicMapCellPosition(ByVal associatedAdvancedRTSGameLayer As PathFindingLayerInterface, ByVal existingCurrentPathGeographicMapCellPosition As GeographicMapCellPosition, ByVal currentPathGeographicMapCellPosition As GeographicMapCellPosition)
        End Sub
    

        Public Overridable Overloads Sub setNextUnvisitedPathGeographicMapCellPosition(ByVal associatedAdvancedRTSGameLayer As PathFindingLayerInterface, ByVal existingNextUnvisitedPathGeographicMapCellPosition As GeographicMapCellPosition, ByVal nextUnvisitedPathGeographicMapCellPosition As GeographicMapCellPosition)
        End Sub
    End Class

End Namespace

