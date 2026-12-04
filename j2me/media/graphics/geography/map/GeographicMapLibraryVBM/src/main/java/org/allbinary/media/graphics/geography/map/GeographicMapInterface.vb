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

    Public Interface GeographicMapInterface
        Overloads Function getId() As Object
        Overloads Function getName() As String
        Overloads Sub reset()
        Overloads Function getAllBinaryTiledLayer() As AllBinaryTiledLayer
        Overloads Function getCellPositionsAt(ByVal layer_ As Layer, ByVal currentCellPositionArray As GeographicMapCellPosition()(), ByVal cellPositionArray As GeographicMapCellPosition()()) As Boolean
        Overloads Function getCellPositionAtXY(ByVal x As Integer, ByVal y As Integer) As GeographicMapCellPosition
        Overloads Function getCellPositionAtXYNoThrow(ByVal x As Integer, ByVal y As Integer) As GeographicMapCellPosition
        Overloads Function getCellTypeFromMapCellTypeInt(ByVal cellTypeId As Integer) As Integer
        Overloads Function getCellTypeAtXY(ByVal x As Integer, ByVal y As Integer) As GeographicMapCellType
        Overloads Function getCellTypeAt(ByVal geographicMapCellPosition_ As GeographicMapCellPosition) As GeographicMapCellType
        Overloads Function getGeographicMapCellPositionFactory() As BasicGeographicMapCellPositionFactory
        Overloads Function getGeographicMapCellPositionFactoryInterface() As GeographicMapCellPositionFactoryInterface
        Overloads Function getForegroundBasicColor() As BasicColor
        Overloads Function getBackgroundBasicColor() As BasicColor
    End Interface

End Namespace

