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

    Public Class CustomMapGenerator
        Inherits CustomMapGeneratorBase
        Public f_customMapArray As Integer()()
        Public f_raceTrackGeographicMap As RaceTrackGeographicMap
        Public f_geographicMapCellTypeFactory As GeographicMapCellTypeFactory
        Public f_dropCellPositionHistory As DropCellPositionHistory

        Private Sub jfields_CustomMapGenerator()
            Me.f_dropCellPositionHistory = DropCellPositionHistory.getInstance()
        End Sub
    

        Public Sub New(ByVal raceTrackGeographicMap_ As RaceTrackGeographicMap)
            Me.jfields_CustomMapGenerator()
        Me.f_raceTrackGeographicMap = raceTrackGeographicMap_
        Me.f_geographicMapCellTypeFactory = Me.f_raceTrackGeographicMap.getGeographicMapCellTypeFactory()
        Dim mapArray As Integer()() = raceTrackGeographicMap_.getRaceTrackData().getMapArray()
        Dim size2 As Integer = mapArray(0).Length
        Me.f_customMapArray = JR.newArray2(Of Integer)(mapArray.Length, size2)
        If (mapArray.Length <> Me.f_customMapArray.Length) OrElse (mapArray(0).Length <> Me.f_customMapArray(0).Length) Then
            Throw JR.toThrow(New JException("Array Incorrect"))
        End If
        End Sub
    

        Public Overloads Overrides Sub copyMapIntoCustomMap()
        Dim mapArray As Integer()() = Me.f_raceTrackGeographicMap.getRaceTrackData().getMapArray()
        Dim startIndex2 As Integer = mapArray(0).Length - 1
        If True Then
        Dim index As Integer = mapArray.Length - 1
        Do While index >= 0
            If True Then
            Dim index2 As Integer = startIndex2
            Do While index2 >= 0
                Me.f_customMapArray(index)(index2) = Me.getCustomType(index2, index, mapArray(index)(index2))
            jcontinue2:
                index2 -= 1
            Loop
            End If
            jbreak2:
        jcontinue1:
            index -= 1
        Loop
        End If
        jbreak1:
        End Sub
    

        Public Overloads Overrides Function getCustomType(ByVal column As Integer, ByVal row As Integer, ByVal currentType As Integer) As Integer
        Dim emptyType As Integer = Me.f_geographicMapCellTypeFactory.getEmptyType()
        Dim geographicMapCellPositionFactory As BasicGeographicMapCellPositionFactory = Me.f_raceTrackGeographicMap.getGeographicMapCellPositionFactory()
        Dim cellPosition_ As CellPosition = geographicMapCellPositionFactory.getAt(column, row)
        If Me.f_dropCellPositionHistory.isCellPositionWithDrop(cellPosition_) Then
            Dim layer_ As AllBinaryLayer = Me.f_dropCellPositionHistory.getLayerInterface(cellPosition_)
            If JR.same(layer_, AllBinaryLayer.f_NULL_ALLBINARY_LAYER) Then
                Return emptyType
            End If
            Dim rtsLayer_ As AdvancedRTSGameLayer = CType(layer_, AdvancedRTSGameLayer)
            If Not ((rtsLayer_.[getType]() = WaypointLayer.getStaticType())) Then
                Return emptyType
            End If
        End If
        Return currentType
        End Function
    

        Public Overloads Overrides Function getCustomMapArray() As Integer()()
        Return Me.f_customMapArray
        End Function
    End Class

End Namespace

