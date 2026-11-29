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

    Public Class WaypointSelectedLogHelper
        Inherits WaypointLogHelper
        Public f_logUtil As LogUtil
        Public f_commonSeps As CommonSeps
        Public f_stringUtil As StringUtil
        Public Shared f_instanceC As WaypointSelectedLogHelper

        Shared Sub New()
            WaypointSelectedLogHelper.f_instanceC = New WaypointSelectedLogHelper()
        End Sub

        Public Sub New()
            Me.jfields_WaypointSelectedLogHelper()
        End Sub

        Private Sub jfields_WaypointSelectedLogHelper()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonSeps = CommonSeps.getInstance()
            Me.f_stringUtil = StringUtil.getInstance()
        End Sub
    

        Public Shared Overloads Function getInstance() As WaypointSelectedLogHelper
        Return WaypointSelectedLogHelper.f_instanceC
        End Function
    

        Public Overloads Overrides Sub onWaypointEvent(ByVal associatedAdvancedRTSGameLayer As PathFindingLayerInterface, ByVal advancedRTSGameLayer As PathFindingLayerInterface)
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append(associatedAdvancedRTSGameLayer.getName())
        stringBuffer.append(" onWaypointEvent: ")
        stringBuffer.append(advancedRTSGameLayer.getName())
        If advancedRTSGameLayer.getParentLayer() IsNot Nothing Then
            stringBuffer.append(" With Parent: ")
            stringBuffer.append(advancedRTSGameLayer.getParentLayer().getName())
        End If
        Me.f_logUtil.putF(JR.toString(stringBuffer), Me, "onWaypointEvent")
        End Sub
    

        Public Overloads Overrides Sub addWaypointFromBuilding(ByVal associatedAdvancedRTSGameLayer As PathFindingLayerInterface, ByVal advancedRTSGameLayer As PathFindingLayerInterface)
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append(associatedAdvancedRTSGameLayer.getName())
        stringBuffer.append(" Adding Waypoint: ")
        stringBuffer.append(advancedRTSGameLayer.getName())
        If advancedRTSGameLayer.getParentLayer() IsNot Nothing Then
            stringBuffer.append(" With Parent: ")
            stringBuffer.append(advancedRTSGameLayer.getParentLayer().getName())
        End If
        Me.f_logUtil.putF(JR.toString(stringBuffer), Me, "selected: onWaypointEvent")
        End Sub
    

        Public Overloads Overrides Sub addWaypointFromBuildingList(ByVal associatedAdvancedRTSGameLayer As PathFindingLayerInterface, ByVal advancedRTSGameLayer As PathFindingLayerInterface, ByVal list As BasicArrayList)
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append(associatedAdvancedRTSGameLayer.getName())
        stringBuffer.append(" Waypoints: ")
        stringBuffer.append(Me.f_stringUtil.toString(list))
        Me.f_logUtil.putF(JR.toString(stringBuffer), Me, "selected: onWaypointEvent")
        End Sub
    

        Public Overloads Overrides Sub insertWaypoint(ByVal associatedAdvancedRTSGameLayer As PathFindingLayerInterface, ByVal index As Integer, ByVal rtsLayer As CollidableDestroyableDamageableLayer, ByVal waypointName As String)
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append(associatedAdvancedRTSGameLayer.getName())
        stringBuffer.append(Me.f_commonSeps.f_SPACE)
        stringBuffer.append(waypointName)
        stringBuffer.append(" Insert: ")
        stringBuffer.append(rtsLayer.getName())
        stringBuffer.append(" for Waypoint: ")
        Me.f_logUtil.putF(JR.toString(stringBuffer), Me, "selected: insertWaypoint")
        End Sub
    

        Public Overloads Overrides Sub insertWaypointList(ByVal associatedAdvancedRTSGameLayer As PathFindingLayerInterface, ByVal index As Integer, ByVal rtsLayer As CollidableDestroyableDamageableLayer, ByVal waypointName As String, ByVal list As BasicArrayList)
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append(associatedAdvancedRTSGameLayer.getName())
        stringBuffer.append(Me.f_commonSeps.f_SPACE)
        stringBuffer.append(waypointName)
        stringBuffer.append(" Insert: ")
        stringBuffer.append(rtsLayer.getName())
        stringBuffer.append(" Waypoints: ")
        stringBuffer.append(Me.f_stringUtil.toString(list))
        Me.f_logUtil.putF(JR.toString(stringBuffer), Me, "selected: insertWaypoint")
        End Sub
    

        Public Overloads Overrides Sub setRandomGeographicMapCellHistoryList(ByVal associatedAdvancedRTSGameLayer As PathFindingLayerInterface, ByVal pathsList As BasicArrayList)
        Dim size As Integer = pathsList.size()
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append(associatedAdvancedRTSGameLayer.getName())
        stringBuffer.append(Me.f_commonSeps.f_SPACE)
        stringBuffer.append(CommonLabels.getInstance().f_START)
        stringBuffer.appendint(size)
        stringBuffer.append(" -> ")
        stringBuffer.append(Me.f_stringUtil.toString(pathsList))
        Me.f_logUtil.putF(JR.toString(stringBuffer), Me, "selected: setRandomGeographicMapCellHistory")
        End Sub
    

        Public Overloads Overrides Sub moveAwayFromBuilding(ByVal associatedAdvancedRTSGameLayer As PathFindingLayerInterface)
        Me.f_logUtil.putF(JR.toString(New StringMaker().append(associatedAdvancedRTSGameLayer.getName()).append(" Trying to move away from building")), Me, "selected: moveAwayFromBuilding")
        End Sub
    

        Public Overloads Overrides Sub needToMove(ByVal associatedAdvancedRTSGameLayer As PathFindingLayerInterface, ByVal unitWaypointBehavior As WaypointBehaviorBase)
        Me.f_logUtil.putF(JR.toString(New StringMaker().append(associatedAdvancedRTSGameLayer.getName()).append(unitWaypointBehavior.getMovementLogicAsString())), Me, "needToMove")
        End Sub
    

        Public Overloads Overrides Sub setRandomGeographicMapCellHistory(ByVal associatedAdvancedRTSGameLayer As PathFindingLayerInterface)
        Me.f_logUtil.putF(JR.toString(New StringMaker().append(associatedAdvancedRTSGameLayer.getName()).append(" pathsList is null")), Me, "setRandomGeographicMapCellHistory")
        End Sub
    

        Public Overloads Overrides Sub setCurrentPathGeographicMapCellPosition(ByVal associatedAdvancedRTSGameLayer As PathFindingLayerInterface, ByVal existingCurrentPathGeographicMapCellPosition As GeographicMapCellPosition, ByVal currentPathGeographicMapCellPosition As GeographicMapCellPosition)
        If existingCurrentPathGeographicMapCellPosition Is Nothing Then
        Me.f_logUtil.putF(JR.toString(New StringMaker().append(associatedAdvancedRTSGameLayer.getName()).append(" currentPathGeographicMapCellPosition: ").append(Me.f_stringUtil.toString(currentPathGeographicMapCellPosition))), Me, "setCurrentPathGeographicMapCellPosition")
        End If
        End Sub
    

        Public Overloads Overrides Sub setNextUnvisitedPathGeographicMapCellPosition(ByVal associatedAdvancedRTSGameLayer As PathFindingLayerInterface, ByVal existingNextUnvisitedPathGeographicMapCellPosition As GeographicMapCellPosition, ByVal nextUnvisitedPathGeographicMapCellPosition As GeographicMapCellPosition)
        If Not JR.same(existingNextUnvisitedPathGeographicMapCellPosition, nextUnvisitedPathGeographicMapCellPosition) Then
        Me.f_logUtil.putF(JR.toString(New StringMaker().append(associatedAdvancedRTSGameLayer.getName()).append(" nextUnvisitedPathGeographicMapCellPosition: ").append(Me.f_stringUtil.toString(nextUnvisitedPathGeographicMapCellPosition))), Me, "setNextUnvisitedPathGeographicMapCellPosition")
        End If
        End Sub
    End Class

End Namespace

