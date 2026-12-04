' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2025 AllBinary 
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

    Public Class NullRaceTrackGeographicMap
        Implements RaceTrackGeographicMapInterface
        Public Shared f_NULL_RACE_TRACK_GEOGRAPHIC_MAP As NullRaceTrackGeographicMap

        Shared Sub New()
            NullRaceTrackGeographicMap.f_NULL_RACE_TRACK_GEOGRAPHIC_MAP = New NullRaceTrackGeographicMap()
        End Sub

        Public Sub New()
        End Sub
    

        Public Overridable Overloads Function getId() As Object
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Function getName() As String
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Sub reset()
        Throw JR.toThrow(New JRuntimeException())
        End Sub
    

        Public Overridable Overloads Function getAllBinaryTiledLayer() As AllBinaryTiledLayer
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Function getCellPositionsAt(ByVal layer_ As Layer, ByVal currentCellPositionArray As GeographicMapCellPosition()(), ByVal cellPositionArray As GeographicMapCellPosition()()) As Boolean
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Function getCellPositionAtXY(ByVal x As Integer, ByVal y As Integer) As GeographicMapCellPosition
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Function getCellPositionAtXYNoThrow(ByVal x As Integer, ByVal y As Integer) As GeographicMapCellPosition
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Function getCellTypeFromMapCellTypeInt(ByVal cellTypeId As Integer) As Integer
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Function getCellTypeAtXY(ByVal x As Integer, ByVal y As Integer) As GeographicMapCellType
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Function getCellTypeAt(ByVal geographicMapCellPosition_ As GeographicMapCellPosition) As GeographicMapCellType
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Function getGeographicMapCellPositionFactory() As BasicGeographicMapCellPositionFactory
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Function getGeographicMapCellPositionFactoryInterface() As GeographicMapCellPositionFactoryInterface
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Function getForegroundBasicColor() As BasicColor
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Function getBackgroundBasicColor() As BasicColor
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Function getRaceTrackInfo() As RaceTrackInfo
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Sub setRaceTrackInfo(ByVal aRaceTrackInfo As RaceTrackInfo)
        Throw JR.toThrow(New JRuntimeException())
        End Sub
    

        Public Overridable Overloads Function getRaceTrackData() As RaceTrackData
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Sub setRaceTrackData(ByVal raceTrackData_ As RaceTrackData)
        Throw JR.toThrow(New JRuntimeException())
        End Sub

        Private Function jimpl_RaceTrackGeographicMapInterface_getRaceTrackInfo_1() As RaceTrackInfo Implements RaceTrackGeographicMapInterface.getRaceTrackInfo
            Return Me.getRaceTrackInfo()
        End Function

        Private Sub jimpl_RaceTrackGeographicMapInterface_setRaceTrackInfo_2(ByVal jp0 As RaceTrackInfo) Implements RaceTrackGeographicMapInterface.setRaceTrackInfo
            Me.setRaceTrackInfo(jp0)
        End Sub

        Private Function jimpl_RaceTrackGeographicMapInterface_getRaceTrackData_3() As RaceTrackData Implements RaceTrackGeographicMapInterface.getRaceTrackData
            Return Me.getRaceTrackData()
        End Function

        Private Sub jimpl_RaceTrackGeographicMapInterface_setRaceTrackData_4(ByVal jp0 As RaceTrackData) Implements RaceTrackGeographicMapInterface.setRaceTrackData
            Me.setRaceTrackData(jp0)
        End Sub

        Private Function jimpl_GeographicMapInterface_getId_1() As Object Implements GeographicMapInterface.getId
            Return Me.getId()
        End Function

        Private Function jimpl_GeographicMapInterface_getName_2() As String Implements GeographicMapInterface.getName
            Return Me.getName()
        End Function

        Private Sub jimpl_GeographicMapInterface_reset_3() Implements GeographicMapInterface.reset
            Me.reset()
        End Sub

        Private Function jimpl_GeographicMapInterface_getAllBinaryTiledLayer_4() As AllBinaryTiledLayer Implements GeographicMapInterface.getAllBinaryTiledLayer
            Return Me.getAllBinaryTiledLayer()
        End Function

        Private Function jimpl_GeographicMapInterface_getCellPositionsAt_5(ByVal jp0 As Layer, ByVal jp1 As GeographicMapCellPosition()(), ByVal jp2 As GeographicMapCellPosition()()) As Boolean Implements GeographicMapInterface.getCellPositionsAt
            Return Me.getCellPositionsAt(jp0, jp1, jp2)
        End Function

        Private Function jimpl_GeographicMapInterface_getCellPositionAtXY_6(ByVal jp0 As Integer, ByVal jp1 As Integer) As GeographicMapCellPosition Implements GeographicMapInterface.getCellPositionAtXY
            Return Me.getCellPositionAtXY(jp0, jp1)
        End Function

        Private Function jimpl_GeographicMapInterface_getCellPositionAtXYNoThrow_7(ByVal jp0 As Integer, ByVal jp1 As Integer) As GeographicMapCellPosition Implements GeographicMapInterface.getCellPositionAtXYNoThrow
            Return Me.getCellPositionAtXYNoThrow(jp0, jp1)
        End Function

        Private Function jimpl_GeographicMapInterface_getCellTypeFromMapCellTypeInt_8(ByVal jp0 As Integer) As Integer Implements GeographicMapInterface.getCellTypeFromMapCellTypeInt
            Return Me.getCellTypeFromMapCellTypeInt(jp0)
        End Function

        Private Function jimpl_GeographicMapInterface_getCellTypeAtXY_9(ByVal jp0 As Integer, ByVal jp1 As Integer) As GeographicMapCellType Implements GeographicMapInterface.getCellTypeAtXY
            Return Me.getCellTypeAtXY(jp0, jp1)
        End Function

        Private Function jimpl_GeographicMapInterface_getCellTypeAt_10(ByVal jp0 As GeographicMapCellPosition) As GeographicMapCellType Implements GeographicMapInterface.getCellTypeAt
            Return Me.getCellTypeAt(jp0)
        End Function

        Private Function jimpl_GeographicMapInterface_getGeographicMapCellPositionFactory_11() As BasicGeographicMapCellPositionFactory Implements GeographicMapInterface.getGeographicMapCellPositionFactory
            Return Me.getGeographicMapCellPositionFactory()
        End Function

        Private Function jimpl_GeographicMapInterface_getGeographicMapCellPositionFactoryInterface_12() As GeographicMapCellPositionFactoryInterface Implements GeographicMapInterface.getGeographicMapCellPositionFactoryInterface
            Return Me.getGeographicMapCellPositionFactoryInterface()
        End Function

        Private Function jimpl_GeographicMapInterface_getForegroundBasicColor_13() As BasicColor Implements GeographicMapInterface.getForegroundBasicColor
            Return Me.getForegroundBasicColor()
        End Function

        Private Function jimpl_GeographicMapInterface_getBackgroundBasicColor_14() As BasicColor Implements GeographicMapInterface.getBackgroundBasicColor
            Return Me.getBackgroundBasicColor()
        End Function
    End Class

End Namespace

