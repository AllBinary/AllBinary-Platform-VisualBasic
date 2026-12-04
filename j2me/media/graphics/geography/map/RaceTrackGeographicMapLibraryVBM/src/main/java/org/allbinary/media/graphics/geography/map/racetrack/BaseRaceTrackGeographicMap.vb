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

    Public Class BaseRaceTrackGeographicMap
        Inherits BasicGeographicMap
        Implements RaceTrackGeographicMapInterface
        Public f_logUtil As LogUtil
        Public f_raceTrackInfo As RaceTrackInfo
        Public f_raceTrackData As RaceTrackData
        Public f_miniGeographicMap As BasicGeographicMap

        Private Sub jfields_BaseRaceTrackGeographicMap()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New(ByVal raceTrackInfo_ As RaceTrackInfo, ByVal raceTrackData_ As RaceTrackData, ByVal tiledLayer As AllBinaryTiledLayer, ByVal miniGeographicMap As BasicGeographicMap, ByVal geographicMapCellPositionFactoryInterface_ As GeographicMapCellPositionFactoryInterface, ByVal geographicMapCellPositionBaseFactory_ As GeographicMapCellPositionBaseFactory, ByVal geographicMapCellTypeFactory_ As GeographicMapCellTypeFactory)
            MyBase.New(raceTrackInfo_.getId(), raceTrackInfo_.getName(), raceTrackData_.getCellTypeIdToGeographicMapCellTypeArray(), tiledLayer, raceTrackInfo_.getForegroundBasicColor(), raceTrackInfo_.getBackgroundBasicColor(), geographicMapCellPositionFactoryInterface_, geographicMapCellPositionBaseFactory_, geographicMapCellTypeFactory_)
            Me.jfields_BaseRaceTrackGeographicMap()
        
        Me.f_raceTrackInfo = raceTrackInfo_
        Me.f_raceTrackData = raceTrackData_
        Me.f_miniGeographicMap = miniGeographicMap
        Dim miniTiledLayer As AllBinaryTiledLayer = Me.f_miniGeographicMap.getAllBinaryTiledLayer()
        If miniTiledLayer.getColumns() <> Me.getGeographicMapCellPositionFactory().getColumns() Then
            Dim [error] As String = JR.toString(New StringMaker().append("RaceTrackMap has incorrect Mini Map columns: ").appendint(miniTiledLayer.getColumns()).append(" != ").appendint(Me.getGeographicMapCellPositionFactory().getColumns()))
            Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
            Me.f_logUtil.putF(commonStrings_.f_EXCEPTION, Me, commonStrings_.f_CONSTRUCTOR)
            Throw JR.toThrow(New JException([error]))
        End If
        If miniTiledLayer.getRows() <> Me.getGeographicMapCellPositionFactory().getRows() Then
            Dim [error] As String = "RaceTrackMap has incorrect Mini Map rows"
            Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
            Me.f_logUtil.putF(commonStrings_.f_EXCEPTION, Me, commonStrings_.f_CONSTRUCTOR)
            Throw JR.toThrow(New JException([error]))
        End If
        End Sub
    

        Public Overridable Overloads Function getRaceTrackInfo() As RaceTrackInfo
        Return Me.f_raceTrackInfo
        End Function
    

        Public Overridable Overloads Sub setRaceTrackInfo(ByVal aRaceTrackInfo As RaceTrackInfo)
        Me.f_raceTrackInfo = aRaceTrackInfo
        End Sub
    

        Public Overridable Overloads Sub setMiniBasicGeographicMap(ByVal miniBasicGeographicMap As BasicGeographicMap)
        Me.f_miniGeographicMap = miniBasicGeographicMap
        End Sub
    

        Public Overridable Overloads Function getMiniBasicGeographicMap() As BasicGeographicMap
        Return Me.f_miniGeographicMap
        End Function
    

        Public Overridable Overloads Function getRaceTrackData() As RaceTrackData
        Return Me.f_raceTrackData
        End Function
    

        Public Overridable Overloads Sub setRaceTrackData(ByVal raceTrackData_ As RaceTrackData)
        Me.f_raceTrackData = raceTrackData_
        End Sub
    

        Public Overloads Overrides Function getId() As Object
        Return MyBase.getId()
        End Function
    

        Public Overloads Overrides Function getName() As String
        Return MyBase.getName()
        End Function
    

        Public Overloads Overrides Sub reset()
        MyBase.reset()
        End Sub
    

        Public Overloads Overrides Function getAllBinaryTiledLayer() As AllBinaryTiledLayer
        Return MyBase.getAllBinaryTiledLayer()
        End Function
    

        Public Overloads Overrides Function getCellTypeFromMapCellTypeInt(ByVal cellTypeId As Integer) As Integer
        Return MyBase.getCellTypeFromMapCellTypeInt(cellTypeId)
        End Function
    

        Public Overloads Overrides Function getCellTypeAt(ByVal cellPosition_ As GeographicMapCellPosition) As GeographicMapCellType
        Return MyBase.getCellTypeAt(cellPosition_)
        End Function
    

        Public Overloads Overrides Function getForegroundBasicColor() As BasicColor
        Return MyBase.getForegroundBasicColor()
        End Function
    

        Public Overloads Overrides Function getBackgroundBasicColor() As BasicColor
        Return MyBase.getBackgroundBasicColor()
        End Function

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

