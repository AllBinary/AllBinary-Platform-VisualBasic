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

    Public Class BasicGeographicMapCellPositionFactory
        Public f_logUtil As LogUtil
        Public f_geographicMapCellPositionArray As GeographicMapCellPosition()()
        Public f_geographicMapInterface As BasicGeographicMap
        Public f_geographicMapCellPositionFactoryInterface As GeographicMapCellPositionFactoryInterface
        Public f_columns As Integer
        Public f_rows As Integer
        Public f_tiledLayer As AllBinaryTiledLayer

        Private Sub jfields_BasicGeographicMapCellPositionFactory()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New(ByVal geographicMapInterface_ As BasicGeographicMap)
            Me.jfields_BasicGeographicMapCellPositionFactory()
        Me.f_geographicMapInterface = geographicMapInterface_
        Me.f_geographicMapCellPositionFactoryInterface = Me.f_geographicMapInterface.getGeographicMapCellPositionFactoryInterface()
        Me.f_tiledLayer = Me.f_geographicMapInterface.getAllBinaryTiledLayer()
        Me.f_columns = Me.f_tiledLayer.getColumns()
        Me.f_rows = Me.f_tiledLayer.getRows()
        Me.f_geographicMapCellPositionArray = JR.newArray2(Of GeographicMapCellPosition)(Me.f_rows, Me.f_columns)
        Me.init()
        End Sub
    

        Public Overloads Sub init()
        Dim tiledLayer As AllBinaryTiledLayer = Me.f_tiledLayer
        Dim columns As Integer = Me.getColumns()
        Dim rows As Integer = Me.getRows()
        Dim width As Integer = tiledLayer.getCellWidth()
        Dim height As Integer = tiledLayer.getCellHeight()
        If True Then
        Dim column As Integer = 0
        Do While column < columns
            If True Then
            Dim row As Integer = 0
            Do While row < rows
                Me.createInstance(column, row, width, height)
            jcontinue2:
                row += 1
            Loop
            End If
            jbreak2:
        jcontinue1:
            column += 1
        Loop
        End If
        jbreak1:
        End Sub
    

        Public Overridable Overloads Sub visit(ByVal geographicMapCelPositionFactoryInitVisitorInterface As GeographicMapCellPositionFactoryInitVisitorInterface)
        Dim tiledLayer As AllBinaryTiledLayer = Me.f_tiledLayer
        Dim columns As Integer = Me.getColumns()
        Dim rows As Integer = Me.getRows()
        Try
            Dim cellPosition_ As GeographicMapCellPosition = Nothing
            If True Then
            Dim column As Integer = 0
            Do While column < columns
                If True Then
                Dim row As Integer = 0
                Do While row < rows
                    cellPosition_ = Me.getAt(column, row)
                    geographicMapCelPositionFactoryInitVisitorInterface.visit(tiledLayer, cellPosition_)
                jcontinue4:
                    row += 1
                Loop
                End If
                jbreak4:
            jcontinue3:
                column += 1
            Loop
            End If
            jbreak3:
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Dim commonSeps_ As CommonSeps = CommonSeps.getInstance()
            Me.f_logUtil.put(JR.toString(New StringMaker().append(commonSeps_.f_BRACKET_OPEN).appendint(rows).append(commonSeps_.f_BRACKET_CLOSE).append(commonSeps_.f_BRACKET_OPEN).appendint(columns).append(commonSeps_.f_BRACKET_CLOSE)), Me, "visit", e)
            Throw JR.toThrow(e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Function getAt(ByVal i_column As Integer, ByVal i_row As Integer) As GeographicMapCellPosition
        Return Me.f_geographicMapCellPositionArray(i_row)(i_column)
        End Function
    

        Public Overridable Overloads Function getInstance(ByVal anotherMapGeographicMapCellPosition As GeographicMapCellPosition) As GeographicMapCellPosition
        Return Me.getAt(anotherMapGeographicMapCellPosition.getColumn(), anotherMapGeographicMapCellPosition.getRow())
        End Function
    

        Public Overridable Overloads Function createInstance(ByVal i_column As Integer, ByVal i_row As Integer, ByVal width As Integer, ByVal height As Integer) As GeographicMapCellPosition
        Dim cellPositionCanBeNull As Object = Me.f_geographicMapCellPositionArray(i_row)(i_column)
        If cellPositionCanBeNull Is Nothing Then
            cellPositionCanBeNull = Me.f_geographicMapCellPositionFactoryInterface.getInstance(Me.f_geographicMapInterface, i_column, i_row, Me.f_columns, Me.f_rows, width, height)
            Me.f_geographicMapCellPositionArray(i_row)(i_column) = CType(cellPositionCanBeNull, GeographicMapCellPosition)
        End If
        Return CType(cellPositionCanBeNull, GeographicMapCellPosition)
        End Function
    

        Public Overridable Overloads Function getColumns() As Integer
        Return Me.f_columns
        End Function
    

        Public Overridable Overloads Function getRows() As Integer
        Return Me.f_rows
        End Function
    End Class

End Namespace

