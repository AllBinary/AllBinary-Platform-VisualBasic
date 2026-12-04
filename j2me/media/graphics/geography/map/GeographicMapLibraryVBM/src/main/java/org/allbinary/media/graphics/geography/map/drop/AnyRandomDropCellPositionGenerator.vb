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

    Public Class AnyRandomDropCellPositionGenerator
        Inherits BaseDropCellPositionGenerator
        Public f_list As BasicArrayList
        Public f_geographicMapInterface As Object

        Public Sub New()
            Me.jfields_AnyRandomDropCellPositionGenerator()
        End Sub

        Private Sub jfields_AnyRandomDropCellPositionGenerator()
            Me.f_list = New BasicArrayListD()
            Me.f_geographicMapInterface = NullUtil.getInstance().f_NULL_OBJECT
        End Sub
    

        Public Overloads Overrides Sub update(ByVal allBinaryGameLayerManager_ As AllBinaryGameLayerManager, ByVal geographicMapInterface_ As BasicGeographicMap)
        Me.f_geographicMapInterface = geographicMapInterface_
        Dim basicGeographicMapCellPositionFactory_ As BasicGeographicMapCellPositionFactory = geographicMapInterface_.getGeographicMapCellPositionFactory()
        Dim randomFactory As MyRandomFactory = MyRandomFactory.getInstance()
        Dim tiledLayer As AllBinaryTiledLayer = geographicMapInterface_.getAllBinaryTiledLayer()
        Dim total As Integer = tiledLayer.getColumns() * tiledLayer.getRows()
        Dim randomColumn As Integer = 0
        Dim randomRow As Integer = 0
        Dim geographicMapCellPosition_ As GeographicMapCellPosition = Nothing
        If True Then
        Dim index As Integer = total
        Do While (JR.preDec(index)) >= 0
            randomColumn = randomFactory.getAbsoluteNextInt(tiledLayer.getColumns())
            randomRow = randomFactory.getAbsoluteNextInt(tiledLayer.getRows())
            geographicMapCellPosition_ = basicGeographicMapCellPositionFactory_.getAt(randomColumn, randomRow)
            If Me.isDropAllowedAt(geographicMapCellPosition_) Then
                Me.f_list.add(geographicMapCellPosition_)
            End If
        jcontinue1:
        Loop
        End If
        jbreak1:
        End Sub
    

        Public Overloads Overrides Sub processTick(ByVal allBinaryLayerManager_ As AllBinaryLayerManager)
        End Sub
    End Class

End Namespace

