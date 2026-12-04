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

    Public Class PathFinderGraphHackVisitor
        Inherits BasePathFinderGraphVisitor
        Public f_logUtil As LogUtil

        Private Sub jfields_PathFinderGraphHackVisitor()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New(ByVal geographicMapInterface_ As BasicGeographicMap, ByVal edgeMinimum As Integer, ByVal minPathWeight As Integer, ByVal maxPathWeight As Integer)
            MyBase.New(geographicMapInterface_, edgeMinimum, minPathWeight, maxPathWeight)
            Me.jfields_PathFinderGraphHackVisitor()
        
        End Sub
    

        Public Overloads Overrides Sub visit(ByVal graph_ As SimpleWeightedGraph, ByVal startPathFindingNodeList As BasicArrayList, ByVal endPathFindingNodeList As BasicArrayList)
        Me.fixStart(graph_, startPathFindingNodeList)
        Me.fixEnd(graph_, endPathFindingNodeList)
        Me.fixOverPassEdges(graph_)
        End Sub
    

        Public Overloads Sub fixStart(ByVal graph_ As SimpleWeightedGraph, ByVal startPathFindingNodeList As BasicArrayList)
        Dim geographicMapCellPositionFactory As BasicGeographicMapCellPositionFactory = Me.f_geographicMapInterface.getGeographicMapCellPositionFactory()
        Dim tiledLayer As AllBinaryTiledLayer = Me.f_geographicMapInterface.getAllBinaryTiledLayer()
        If True Then
        Dim index As Integer = startPathFindingNodeList.size() - 1
        Do While index >= 0
            Dim startPathFindingNode As PathFindingNode = CType(startPathFindingNodeList.[get](index), PathFindingNode)
            Dim geographicMapCellPosition_ As GeographicMapCellPosition = startPathFindingNode.f_geographicMapCellPosition
            Dim column As Integer = geographicMapCellPosition_.getColumn()
            Dim row As Integer = geographicMapCellPosition_.getRow()
            Dim nextRow As Integer = row + 1
            If tiledLayer.isOnTileLayer(column, nextRow) Then
                Dim geographicMapCellPositionNeighbor As GeographicMapCellPosition = geographicMapCellPositionFactory.getAt(column, nextRow)
                graph_.removeEdge(geographicMapCellPosition_, geographicMapCellPositionNeighbor)
            End If
        jcontinue1:
            index -= 1
        Loop
        End If
        jbreak1:
        End Sub
    

        Public Overloads Sub fixEnd(ByVal graph_ As SimpleWeightedGraph, ByVal endPathFindingNodeList As BasicArrayList)
        Dim geographicMapCellPositionFactory As BasicGeographicMapCellPositionFactory = Me.f_geographicMapInterface.getGeographicMapCellPositionFactory()
        Dim tiledLayer As AllBinaryTiledLayer = Me.f_geographicMapInterface.getAllBinaryTiledLayer()
        If True Then
        Dim index As Integer = endPathFindingNodeList.size() - 1
        Do While index >= 0
            Dim endPathFindingNode As PathFindingNode = CType(endPathFindingNodeList.[get](index), PathFindingNode)
            Dim geographicMapCellPosition_ As GeographicMapCellPosition = endPathFindingNode.f_geographicMapCellPosition
            graph_.addVertex(geographicMapCellPosition_)
            Dim column As Integer = geographicMapCellPosition_.getColumn()
            Dim row As Integer = geographicMapCellPosition_.getRow()
            Dim nextRow As Integer = row + 1
            If tiledLayer.isOnTileLayer(column, nextRow) Then
                Dim geographicMapCellPositionNeighbor As GeographicMapCellPosition = geographicMapCellPositionFactory.getAt(column, nextRow)
                graph_.addEdge(geographicMapCellPosition_, geographicMapCellPositionNeighbor)
            End If
        jcontinue2:
            index -= 1
        Loop
        End If
        jbreak2:
        End Sub
    

        Public Overloads Sub fixOverPassEdges(ByVal graph_ As SimpleWeightedGraph)
        Dim geographicMapCellPositionFactory As BasicGeographicMapCellPositionFactory = Me.f_geographicMapInterface.getGeographicMapCellPositionFactory()
        Dim raceTrackGeographicMap_ As RaceTrackGeographicMap = CType(Me.f_geographicMapInterface, RaceTrackGeographicMap)
        Dim CellPositionArray As CellPosition() = raceTrackGeographicMap_.getRaceTrackData().getOverPassGeographicMapCellPositionArray()
        If True Then
        Dim index As Integer = CellPositionArray.Length - 1
        Do While index >= 0
            Dim overPassGeographicMapCellPosition As CellPosition = CellPositionArray(index)
            Me.f_logUtil.putF("Fixing Over Pass: " & JR.str(overPassGeographicMapCellPosition.getColumn()) & ", " & JR.str(overPassGeographicMapCellPosition.getRow()), Me, "fixOverPassEdges")
            Dim underPassGeographicMapCellPosition As GeographicMapCellPosition = geographicMapCellPositionFactory.getAt(overPassGeographicMapCellPosition.getColumn(), overPassGeographicMapCellPosition.getRow())
            Dim rightUnderPassGeographicMapCellPosition As GeographicMapCellPosition = geographicMapCellPositionFactory.getAt(overPassGeographicMapCellPosition.getColumn() + 1, overPassGeographicMapCellPosition.getRow())
            Dim leftUnderPassGeographicMapCellPosition As GeographicMapCellPosition = geographicMapCellPositionFactory.getAt(overPassGeographicMapCellPosition.getColumn() - 1, overPassGeographicMapCellPosition.getRow())
            graph_.removeEdge(underPassGeographicMapCellPosition, rightUnderPassGeographicMapCellPosition)
            graph_.removeEdge(underPassGeographicMapCellPosition, leftUnderPassGeographicMapCellPosition)
            graph_.addVertex(overPassGeographicMapCellPosition)
            graph_.addEdge(overPassGeographicMapCellPosition, rightUnderPassGeographicMapCellPosition)
            graph_.addEdge(overPassGeographicMapCellPosition, leftUnderPassGeographicMapCellPosition)
        jcontinue3:
            index -= 1
        Loop
        End If
        jbreak3:
        End Sub
    

        Public Overloads Overrides Sub fixPath(ByVal startPathFindingNodeList As BasicArrayList, ByVal endPathFindingNodeList As BasicArrayList, ByVal pathList As BasicArrayList)
        If True Then
        Dim index As Integer = startPathFindingNodeList.size() - 1
        Do While index >= 0
            Dim endPathFindingNode As PathFindingNode = CType(endPathFindingNodeList.[get](index), PathFindingNode)
            Dim startPathFindingNode As PathFindingNode = CType(startPathFindingNodeList.[get](index), PathFindingNode)
            If BasicGeographicMapUtil.getInstance().isSameCellPosition(startPathFindingNode.f_geographicMapCellPosition, endPathFindingNode.f_geographicMapCellPosition) Then
                If pathList.remove(endPathFindingNode.f_geographicMapCellPosition) Then
                    pathList.remove(startPathFindingNode.f_geographicMapCellPosition)
                    pathList.addAt(0, startPathFindingNode.f_geographicMapCellPosition)
                End If
            End If
        jcontinue4:
            index -= 1
        Loop
        End If
        jbreak4:
        Me.removeOverPassEdges(pathList)
        End Sub
    

        Public Overloads Sub removeOverPassEdges(ByVal pathList As BasicArrayList)
        Dim geographicMapCellPositionFactory As BasicGeographicMapCellPositionFactory = Me.f_geographicMapInterface.getGeographicMapCellPositionFactory()
        Dim raceTrackGeographicMap_ As RaceTrackGeographicMap = CType(Me.f_geographicMapInterface, RaceTrackGeographicMap)
        Dim CellPositionArray As CellPosition() = raceTrackGeographicMap_.getRaceTrackData().getOverPassGeographicMapCellPositionArray()
        If True Then
        Dim index As Integer = CellPositionArray.Length - 1
        Do While index >= 0
            Dim overPassGeographicMapCellPosition As CellPosition = CellPositionArray(index)
            Dim underPassGeographicMapCellPosition As GeographicMapCellPosition = geographicMapCellPositionFactory.getAt(overPassGeographicMapCellPosition.getColumn(), overPassGeographicMapCellPosition.getRow())
            Dim indexOf As Integer = pathList.indexOf(overPassGeographicMapCellPosition)
            If indexOf <> (-1) Then
                pathList.[set](indexOf, underPassGeographicMapCellPosition)
            End If
        jcontinue5:
            index -= 1
        Loop
        End If
        jbreak5:
        End Sub
    

        Public Overloads Overrides Function isValid(ByVal graphPath_ As GraphPath) As Boolean
        If ((graphPath_.getEdgeList().size() > Me.f_edgeMinimum) AndAlso (graphPath_.getWeight() < Me.f_maxPathWeight)) AndAlso (graphPath_.getWeight() > Me.f_minPathWeight) Then
            Return True
        Else
            Return False
        End If
        End Function
    End Class

End Namespace

