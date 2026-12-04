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

    Public Class BasicGeographicMap
        Inherits SimpleGeographicMap
        Implements GeographicMapInterface
        Public f_mathUtil As MathUtil
        Public f_geographicMapCellPositionFactory As BasicGeographicMapCellPositionFactory
        Public f_geographicMapCellPositionFactoryInterface As GeographicMapCellPositionFactoryInterface
        Public f_geographicMapCellTypeFactory As GeographicMapCellTypeFactory
        Public Shared f_NULL_BASIC_GEOGRAPHIC_MAP_ARRAY As BasicGeographicMap()

        Shared Sub New()
            BasicGeographicMap.f_NULL_BASIC_GEOGRAPHIC_MAP_ARRAY = New BasicGeographicMap((0) - 1) {}
        End Sub

        Private Sub jfields_BasicGeographicMap()
            Me.f_mathUtil = MathUtil.getInstance()
        End Sub
    

        Public Sub New(ByVal id_ As Object, ByVal name As String, ByVal cellTypeIdToGeographicMapCellType As Integer(), ByVal tiledLayer As AllBinaryTiledLayer, ByVal foregroundBasicColor As BasicColor, ByVal backgroundBasicColor As BasicColor, ByVal geographicMapCellPositionFactoryInterface_ As GeographicMapCellPositionFactoryInterface, ByVal geographicMapCellPositionBaseFactory_ As GeographicMapCellPositionBaseFactory, ByVal geographicMapCellTypeFactory_ As GeographicMapCellTypeFactory)
            MyBase.New(id_, name, cellTypeIdToGeographicMapCellType, tiledLayer, foregroundBasicColor, backgroundBasicColor)
            Me.jfields_BasicGeographicMap()
        
        Me.f_geographicMapCellPositionFactoryInterface = geographicMapCellPositionFactoryInterface_
        Me.f_geographicMapCellPositionFactory = geographicMapCellPositionBaseFactory_.getInstance(Me)
        Me.f_geographicMapCellTypeFactory = geographicMapCellTypeFactory_
        End Sub
    

        Public Overridable Overloads Function getCellPosition(ByVal direction As Integer, ByVal oldGeographicMapCellPosition As GeographicMapCellPosition) As GeographicMapCellPosition
        Dim jsw1 As Integer = direction
        Dim jfall1 As Boolean = False
        If jfall1 OrElse jsw1 = 0 Then
                Return Me.f_geographicMapCellPositionFactory.getAt(oldGeographicMapCellPosition.getColumn() - 1, oldGeographicMapCellPosition.getRow())
            jfall1 = True
        End If
        If jfall1 OrElse jsw1 = 1 Then
                Return Me.f_geographicMapCellPositionFactory.getAt(oldGeographicMapCellPosition.getColumn() + 1, oldGeographicMapCellPosition.getRow())
            jfall1 = True
        End If
        If jfall1 OrElse jsw1 = 2 Then
                Return Me.f_geographicMapCellPositionFactory.getAt(oldGeographicMapCellPosition.getColumn(), oldGeographicMapCellPosition.getRow() - 1)
            jfall1 = True
        End If
        If jfall1 OrElse jsw1 = 3 Then
                Return Me.f_geographicMapCellPositionFactory.getAt(oldGeographicMapCellPosition.getColumn(), oldGeographicMapCellPosition.getRow() + 1)
            jfall1 = True
        End If
        If jfall1 OrElse Not (False OrElse jsw1 = 0 OrElse jsw1 = 1 OrElse jsw1 = 2 OrElse jsw1 = 3) Then
                Throw JR.toThrow(New JException("Only Four Directions"))
            jfall1 = True
        End If
        jbreak1:
        End Function
    

        Public Overridable Overloads Function getCellPositionNoThrow(ByVal direction As Integer, ByVal oldGeographicMapCellPosition As GeographicMapCellPosition) As GeographicMapCellPosition
        Dim jsw2 As Integer = direction
        Dim jfall2 As Boolean = False
        If jfall2 OrElse jsw2 = 0 Then
                If (oldGeographicMapCellPosition.getColumn() - 1) >= 0 Then
                    Return Me.f_geographicMapCellPositionFactory.getAt(oldGeographicMapCellPosition.getColumn() - 1, oldGeographicMapCellPosition.getRow())
                Else
                    Return SimpleGeographicMapCellPositionFactory.f_NULL_GEOGRAPHIC_MAP_CELL_POSITION
                End If
            jfall2 = True
        End If
        If jfall2 OrElse jsw2 = 1 Then
                If (oldGeographicMapCellPosition.getColumn() + 1) < Me.getAllBinaryTiledLayer().getColumns() Then
                    Return Me.f_geographicMapCellPositionFactory.getAt(oldGeographicMapCellPosition.getColumn() + 1, oldGeographicMapCellPosition.getRow())
                Else
                    Return SimpleGeographicMapCellPositionFactory.f_NULL_GEOGRAPHIC_MAP_CELL_POSITION
                End If
            jfall2 = True
        End If
        If jfall2 OrElse jsw2 = 2 Then
                If (oldGeographicMapCellPosition.getRow() - 1) >= 0 Then
                    Return Me.f_geographicMapCellPositionFactory.getAt(oldGeographicMapCellPosition.getColumn(), oldGeographicMapCellPosition.getRow() - 1)
                Else
                    Return SimpleGeographicMapCellPositionFactory.f_NULL_GEOGRAPHIC_MAP_CELL_POSITION
                End If
            jfall2 = True
        End If
        If jfall2 OrElse jsw2 = 3 Then
                If (oldGeographicMapCellPosition.getRow() + 1) < Me.getAllBinaryTiledLayer().getRows() Then
                    Return Me.f_geographicMapCellPositionFactory.getAt(oldGeographicMapCellPosition.getColumn(), oldGeographicMapCellPosition.getRow() + 1)
                Else
                    Return SimpleGeographicMapCellPositionFactory.f_NULL_GEOGRAPHIC_MAP_CELL_POSITION
                End If
            jfall2 = True
        End If
        If jfall2 OrElse Not (False OrElse jsw2 = 0 OrElse jsw2 = 1 OrElse jsw2 = 2 OrElse jsw2 = 3) Then
                Return SimpleGeographicMapCellPositionFactory.f_NULL_GEOGRAPHIC_MAP_CELL_POSITION
            jfall2 = True
        End If
        jbreak2:
        End Function
    

        Public Overridable Overloads Function isOfFourDirections(ByVal oldGeographicMapCellPosition As GeographicMapCellPosition, ByVal newGeographicMapCellPosition As GeographicMapCellPosition) As Boolean
        If True Then
        Dim index As Integer = 0
        Do While index < 4
            If JR.same(newGeographicMapCellPosition, Me.getCellPositionNoThrow(index, oldGeographicMapCellPosition)) Then
                Return True
            End If
        jcontinue3:
            index += 1
        Loop
        End If
        jbreak3:
        Return False
        End Function
    

        Public Overridable Overloads Function getCellPositionAtXY(ByVal x As Integer, ByVal y As Integer) As GeographicMapCellPosition
        Dim allBinaryTiledLayer_ As AllBinaryTiledLayer = Me.getAllBinaryTiledLayer()
        Dim i_column As Integer = Me.f_mathUtil.abs(x \ allBinaryTiledLayer_.getCellHeight())
        Dim i_row As Integer = Me.f_mathUtil.abs(y \ allBinaryTiledLayer_.getCellWidth())
        Return Me.f_geographicMapCellPositionFactory.getAt(i_column, i_row)
        End Function
    

        Public Overridable Overloads Function getCellPositionAtXYNoThrow(ByVal x As Integer, ByVal y As Integer) As GeographicMapCellPosition
        Dim allBinaryTiledLayer_ As AllBinaryTiledLayer = Me.getAllBinaryTiledLayer()
        Dim i_column As Integer = Me.f_mathUtil.abs(x \ allBinaryTiledLayer_.getCellHeight())
        Dim i_row As Integer = Me.f_mathUtil.abs(y \ allBinaryTiledLayer_.getCellWidth())
        If (allBinaryTiledLayer_.getColumns() > i_column) AndAlso (allBinaryTiledLayer_.getRows() > i_row) Then
            Try
                Return Me.f_geographicMapCellPositionFactory.getAt(i_column, i_row)
            Catch jex1 As System.Exception
                Dim jt1 As Object = JR.throwable(jex1)
                If TypeOf jt1 Is JException Then
                    Dim e As JException = jt1
                Return SimpleGeographicMapCellPositionFactory.f_NULL_GEOGRAPHIC_MAP_CELL_POSITION
                Else
                    Throw
                End If
            End Try
        Else
            Return SimpleGeographicMapCellPositionFactory.f_NULL_GEOGRAPHIC_MAP_CELL_POSITION
        End If
        End Function
    

        Public Overridable Overloads Function isOnMap(ByVal geographicMapCellPosition_ As GeographicMapCellPosition) As Boolean
        Dim allBinaryTiledLayer_ As AllBinaryTiledLayer = Me.getAllBinaryTiledLayer()
        Dim i_column As Integer = geographicMapCellPosition_.getColumn()
        Dim i_row As Integer = geographicMapCellPosition_.getRow()
        If (allBinaryTiledLayer_.getColumns() > i_column) AndAlso (allBinaryTiledLayer_.getRows() > i_row) Then
            Return True
        Else
            Return False
        End If
        End Function
    

        Public Overridable Overloads Function getCellPositionAtNoThrow(ByVal x As Integer, ByVal y As Integer, ByVal x2 As Integer, ByVal y2 As Integer, ByVal geographicMapCellPositionList As BasicArrayList) As BasicArrayList
        geographicMapCellPositionList.clear()
        Dim allBinaryTiledLayer_ As AllBinaryTiledLayer = Me.getAllBinaryTiledLayer()
        Dim i_columnMin As Integer = Me.f_mathUtil.abs(x \ allBinaryTiledLayer_.getCellHeight())
        Dim i_rowMin As Integer = Me.f_mathUtil.abs(y \ allBinaryTiledLayer_.getCellWidth())
        Dim i_columnMax As Integer = Me.f_mathUtil.abs(x2 \ allBinaryTiledLayer_.getCellHeight()) + 1
        Dim i_rowMax As Integer = Me.f_mathUtil.abs(y2 \ allBinaryTiledLayer_.getCellWidth()) + 1
        If True Then
        Dim columnIndex As Integer = i_columnMin
        Do While columnIndex < i_columnMax
            If True Then
            Dim rowIndex As Integer = i_rowMin
            Do While rowIndex < i_rowMax
                If (allBinaryTiledLayer_.getColumns() > columnIndex) AndAlso (allBinaryTiledLayer_.getRows() > rowIndex) Then
                    geographicMapCellPositionList.add(Me.f_geographicMapCellPositionFactory.getAt(columnIndex, rowIndex))
                End If
            jcontinue5:
                rowIndex += 1
            Loop
            End If
            jbreak5:
        jcontinue4:
            columnIndex += 1
        Loop
        End If
        jbreak4:
        Return geographicMapCellPositionList
        End Function
    

        Public Overridable Overloads Function getCellPositionsAt(ByVal layer_ As Layer, ByVal currentCellPositionArray As GeographicMapCellPosition()(), ByVal cellPositionArray As GeographicMapCellPosition()()) As Boolean
        Dim hasChanged As Boolean = False
        Dim size As Integer = cellPositionArray.Length
        Dim size2 As Integer = cellPositionArray(0).Length
        Dim xPortion As Integer = layer_.getXP() \ (size - 1)
        Dim yPortion As Integer = layer_.getYP() \ (size - 1)
        If True Then
        Dim index As Integer = 0
        Do While index < size
            If True Then
            Dim index2 As Integer = 0
            Do While index2 < size2
                Dim x As Integer = xPortion * index
                Dim y As Integer = yPortion * index
                cellPositionArray(index)(index2) = Me.getCellPositionAtXY(x, y)
                If Not JR.same(currentCellPositionArray(index)(index2), cellPositionArray(index)(index2)) Then
                    hasChanged = True
                End If
            jcontinue7:
                index2 += 1
            Loop
            End If
            jbreak7:
        jcontinue6:
            index += 1
        Loop
        End If
        jbreak6:
        Return hasChanged
        End Function
    

        Public Overridable Overloads Function getCellTypeAtXY(ByVal x As Integer, ByVal y As Integer) As GeographicMapCellType
        Dim cellPosition_ As GeographicMapCellPosition = Me.getCellPositionAtXY(x, y)
        Return Me.getCellTypeAt(cellPosition_)
        End Function
    

        Public Overridable Overloads Function getGeographicMapCellPositionFactory() As BasicGeographicMapCellPositionFactory
        Return Me.f_geographicMapCellPositionFactory
        End Function
    

        Public Overridable Overloads Function getGeographicMapCellPositionFactoryInterface() As GeographicMapCellPositionFactoryInterface
        Return Me.f_geographicMapCellPositionFactoryInterface
        End Function
    

        Public Overridable Overloads Function getGeographicMapCellTypeFactory() As GeographicMapCellTypeFactory
        Return Me.f_geographicMapCellTypeFactory
        End Function
    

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

