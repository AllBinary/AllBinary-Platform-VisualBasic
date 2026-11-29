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

    Public Class CloseLoopRaceTrackGeographicMapCellTypeFactory
        Inherits RaceTrackGeographicMapCellTypeFactory
        Public Shared f_instanceC As CloseLoopRaceTrackGeographicMapCellTypeFactory

        Shared Sub New()
            CloseLoopRaceTrackGeographicMapCellTypeFactory.f_instanceC = New CloseLoopRaceTrackGeographicMapCellTypeFactory()
        End Sub
    

        Public Shared Overloads Function getInstance() As CloseLoopRaceTrackGeographicMapCellTypeFactory
        Return CloseLoopRaceTrackGeographicMapCellTypeFactory.f_instanceC
        End Function
    

        Public Sub New()
        Me.f_EMPTY_CELL_TYPE = EmptyRaceRaceTrackGeographicMapCellTypeFactory.getInstance().f_EMPTY_CELL_TYPE
        Me.f_EASY_CELL_TYPE = Me.f_EMPTY_CELL_TYPE
        Me.f_FINISH_LINE_ROAD_CELL_TYPE = Me.f_START_LINE_ROAD_CELL_TYPE
        End Sub
    End Class

End Namespace

