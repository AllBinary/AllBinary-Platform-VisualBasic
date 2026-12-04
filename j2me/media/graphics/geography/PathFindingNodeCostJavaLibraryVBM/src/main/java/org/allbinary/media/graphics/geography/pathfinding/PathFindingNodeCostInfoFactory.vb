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

    Public Class PathFindingNodeCostInfoFactory
        Inherits PathFindingNodeCostInfoFactoryBase
        Public f_pathFindingNodeCostInfoAdjacencyList As PathFindingNodeCostInfo()()
    

        Public Sub New(ByVal max As Integer)
        Me.f_pathFindingNodeCostInfoAdjacencyList = JR.newArray2(Of PathFindingNodeCostInfo)(max, max)
        End Sub
    

        Public Overloads Overrides Sub create(ByVal geographicMapInterface_ As BasicGeographicMap, ByVal goingToGeographicMapCellPosition As GeographicMapCellPosition, ByVal geographicMapCellPosition_ As GeographicMapCellPosition, ByVal costFromStart As Long, ByVal costToEnd As Long)
        Me.getInstance(goingToGeographicMapCellPosition, geographicMapCellPosition_, costFromStart, costToEnd)
        End Sub
    

        Public Overridable Overloads Function getInstance(ByVal goingToGeographicMapCellPosition As GeographicMapCellPosition, ByVal geographicMapCellPosition_ As GeographicMapCellPosition, ByVal costFromStart As Long, ByVal costToEnd As Long) As PathFindingNodeCostInfo
        Dim pathFindingNodeCostInfo_ As PathFindingNodeCostInfo = Me.getInstance(goingToGeographicMapCellPosition, geographicMapCellPosition_)
        If pathFindingNodeCostInfo_ Is Nothing Then
            pathFindingNodeCostInfo_ = New PathFindingNodeCostInfo(costFromStart, costToEnd)
            pathFindingNodeCostInfo_.setCalculatedTotalCost()
            Me.f_pathFindingNodeCostInfoAdjacencyList(geographicMapCellPosition_.getId())(goingToGeographicMapCellPosition.getId()) = pathFindingNodeCostInfo_
        Else
            pathFindingNodeCostInfo_.setCostFromStart(costFromStart)
            pathFindingNodeCostInfo_.setCostToEnd(costToEnd)
            pathFindingNodeCostInfo_.setCalculatedTotalCost()
        End If
        Return pathFindingNodeCostInfo_
        End Function
    

        Public Overridable Overloads Function getInstance(ByVal goingToFromGeographicMapCellPosition As GeographicMapCellPosition, ByVal geographicMapCellPosition_ As GeographicMapCellPosition) As PathFindingNodeCostInfo
        Return Me.f_pathFindingNodeCostInfoAdjacencyList(geographicMapCellPosition_.getId())(goingToFromGeographicMapCellPosition.getId())
        End Function
    

        Public Overloads Overrides Function getTotalCost(ByVal geographicMapInterface_ As BasicGeographicMap, ByVal comingFromGeographicMapCellPosition As GeographicMapCellPosition, ByVal geographicMapCellPosition_ As GeographicMapCellPosition) As Long
        Return Me.getInstance(comingFromGeographicMapCellPosition, geographicMapCellPosition_).f_totalCostP
        End Function
    End Class

End Namespace

