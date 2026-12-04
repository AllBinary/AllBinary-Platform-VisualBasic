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

    Public Class RaceTrackRandomDropCellPositionGenerator
        Inherits RaceTrackDropCellPositionGenerator
        Public f_myRandomFactory As MyRandomFactory
        Public f_cellsPerRowOrColumn As Integer
        Public f_totalCells As Integer
        Public f_rowArray As Integer()
        Public f_columnArray As Integer()
        Public f_cellWidth As Integer
        Public f_cellHeight As Integer
        Public Shared f_SINGLETON As RaceTrackRandomDropCellPositionGenerator

        Shared Sub New()
            RaceTrackRandomDropCellPositionGenerator.f_SINGLETON = New RaceTrackRandomDropCellPositionGenerator()
        End Sub

        Private Sub jfields_RaceTrackRandomDropCellPositionGenerator()
            Me.f_myRandomFactory = MyRandomFactory.getInstance()
            Me.f_cellsPerRowOrColumn = 3
            Me.f_totalCells = Me.f_cellsPerRowOrColumn * Me.f_cellsPerRowOrColumn
            Me.f_rowArray = New Integer() {0, 1, 2, 0, 1, 2, 0, 1, 2}
            Me.f_columnArray = New Integer() {0, 0, 0, 1, 1, 1, 2, 2, 2}
        End Sub
    

        Public Shared Overloads Function getInstance() As RaceTrackRandomDropCellPositionGenerator
        Return RaceTrackRandomDropCellPositionGenerator.f_SINGLETON
        End Function
    

        Public Sub New()
            Me.jfields_RaceTrackRandomDropCellPositionGenerator()
        End Sub
    

        Public Overloads Overrides Sub update(ByVal allBinaryGameLayerManager_ As AllBinaryGameLayerManager, ByVal geographicMapInterface_ As BasicGeographicMap)
        MyBase.update(allBinaryGameLayerManager_, geographicMapInterface_)
        Dim tiledLayer As AllBinaryTiledLayer = geographicMapInterface_.getAllBinaryTiledLayer()
        Me.f_cellWidth = tiledLayer.getCellWidth() \ Me.f_cellsPerRowOrColumn
        Me.f_cellHeight = tiledLayer.getCellHeight() \ Me.f_cellsPerRowOrColumn
        End Sub
    

        Public Overloads Overrides Sub drop(ByVal allBinaryLayerManager_ As AllBinaryLayerManager, ByVal index As Integer)
        Dim geographicMapCellPosition_ As GeographicMapCellPosition = CType(Me.f_list.[get](index), GeographicMapCellPosition)
        Dim point As GPoint = geographicMapCellPosition_.getPoint()
        Dim randomCell As Integer = Me.f_myRandomFactory.getAbsoluteNextInt(Me.f_totalCells)
        Dim row As Integer = Me.f_rowArray(randomCell)
        Dim column As Integer = Me.f_columnArray(randomCell)
        Dim x As Integer = point.getX() + (row * Me.f_cellWidth)
        Dim y As Integer = point.getY() + (column * Me.f_cellHeight)
        Dim pickedUpLayerInterfaceFactory As PickedUpLayerInterfaceFactoryInterface = DropLayerFactory.getInstance().getRandomInstance()
        Dim tiledLayer As AllBinaryTiledLayer = Me.f_raceTrackGeographicMap.getAllBinaryTiledLayer()
        Dim pickupLayer_ As RaceTrackPickupLayer = CType(PickupLayerCircularStaticPool.getInstance().getInstanceXYZ(pickedUpLayerInterfaceFactory, x, y, tiledLayer.getZP() + 3), RaceTrackPickupLayer)
        pickupLayer_.setTiledLayer(tiledLayer)
        allBinaryLayerManager_.append(pickupLayer_)
        End Sub
    End Class

End Namespace

