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

    Public Class AllBinaryJ2METiledLayer
        Inherits AllBinaryTiledLayer
        Public f_tiledLayerP As TiledLayer
        Public f_debugColor As Integer
        Public f_font2 As Font

        Private Sub jfields_AllBinaryJ2METiledLayer()
            Me.f_font2 = Font.getFont(Font.f_FACE_SYSTEM, Font.f_STYLE_PLAIN, 4)
        End Sub
    

        Public Sub New(ByVal dataId As Object, ByVal tiledLayer_ As TiledLayer, ByVal mapTwoDArray As Integer()(), ByVal debugColor As Integer)
            MyBase.New(dataId, tiledLayer_.getWidth(), tiledLayer_.getHeight(), tiledLayer_.getCellWidth(), tiledLayer_.getCellHeight())
            Me.jfields_AllBinaryJ2METiledLayer()
        
        Me.f_tiledLayerP = tiledLayer_
        Me.f_debugColor = debugColor
        Me.setCells(mapTwoDArray)
        End Sub
    

        Public Overloads Overrides Sub paint(ByVal graphics_ As Graphics)
        Me.f_tiledLayerP.paint(graphics_)
        End Sub
    

        Public Overridable Overloads Sub paintDebug(ByVal graphics_ As Graphics)
        Dim font_ As Font = graphics_.getFont()
        graphics_.setFont(Me.f_font2)
        graphics_.setColor(Me.f_debugColor)
        Dim x As Integer = Me.f_tiledLayerP.getX()
        Dim y As Integer = Me.f_tiledLayerP.getY()
        Dim firstColumn As Integer = 0
        Dim firstRow As Integer = 0
        Dim totalColumns As Integer = Me.f_tiledLayerP.getColumns()
        Dim totalRows As Integer = Me.f_tiledLayerP.getRows()
        Dim x0 As Integer = x
        Dim tile As Integer = 0
        Dim tileHeight As Integer = Me.f_tiledLayerP.getCellHeight()
        Dim tileWidth As Integer = Me.f_tiledLayerP.getCellWidth()
        Dim commonSeps_ As CommonSeps = CommonSeps.getInstance()
        Dim stringMaker_ As StringMaker = New StringMaker()
        If True Then
        Dim rowIndex As Integer = firstRow
        Do While rowIndex < totalRows
            x = x0
            If True Then
            Dim columnIndex As Integer = firstColumn
            Do While columnIndex < totalColumns
                tile = Me.f_tiledLayerP.getCell(columnIndex, rowIndex)
                If tile < 0 Then
                    tile = Me.f_tiledLayerP.getAnimatedTile(tile)
                End If
                If tile = 0 Then
                    GoTo jcontinue2
                End If
                tile -= 1
                stringMaker_.delete(0, stringMaker_.length())
                graphics_.drawString(JR.toString(stringMaker_.appendint(columnIndex).append(commonSeps_.f_COMMA).appendint(rowIndex).append(commonSeps_.f_COLON).appendint(tile)), x + 5, y + 10, 0)
            jcontinue2:
                columnIndex += 1
                x = x + tileWidth
            Loop
            End If
            jbreak2:
        jcontinue1:
            rowIndex += 1
            y = y + tileHeight
        Loop
        End If
        jbreak1:
        graphics_.setFont(font_)
        End Sub
    

        Public Overloads Overrides Sub moveDXY(ByVal dx As Integer, ByVal dy As Integer)
        Me.f_tiledLayerP.move(dx, dy)
        MyBase.moveDXY(-(dx), -(dy))
        End Sub
    

        Public Overloads Overrides Sub setPosition(ByVal x As Integer, ByVal y As Integer, ByVal z As Integer)
        Me.f_tiledLayerP.setPosition(x, y)
        MyBase.setPosition(-(x), -(y), z)
        End Sub
    

        Public Overridable Overloads Function getTiledLayer() As TiledLayer
        Return Me.f_tiledLayerP
        End Function
    

        Public Overloads Overrides Function getCellWidth() As Integer
        Return Me.f_tiledLayerP.getCellWidth()
        End Function
    

        Public Overloads Overrides Function getCellHeight() As Integer
        Return Me.f_tiledLayerP.getCellHeight()
        End Function
    

        Public Overloads Overrides Function getCell(ByVal col As Integer, ByVal row As Integer) As Integer
        Return Me.f_tiledLayerP.getCell(col, row)
        End Function
    

        Public Overloads Overrides Function getColumns() As Integer
        Return Me.f_tiledLayerP.getColumns()
        End Function
    

        Public Overloads Overrides Function getRows() As Integer
        Return Me.f_tiledLayerP.getRows()
        End Function
    

        Public Overloads Overrides Sub setCell(ByVal col As Integer, ByVal row As Integer, ByVal index As Integer)
        Me.f_tiledLayerP.setCell(col, row, index)
        End Sub
    

        Public Overloads Overrides Function getAnimatedTile(ByVal animationTileIndex As Integer) As Integer
        Return Me.f_tiledLayerP.getAnimatedTile(animationTileIndex)
        End Function
    End Class

End Namespace

