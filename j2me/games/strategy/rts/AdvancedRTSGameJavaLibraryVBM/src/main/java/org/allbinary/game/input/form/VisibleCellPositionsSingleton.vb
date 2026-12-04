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

    Public Class VisibleCellPositionsSingleton
        Implements BuildingEventListenerInterface, ScrollMapEventListenerInterface
        Public f_stationaryVisibleCellPositions As Short()()
        Public f_visibleCellPositions As Short()()
        Public f_currentlyVisibleCellPositions As Short()()
        Public f_ALL_VISIBLE_TILEDLAYER As SimpleTiledLayer
        Public f_simpleTiledLayer As SimpleTiledLayer
        Public f_paintSimpleTiledLayer As SimpleTiledLayer
        Public f_currentIndex As Integer
        Public Shared f_instance As VisibleCellPositionsSingleton

        Shared Sub New()
            VisibleCellPositionsSingleton.f_instance = New VisibleCellPositionsSingleton()
        End Sub

        Private Sub jfields_VisibleCellPositionsSingleton()
            Me.f_stationaryVisibleCellPositions = NullUtil.getInstance().f_NULL_SHORT_ARRAY_ARRAY
            Me.f_visibleCellPositions = NullUtil.getInstance().f_NULL_SHORT_ARRAY_ARRAY
            Me.f_currentlyVisibleCellPositions = NullUtil.getInstance().f_NULL_SHORT_ARRAY_ARRAY
            Me.f_ALL_VISIBLE_TILEDLAYER = New SimpleTiledLayer(0, 0, 0, 0)
            Me.f_simpleTiledLayer = Me.f_ALL_VISIBLE_TILEDLAYER
            Me.f_paintSimpleTiledLayer = Me.f_ALL_VISIBLE_TILEDLAYER
        End Sub
    

        Public Shared Overloads Function getInstance() As VisibleCellPositionsSingleton
        Return VisibleCellPositionsSingleton.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_VisibleCellPositionsSingleton()
        LocalPlayerBuildingEventHandler.getInstance().addListenerInterface(Me)
        ScrollMapEventHandler.getInstance().addListenerInterface(Me)
        End Sub
    

        Public Overridable Overloads Sub init(ByVal simpleTiledLayer_ As SimpleTiledLayer)
        Me.f_paintSimpleTiledLayer = Me.f_ALL_VISIBLE_TILEDLAYER
        Me.f_currentIndex = 0
        Dim rows As Integer = simpleTiledLayer_.getRows()
        Dim columns As Integer = simpleTiledLayer_.getColumns()
        Me.f_stationaryVisibleCellPositions = JR.newArray2(Of Short)(rows, columns)
        Me.f_visibleCellPositions = JR.newArray2(Of Short)(rows, columns)
        Me.f_currentlyVisibleCellPositions = JR.newArray2(Of Short)(rows, columns)
        Me.setSimpleTiledLayer(simpleTiledLayer_)
        End Sub
    

        Public Overridable Overloads Sub onEvent(ByVal eventObject As AllBinaryEventObject)
        ForcedLogUtil.log(EventStrings.getInstance().f_PERFORMANCE_MESSAGE, Me)
        End Sub
    

        Public Overridable Overloads Sub onBuildingEvent(ByVal [event] As RTSLayerEvent)
        Me.f_paintSimpleTiledLayer = Me.f_simpleTiledLayer
        End Sub
    

        Public Overridable Overloads Sub onMoveEvent(ByVal scrollMapEvent_ As ScrollMapEvent)
        Me.move(scrollMapEvent_.getDx(), scrollMapEvent_.getDy())
        End Sub
    

        Public Overridable Overloads Sub addStationaryCellPositions(ByVal list As BasicArrayList)
        If True Then
        Dim index As Integer = list.size() - 1
        Do While index >= 0
            Dim cellPosition_ As CellPosition = CType(list.[get](index), CellPosition)
            Me.f_stationaryVisibleCellPositions(cellPosition_.getRow())(cellPosition_.getColumn()) += 1
        jcontinue1:
            index -= 1
        Loop
        End If
        jbreak1:
        End Sub
    

        Public Overridable Overloads Sub removeStationaryCellPositions(ByVal list As BasicArrayList)
        If True Then
        Dim index As Integer = list.size() - 1
        Do While index >= 0
            Dim cellPosition_ As CellPosition = CType(list.[get](index), CellPosition)
            Me.f_stationaryVisibleCellPositions(cellPosition_.getRow())(cellPosition_.getColumn()) -= 1
        jcontinue2:
            index -= 1
        Loop
        End If
        jbreak2:
        End Sub
    

        Public Overridable Overloads Sub update()
        If Me.f_currentIndex = 0 Then
            Dim temp As Short()() = Me.f_currentlyVisibleCellPositions
            Me.f_currentlyVisibleCellPositions = Me.f_visibleCellPositions
            Me.f_visibleCellPositions = temp
            If True Then
            Dim index As Integer = Me.f_visibleCellPositions.Length - 1
            Do While index >= 0
                If True Then
                Dim index2 As Integer = Me.f_visibleCellPositions(0).Length - 1
                Do While index2 >= 0
                    Me.f_visibleCellPositions(index)(index2) = Me.f_stationaryVisibleCellPositions(index)(index2)
                jcontinue4:
                    index2 -= 1
                Loop
                End If
                jbreak4:
            jcontinue3:
                index -= 1
            Loop
            End If
            jbreak3:
        End If
        Me.f_currentIndex += 1
        If Me.f_currentIndex > 10 Then
            Me.f_currentIndex = 0
        End If
        End Sub
    

        Public Overridable Overloads Function shouldProcess() As Boolean
        If Me.f_currentIndex = 0 Then
            Return True
        Else
            Return False
        End If
        End Function
    

        Public Overridable Overloads Sub addCellPositions(ByVal list As BasicArrayList)
        If True Then
        Dim index As Integer = list.size() - 1
        Do While index >= 0
            Dim cellPosition_ As CellPosition = CType(list.[get](index), CellPosition)
            Me.f_visibleCellPositions(cellPosition_.getRow())(cellPosition_.getColumn()) += 1
        jcontinue5:
            index -= 1
        Loop
        End If
        jbreak5:
        End Sub
    

        Public Overridable Overloads Function isVisible(ByVal cellPosition_ As CellPosition) As Boolean
        If Me.f_visibleCellPositions(cellPosition_.getRow())(cellPosition_.getColumn()) > 0 Then
            Return True
        Else
            Return False
        End If
        End Function
    

        Public Overridable Overloads Sub move(ByVal dx As Integer, ByVal dy As Integer)
        Me.getSimpleTiledLayer().moveDXY(dx, dy)
        End Sub
    

        Public Overridable Overloads Sub paint(ByVal graphics_ As Graphics)
        Me.f_paintSimpleTiledLayer.paint(graphics_, Me.f_currentlyVisibleCellPositions)
        End Sub
    

        Public Overloads Sub setSimpleTiledLayer(ByVal simpleTiledLayer_ As SimpleTiledLayer)
        Me.f_simpleTiledLayer = simpleTiledLayer_
        End Sub
    

        Public Overridable Overloads Function getSimpleTiledLayer() As SimpleTiledLayer
        Return Me.f_simpleTiledLayer
        End Function

        Private Sub jimpl_BuildingEventListenerInterface_onBuildingEvent_1(ByVal jp0 As RTSLayerEvent) Implements BuildingEventListenerInterface.onBuildingEvent
            Me.onBuildingEvent(jp0)
        End Sub

        Private Sub jimpl_ScrollMapEventListenerInterface_onMoveEvent_1(ByVal jp0 As ScrollMapEvent) Implements ScrollMapEventListenerInterface.onMoveEvent
            Me.onMoveEvent(jp0)
        End Sub

        Private Sub jimpl_EventListenerInterface_onEvent_1(ByVal jp0 As AllBinaryEventObject) Implements EventListenerInterface.onEvent
            Me.onEvent(jp0)
        End Sub
    End Class

End Namespace

