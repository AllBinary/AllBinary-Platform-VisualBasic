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
    

        Public Overridable Overloads Function getInstance(ByVal raceTrackInfo_ As RaceTrackInfo, ByVal raceTrackData_ As RaceTrackData, ByVal tiledLayerFactoryInterface As AllBinaryTiledLayerFactoryInterface, ByVal geographicMapCellPositionFactoryInterface_ As GeographicMapCellPositionFactoryInterface, ByVal geographicMapCellTypeFactory_ As GeographicMapCellTypeFactory) As BasicGeographicMap
        Return New BasicGeographicMap(SmallIntegerSingletonFactory.getInstance().getAt((raceTrackInfo_.getId().intValue() + 100) + 1), raceTrackInfo_.getName(), raceTrackData_.getCellTypeIdToGeographicMapCellTypeArray(), tiledLayerFactoryInterface.getMiniInstance(raceTrackData_), BasicColorFactory.getInstance().f_CLEAR_COLOR, BasicColorFactory.getInstance().f_CLEAR_COLOR, geographicMapCellPositionFactoryInterface_, New GeographicMapCellPositionBaseFactory(), geographicMapCellTypeFactory_)
        End Function
    End Class

End Namespace

