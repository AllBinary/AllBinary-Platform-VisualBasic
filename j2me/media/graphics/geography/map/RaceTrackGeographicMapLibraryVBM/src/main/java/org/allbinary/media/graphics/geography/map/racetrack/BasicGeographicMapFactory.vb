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

    Public Class BasicGeographicMapFactory

        Public Sub New()
        End Sub
    

        Public Overridable Overloads Function getInstance(ByVal raceTrackInfo As RaceTrackInfo, ByVal raceTrackData As RaceTrackData, ByVal tiledLayerFactoryInterface As AllBinaryTiledLayerFactoryInterface, ByVal geographicMapCellPositionFactoryInterface As GeographicMapCellPositionFactoryInterface, ByVal geographicMapCellTypeFactory As GeographicMapCellTypeFactory) As BasicGeographicMap
        Return New BasicGeographicMap(SmallIntegerSingletonFactory.getInstance().getAt((raceTrackInfo.getId().intValue() + 100) + 1), raceTrackInfo.getName(), raceTrackData.getCellTypeIdToGeographicMapCellTypeArray(), tiledLayerFactoryInterface.getMiniInstance(raceTrackData), BasicColorFactory.getInstance().f_CLEAR_COLOR, BasicColorFactory.getInstance().f_CLEAR_COLOR, geographicMapCellPositionFactoryInterface, New GeographicMapCellPositionBaseFactory(), geographicMapCellTypeFactory)
        End Function
    End Class

End Namespace

