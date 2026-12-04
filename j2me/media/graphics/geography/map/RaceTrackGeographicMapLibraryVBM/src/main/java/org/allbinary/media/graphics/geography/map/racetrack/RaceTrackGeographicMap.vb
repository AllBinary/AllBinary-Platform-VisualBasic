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

    Public Class RaceTrackGeographicMap
        Inherits BaseRaceTrackGeographicMap
        Public f_customMapGenerator As CustomMapGeneratorBase
    

        Public Sub New(ByVal raceTrackInfo_ As RaceTrackInfo, ByVal raceTrackData_ As RaceTrackData, ByVal tiledLayerFactoryInterface As AllBinaryTiledLayerFactoryInterface, ByVal geographicMapCellPositionFactoryInterface_ As GeographicMapCellPositionFactoryInterface, ByVal geographicMapCellPositionBaseFactory_ As GeographicMapCellPositionBaseFactory, ByVal geographicMapCellTypeFactory_ As GeographicMapCellTypeFactory, ByVal customMapGeneratorBaseFactory_ As CustomMapGeneratorBaseFactory)
            MyBase.New(raceTrackInfo_, raceTrackData_, tiledLayerFactoryInterface.getInstance(raceTrackInfo_, raceTrackData_), New BasicGeographicMapFactory().getInstance(raceTrackInfo_, raceTrackData_, tiledLayerFactoryInterface, geographicMapCellPositionFactoryInterface_, geographicMapCellTypeFactory_), geographicMapCellPositionFactoryInterface_, geographicMapCellPositionBaseFactory_, geographicMapCellTypeFactory_)
        
        Me.f_customMapGenerator = customMapGeneratorBaseFactory_.create(Me)
        End Sub
    

        Public Overridable Overloads Function getCustomMapGenerator() As CustomMapGeneratorBase
        Return Me.f_customMapGenerator
        End Function
    

        Public Overridable Overloads Function isValid(ByVal geographicMapCellPosition_ As GeographicMapCellPosition) As Boolean
        Dim customMapArray As Integer()() = Me.f_customMapGenerator.getCustomMapArray()
        If geographicMapCellPosition_.getColumn() >= customMapArray(0).Length Then
            Dim stringBuffer As StringMaker = New StringMaker()
            stringBuffer.append("Column: ")
            stringBuffer.appendint(geographicMapCellPosition_.getColumn())
            stringBuffer.append(" not in: ")
            stringBuffer.appendint(customMapArray(0).Length)
            Me.f_logUtil.putF(JR.toString(stringBuffer), Me, Me.f_commonStrings.f_IS_VALID)
            If geographicMapCellPosition_.getColumn() = customMapArray(0).Length Then
                Return True
            Else
                Return False
            End If
        ElseIf geographicMapCellPosition_.getRow() > customMapArray.Length Then
            Dim stringBuffer As StringMaker = New StringMaker()
            stringBuffer.append("Row: ")
            stringBuffer.appendint(geographicMapCellPosition_.getRow())
            stringBuffer.append(" not in: ")
            stringBuffer.appendint(customMapArray.Length)
            Me.f_logUtil.putF(JR.toString(stringBuffer), Me, Me.f_commonStrings.f_IS_VALID)
            If geographicMapCellPosition_.getRow() = customMapArray.Length Then
                Return True
            Else
                Return False
            End If
        End If
        Return True
        End Function
    End Class

End Namespace

