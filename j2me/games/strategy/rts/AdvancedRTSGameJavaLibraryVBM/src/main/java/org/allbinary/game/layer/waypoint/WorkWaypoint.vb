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

    Public Class WorkWaypoint
        Inherits Waypoint
        Public Shared f_ID As Object

        Shared Sub New()
            WorkWaypoint.f_ID = SmallIntegerSingletonFactory.getInstance().getAt(25)
        End Sub
    

        Public Sub New(ByVal ownerLayer As PathFindingLayerInterface)
            MyBase.New(ownerLayer, WorkSound.getInstance())
        
        End Sub
    

        Public Overloads Overrides Sub visit(ByVal unitLayer As UnitLayer)
        If unitLayer.getGroupInterface()(0) <> Me.f_ownerLayer.getGroupInterface()(0) Then
            Return
        End If
        Dim size As Integer = Me.getConnectedWaypointList().size()
        If size > 0 Then
            Dim occupyList As BasicArrayList = Me.f_ownerLayer.getGeographicMapCellPositionArea().getOccupyingGeographicMapCellPositionList()
            Dim outOfResources As Boolean = True
            Dim geologicalGeographicMapCellPosition As GeologicalGeographicMapCellPosition = Nothing
            Dim geologicalResource As GeologicalResource = Nothing
            If True Then
            Dim index As Integer = occupyList.size()
            Do While (JR.preDec(index)) >= 0
                geologicalGeographicMapCellPosition = CType(occupyList.[get](index), GeologicalGeographicMapCellPosition)
                geologicalResource = geologicalGeographicMapCellPosition.getGeologicalResource()
                If geologicalResource.getTotal() >= 1 Then
                    outOfResources = False
                    Dim maxResourceLoad As Integer = CInt(unitLayer.getMaxResourceLoad())
                    geologicalResource.remove(maxResourceLoad)
                    unitLayer.setLoad(maxResourceLoad)
                End If
            jcontinue1:
            Loop
            End If
            jbreak1:
            Dim waypointInfoHudPaintable As WaypointInfoHudPaintable = CType(Me.f_ownerLayer.getHudPaintable(), WaypointInfoHudPaintable)
            If JR.same(Me.f_ownerLayer, waypointInfoHudPaintable.getRtsLayer()) Then
                waypointInfoHudPaintable.updateSelectionInfo()
            End If
            If Not (outOfResources) Then
                Dim unitWaypointBehavior As UnitWaypointBehavior = CType(unitLayer.getWaypointBehavior(), UnitWaypointBehavior)
                Dim rtsLayer As RTSLayer = Nothing
                Do While Me.getConnectedWaypointList().size() > 0
                    rtsLayer = CType(Me.getConnectedWaypointList().[get](0), RTSLayer)
                    If rtsLayer.isDestroyed() Then
                        Me.getConnectedWaypointList().remove(rtsLayer)
                    Else
                        unitWaypointBehavior.insertWaypoint(0, rtsLayer)
                        GoTo jbreak2
                    End If
                jcontinue2:
                Loop
                jbreak2:
            End If
        End If
        End Sub
    

        Public Overloads Overrides Function [getType]() As Integer
        Return 2
        End Function
    End Class

End Namespace

