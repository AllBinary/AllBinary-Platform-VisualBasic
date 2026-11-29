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

    Public Class AllBinaryTiledLayerFactory
        Implements AllBinaryTiledLayerFactoryInterface

        Public Sub New()
        End Sub
    

        Public Overridable Overloads Function getInstance(ByVal raceTrackInfo As RaceTrackInfo, ByVal raceTrackData As RaceTrackData) As AllBinaryTiledLayer
        Dim allbinaryTiledLayer As AllBinaryTiledLayer = Nothing
        Dim tiledLayer As TiledLayer = New TiledLayerFactory().getInstance(raceTrackData)
        allbinaryTiledLayer = New AllBinaryJ2METiledLayer(raceTrackData.getId(), tiledLayer, raceTrackData.getMapArray(), BasicColorFactory.getInstance().f_RED.intValue())
        allbinaryTiledLayer.setCells(raceTrackData.getMapArray())
        Return allbinaryTiledLayer
        End Function
    

        Public Overridable Overloads Function getMiniInstance(ByVal raceTrackData As RaceTrackData) As AllBinaryTiledLayer
        Dim smallIntegerSingletonFactory As SmallIntegerSingletonFactory = SmallIntegerSingletonFactory.getInstance()
        Dim tiledLayer As TiledLayer = New TiledLayerFactory().getMiniInstance(raceTrackData)
        Dim allbinaryTiledLayer As AllBinaryTiledLayer = New AllBinaryJ2METiledLayer(smallIntegerSingletonFactory.getAt((raceTrackData.getId().intValue() + 100) + 1), tiledLayer, raceTrackData.getMapArray(), BasicColorFactory.getInstance().f_RED.intValue())
        allbinaryTiledLayer.setCells(raceTrackData.getMapArray())
        Return allbinaryTiledLayer
        End Function

        Private Function jimpl_AllBinaryTiledLayerFactoryInterface_getInstance_1(ByVal jp0 As RaceTrackInfo, ByVal jp1 As RaceTrackData) As AllBinaryTiledLayer Implements AllBinaryTiledLayerFactoryInterface.getInstance
            Return Me.getInstance(jp0, jp1)
        End Function

        Private Function jimpl_AllBinaryTiledLayerFactoryInterface_getMiniInstance_2(ByVal jp0 As RaceTrackData) As AllBinaryTiledLayer Implements AllBinaryTiledLayerFactoryInterface.getMiniInstance
            Return Me.getMiniInstance(jp0)
        End Function
    End Class

End Namespace

