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

    Public Class TiledLayerFactory

        Public Sub New()
        End Sub
    

        Public Overridable Overloads Function getInstance(ByVal raceTrackData_ As RaceTrackData) As TiledLayer
        Dim mapArray As Integer()() = raceTrackData_.getMapArray()
        Return New TiledLayer(mapArray(0).Length, mapArray.Length, raceTrackData_.getTileSetImage(), raceTrackData_.getCellWidth(), raceTrackData_.getCellHeight())
        End Function
    

        Public Overridable Overloads Function getMiniInstance(ByVal raceTrackData_ As RaceTrackData) As TiledLayer
        Dim mapArray As Integer()() = raceTrackData_.getMapArray()
        Return New TiledLayer(mapArray(0).Length, mapArray.Length, raceTrackData_.getMiniTileSetImage(), raceTrackData_.getMiniCellWidth(), raceTrackData_.getMiniCellHeight())
        End Function
    End Class

End Namespace

