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

    Public Class PathFindingInfoFactory
        Inherits BasePathFindingInfoFactory
        Public f_MAX_DIRECTIONS As Integer
        Public f_pathFindingInfo As PathFindingInfo
        Public f_basicGeographicMapGraph As BasicGeographicMapGraph
        Public f_basicGeographicMapPathFinder As BasicGeographicMapPathFinder
        Public f_pathFinderGraphVisitorFactoryInterface As PathFinderGraphVisitorFactoryBase
        Public Shared f_instance As PathFindingInfoFactory

        Private Sub jfields_PathFindingInfoFactory()
            Me.f_MAX_DIRECTIONS = 4
        End Sub
    

        Public Shared Overloads Function getInstance() As PathFindingInfoFactory
        Return PathFindingInfoFactory.f_instance
        End Function
    

        Public Shared Overloads Sub initMax(ByVal max As Integer)
        PathFindingInfoFactory.f_instance = New PathFindingInfoFactory(New SimplePathFinderGraphVisitorFactory(1, 1, JInteger.f_MAX_VALUE), max)
        End Sub
    

        Public Sub New(ByVal pathFinderGraphVisitorFactoryInterface As PathFinderGraphVisitorFactoryBase, ByVal max As Integer)
            Me.jfields_PathFindingInfoFactory()
        Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
        PreLogUtil.put("Using Dynamic Path Finding", Me, commonStrings_.f_GET_INSTANCE)
        Me.f_basicGeographicMapPathFinder = New BasicGeographicMapPathFinder(max)
        Me.f_pathFindingInfo = New PathFindingInfo(New PathFindingNodeCostInfoFactory(max), New BasicArrayListS(1), New BasicArrayListS(1))
        Me.f_basicGeographicMapGraph = New BasicGeographicMapGraph(CType(Me.f_pathFindingInfo.getPathFindingNodeCostInfoFactoryInterface(), PathFindingNodeCostInfoFactory))
        Me.f_pathFinderGraphVisitorFactoryInterface = pathFinderGraphVisitorFactoryInterface
        End Sub
    

        Public Overloads Overrides Function getInstancePathFindingInfo(ByVal geographicMapInterface_ As BasicGeographicMap, ByVal mapArray As Integer()()) As PathFindingInfo
        Dim pathFindingInfo_ As PathFindingInfo = New PathFindingInfo(Me.f_pathFindingInfo.getPathFindingNodeCostInfoFactoryInterface(), New BasicArrayListS(1), New BasicArrayListS(1))
        RaceTrackRoadsGeographicMapCellHistoryFactory.getInstance().init()
        Me.init(geographicMapInterface_, pathFindingInfo_, mapArray)
        Me.f_basicGeographicMapPathFinder.init(geographicMapInterface_, Me.f_basicGeographicMapGraph, Me.f_pathFinderGraphVisitorFactoryInterface.getInstance(geographicMapInterface_))
        pathFindingInfo_.setPathFinder(Me.f_basicGeographicMapPathFinder)
        Return pathFindingInfo_
        End Function
    

        Public Overloads Overrides Sub init(ByVal geographicMapInterface_ As BasicGeographicMap, ByVal pathFindingInfo_ As PathFindingInfo, ByVal mapArray As Integer()())
        MyBase.init(geographicMapInterface_, pathFindingInfo_, mapArray)
        Me.buildPathFindingNodes(geographicMapInterface_, pathFindingInfo_, mapArray)
        End Sub
    

        Public Overloads Sub buildPathFindingNodesForCellPosition(ByVal geographicMapInterface_ As BasicGeographicMap, ByVal pathFindingInfo_ As PathFindingInfo, ByVal mapArray As Integer()(), ByVal cellPosition_ As GeographicMapCellPosition)
        Dim geographicMapCellPositionFactory As BasicGeographicMapCellPositionFactory = geographicMapInterface_.getGeographicMapCellPositionFactory()
        Dim cellTypeId As Integer = mapArray(cellPosition_.getRow())(cellPosition_.getColumn())
        Dim geographicMapCellType_ As GeographicMapCellType = GeographicMapCellTypeFactory.getInstance().[get](geographicMapInterface_.getCellTypeFromMapCellTypeInt(cellTypeId))
        Dim raceTrackGeographicMapCellType_ As RaceTrackGeographicMapCellType = CType(geographicMapCellType_, RaceTrackGeographicMapCellType)
        Dim allBinaryTiledLayer_ As AllBinaryTiledLayer = geographicMapInterface_.getAllBinaryTiledLayer()
        Dim pathFindingNodeCostInfoFactoryInterface As PathFindingNodeCostInfoFactoryBase = pathFindingInfo_.getPathFindingNodeCostInfoFactoryInterface()
        Dim basicGeographicMapUtil_ As BasicGeographicMapUtil = BasicGeographicMapUtil.getInstance()
        Dim row As Integer = 0
        Dim column As Integer = 0
        Dim goingToGeographicMapCellPosition As GeographicMapCellPosition = Nothing
        Dim costFromStart As Integer = 0
        Dim costToEnd As Integer = 0
        If True Then
        Dim index As Integer = 0
        Do While index < Me.f_MAX_DIRECTIONS
            row = basicGeographicMapUtil_.getBorderingRow(index, cellPosition_)
            column = basicGeographicMapUtil_.getBorderingColumn(index, cellPosition_)
            If (((row < allBinaryTiledLayer_.getRows()) AndAlso (column < allBinaryTiledLayer_.getColumns())) AndAlso (row >= 0)) AndAlso (column >= 0) Then
                goingToGeographicMapCellPosition = geographicMapCellPositionFactory.getAt(column, row)
                costFromStart = raceTrackGeographicMapCellType_.getTravelCost()
                costToEnd = costFromStart
                pathFindingNodeCostInfoFactoryInterface.create(geographicMapInterface_, goingToGeographicMapCellPosition, cellPosition_, costFromStart, costToEnd)
            End If
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        End Sub
    

        Public Overloads Sub buildPathFindingNodes(ByVal geographicMapInterface_ As BasicGeographicMap, ByVal pathFindingInfo_ As PathFindingInfo, ByVal mapArray As Integer()())
        Dim geographicMapCellPositionFactory As BasicGeographicMapCellPositionFactory = geographicMapInterface_.getGeographicMapCellPositionFactory()
        Dim allBinaryTiledLayer_ As AllBinaryTiledLayer = geographicMapInterface_.getAllBinaryTiledLayer()
        Dim totalColumns As Integer = allBinaryTiledLayer_.getColumns()
        Dim totalRows As Integer = allBinaryTiledLayer_.getRows()
        If True Then
        Dim column As Integer = 0
        Do While column < totalColumns
            If True Then
            Dim row As Integer = 0
            Do While row < totalRows
                Me.buildPathFindingNodesForCellPosition(geographicMapInterface_, pathFindingInfo_, mapArray, geographicMapCellPositionFactory.getAt(column, row))
            jcontinue3:
                row += 1
            Loop
            End If
            jbreak3:
        jcontinue2:
            column += 1
        Loop
        End If
        jbreak2:
        End Sub
    End Class

End Namespace

