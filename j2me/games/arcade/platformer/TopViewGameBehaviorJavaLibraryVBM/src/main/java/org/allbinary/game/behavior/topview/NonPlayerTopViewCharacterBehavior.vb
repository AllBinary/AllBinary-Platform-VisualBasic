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

    Public Class NonPlayerTopViewCharacterBehavior
        Inherits TopViewCharacterBehavior
        Public f_geographicMapBehavior As MultiGeographicMapBehavior
        Public f_CLIFF As BasicTerrainInfo

        Public Sub New()
            Me.jfields_NonPlayerTopViewCharacterBehavior()
        End Sub

        Private Sub jfields_NonPlayerTopViewCharacterBehavior()
            Me.f_geographicMapBehavior = New MultiGeographicMapBehavior()
            Me.f_CLIFF = New BasicTerrainInfo(AngleFactory.getInstance().f_DOWN)
        End Sub
    

        Public Overridable Overloads Sub terrainEvent(ByVal layer As AllBinaryLayer, ByVal direction As Direction, ByVal x As Integer, ByVal y As Integer, ByVal geographicMapInterfaceArray As BasicGeographicMap(), ByVal geographicMapCellTypeArray As GeographicMapCellType(), ByVal geographicMapCellPosition As GeographicMapCellPosition)
        Dim maxColumns As Integer = geographicMapInterfaceArray(0).getAllBinaryTiledLayer().getColumns()
        If (geographicMapCellPosition.getColumn() > 0) AndAlso (geographicMapCellPosition.getColumn() < maxColumns) Then
            Dim nextTerrainGeographicMapCellPosition As GeographicMapCellPosition = SimpleGeographicMapCellPositionFactory.f_NULL_GEOGRAPHIC_MAP_CELL_POSITION
            Dim geographicMapCellPositionFactory As BasicGeographicMapCellPositionFactory = geographicMapInterfaceArray(0).getGeographicMapCellPositionFactory()
            If JR.same(direction, DirectionFactory.getInstance().f_LEFT) Then
                nextTerrainGeographicMapCellPosition = geographicMapCellPositionFactory.getAt(geographicMapCellPosition.getColumn() - 1, geographicMapCellPosition.getRow())
            ElseIf JR.same(direction, DirectionFactory.getInstance().f_RIGHT) Then
                nextTerrainGeographicMapCellPosition = geographicMapCellPositionFactory.getAt(geographicMapCellPosition.getColumn() + 1, geographicMapCellPosition.getRow())
            End If
            Me.f_geographicMapBehavior.getCellTypeAt(geographicMapInterfaceArray, geographicMapCellTypeArray, nextTerrainGeographicMapCellPosition)
            Dim hasSolidBlock As Boolean = Me.hasSolidBlock(geographicMapInterfaceArray, geographicMapCellTypeArray)
            If Not (hasSolidBlock) Then
                Dim terrainEvent_ As TerrainEvent = TerrainEventCircularStaticPool.getInstance().getNext(Me.f_CLIFF)
                TerrainEventHandler.getInstance(layer).fireEvent(terrainEvent_)
            End If
        End If
        End Sub
    

        Public Overloads Overrides Sub terrainMove(ByVal layer As AllBinaryLayer, ByVal geographicMapInterfaceArray As BasicGeographicMap(), ByVal x As Integer, ByVal y As Integer)
        layer.moveDXY(x, y)
        End Sub
    End Class

End Namespace

