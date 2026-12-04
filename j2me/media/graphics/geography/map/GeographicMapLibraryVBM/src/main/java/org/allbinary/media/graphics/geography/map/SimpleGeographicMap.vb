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

    Public Class SimpleGeographicMap
        Public f_commonStrings As CommonStrings
        Public f_id As Object
        Public f_name As String
        Public f_cellTypeIdToGeographicMapCellType As Integer()
        Public f_tiledLayer As AllBinaryTiledLayer
        Public f_foregroundBasicColor As BasicColor
        Public f_backgroundBasicColor As BasicColor
        Public f_geographicMapCellTypeFactory As GeographicMapCellTypeFactory

        Private Sub jfields_SimpleGeographicMap()
            Me.f_commonStrings = CommonStrings.getInstance()
            Me.f_foregroundBasicColor = BasicColorFactory.getInstance().f_NULL_COLOR
            Me.f_backgroundBasicColor = BasicColorFactory.getInstance().f_NULL_COLOR
            Me.f_geographicMapCellTypeFactory = GeographicMapCellTypeFactory.getInstance()
        End Sub
    

        Public Sub New(ByVal id_ As Object, ByVal name As String, ByVal cellTypeIdToGeographicMapCellType As Integer(), ByVal tiledLayer As AllBinaryTiledLayer, ByVal foregroundBasicColor As BasicColor, ByVal backgroundBasicColor As BasicColor)
            Me.jfields_SimpleGeographicMap()
        Me.f_id = id_
        Me.f_name = name
        Me.f_cellTypeIdToGeographicMapCellType = cellTypeIdToGeographicMapCellType
        Me.f_tiledLayer = tiledLayer
        Me.setBackgroundBasicColor(backgroundBasicColor)
        Me.setForegroundBasicColor(foregroundBasicColor)
        End Sub
    

        Public Overridable Overloads Function getId() As Object
        Return Me.f_id
        End Function
    

        Public Overridable Overloads Function getName() As String
        Return Me.f_name
        End Function
    

        Public Overridable Overloads Sub reset()
        End Sub
    

        Public Overridable Overloads Function getAllBinaryTiledLayer() As AllBinaryTiledLayer
        Return Me.f_tiledLayer
        End Function
    

        Public Overridable Overloads Function getCellTypeAt(ByVal cellPosition_ As GeographicMapCellPosition) As GeographicMapCellType
        Dim i_column As Integer = cellPosition_.getColumn()
        Dim i_row As Integer = cellPosition_.getRow()
        Dim cellTypeId As Integer = Me.f_tiledLayer.getCell(i_column, i_row)
        If cellTypeId < 0 Then
            cellTypeId = Me.f_tiledLayer.getAnimatedTile(cellTypeId)
        End If
        Return Me.f_geographicMapCellTypeFactory.[get](Me.f_cellTypeIdToGeographicMapCellType(cellTypeId))
        End Function
    

        Public Overridable Overloads Function getCellTypeFromMapCellTypeInt(ByVal cellTypeId As Integer) As Integer
        Return Me.f_cellTypeIdToGeographicMapCellType(cellTypeId)
        End Function
    

        Public Overridable Overloads Function getForegroundBasicColor() As BasicColor
        Return Me.f_foregroundBasicColor
        End Function
    

        Public Overloads Sub setForegroundBasicColor(ByVal foregroundBasicColor As BasicColor)
        Me.f_foregroundBasicColor = foregroundBasicColor
        End Sub
    

        Public Overridable Overloads Function getBackgroundBasicColor() As BasicColor
        Return Me.f_backgroundBasicColor
        End Function
    

        Public Overloads Sub setBackgroundBasicColor(ByVal backgroundBasicColor As BasicColor)
        Me.f_backgroundBasicColor = backgroundBasicColor
        End Sub
    End Class

End Namespace

