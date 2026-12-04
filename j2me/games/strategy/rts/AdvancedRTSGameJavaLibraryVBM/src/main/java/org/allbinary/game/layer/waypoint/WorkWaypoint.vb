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
    

        Public Overloads Overrides Sub visit(ByVal unitLayer_ As UnitLayer)
        If Not JR.same(unitLayer_.getGroupInterface()(0), Me.f_ownerLayer.getGroupInterface()(0)) Then
            Return
        End If
        Dim size As Integer = Me.getConnectedWaypointList().size()
        If size > 0 Then
            Dim occupyList As BasicArrayList = Me.f_ownerLayer.getGeographicMapCellPositionArea().getOccupyingGeographicMapCellPositionList()
            Dim outOfResources As Boolean = True
            Dim geologicalGeographicMapCellPosition_ As GeologicalGeographicMapCellPosition = Nothing
            Dim geologicalResource_ As GeologicalResource = Nothing
            If True Then
            Dim index As Integer = occupyList.size()
            Do While (JR.preDec(index)) >= 0
                geologicalGeographicMapCellPosition_ = CType(occupyList.[get](index), GeologicalGeographicMapCellPosition)
                geologicalResource_ = geologicalGeographicMapCellPosition_.getGeologicalResource()
                If geologicalResource_.getTotal() >= 1 Then
                    outOfResources = False
                    Dim maxResourceLoad As Integer = CInt(unitLayer_.getMaxResourceLoad())
                    geologicalResource_.remove(maxResourceLoad)
                    unitLayer_.setLoad(maxResourceLoad)
                End If
            jcontinue1:
            Loop
            End If
            jbreak1:
            Dim waypointInfoHudPaintable_ As WaypointInfoHudPaintable = CType(Me.f_ownerLayer.getHudPaintable(), WaypointInfoHudPaintable)
            If JR.same(Me.f_ownerLayer, waypointInfoHudPaintable_.getRtsLayer()) Then
                waypointInfoHudPaintable_.updateSelectionInfo()
            End If
            If Not (outOfResources) Then
                Dim unitWaypointBehavior_ As UnitWaypointBehavior = CType(unitLayer_.getWaypointBehavior(), UnitWaypointBehavior)
                Dim rtsLayer_ As RTSLayer = Nothing
                Do While Me.getConnectedWaypointList().size() > 0
                    rtsLayer_ = CType(Me.getConnectedWaypointList().[get](0), RTSLayer)
                    If rtsLayer_.isDestroyed() Then
                        Me.getConnectedWaypointList().remove(rtsLayer_)
                    Else
                        unitWaypointBehavior_.insertWaypoint(0, rtsLayer_)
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

