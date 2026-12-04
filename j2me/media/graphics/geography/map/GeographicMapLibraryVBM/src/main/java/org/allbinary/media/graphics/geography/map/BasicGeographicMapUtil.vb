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

    Public Class BasicGeographicMapUtil
        Public f_logUtil As LogUtil
        Public Shared f_instance As BasicGeographicMapUtil

        Shared Sub New()
            BasicGeographicMapUtil.f_instance = New BasicGeographicMapUtil()
        End Sub

        Public Sub New()
            Me.jfields_BasicGeographicMapUtil()
        End Sub

        Private Sub jfields_BasicGeographicMapUtil()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Shared Overloads Function getInstance() As BasicGeographicMapUtil
        Return BasicGeographicMapUtil.f_instance
        End Function
    

        Public Overridable Overloads Function getBorderingRow(ByVal direction As Integer, ByVal oldGeographicMapCellPosition As GeographicMapCellPosition) As Integer
        Dim LOCATION_CHANGE As Integer = 1
        Dim jsw1 As Integer = direction
        Dim jfall1 As Boolean = False
        If jfall1 OrElse jsw1 = 0 Then
                Return oldGeographicMapCellPosition.getRow()
            jfall1 = True
        End If
        If jfall1 OrElse jsw1 = 1 Then
                Return oldGeographicMapCellPosition.getRow()
            jfall1 = True
        End If
        If jfall1 OrElse jsw1 = 2 Then
                Return oldGeographicMapCellPosition.getRow() + LOCATION_CHANGE
            jfall1 = True
        End If
        If jfall1 OrElse jsw1 = 3 Then
                Return oldGeographicMapCellPosition.getRow() - LOCATION_CHANGE
            jfall1 = True
        End If
        If jfall1 OrElse Not (False OrElse jsw1 = 0 OrElse jsw1 = 1 OrElse jsw1 = 2 OrElse jsw1 = 3) Then
                Throw JR.toThrow(New JException("Only Four Directions"))
            jfall1 = True
        End If
        jbreak1:
        End Function
    

        Public Overridable Overloads Function getBorderingColumn(ByVal direction As Integer, ByVal oldGeographicMapCellPosition As GeographicMapCellPosition) As Integer
        Dim LOCATION_CHANGE As Integer = 1
        Dim jsw2 As Integer = direction
        Dim jfall2 As Boolean = False
        If jfall2 OrElse jsw2 = 0 Then
                Return oldGeographicMapCellPosition.getColumn() - LOCATION_CHANGE
            jfall2 = True
        End If
        If jfall2 OrElse jsw2 = 1 Then
                Return oldGeographicMapCellPosition.getColumn() + LOCATION_CHANGE
            jfall2 = True
        End If
        If jfall2 OrElse jsw2 = 2 Then
                Return oldGeographicMapCellPosition.getColumn()
            jfall2 = True
        End If
        If jfall2 OrElse jsw2 = 3 Then
                Return oldGeographicMapCellPosition.getColumn()
            jfall2 = True
        End If
        If jfall2 OrElse Not (False OrElse jsw2 = 0 OrElse jsw2 = 1 OrElse jsw2 = 2 OrElse jsw2 = 3) Then
                Throw JR.toThrow(New JException("Only Four Directions"))
            jfall2 = True
        End If
        jbreak2:
        End Function
    

        Public Overridable Overloads Function isSameCellPosition(ByVal fromGeographicMapCellPosition As GeographicMapCellPosition, ByVal toGeographicMapCellPosition As GeographicMapCellPosition) As Boolean
        Dim fromColumn As Integer = fromGeographicMapCellPosition.getColumn()
        Dim fromRow As Integer = fromGeographicMapCellPosition.getRow()
        Dim goColumn As Integer = toGeographicMapCellPosition.getColumn()
        Dim goRow As Integer = toGeographicMapCellPosition.getRow()
        If (fromColumn = goColumn) AndAlso (fromRow = goRow) Then
            Return True
        Else
            Return False
        End If
        End Function
    

        Public Overridable Overloads Function createAllBinaryTiledLayerArray(ByVal geographicMapInterfaceArray As BasicGeographicMap()) As Layer()
        Dim tiledLayerArray As Layer() = New Layer((geographicMapInterfaceArray.Length) - 1) {}
        Return Me.getAllBinaryTiledLayerArray(geographicMapInterfaceArray, tiledLayerArray, 0)
        End Function
    

        Public Overridable Overloads Function getAllBinaryTiledLayerArray(ByVal geographicMapInterfaceArray As BasicGeographicMap(), ByVal tiledLayerArray As Layer(), ByVal startIndex As Integer) As Layer()
        Dim geographicMapInterface_ As BasicGeographicMap = Nothing
        Dim size As Integer = geographicMapInterfaceArray.Length
        Dim count As Integer = 0
        If True Then
        Dim index As Integer = size + startIndex
        Do While (JR.preDec(index)) >= startIndex
            geographicMapInterface_ = geographicMapInterfaceArray(index)
            tiledLayerArray(JR.postInc(count)) = geographicMapInterface_.getAllBinaryTiledLayer()
        jcontinue3:
        Loop
        End If
        jbreak3:
        Return tiledLayerArray
        End Function
    

        Public Overridable Overloads Sub move(ByVal geographicMapInterfaceArray As BasicGeographicMap(), ByVal dx As Integer, ByVal dy As Integer)
        Dim geographicMapInterface_ As BasicGeographicMap = Nothing
        Dim size As Integer = geographicMapInterfaceArray.Length
        If True Then
        Dim index As Integer = size
        Do While (JR.preDec(index)) >= 0
            geographicMapInterface_ = geographicMapInterfaceArray(index)
            geographicMapInterface_.getAllBinaryTiledLayer().moveDXY(dx, dy)
        jcontinue4:
        Loop
        End If
        jbreak4:
        End Sub
    

        Public Overridable Overloads Sub setPosition(ByVal geographicMapInterfaceArray As BasicGeographicMap(), ByVal x As Integer, ByVal y As Integer)
        Dim geographicMapInterface_ As BasicGeographicMap = Nothing
        Dim size As Integer = geographicMapInterfaceArray.Length
        If True Then
        Dim index As Integer = size
        Do While (JR.preDec(index)) >= 0
            geographicMapInterface_ = geographicMapInterfaceArray(index)
            geographicMapInterface_.getAllBinaryTiledLayer().setPosition(x, y, geographicMapInterface_.getAllBinaryTiledLayer().getZP())
        jcontinue5:
        Loop
        End If
        jbreak5:
        End Sub
    End Class

End Namespace

