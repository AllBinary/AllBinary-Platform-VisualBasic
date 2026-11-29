' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2022 AllBinary 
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

    Public Class GeographicMapTopViewGameLayerBehavior2
        Inherits GeographicMapTopViewLayerBehavior
        Public f_gravityUtil As GravityUtil
        Public f_geographicMapBehavior As MultiGeographicMapBehavior
        Public f_autoStepBlocks As Boolean
        Public f_offsetY As Integer
        Public f_previousGeographicMapCellPosition As GeographicMapCellPosition

        Private Sub jfields_GeographicMapTopViewGameLayerBehavior2()
            Me.f_gravityUtil = GravityUtil.getInstance()
            Me.f_geographicMapBehavior = New MultiGeographicMapBehavior()
            Me.f_previousGeographicMapCellPosition = SimpleGeographicMapCellPositionFactory.f_NULL_GEOGRAPHIC_MAP_CELL_POSITION
        End Sub
    

        Public Sub New(ByVal maxGravityActionIndex As Integer, ByVal autoStepBlocks As Boolean, ByVal offsetY As Integer)
            MyBase.New(maxGravityActionIndex)
            Me.jfields_GeographicMapTopViewGameLayerBehavior2()
        
        Me.f_autoStepBlocks = autoStepBlocks
        Me.f_offsetY = offsetY
        End Sub
    

        Public Overloads Overrides Sub gravity(ByVal velocityProperties As VelocityProperties, ByVal geographicMapInterfaceArray As BasicGeographicMap(), ByVal geographicMapCellTypeArray As GeographicMapCellType(), ByVal geographicMapCellPosition As GeographicMapCellPosition)
        If Not JR.same(geographicMapCellPosition, SimpleGeographicMapCellPositionFactory.f_NULL_GEOGRAPHIC_MAP_CELL_POSITION) Then
            Me.f_geographicMapBehavior.getCellTypeAt(geographicMapInterfaceArray, geographicMapCellTypeArray, geographicMapCellPosition)
            Dim hasSolidBlock As Boolean = Me.hasSolidBlock(geographicMapInterfaceArray, geographicMapCellTypeArray)
            If Not (hasSolidBlock) Then
                Me.f_gravityUtil.process(velocityProperties, Me.f_gravityUtil.f_GAME_GRAVITY_VELOCITY)
                velocityProperties.limitXYToForwardAndReverseMaxVelocity()
                Me.gravity()
            Else
            End If
        End If
        End Sub
    

        Public Overloads Function getPositionTopLeft(ByVal geographicMapInterfaceArray As BasicGeographicMap(), ByVal layer As AllBinaryLayer, ByVal x As Integer, ByVal y As Integer) As GeographicMapCellPosition
        Dim xCellPosition As Integer = layer.getXP() + (-(x))
        Dim yCellPosition As Integer = layer.getYP() + (-(y))
        Return geographicMapInterfaceArray(0).getCellPositionAtXYNoThrow(xCellPosition, yCellPosition)
        End Function
    

        Public Overloads Function getPositionTopRight(ByVal geographicMapInterfaceArray As BasicGeographicMap(), ByVal layer As AllBinaryLayer, ByVal x As Integer, ByVal y As Integer) As GeographicMapCellPosition
        Dim xCellPosition As Integer = (layer.getXP() + (-(x))) + layer.getWidth()
        Dim yCellPosition As Integer = layer.getYP() + (-(y))
        Return geographicMapInterfaceArray(0).getCellPositionAtXYNoThrow(xCellPosition, yCellPosition)
        End Function
    

        Public Overloads Function getPositionBottomLeft(ByVal geographicMapInterfaceArray As BasicGeographicMap(), ByVal layer As AllBinaryLayer, ByVal x As Integer, ByVal y As Integer) As GeographicMapCellPosition
        Dim xCellPosition As Integer = layer.getXP() + (-(x))
        Dim yCellPosition As Integer = (layer.getYP() + (-(y))) + layer.getHeight()
        Return geographicMapInterfaceArray(0).getCellPositionAtXYNoThrow(xCellPosition, yCellPosition)
        End Function
    

        Public Overloads Function getPositionBottomRight(ByVal geographicMapInterfaceArray As BasicGeographicMap(), ByVal layer As AllBinaryLayer, ByVal x As Integer, ByVal y As Integer) As GeographicMapCellPosition
        Dim xCellPosition As Integer = (layer.getXP() + (-(x))) + layer.getWidth()
        Dim yCellPosition As Integer = (layer.getYP() + (-(y))) + layer.getHeight()
        Return geographicMapInterfaceArray(0).getCellPositionAtXYNoThrow(xCellPosition, yCellPosition)
        End Function
    

        Public Overloads Function getLeftPosition(ByVal geographicMapInterfaceArray As BasicGeographicMap(), ByVal layer As AllBinaryLayer) As GeographicMapCellPosition
        Dim xCellPosition As Integer = layer.getXP()
        Dim yCellPosition As Integer = layer.getYP() + layer.getHeight()
        Return geographicMapInterfaceArray(0).getCellPositionAtXYNoThrow(xCellPosition, yCellPosition)
        End Function
    

        Public Overloads Function getRightPosition(ByVal geographicMapInterfaceArray As BasicGeographicMap(), ByVal layer As AllBinaryLayer) As GeographicMapCellPosition
        Dim xCellPosition As Integer = layer.getXP() + layer.getWidth()
        Dim yCellPosition As Integer = layer.getYP() + layer.getHeight()
        Return geographicMapInterfaceArray(0).getCellPositionAtXYNoThrow(xCellPosition, yCellPosition)
        End Function
    

        Public Overloads Overrides Function getGeographicMapCellPositionIfNotSolidBlockOrOffMapLocation(ByVal geographicMapInterfaceArray As BasicGeographicMap(), ByVal geographicMapCellTypeArray As GeographicMapCellType(), ByVal velocityProperties As VelocityProperties, ByVal layer As AllBinaryLayer, ByVal x As Integer, ByVal y As Integer) As GeographicMapCellPosition
        Dim geographicMapCellPosition As GeographicMapCellPosition = SimpleGeographicMapCellPositionFactory.f_NULL_GEOGRAPHIC_MAP_CELL_POSITION
        Dim topLeftGeographicMapCellPosition As GeographicMapCellPosition = Me.getPositionTopLeft(geographicMapInterfaceArray, layer, x, y)
        geographicMapCellPosition = Me.getGeographicMapCellPositionIfNotSolidBlockOrOffMap(geographicMapInterfaceArray, geographicMapCellTypeArray, topLeftGeographicMapCellPosition, velocityProperties, layer)
        If JR.same(geographicMapCellPosition, SimpleGeographicMapCellPositionFactory.f_NULL_GEOGRAPHIC_MAP_CELL_POSITION) Then
            Return SimpleGeographicMapCellPositionFactory.f_NULL_GEOGRAPHIC_MAP_CELL_POSITION
        End If
        Dim topRightGeographicMapCellPosition As GeographicMapCellPosition = Me.getPositionTopRight(geographicMapInterfaceArray, layer, x, y)
        geographicMapCellPosition = Me.getGeographicMapCellPositionIfNotSolidBlockOrOffMap(geographicMapInterfaceArray, geographicMapCellTypeArray, topRightGeographicMapCellPosition, velocityProperties, layer)
        If JR.same(geographicMapCellPosition, SimpleGeographicMapCellPositionFactory.f_NULL_GEOGRAPHIC_MAP_CELL_POSITION) Then
            Return SimpleGeographicMapCellPositionFactory.f_NULL_GEOGRAPHIC_MAP_CELL_POSITION
        End If
        Dim bottomLeftGeographicMapCellPosition As GeographicMapCellPosition = Me.getPositionBottomLeft(geographicMapInterfaceArray, layer, x, y)
        geographicMapCellPosition = Me.getGeographicMapCellPositionIfNotSolidBlockOrOffMap(geographicMapInterfaceArray, geographicMapCellTypeArray, bottomLeftGeographicMapCellPosition, velocityProperties, layer)
        If JR.same(geographicMapCellPosition, SimpleGeographicMapCellPositionFactory.f_NULL_GEOGRAPHIC_MAP_CELL_POSITION) Then
            Return SimpleGeographicMapCellPositionFactory.f_NULL_GEOGRAPHIC_MAP_CELL_POSITION
        End If
        Dim bottomRightGeographicMapCellPosition As GeographicMapCellPosition = Me.getPositionBottomRight(geographicMapInterfaceArray, layer, x, y)
        geographicMapCellPosition = Me.getGeographicMapCellPositionIfNotSolidBlockOrOffMap(geographicMapInterfaceArray, geographicMapCellTypeArray, bottomRightGeographicMapCellPosition, velocityProperties, layer)
        If JR.same(geographicMapCellPosition, SimpleGeographicMapCellPositionFactory.f_NULL_GEOGRAPHIC_MAP_CELL_POSITION) Then
        Else
        End If
        Return geographicMapCellPosition
        End Function
    

        Public Overloads Overrides Function getGeographicMapCellPositionIfNotSolidBlockOrOffMap(ByVal geographicMapInterfaceArray As BasicGeographicMap(), ByVal geographicMapCellTypeArray As GeographicMapCellType(), ByVal geographicMapCellPosition As GeographicMapCellPosition, ByVal velocityProperties As VelocityProperties, ByVal layer As AllBinaryLayer) As GeographicMapCellPosition
        If Not JR.same(geographicMapCellPosition, SimpleGeographicMapCellPositionFactory.f_NULL_GEOGRAPHIC_MAP_CELL_POSITION) Then
            Dim possibleStepGeographicMapCellPosition As GeographicMapCellPosition = geographicMapCellPosition
            Dim tiledLayer As AllBinaryTiledLayer = geographicMapInterfaceArray(0).getAllBinaryTiledLayer()
            If (((possibleStepGeographicMapCellPosition.getColumn() > 0) AndAlso (possibleStepGeographicMapCellPosition.getRow() > 0)) AndAlso (possibleStepGeographicMapCellPosition.getColumn() < tiledLayer.getColumns())) AndAlso (possibleStepGeographicMapCellPosition.getRow() < tiledLayer.getRows()) Then
                Me.f_geographicMapBehavior.getCellTypeAt(geographicMapInterfaceArray, geographicMapCellTypeArray, possibleStepGeographicMapCellPosition)
                Dim hasSolidBlock As Boolean = Me.hasSolidBlock(geographicMapInterfaceArray, geographicMapCellTypeArray)
                Dim hasOffMap As Boolean = Me.isOffMap(geographicMapInterfaceArray, geographicMapCellTypeArray)
                If hasSolidBlock OrElse hasOffMap Then
                    Me.f_previousGeographicMapCellPosition = SimpleGeographicMapCellPositionFactory.f_NULL_GEOGRAPHIC_MAP_CELL_POSITION
                    Return SimpleGeographicMapCellPositionFactory.f_NULL_GEOGRAPHIC_MAP_CELL_POSITION
                Else
                    Me.f_previousGeographicMapCellPosition = possibleStepGeographicMapCellPosition
                    Return possibleStepGeographicMapCellPosition
                End If
            End If
        Else
        End If
        Me.f_previousGeographicMapCellPosition = SimpleGeographicMapCellPositionFactory.f_NULL_GEOGRAPHIC_MAP_CELL_POSITION
        Return SimpleGeographicMapCellPositionFactory.f_NULL_GEOGRAPHIC_MAP_CELL_POSITION
        End Function
    

        Public Overloads Overrides Sub moveAndLand(ByVal geographicMapInterfaceArray As BasicGeographicMap(), ByVal geographicMapCellTypeArray As GeographicMapCellType(), ByVal geographicMapCellPosition As GeographicMapCellPosition, ByVal velocityProperties As VelocityProperties, ByVal layer As AllBinaryLayer, ByVal x As Integer, ByVal y As Integer)
        If Not JR.same(geographicMapCellPosition, SimpleGeographicMapCellPositionFactory.f_NULL_GEOGRAPHIC_MAP_CELL_POSITION) Then
            Dim topViewCharacterInterface As TopViewCharacterInterface = (CType(layer, TopViewCharacterInterface))
            topViewCharacterInterface.terrainMove(geographicMapInterfaceArray, geographicMapCellTypeArray, x, y)
        Else
        End If
        End Sub
    

        Public Overloads Overrides Function move(ByVal geographicMapInterfaceArray As BasicGeographicMap(), ByVal geographicMapCellTypeArray As GeographicMapCellType(), ByVal velocityProperties As VelocityProperties, ByVal layer As AllBinaryLayer, ByVal x As Integer, ByVal y As Integer) As Boolean
        Dim geographicMapCellPosition As GeographicMapCellPosition = Me.getGeographicMapCellPositionIfNotSolidBlockOrOffMapLocation(geographicMapInterfaceArray, geographicMapCellTypeArray, velocityProperties, layer, x, y)
        Me.moveAndLand(geographicMapInterfaceArray, geographicMapCellTypeArray, geographicMapCellPosition, velocityProperties, layer, x, y)
        If JR.same(geographicMapCellPosition, SimpleGeographicMapCellPositionFactory.f_NULL_GEOGRAPHIC_MAP_CELL_POSITION) Then
            Return False
        Else
            Return True
        End If
        End Function
    

        Public Overloads Overrides Sub left(ByVal geographicMapInterfaceArray As BasicGeographicMap(), ByVal geographicMapCellTypeArray As GeographicMapCellType(), ByVal velocityProperties As VelocityProperties, ByVal layer As AllBinaryLayer)
        Dim geographicMapCellPosition As GeographicMapCellPosition = Me.getLeftPosition(geographicMapInterfaceArray, layer)
        If Not JR.same(geographicMapCellPosition, SimpleGeographicMapCellPositionFactory.f_NULL_GEOGRAPHIC_MAP_CELL_POSITION) Then
            Dim possibleStepGeographicMapCellPosition As GeographicMapCellPosition = geographicMapInterfaceArray(0).getGeographicMapCellPositionFactory().getAt(geographicMapCellPosition.getColumn(), geographicMapCellPosition.getRow() - 1)
            Me.f_geographicMapBehavior.getCellTypeAt(geographicMapInterfaceArray, geographicMapCellTypeArray, possibleStepGeographicMapCellPosition)
            Dim hasSolidBlock As Boolean = Me.hasSolidBlock(geographicMapInterfaceArray, geographicMapCellTypeArray)
            If hasSolidBlock Then
                If Me.f_autoStepBlocks Then
                    Dim topViewCharacterInterface As TopViewCharacterInterface = (CType(layer, TopViewCharacterInterface))
                    topViewCharacterInterface.leftp()
                Else
                    velocityProperties.getVelocityXBasicDecimalP().setint(0)
                End If
            Else
                Dim topViewCharacterInterface As TopViewCharacterInterface = (CType(layer, TopViewCharacterInterface))
                topViewCharacterInterface.leftp()
            End If
        End If
        End Sub
    

        Public Overloads Overrides Sub right(ByVal geographicMapInterfaceArray As BasicGeographicMap(), ByVal geographicMapCellTypeArray As GeographicMapCellType(), ByVal velocityProperties As VelocityProperties, ByVal layer As AllBinaryLayer)
        Dim geographicMapCellPosition As GeographicMapCellPosition = Me.getRightPosition(geographicMapInterfaceArray, layer)
        If Not JR.same(geographicMapCellPosition, SimpleGeographicMapCellPositionFactory.f_NULL_GEOGRAPHIC_MAP_CELL_POSITION) Then
            Dim possibleStepGeographicMapCellPosition As GeographicMapCellPosition = geographicMapInterfaceArray(0).getGeographicMapCellPositionFactory().getAt(geographicMapCellPosition.getColumn(), geographicMapCellPosition.getRow() - 1)
            Me.f_geographicMapBehavior.getCellTypeAt(geographicMapInterfaceArray, geographicMapCellTypeArray, possibleStepGeographicMapCellPosition)
            Dim hasSolidBlock As Boolean = Me.hasSolidBlock(geographicMapInterfaceArray, geographicMapCellTypeArray)
            If hasSolidBlock Then
                If Me.f_autoStepBlocks Then
                    Dim topViewCharacterInterface As TopViewCharacterInterface = (CType(layer, TopViewCharacterInterface))
                    topViewCharacterInterface.rightp()
                Else
                    velocityProperties.getVelocityXBasicDecimalP().setint(0)
                End If
            Else
                Dim topViewCharacterInterface As TopViewCharacterInterface = (CType(layer, TopViewCharacterInterface))
                topViewCharacterInterface.rightp()
            End If
        End If
        End Sub
    End Class

End Namespace

