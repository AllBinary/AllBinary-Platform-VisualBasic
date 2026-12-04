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

    Public Class RaceTrackData
        Public f_tileSetImage As Image
        Public f_miniTileSetImage As Image
        Public f_cellWidth As Integer
        Public f_cellHeight As Integer
        Public f_miniCellWidth As Integer
        Public f_miniCellHeight As Integer
        Public f_mapArray As Integer()()
        Public f_cellTypeIdToGeographicMapCellTypeArray As Integer()
        Public f_NO_OVER_PASSES_ARRAY As CellPosition()
        Public f_overPassGeographicMapCellPositionArray As CellPosition()
        Public f_id As Object

        Private Sub jfields_RaceTrackData()
            Me.f_tileSetImage = NullImage.f_NULL_IMAGE
            Me.f_miniTileSetImage = NullImage.f_NULL_IMAGE
            Me.f_cellWidth = 0
            Me.f_cellHeight = 0
            Me.f_miniCellWidth = 0
            Me.f_miniCellHeight = 0
            Me.f_mapArray = NullUtil.getInstance().f_NULL_INT_ARRAY_ARRAY
            Me.f_cellTypeIdToGeographicMapCellTypeArray = NullUtil.getInstance().f_NULL_INT_ARRAY
            Me.f_NO_OVER_PASSES_ARRAY = New CellPosition((0) - 1) {}
            Me.f_overPassGeographicMapCellPositionArray = Me.f_NO_OVER_PASSES_ARRAY
        End Sub
    

        Public Sub New(ByVal id_ As Object, ByVal cellWidth As Integer, ByVal cellHeight As Integer, ByVal miniCellWidth As Integer, ByVal miniCellHeight As Integer, ByVal cellTypeIdToGeographicMapCellTypeArray As Integer(), ByVal mapArray As Integer()())
            Me.jfields_RaceTrackData()
        Me.f_id = id_
        Me.f_cellWidth = cellWidth
        Me.f_cellHeight = cellHeight
        Me.f_miniCellWidth = miniCellWidth
        Me.f_miniCellHeight = miniCellHeight
        Me.f_mapArray = mapArray
        Me.f_cellTypeIdToGeographicMapCellTypeArray = cellTypeIdToGeographicMapCellTypeArray
        End Sub
    

        Public Overridable Overloads Sub setMapArray(ByVal mapArray As Integer()())
        Me.f_mapArray = mapArray
        End Sub
    

        Public Overridable Overloads Function getMapArray() As Integer()()
        Return Me.f_mapArray
        End Function
    

        Public Overridable Overloads Sub setCellTypeIdToGeographicMapCellTypeArray(ByVal cellTypeIdToGeographicMapCellTypeArray As Integer())
        Me.f_cellTypeIdToGeographicMapCellTypeArray = cellTypeIdToGeographicMapCellTypeArray
        End Sub
    

        Public Overridable Overloads Function getCellTypeIdToGeographicMapCellTypeArray() As Integer()
        Return Me.f_cellTypeIdToGeographicMapCellTypeArray
        End Function
    

        Public Overloads Sub setCellWidth(ByVal cellWidth As Integer)
        Me.f_cellWidth = cellWidth
        End Sub
    

        Public Overridable Overloads Function getCellWidth() As Integer
        Return Me.f_cellWidth
        End Function
    

        Public Overloads Sub setCellHeight(ByVal cellHeight As Integer)
        Me.f_cellHeight = cellHeight
        End Sub
    

        Public Overridable Overloads Function getCellHeight() As Integer
        Return Me.f_cellHeight
        End Function
    

        Public Overridable Overloads Function getOverPassGeographicMapCellPositionArray() As CellPosition()
        Return Me.f_overPassGeographicMapCellPositionArray
        End Function
    

        Public Overridable Overloads Sub setOverPassGeographicMapCellPositionArray(ByVal overPassGeographicMapCellPositionArray As CellPosition())
        Me.f_overPassGeographicMapCellPositionArray = overPassGeographicMapCellPositionArray
        End Sub
    

        Public Overridable Overloads Function getTileSetImage() As Image
        Return Me.f_tileSetImage
        End Function
    

        Public Overridable Overloads Sub setTileSetImage(ByVal tileSetImage As Image)
        Me.f_tileSetImage = tileSetImage
        End Sub
    

        Public Overridable Overloads Function getMiniTileSetImage() As Image
        Return Me.f_miniTileSetImage
        End Function
    

        Public Overridable Overloads Sub setMiniTileSetImage(ByVal miniTileSetImage As Image)
        Me.f_miniTileSetImage = miniTileSetImage
        End Sub
    

        Public Overridable Overloads Function getMiniCellWidth() As Integer
        Return Me.f_miniCellWidth
        End Function
    

        Public Overridable Overloads Sub setMiniCellWidth(ByVal miniCellWidth As Integer)
        Me.f_miniCellWidth = miniCellWidth
        End Sub
    

        Public Overridable Overloads Function getMiniCellHeight() As Integer
        Return Me.f_miniCellHeight
        End Function
    

        Public Overridable Overloads Sub setMiniCellHeight(ByVal miniCellHeight As Integer)
        Me.f_miniCellHeight = miniCellHeight
        End Sub
    

        Public Overridable Overloads Sub setId(ByVal id_ As Object)
        Me.f_id = id_
        End Sub
    

        Public Overridable Overloads Function getId() As Object
        Return Me.f_id
        End Function
    End Class

End Namespace

