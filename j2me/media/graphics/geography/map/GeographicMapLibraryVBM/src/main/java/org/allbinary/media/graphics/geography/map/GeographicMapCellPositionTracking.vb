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

    Public Class GeographicMapCellPositionTracking
        Public f_currentGeographicMapCellPosition As GeographicMapCellPosition
        Public f_previousGeographicMapCellPosition As GeographicMapCellPosition
        Public f_newGeographicMapCellPosition As GeographicMapCellPosition
        Public f_currentCellType As GeographicMapCellType

        Private Sub jfields_GeographicMapCellPositionTracking()
            Me.f_currentGeographicMapCellPosition = SimpleGeographicMapCellPositionFactory.f_NULL_GEOGRAPHIC_MAP_CELL_POSITION
            Me.f_previousGeographicMapCellPosition = SimpleGeographicMapCellPositionFactory.f_NULL_GEOGRAPHIC_MAP_CELL_POSITION
            Me.f_newGeographicMapCellPosition = SimpleGeographicMapCellPositionFactory.f_NULL_GEOGRAPHIC_MAP_CELL_POSITION
            Me.f_currentCellType = GeographicMapCellType.f_NULL_GEOGRAPHIC_MAP_CELL_TYPE
        End Sub
    

        Public Sub New()
            Me.jfields_GeographicMapCellPositionTracking()
        End Sub
    

        Public Overridable Overloads Function getCurrentOverCellType(ByVal geographicMap As BasicGeographicMap) As GeographicMapCellType
        Dim geographicMapCellPosition_ As GeographicMapCellPosition = Me.f_currentGeographicMapCellPosition
        If Not JR.same(geographicMapCellPosition_, Me.f_previousGeographicMapCellPosition) Then
            Me.f_currentCellType = geographicMap.getCellTypeAt(geographicMapCellPosition_)
        End If
        Return Me.f_currentCellType
        End Function
    

        Public Overridable Overloads Function updateStart(ByVal gameCanvasInterface As AllBinaryGameCanvasInterface, ByVal layer_ As AllBinaryLayer) As Boolean
        If Not JR.same(gameCanvasInterface, SimpleGeographicMapCellPositionFactory.f_NULL_GEOGRAPHIC_MAP_CELL_POSITION) Then
            Dim geographicMapCompositeInterface_ As GeographicMapCompositeInterface = CType(gameCanvasInterface.getLayerManager(), GeographicMapCompositeInterface)
            Dim geographicMapInterface_ As BasicGeographicMap = geographicMapCompositeInterface_.getGeographicMapInterface()(0)
            Me.f_newGeographicMapCellPosition = geographicMapInterface_.getCellPositionAtXY(layer_.getXP() + layer_.getHalfWidth(), layer_.getYP() + layer_.getHalfHeight())
            If Not JR.same(Me.f_newGeographicMapCellPosition, Me.f_currentGeographicMapCellPosition) Then
                Me.f_currentGeographicMapCellPosition = Me.f_newGeographicMapCellPosition
                Return True
            End If
        End If
        Return False
        End Function
    

        Public Overridable Overloads Function updateEnd() As Boolean
        If Not JR.same(Me.f_currentGeographicMapCellPosition, Me.f_previousGeographicMapCellPosition) Then
            Me.f_previousGeographicMapCellPosition = Me.f_currentGeographicMapCellPosition
            Return True
        End If
        Return False
        End Function
    

        Public Overridable Overloads Function getPreviousGeographicMapCellPosition() As GeographicMapCellPosition
        Return Me.f_previousGeographicMapCellPosition
        End Function
    

        Public Overridable Overloads Function getCurrentGeographicMapCellPosition() As GeographicMapCellPosition
        Return Me.f_currentGeographicMapCellPosition
        End Function
    End Class

End Namespace

