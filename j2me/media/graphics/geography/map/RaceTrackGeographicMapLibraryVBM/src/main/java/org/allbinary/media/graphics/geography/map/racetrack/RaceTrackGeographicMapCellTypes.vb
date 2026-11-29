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

    Public Class RaceTrackGeographicMapCellTypes
        Public f_BOTTOM_LEFT_TURN_ROAD_CELL_TYPE As RaceTrackGeographicMapCellType
        Public f_BOTTOM_RIGHT_TURN_ROAD_CELL_TYPE As RaceTrackGeographicMapCellType
        Public f_TOP_LEFT_TURN_ROAD_CELL_TYPE As RaceTrackGeographicMapCellType
        Public f_TOP_RIGHT_TURN_ROAD_CELL_TYPE As RaceTrackGeographicMapCellType
        Public f_HORIZONTAL_STRAIGHT_ROAD_CELL_TYPE As RaceTrackGeographicMapCellType
        Public f_VERTICAL_STRAIGHT_ROAD_CELL_TYPE As RaceTrackGeographicMapCellType
        Public f_START_LINE_ROAD_CELL_TYPE As RaceTrackGeographicMapCellType
        Public f_DEFAULT_FINISH_LINE_ROAD_CELL_TYPE As RaceTrackGeographicMapCellType
        Public Shared f_instance As RaceTrackGeographicMapCellTypes

        Shared Sub New()
            RaceTrackGeographicMapCellTypes.f_instance = New RaceTrackGeographicMapCellTypes()
        End Sub
    

        Public Shared Overloads Function getInstance() As RaceTrackGeographicMapCellTypes
        Return RaceTrackGeographicMapCellTypes.f_instance
        End Function
    

        Public Sub New()
        Me.f_BOTTOM_LEFT_TURN_ROAD_CELL_TYPE = New RaceTrackGeographicMapCellType("Bottom Left Turn", 1, 1, 0)
        Me.f_BOTTOM_RIGHT_TURN_ROAD_CELL_TYPE = New RaceTrackGeographicMapCellType("Bottom Right Turn", 2, 1, 0)
        Me.f_TOP_LEFT_TURN_ROAD_CELL_TYPE = New RaceTrackGeographicMapCellType("Top Left Turn", 3, 1, 0)
        Me.f_TOP_RIGHT_TURN_ROAD_CELL_TYPE = New RaceTrackGeographicMapCellType("Top Right Turne", 4, 1, 0)
        Me.f_HORIZONTAL_STRAIGHT_ROAD_CELL_TYPE = New RaceTrackGeographicMapCellType("Horizontal Straight", 5, 1, 0)
        Me.f_VERTICAL_STRAIGHT_ROAD_CELL_TYPE = New RaceTrackGeographicMapCellType("Vertical Straight", 6, 1, 0)
        Me.f_START_LINE_ROAD_CELL_TYPE = New RaceTrackGeographicMapCellType("Start Line", 7, 1, 0)
        Me.f_DEFAULT_FINISH_LINE_ROAD_CELL_TYPE = New RaceTrackGeographicMapCellType("Finish Line", 8, 1, 0)
        End Sub
    End Class

End Namespace

