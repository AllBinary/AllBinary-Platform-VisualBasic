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

    Public Class EmptyRaceRaceTrackGeographicMapCellTypeFactory
        Inherits RaceTrackGeographicMapCellTypeFactory
        Public Shared f_instanceC As EmptyRaceRaceTrackGeographicMapCellTypeFactory

        Shared Sub New()
            EmptyRaceRaceTrackGeographicMapCellTypeFactory.f_instanceC = New EmptyRaceRaceTrackGeographicMapCellTypeFactory()
        End Sub
    

        Public Shared Overloads Function getInstance() As EmptyRaceRaceTrackGeographicMapCellTypeFactory
        Return EmptyRaceRaceTrackGeographicMapCellTypeFactory.f_instanceC
        End Function
    

        Public Sub New()
        Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
        Me.f_EMPTY_CELL_TYPE = New RaceTrackGeographicMapCellType(commonStrings_.f_EMPTY, 0, PathFindingNodeCostInfoData.getInstance().f_MAX_NODE_COST, 1)
        Me.f_EASY_CELL_TYPE = New RaceTrackGeographicMapCellType("Easy", 19, 1, 0)
        Me.f_FINISH_LINE_ROAD_CELL_TYPE = Me.f_DEFAULT_FINISH_LINE_ROAD_CELL_TYPE
        End Sub
    End Class

End Namespace

