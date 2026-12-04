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
    

        Public Sub New(ByVal max As Integer)
        End Sub
    

        Public Overloads Overrides Sub create(ByVal geographicMapInterface_ As BasicGeographicMap, ByVal goingToGeographicMapCellPosition As GeographicMapCellPosition, ByVal geographicMapCellPosition_ As GeographicMapCellPosition, ByVal costFromStart As Long, ByVal costToEnd As Long)
        End Sub
    

        Public Overloads Overrides Function getTotalCost(ByVal geographicMapInterface_ As BasicGeographicMap, ByVal comingFromGeographicMapCellPosition As GeographicMapCellPosition, ByVal geographicMapCellPosition_ As GeographicMapCellPosition) As Long
        Dim geographicMapCellType_ As GeographicMapCellType = geographicMapInterface_.getCellTypeAt(comingFromGeographicMapCellPosition)
        Dim geographicMapCellType2 As GeographicMapCellType = geographicMapInterface_.getCellTypeAt(geographicMapCellPosition_)
        Dim raceTrackGeographicMapCellType_ As RaceTrackGeographicMapCellType = CType(geographicMapCellType_, RaceTrackGeographicMapCellType)
        Dim raceTrackGeographicMapCellType2 As RaceTrackGeographicMapCellType = CType(geographicMapCellType2, RaceTrackGeographicMapCellType)
        Return (CLng(raceTrackGeographicMapCellType_.getTravelCost())) + raceTrackGeographicMapCellType2.getTravelCost()
        End Function
    End Class

End Namespace

