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
        Public f_pathFindingInfo As PathFindingInfo
        Public f_pathFinder As PathFinder
        Public Shared f_instance As PathFindingInfoFactory
        Public Shared f_MAX As Integer

        Shared Sub New()
            PathFindingInfoFactory.f_instance = New PathFindingInfoFactory()
            PathFindingInfoFactory.f_MAX = 32768
        End Sub
    

        Public Shared Overloads Function getInstance() As PathFindingInfoFactory
        Return PathFindingInfoFactory.f_instance
        End Function
    

        Public Shared Overloads Sub initMax(ByVal max As Integer)
        PathFindingInfoFactory.f_MAX = max
        End Sub
    

        Public Sub New()
        Me.f_pathFindingInfo = New PathFindingInfo(New PathFindingNodeCostInfoFactory(PathFindingInfoFactory.f_MAX), New BasicArrayListS(1), New BasicArrayListS(1))
        Me.f_pathFinder = New PathFinder()
        End Sub
    

        Public Overloads Overrides Function getInstancePathFindingInfo(ByVal geographicMapInterface_ As BasicGeographicMap, ByVal mapArray As Integer()()) As PathFindingInfo
        Dim pathFindingInfo_ As PathFindingInfo = New PathFindingInfo(Me.f_pathFindingInfo.getPathFindingNodeCostInfoFactoryInterface(), New BasicArrayListS(1), New BasicArrayListS(1))
        RaceTrackRoadsGeographicMapCellHistoryFactory.getInstance().init()
        Me.init(geographicMapInterface_, pathFindingInfo_, mapArray)
        Me.f_pathFinder.init(geographicMapInterface_)
        pathFindingInfo_.setPathFinder(Me.f_pathFinder)
        Return pathFindingInfo_
        End Function
    

        Public Overloads Overrides Sub init(ByVal geographicMapInterface_ As BasicGeographicMap, ByVal pathFindingInfo_ As PathFindingInfo, ByVal mapArray As Integer()())
        MyBase.init(geographicMapInterface_, pathFindingInfo_, mapArray)
        Me.buildPathFindingNodes(geographicMapInterface_, pathFindingInfo_, mapArray)
        End Sub
    

        Public Overloads Sub buildPathFindingNodesForCellPosition(ByVal geographicMapInterface_ As BasicGeographicMap, ByVal pathFindingInfo_ As PathFindingInfo, ByVal mapArray As Integer()(), ByVal cellPosition_ As GeographicMapCellPosition)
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
            jcontinue2:
                row += 1
            Loop
            End If
            jbreak2:
        jcontinue1:
            column += 1
        Loop
        End If
        jbreak1:
        End Sub
    End Class

End Namespace

