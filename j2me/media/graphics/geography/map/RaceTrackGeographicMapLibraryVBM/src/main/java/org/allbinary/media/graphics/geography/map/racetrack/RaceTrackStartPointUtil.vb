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
    

        Public Shared Overloads Function [get](ByVal geographicMapInterface_ As BasicGeographicMap, ByVal pathFindingInfo_ As PathFindingInfo, ByVal index As Integer) As GPoint
        Dim list As BasicArrayList = pathFindingInfo_.getStartPathFindingNodeList()
        Dim startPathFindingNode As PathFindingNode = CType(list.[get](index), PathFindingNode)
        Dim geographicMapCellPosition_ As GeographicMapCellPosition = startPathFindingNode.f_geographicMapCellPosition
        Dim point_ As GPoint = geographicMapCellPosition_.getPoint()
        Return PointFactory.getInstance().createXY(point_.getX(), point_.getY() + geographicMapInterface_.getAllBinaryTiledLayer().getHalfCellHeight())
        End Function
    End Class

End Namespace

