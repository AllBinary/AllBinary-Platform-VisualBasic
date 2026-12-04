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

    Public Class CellPositionsUtil
        Public f_reusableSingleThreadedSurroundingList As BasicArrayList
        Public f_surroundArray As Integer()()
        Public Shared f_instance As CellPositionsUtil

        Shared Sub New()
            CellPositionsUtil.f_instance = New CellPositionsUtil()
        End Sub

        Public Sub New()
            Me.jfields_CellPositionsUtil()
        End Sub

        Private Sub jfields_CellPositionsUtil()
            Me.f_reusableSingleThreadedSurroundingList = New BasicArrayListS(8)
            Me.f_surroundArray = New Integer()() {New Integer() {-1, -1}, New Integer() {0, -1}, New Integer() {1, -1}, New Integer() {-1, 1}, New Integer() {0, 1}, New Integer() {1, 1}, New Integer() {1, 0}, New Integer() {-1, 0}}
        End Sub
    

        Public Shared Overloads Function getInstance() As CellPositionsUtil
        Return CellPositionsUtil.f_instance
        End Function
    

        Public Overloads Function getAll(ByVal geographicMapInterface_ As BasicGeographicMap, ByVal topRightGeographicMapCellPosition As GeographicMapCellPosition, ByVal columns As Integer, ByVal rows As Integer, ByVal reusableList As BasicArrayList) As BasicArrayList
        reusableList.clear()
        Dim geographicMapCellPositionFactory As BasicGeographicMapCellPositionFactory = geographicMapInterface_.getGeographicMapCellPositionFactory()
        Dim lastColumn As Integer = topRightGeographicMapCellPosition.getColumn() + columns
        Dim lastRow As Integer = topRightGeographicMapCellPosition.getRow() + rows
        If ((columns > 1) AndAlso (lastColumn > geographicMapInterface_.getAllBinaryTiledLayer().getColumns())) OrElse ((rows > 1) AndAlso (lastRow > geographicMapInterface_.getAllBinaryTiledLayer().getRows())) Then
            Return reusableList
        End If
        If True Then
        Dim rowIndex As Integer = 0
        Do While rowIndex < rows
            If True Then
            Dim columnIndex As Integer = 0
            Do While columnIndex < columns
                Dim geographicMapCellPosition_ As GeographicMapCellPosition = geographicMapCellPositionFactory.getAt(topRightGeographicMapCellPosition.getColumn() + columnIndex, topRightGeographicMapCellPosition.getRow() + rowIndex)
                reusableList.add(geographicMapCellPosition_)
            jcontinue2:
                columnIndex += 1
            Loop
            End If
            jbreak2:
        jcontinue1:
            rowIndex += 1
        Loop
        End If
        jbreak1:
        Return reusableList
        End Function
    

        Public Overloads Function getAllSurrounding(ByVal geographicMapInterface_ As BasicGeographicMap, ByVal occupyList As BasicArrayList, ByVal reusableList As BasicArrayList) As BasicArrayList
        reusableList.clear()
        If True Then
        Dim index As Integer = occupyList.size() - 1
        Do While index >= 0
            Dim layerGeographicMapCellPosition As GeographicMapCellPosition = CType(occupyList.[get](index), GeographicMapCellPosition)
            Dim surroundingGeographicMapCellPositionList As BasicArrayList = Me.getAllSurroundingAt(geographicMapInterface_, layerGeographicMapCellPosition, Me.f_reusableSingleThreadedSurroundingList)
            If True Then
            Dim index2 As Integer = surroundingGeographicMapCellPositionList.size() - 1
            Do While index2 >= 0
                Dim geographicMapCellPosition_ As GeographicMapCellPosition = CType(surroundingGeographicMapCellPositionList.[get](index2), GeographicMapCellPosition)
                If (Not (reusableList.contains(geographicMapCellPosition_))) AndAlso (Not (occupyList.contains(geographicMapCellPosition_))) Then
                    reusableList.add(geographicMapCellPosition_)
                End If
            jcontinue4:
                index2 -= 1
            Loop
            End If
            jbreak4:
        jcontinue3:
            index -= 1
        Loop
        End If
        jbreak3:
        Return reusableList
        End Function
    

        Public Overloads Function getAllSurroundingAt(ByVal geographicMapInterface_ As BasicGeographicMap, ByVal layerGeographicMapCellPosition As GeographicMapCellPosition, ByVal reusableSurroundingList As BasicArrayList) As BasicArrayList
        reusableSurroundingList.clear()
        Dim geographicMapCellPositionFactory As BasicGeographicMapCellPositionFactory = geographicMapInterface_.getGeographicMapCellPositionFactory()
        Dim tiledLayer As AllBinaryTiledLayer = geographicMapInterface_.getAllBinaryTiledLayer()
        Dim row As Integer = 0
        Dim column As Integer = 0
        If True Then
        Dim index As Integer = 0
        Do While index < 8
            column = layerGeographicMapCellPosition.getColumn() + Me.f_surroundArray(index)(0)
            row = layerGeographicMapCellPosition.getRow() + Me.f_surroundArray(index)(1)
            If tiledLayer.isOnTileLayer(column, row) Then
                Dim geographicMapCellPosition_ As GeographicMapCellPosition = geographicMapCellPositionFactory.getAt(column, row)
                reusableSurroundingList.add(geographicMapCellPosition_)
            End If
        jcontinue5:
            index += 1
        Loop
        End If
        jbreak5:
        Return reusableSurroundingList
        End Function
    End Class

End Namespace

