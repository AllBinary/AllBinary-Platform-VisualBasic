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

    Public Class DropCellPositionHistory
        Public f_cellPositionFactory As CellPositionFactory
        Public f_positionList As BasicArrayList
        Public f_layerList As BasicArrayList
        Public Shared f_SINGLETON As DropCellPositionHistory

        Shared Sub New()
            DropCellPositionHistory.f_SINGLETON = New DropCellPositionHistory()
        End Sub

        Public Sub New()
            Me.jfields_DropCellPositionHistory()
        End Sub

        Private Sub jfields_DropCellPositionHistory()
            Me.f_cellPositionFactory = CellPositionFactory.getInstance()
            Me.f_positionList = New BasicArrayListD()
            Me.f_layerList = New BasicArrayListD()
        End Sub
    

        Public Shared Overloads Function getInstance() As DropCellPositionHistory
        Return DropCellPositionHistory.f_SINGLETON
        End Function
    

        Public Overridable Overloads Sub add(ByVal cellPosition As CellPosition, ByVal layerInterface As AllBinaryLayer)
        Me.f_positionList.add(cellPosition)
        Me.f_layerList.add(layerInterface)
        End Sub
    

        Public Overridable Overloads Sub addAll(ByVal list As BasicArrayList, ByVal layerInterface As AllBinaryLayer)
        If True Then
        Dim index As Integer = list.size() - 1
        Do While index >= 0
            Me.add(CType(list.[get](index), CellPosition), layerInterface)
        jcontinue1:
            index -= 1
        Loop
        End If
        jbreak1:
        End Sub
    

        Public Overridable Overloads Sub remove(ByVal cellPosition As CellPosition)
        Dim index As Integer = Me.f_positionList.indexOf(cellPosition)
        If index >= 0 Then
            Me.f_positionList.removeAt(index)
            Me.f_layerList.removeAt(index)
        End If
        End Sub
    

        Public Overridable Overloads Sub removeAll(ByVal layerInterface As AllBinaryLayer)
        Dim index As Integer = 0
        Do While index <> (-1)
            index = Me.f_layerList.indexOf(layerInterface)
            If index >= 0 Then
                Me.f_positionList.removeAt(index)
                Me.f_layerList.removeAt(index)
            End If
        jcontinue2:
        Loop
        jbreak2:
        End Sub
    

        Public Overridable Overloads Sub clear()
        Me.f_positionList.clear()
        Me.f_layerList.clear()
        End Sub
    

        Public Overridable Overloads Function isCellPositionWithDrop(ByVal cellPosition As CellPosition) As Boolean
        Return Me.f_positionList.contains(cellPosition)
        End Function
    

        Public Overridable Overloads Function anyCellPositionWithDrop(ByVal list As BasicArrayList) As Boolean
        If True Then
        Dim index As Integer = list.size() - 1
        Do While index >= 0
            If Me.isCellPositionWithDrop(CType(list.[get](index), CellPosition)) Then
                Return True
            End If
        jcontinue3:
            index -= 1
        Loop
        End If
        jbreak3:
        Return False
        End Function
    

        Public Overridable Overloads Function getCellPositionWithDrop(ByVal list As BasicArrayList) As CellPosition
        Dim cellPosition As CellPosition = Nothing
        If True Then
        Dim index As Integer = list.size() - 1
        Do While index >= 0
            cellPosition = CType(list.[get](index), CellPosition)
            If Me.isCellPositionWithDrop(cellPosition) Then
                Return cellPosition
            End If
        jcontinue4:
            index -= 1
        Loop
        End If
        jbreak4:
        Return Me.f_cellPositionFactory.f_NONE
        End Function
    

        Public Overridable Overloads Function getLayerInterface(ByVal cellPosition As CellPosition) As AllBinaryLayer
        Dim index As Integer = Me.f_positionList.indexOf(cellPosition)
        If index >= 0 Then
            Return CType(Me.f_layerList.[get](index), AllBinaryLayer)
        Else
            Return AllBinaryLayer.f_NULL_ALLBINARY_LAYER
        End If
        End Function
    End Class

End Namespace

