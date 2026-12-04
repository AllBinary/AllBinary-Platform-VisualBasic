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

    Public Class RaceTrackGeographicMapCellTypeFactory
        Inherits GeographicMapCellTypeFactory
        Public f_EMPTY_CELL_TYPE As GeographicMapCellType
        Public f_EASY_CELL_TYPE As GeographicMapCellType
        Public f_BOTTOM_LEFT_TURN_ROAD_CELL_TYPE As RaceTrackGeographicMapCellType
        Public f_BOTTOM_RIGHT_TURN_ROAD_CELL_TYPE As RaceTrackGeographicMapCellType
        Public f_TOP_LEFT_TURN_ROAD_CELL_TYPE As RaceTrackGeographicMapCellType
        Public f_TOP_RIGHT_TURN_ROAD_CELL_TYPE As RaceTrackGeographicMapCellType
        Public f_HORIZONTAL_STRAIGHT_ROAD_CELL_TYPE As RaceTrackGeographicMapCellType
        Public f_VERTICAL_STRAIGHT_ROAD_CELL_TYPE As RaceTrackGeographicMapCellType
        Public f_START_LINE_ROAD_CELL_TYPE As RaceTrackGeographicMapCellType
        Public f_DEFAULT_FINISH_LINE_ROAD_CELL_TYPE As RaceTrackGeographicMapCellType
        Public f_FINISH_LINE_ROAD_CELL_TYPE As GeographicMapCellType
        Public Shared f_instanceC As RaceTrackGeographicMapCellTypeFactory

        Shared Sub New()
            RaceTrackGeographicMapCellTypeFactory.f_instanceC = New RaceTrackGeographicMapCellTypeFactory()
        End Sub

        Private Sub jfields_RaceTrackGeographicMapCellTypeFactory()
            Me.f_EMPTY_CELL_TYPE = New GeographicMapCellType(0, -1)
            Me.f_EASY_CELL_TYPE = Me.f_EMPTY_CELL_TYPE
            Me.f_FINISH_LINE_ROAD_CELL_TYPE = GeographicMapCellType.f_NULL_GEOGRAPHIC_MAP_CELL_TYPE
        End Sub
    

        Public Shared Overloads Function getInstance() As RaceTrackGeographicMapCellTypeFactory
        Return RaceTrackGeographicMapCellTypeFactory.f_instanceC
        End Function
    

        Public Sub New()
            Me.jfields_RaceTrackGeographicMapCellTypeFactory()
        Dim raceTrackGeographicMapCellTypes_ As RaceTrackGeographicMapCellTypes = RaceTrackGeographicMapCellTypes.getInstance()
        Me.f_BOTTOM_LEFT_TURN_ROAD_CELL_TYPE = raceTrackGeographicMapCellTypes_.f_BOTTOM_LEFT_TURN_ROAD_CELL_TYPE
        Me.f_BOTTOM_RIGHT_TURN_ROAD_CELL_TYPE = raceTrackGeographicMapCellTypes_.f_BOTTOM_RIGHT_TURN_ROAD_CELL_TYPE
        Me.f_TOP_LEFT_TURN_ROAD_CELL_TYPE = raceTrackGeographicMapCellTypes_.f_TOP_LEFT_TURN_ROAD_CELL_TYPE
        Me.f_TOP_RIGHT_TURN_ROAD_CELL_TYPE = raceTrackGeographicMapCellTypes_.f_TOP_RIGHT_TURN_ROAD_CELL_TYPE
        Me.f_HORIZONTAL_STRAIGHT_ROAD_CELL_TYPE = raceTrackGeographicMapCellTypes_.f_HORIZONTAL_STRAIGHT_ROAD_CELL_TYPE
        Me.f_VERTICAL_STRAIGHT_ROAD_CELL_TYPE = raceTrackGeographicMapCellTypes_.f_VERTICAL_STRAIGHT_ROAD_CELL_TYPE
        Me.f_START_LINE_ROAD_CELL_TYPE = raceTrackGeographicMapCellTypes_.f_START_LINE_ROAD_CELL_TYPE
        Me.f_DEFAULT_FINISH_LINE_ROAD_CELL_TYPE = raceTrackGeographicMapCellTypes_.f_DEFAULT_FINISH_LINE_ROAD_CELL_TYPE
        End Sub
    

        Public Overloads Overrides Function getStartType() As Integer
        Return Me.f_START_LINE_ROAD_CELL_TYPE.[getType]()
        End Function
    

        Public Overloads Overrides Function getEndType() As Integer
        Return Me.f_FINISH_LINE_ROAD_CELL_TYPE.[getType]()
        End Function
    

        Public Overloads Overrides Function getEmptyType() As Integer
        Return Me.f_EMPTY_CELL_TYPE.[getType]()
        End Function
    

        Public Overloads Overrides Function isPath(ByVal cellType As GeographicMapCellType) As Boolean
        If (Not JR.same(cellType, Me.f_EMPTY_CELL_TYPE)) AndAlso (Not JR.same(cellType, Me.f_EASY_CELL_TYPE)) Then
            Return True
        End If
        Return False
        End Function
    End Class

End Namespace

