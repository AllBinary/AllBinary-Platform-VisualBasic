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

    Public Class RaceTrackStartPointUtil

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function [get](ByVal geographicMapInterface As BasicGeographicMap, ByVal pathFindingInfo As PathFindingInfo, ByVal index As Integer) As GPoint
        Dim list As BasicArrayList = pathFindingInfo.getStartPathFindingNodeList()
        Dim startPathFindingNode As PathFindingNode = CType(list.[get](index), PathFindingNode)
        Dim geographicMapCellPosition As GeographicMapCellPosition = startPathFindingNode.f_geographicMapCellPosition
        Dim point As GPoint = geographicMapCellPosition.getPoint()
        Return PointFactory.getInstance().createXY(point.getX(), point.getY() + geographicMapInterface.getAllBinaryTiledLayer().getHalfCellHeight())
        End Function
    End Class

End Namespace

