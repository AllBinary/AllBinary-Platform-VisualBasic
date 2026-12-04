' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2006 AllBinary 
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

    Public Class AllBinaryTiledLayer
        Inherits Layer
        Implements NamedInterface, PaintableInterface
        Public f_cellWidth As Integer
        Public f_cellHeight As Integer
        Public f_halfWidth As Integer
        Public f_halfHeight As Integer
        Public f_halfCellWidth As Integer
        Public f_halfCellHeight As Integer
        Public f_dataId As Object
    

        Public Sub New(ByVal dataId As Object, ByVal width As Integer, ByVal height As Integer, ByVal cellWidth As Integer, ByVal cellHeight As Integer)
            MyBase.New(0, 0)
        
        Me.f_dataId = dataId
        Me.setLayerWidth(width)
        Me.setLayerHeight(height)
        MyBase.setPosition(0, 0, 0)
        Me.f_cellWidth = cellWidth
        Me.f_cellHeight = cellHeight
        Me.f_halfWidth = (Me.getWidth() >> 1)
        Me.f_halfHeight = (Me.getHeight() >> 1)
        Me.f_halfCellWidth = (cellWidth >> 1)
        Me.f_halfCellHeight = (cellHeight >> 1)
        End Sub
    

        Public Overridable Overloads Sub setCells(ByVal mapTwoDArray As Integer()())
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append("Start: r: ")
        stringBuffer.appendint(mapTwoDArray.Length)
        stringBuffer.append(" c: ")
        stringBuffer.appendint(mapTwoDArray(0).Length)
        stringBuffer.append(" rows: ")
        stringBuffer.appendint(Me.getRows())
        stringBuffer.append(" columns: ")
        stringBuffer.appendint(Me.getColumns())
        Me.f_logUtil.putF(JR.toString(stringBuffer), Me, "setCells")
        Dim rows As Integer = Me.getRows()
        Dim columns As Integer = Me.getColumns()
        If True Then
        Dim col As Integer = 0
        Do While col < columns
            If True Then
            Dim row As Integer = 0
            Do While row < rows
                Me.setCell(col, row, mapTwoDArray(row)(col))
            jcontinue2:
                row += 1
            Loop
            End If
            jbreak2:
        jcontinue1:
            col += 1
        Loop
        End If
        jbreak1:
        End Sub
    

        Public Overridable Overloads Sub updateCells(ByVal mapTwoDArray As Integer()(), ByVal fromTileId As Integer, ByVal toTileId As Integer)
        Dim rows As Integer = Me.getRows()
        Dim columns As Integer = Me.getColumns()
        If True Then
        Dim col As Integer = 0
        Do While col < columns
            If True Then
            Dim row As Integer = 0
            Do While row < rows
                If fromTileId = mapTwoDArray(row)(col) Then
                    mapTwoDArray(row)(col) = toTileId
                    Me.setCell(col, row, mapTwoDArray(row)(col))
                End If
            jcontinue4:
                row += 1
            Loop
            End If
            jbreak4:
        jcontinue3:
            col += 1
        Loop
        End If
        jbreak3:
        End Sub
    

        Public Overridable Overloads Function getName() As String
        Return JR.getClass(Me)
        End Function
    

        Public Overloads Overrides Sub paint(ByVal graphics_ As Graphics)
        End Sub
    

        Public Overridable Overloads Sub paintThreed(ByVal graphics_ As Graphics)
        End Sub
    

        Public Overridable Overloads Function getX2() As Integer
        Return Me.f_x + Me.getWidth()
        End Function
    

        Public Overridable Overloads Function getY2() As Integer
        Return Me.f_y + Me.getHeight()
        End Function
    

        Public Overridable Overloads Function getZ2() As Integer
        Return CInt((Me.f_z + Me.getDepth()))
        End Function
    

        Public Overridable Overloads Function getCellWidth() As Integer
        Return Me.f_cellWidth
        End Function
    

        Public Overridable Overloads Function getCellHeight() As Integer
        Return Me.f_cellHeight
        End Function
    

        Public Overridable Overloads Function getCell(ByVal col As Integer, ByVal row As Integer) As Integer
        Return -1
        End Function
    

        Public Overridable Overloads Function getColumns() As Integer
        Return -1
        End Function
    

        Public Overridable Overloads Function getRows() As Integer
        Return -1
        End Function
    

        Public Overridable Overloads Sub setCell(ByVal col As Integer, ByVal row As Integer, ByVal tileIndex As Integer)
        End Sub
    

        Public Overridable Overloads Function getHalfWidth() As Integer
        Return Me.f_halfWidth
        End Function
    

        Public Overridable Overloads Function getHalfHeight() As Integer
        Return Me.f_halfHeight
        End Function
    

        Public Overridable Overloads Function getDataId() As Object
        Return Me.f_dataId
        End Function
    

        Public Overridable Overloads Function getHalfCellWidth() As Integer
        Return Me.f_halfCellWidth
        End Function
    

        Public Overridable Overloads Function getHalfCellHeight() As Integer
        Return Me.f_halfCellHeight
        End Function
    

        Public Overridable Overloads Function isOnTileLayer(ByVal column As Integer, ByVal row As Integer) As Boolean
        If (((Me.getColumns() > column) AndAlso (Me.getRows() > row)) AndAlso (row >= 0)) AndAlso (column >= 0) Then
            Return True
        Else
            Return False
        End If
        End Function
    

        Public Overridable Overloads Function getAnimatedTile(ByVal animationTileIndex As Integer) As Integer
        Return animationTileIndex
        End Function

        Private Function jimpl_NamedInterface_getName_1() As String Implements NamedInterface.getName
            Return Me.getName()
        End Function

        Private Sub jimpl_PaintableInterface_paint_1(ByVal jp0 As Graphics) Implements PaintableInterface.paint
            Me.paint(jp0)
        End Sub

        Private Sub jimpl_PaintableInterface_paintThreed_2(ByVal jp0 As Graphics) Implements PaintableInterface.paintThreed
            Me.paintThreed(jp0)
        End Sub
    End Class

End Namespace

