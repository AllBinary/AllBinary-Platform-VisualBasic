' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2003 AllBinary 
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

    Public Class GeographicMapCellPositionArea
        Inherits GeographicMapCellPositionAreaBase
        Public f_cellPositionsUtil As CellPositionsUtil
        Public f_layerCoveringCellPositionsUtil As LayerCoveringCellPositionsUtil
        Public f_reusableOccupyingGeographicMapCellPositionList As BasicArrayList
        Public f_reusableSurroundingGeographicMapCellPositionList As BasicArrayList
        Public f_surroundingCircularIndexUtil As CircularIndexUtil
        Public f_layerInterface As AllBinaryLayer
        Public f_LIST As BasicArrayList
        Public f_occupyingGeographicMapCellPositionList As BasicArrayList
        Public f_surroundingGeographicMapCellPositionList As BasicArrayList

        Private Sub jfields_GeographicMapCellPositionArea()
            Me.f_cellPositionsUtil = CellPositionsUtil.getInstance()
            Me.f_layerCoveringCellPositionsUtil = LayerCoveringCellPositionsUtil.getInstance()
            Me.f_reusableOccupyingGeographicMapCellPositionList = New BasicArrayListS(4)
            Me.f_reusableSurroundingGeographicMapCellPositionList = New BasicArrayListS(12)
            Me.f_surroundingCircularIndexUtil = CircularIndexUtil.createInstance(0)
            Me.f_LIST = BasicArrayListUtil.getInstance().getImmutableInstance()
            Me.f_occupyingGeographicMapCellPositionList = Me.f_LIST
            Me.f_surroundingGeographicMapCellPositionList = Me.f_LIST
        End Sub
    

        Public Sub New(ByVal layerInterface_ As AllBinaryLayer)
            Me.jfields_GeographicMapCellPositionArea()
        Me.f_layerInterface = layerInterface_
        End Sub
    

        Public Overloads Overrides Sub update(ByVal geographicMapInterface_ As BasicGeographicMap)
        Me.f_occupyingGeographicMapCellPositionList = Me.f_layerCoveringCellPositionsUtil.getAllXY(geographicMapInterface_, Me.f_layerInterface, Me.f_layerInterface.getXP(), Me.f_layerInterface.getYP(), Me.f_reusableOccupyingGeographicMapCellPositionList)
        Me.f_surroundingGeographicMapCellPositionList = Me.f_cellPositionsUtil.getAllSurrounding(geographicMapInterface_, Me.f_occupyingGeographicMapCellPositionList, Me.f_reusableSurroundingGeographicMapCellPositionList)
        Me.f_surroundingCircularIndexUtil.setSize(Me.f_surroundingGeographicMapCellPositionList.size())
        End Sub
    

        Public Overloads Overrides Function getOccupyingGeographicMapCellPositionList() As BasicArrayList
        Return Me.f_occupyingGeographicMapCellPositionList
        End Function
    

        Public Overloads Overrides Function getSurroundingGeographicMapCellPositionList() As BasicArrayList
        Return Me.f_surroundingGeographicMapCellPositionList
        End Function
    

        Public Overloads Overrides Function getNextSurroundingGeographicMapCellPosition() As GeographicMapCellPosition
        Dim geographicMapCellPosition_ As GeographicMapCellPosition = CType(Me.f_surroundingGeographicMapCellPositionList.[get](Me.f_surroundingCircularIndexUtil.getIndex()), GeographicMapCellPosition)
        Me.f_surroundingCircularIndexUtil.[next]()
        Return geographicMapCellPosition_
        End Function
    End Class

End Namespace

