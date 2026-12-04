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

    Public Class LayerPartialCellPositionsUtil
        Public Shared f_instance As LayerPartialCellPositionsUtil

        Shared Sub New()
            LayerPartialCellPositionsUtil.f_instance = New LayerPartialCellPositionsUtil()
        End Sub

        Public Sub New()
        End Sub
    

        Public Overloads Function getAll(ByVal geographicMapInterface_ As BasicGeographicMap, ByVal layerInterface_ As AllBinaryLayer, ByVal reusableList As BasicArrayList) As BasicArrayList
        reusableList.clear()
        Dim topLeftGeographicMapCellPosition As GeographicMapCellPosition = geographicMapInterface_.getCellPositionAtXYNoThrow(layerInterface_.getXP(), layerInterface_.getYP())
        Dim topRightGeographicMapCellPosition As GeographicMapCellPosition = geographicMapInterface_.getCellPositionAtXYNoThrow(layerInterface_.getXP() + layerInterface_.getWidth(), layerInterface_.getYP())
        Dim bottomLeftGeographicMapCellPosition As GeographicMapCellPosition = geographicMapInterface_.getCellPositionAtXYNoThrow(layerInterface_.getXP(), layerInterface_.getYP() + layerInterface_.getHeight())
        Dim bottomRightGeographicMapCellPosition As GeographicMapCellPosition = geographicMapInterface_.getCellPositionAtXYNoThrow(layerInterface_.getXP() + layerInterface_.getWidth(), layerInterface_.getYP() + layerInterface_.getHeight())
        If Not JR.same(topLeftGeographicMapCellPosition, SimpleGeographicMapCellPositionFactory.f_NULL_GEOGRAPHIC_MAP_CELL_POSITION) Then
            reusableList.add(topLeftGeographicMapCellPosition)
        End If
        If (Not JR.same(topRightGeographicMapCellPosition, SimpleGeographicMapCellPositionFactory.f_NULL_GEOGRAPHIC_MAP_CELL_POSITION)) AndAlso (Not JR.same(topLeftGeographicMapCellPosition, topRightGeographicMapCellPosition)) Then
            reusableList.add(topRightGeographicMapCellPosition)
        End If
        If (Not JR.same(bottomLeftGeographicMapCellPosition, SimpleGeographicMapCellPositionFactory.f_NULL_GEOGRAPHIC_MAP_CELL_POSITION)) AndAlso (Not (reusableList.contains(bottomLeftGeographicMapCellPosition))) Then
            reusableList.add(bottomLeftGeographicMapCellPosition)
        End If
        If (Not JR.same(bottomRightGeographicMapCellPosition, SimpleGeographicMapCellPositionFactory.f_NULL_GEOGRAPHIC_MAP_CELL_POSITION)) AndAlso (Not (reusableList.contains(bottomRightGeographicMapCellPosition))) Then
            reusableList.add(bottomRightGeographicMapCellPosition)
        End If
        Return reusableList
        End Function
    

        Public Overloads Function getAllDXY(ByVal geographicMapInterface_ As BasicGeographicMap, ByVal layerInterface_ As AllBinaryLayer, ByVal dx As Integer, ByVal dy As Integer, ByVal reusableList As BasicArrayList) As BasicArrayList
        reusableList.clear()
        Dim topLeftGeographicMapCellPosition As GeographicMapCellPosition = geographicMapInterface_.getCellPositionAtXYNoThrow(layerInterface_.getXP() + dx, layerInterface_.getYP() + dy)
        Dim topRightGeographicMapCellPosition As GeographicMapCellPosition = geographicMapInterface_.getCellPositionAtXYNoThrow((layerInterface_.getXP() + layerInterface_.getWidth()) + dx, layerInterface_.getYP() + dy)
        Dim bottomLeftGeographicMapCellPosition As GeographicMapCellPosition = geographicMapInterface_.getCellPositionAtXYNoThrow(layerInterface_.getXP() + dx, (layerInterface_.getYP() + layerInterface_.getHeight()) + dy)
        Dim bottomRightGeographicMapCellPosition As GeographicMapCellPosition = geographicMapInterface_.getCellPositionAtXYNoThrow((layerInterface_.getXP() + layerInterface_.getWidth()) + dx, (layerInterface_.getYP() + layerInterface_.getHeight()) + dy)
        If Not JR.same(topLeftGeographicMapCellPosition, SimpleGeographicMapCellPositionFactory.f_NULL_GEOGRAPHIC_MAP_CELL_POSITION) Then
            reusableList.add(topLeftGeographicMapCellPosition)
        End If
        If (Not JR.same(topRightGeographicMapCellPosition, SimpleGeographicMapCellPositionFactory.f_NULL_GEOGRAPHIC_MAP_CELL_POSITION)) AndAlso (Not JR.same(topLeftGeographicMapCellPosition, topRightGeographicMapCellPosition)) Then
            reusableList.add(topRightGeographicMapCellPosition)
        End If
        If (Not JR.same(bottomLeftGeographicMapCellPosition, SimpleGeographicMapCellPositionFactory.f_NULL_GEOGRAPHIC_MAP_CELL_POSITION)) AndAlso (Not (reusableList.contains(bottomLeftGeographicMapCellPosition))) Then
            reusableList.add(bottomLeftGeographicMapCellPosition)
        End If
        If (Not JR.same(bottomRightGeographicMapCellPosition, SimpleGeographicMapCellPositionFactory.f_NULL_GEOGRAPHIC_MAP_CELL_POSITION)) AndAlso (Not (reusableList.contains(bottomRightGeographicMapCellPosition))) Then
            reusableList.add(bottomRightGeographicMapCellPosition)
        End If
        Return reusableList
        End Function
    

        Public Shared Overloads Function getInstance() As LayerPartialCellPositionsUtil
        Return LayerPartialCellPositionsUtil.f_instance
        End Function
    End Class

End Namespace

