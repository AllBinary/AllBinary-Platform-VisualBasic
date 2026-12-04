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
    

        Public Overridable Overloads Function getInstance(ByVal raceTrackInfo_ As RaceTrackInfo, ByVal raceTrackData_ As RaceTrackData) As AllBinaryTiledLayer
        Dim allbinaryTiledLayer_ As AllBinaryTiledLayer = Nothing
        Dim tiledLayer_ As TiledLayer = New TiledLayerFactory().getInstance(raceTrackData_)
        allbinaryTiledLayer_ = New AllBinaryJ2METiledLayer(raceTrackData_.getId(), tiledLayer_, raceTrackData_.getMapArray(), BasicColorFactory.getInstance().f_RED.intValue())
        allbinaryTiledLayer_.setCells(raceTrackData_.getMapArray())
        Return allbinaryTiledLayer_
        End Function
    

        Public Overridable Overloads Function getMiniInstance(ByVal raceTrackData_ As RaceTrackData) As AllBinaryTiledLayer
        Dim smallIntegerSingletonFactory_ As SmallIntegerSingletonFactory = SmallIntegerSingletonFactory.getInstance()
        Dim tiledLayer_ As TiledLayer = New TiledLayerFactory().getMiniInstance(raceTrackData_)
        Dim allbinaryTiledLayer_ As AllBinaryTiledLayer = New AllBinaryJ2METiledLayer(smallIntegerSingletonFactory_.getAt((raceTrackData_.getId().intValue() + 100) + 1), tiledLayer_, raceTrackData_.getMapArray(), BasicColorFactory.getInstance().f_RED.intValue())
        allbinaryTiledLayer_.setCells(raceTrackData_.getMapArray())
        Return allbinaryTiledLayer_
        End Function

        Private Function jimpl_AllBinaryTiledLayerFactoryInterface_getInstance_1(ByVal jp0 As RaceTrackInfo, ByVal jp1 As RaceTrackData) As AllBinaryTiledLayer Implements AllBinaryTiledLayerFactoryInterface.getInstance
            Return Me.getInstance(jp0, jp1)
        End Function

        Private Function jimpl_AllBinaryTiledLayerFactoryInterface_getMiniInstance_2(ByVal jp0 As RaceTrackData) As AllBinaryTiledLayer Implements AllBinaryTiledLayerFactoryInterface.getMiniInstance
            Return Me.getMiniInstance(jp0)
        End Function
    End Class

End Namespace

