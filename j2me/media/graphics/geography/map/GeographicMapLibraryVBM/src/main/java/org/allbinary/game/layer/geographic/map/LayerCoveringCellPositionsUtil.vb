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

    Public Class LayerCoveringCellPositionsUtil
        Public f_cellPositionsUtil As CellPositionsUtil
        Public Shared f_instance As LayerCoveringCellPositionsUtil

        Shared Sub New()
            LayerCoveringCellPositionsUtil.f_instance = New LayerCoveringCellPositionsUtil()
        End Sub

        Public Sub New()
            Me.jfields_LayerCoveringCellPositionsUtil()
        End Sub

        Private Sub jfields_LayerCoveringCellPositionsUtil()
            Me.f_cellPositionsUtil = CellPositionsUtil.getInstance()
        End Sub
    

        Public Shared Overloads Function getInstance() As LayerCoveringCellPositionsUtil
        Return LayerCoveringCellPositionsUtil.f_instance
        End Function
    

        Public Overloads Function getAllXY(ByVal geographicMapInterface_ As BasicGeographicMap, ByVal layerInterface_ As AllBinaryLayer, ByVal x As Integer, ByVal y As Integer, ByVal reusableList As BasicArrayList) As BasicArrayList
        Dim topLeftGeographicMapCellPosition As GeographicMapCellPosition = geographicMapInterface_.getCellPositionAtXY(x, y)
        Return Me.getAll(geographicMapInterface_, topLeftGeographicMapCellPosition, layerInterface_, reusableList)
        End Function
    

        Public Overloads Function getAll(ByVal geographicMapInterface_ As BasicGeographicMap, ByVal topLeftGeographicMapCellPosition As GeographicMapCellPosition, ByVal layerInterface_ As AllBinaryLayer, ByVal reusableList As BasicArrayList) As BasicArrayList
        reusableList.clear()
        Dim columns As Integer = layerInterface_.getWidth() \ geographicMapInterface_.getAllBinaryTiledLayer().getCellWidth()
        Dim rows As Integer = layerInterface_.getHeight() \ geographicMapInterface_.getAllBinaryTiledLayer().getCellHeight()
        If columns = 0 Then
        columns = 1
        End If
        If rows = 0 Then
        rows = 1
        End If
        Return Me.f_cellPositionsUtil.getAll(geographicMapInterface_, topLeftGeographicMapCellPosition, columns, rows, reusableList)
        End Function
    End Class

End Namespace

