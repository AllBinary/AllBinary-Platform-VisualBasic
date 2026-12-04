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

    Public Class AssignWaypointsUtil
        Public f_logUtil As LogUtil
        Public f_WAYPOINT_EVENT As RTSLayerEvent
        Public Shared f_instance As AssignWaypointsUtil

        Shared Sub New()
            AssignWaypointsUtil.f_instance = New AssignWaypointsUtil()
        End Sub

        Public Sub New()
            Me.jfields_AssignWaypointsUtil()
        End Sub

        Private Sub jfields_AssignWaypointsUtil()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_WAYPOINT_EVENT = New RTSLayerEvent(NullPathFindingLayer.f_NULL_PATH_FINDING_LAYER)
        End Sub
    

        Public Shared Overloads Function getInstance() As AssignWaypointsUtil
        Return AssignWaypointsUtil.f_instance
        End Function
    

        Public Overridable Overloads Sub [set](ByVal unitLayer_ As UnitLayer, ByVal ownerAdvancedRTSGameLayer As AdvancedRTSGameLayer)
        Try
            Dim list As BasicArrayList = ownerAdvancedRTSGameLayer.getWaypointBehavior().getOwnedWaypointList()
            Dim unitWaypointBehavior_ As UnitWaypointBehavior = CType(unitLayer_.getWaypointBehavior(), UnitWaypointBehavior)
            If True Then
            Dim index As Integer = list.size() - 1
            Do While index >= 0
                Dim ownedWaypointLayer As RTSLayer = CType(list.[get](index), RTSLayer)
                Me.f_WAYPOINT_EVENT.setRtsLayer(ownedWaypointLayer)
                unitWaypointBehavior_.onWaypointEvent(Me.f_WAYPOINT_EVENT)
            jcontinue1:
                index -= 1
            Loop
            End If
            jbreak1:
            Dim waypointLayer As PathFindingLayerInterface = PrimaryWaypointHelper.getInstance().getWaypointLayer()
            If Not JR.same(waypointLayer, NullPathFindingLayer.f_NULL_PATH_FINDING_LAYER) Then
                Me.f_WAYPOINT_EVENT.setRtsLayer(waypointLayer)
                unitWaypointBehavior_.onWaypointEvent(Me.f_WAYPOINT_EVENT)
            End If
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
            Me.f_logUtil.put(commonStrings_.f_EXCEPTION, Me, "set", e)
            Else
                Throw
            End If
        End Try
        End Sub
    End Class

End Namespace

