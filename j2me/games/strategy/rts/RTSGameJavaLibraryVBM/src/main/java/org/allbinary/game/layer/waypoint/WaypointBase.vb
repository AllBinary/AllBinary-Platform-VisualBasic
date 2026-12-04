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

    Public Class WaypointBase
        Implements EventListenerInterface
        Public f_connectedWaypointList As BasicArrayList
        Public f_sound As Sound
        Public f_allBinaryGameLayerManagerP As AllBinaryGameLayerManager
        Public Shared f_NULL_WAYPOINT_BASE As WaypointBase

        Shared Sub New()
            WaypointBase.f_NULL_WAYPOINT_BASE = New WaypointBase(NoSound.getInstance())
        End Sub

        Private Sub jfields_WaypointBase()
            Me.f_connectedWaypointList = New BasicArrayListD()
            Me.f_allBinaryGameLayerManagerP = AllBinaryGameLayerManager.getNullInstance()
        End Sub
    

        Public Sub New(ByVal sound_ As Sound)
            Me.jfields_WaypointBase()
        Me.f_sound = sound_
        End Sub
    

        Public Overridable Overloads Function getSound() As Sound
        Return Me.f_sound
        End Function
    

        Public Overridable Overloads Sub setAllBinaryGameLayerManager(ByVal allBinaryGameLayerManager_ As AllBinaryGameLayerManager)
        Me.f_allBinaryGameLayerManagerP = allBinaryGameLayerManager_
        End Sub
    

        Public Overridable Overloads Function getConnectedWaypointList() As BasicArrayList
        Return Me.f_connectedWaypointList
        End Function
    

        Public Overridable Overloads Sub onEvent(ByVal eventObject As AllBinaryEventObject)
        ForcedLogUtil.log(EventStrings.getInstance().f_PERFORMANCE_MESSAGE, Me)
        End Sub
    

        Public Overridable Overloads Function getPathFindingInfo(ByVal geographicMapCellPosition_ As GeographicMapCellPosition) As PathFindingInfo
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Function getPathsList(ByVal geographicMapCellPosition_ As GeographicMapCellPosition, ByVal pathFindingInfo_ As PathFindingInfo, ByVal multipassState_ As MultipassState) As BasicArrayList
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Function getPathsListRunnable(ByVal geographicMapCellPosition_ As GeographicMapCellPosition) As BasicArrayList
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Function getPathsListFromCacheOnly(ByVal geographicMapCellPosition_ As GeographicMapCellPosition) As BasicArrayList
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Sub visit(ByVal unitLayer As PathFindingLayerInterface)
        End Sub
    

        Public Overridable Overloads Sub reset()
        End Sub
    

        Public Overridable Overloads Function [getType]() As Integer
        Return 0
        End Function

        Private Sub jimpl_EventListenerInterface_onEvent_1(ByVal jp0 As AllBinaryEventObject) Implements EventListenerInterface.onEvent
            Me.onEvent(jp0)
        End Sub
    End Class

End Namespace

