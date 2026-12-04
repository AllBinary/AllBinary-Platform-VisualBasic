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

    Public Class BasicTouchButtonCellPositionFactory
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_TOP_RIGHT As CellPosition
        Public f_TOP_LEFT As CellPosition
        Public f_SECOND_FROM_TOP_LEFT As CellPosition
        Public f_SECOND_FROM_TOP_RIGHT As CellPosition
        Public f_TOP_SECOND_FROM_LEFT As CellPosition
        Public f_TOP_SECOND_FROM_RIGHT As CellPosition
        Public f_BOTTOM_RIGHT As CellPosition
        Public f_BOTTOM_SECOND_FROM_RIGHT As CellPosition
        Public f_SECOND_FROM_BOTTOM_RIGHT As CellPosition
        Public f_THIRD_FROM_BOTTOM_RIGHT As CellPosition
        Public f_FOURTH_FROM_BOTTOM_RIGHT As CellPosition
        Public f_SECOND_FROM_BOTTOM_SECOND_FROM_RIGHT As CellPosition
        Public f_SECOND_FROM_BOTTOM_THIRD_FROM_RIGHT As CellPosition
        Public f_SECOND_FROM_BOTTOM_FOURTH_FROM_RIGHT As CellPosition
        Public f_BOTTOM_THIRD_FROM_RIGHT As CellPosition
        Public f_BOTTOM_FOURTH_FROM_RIGHT As CellPosition
        Public f_BOTTOM_SECOND_FROM_LEFT As CellPosition
        Public f_SECOND_FROM_BOTTOM_LEFT As CellPosition
        Public f_THIRD_FROM_BOTTOM_LEFT As CellPosition
        Public f_BOTTOM_LEFT As CellPosition
        Public f_SECOND_FROM_BOTTOM_SECOND_FROM_LEFT As CellPosition

        Private Sub jfields_BasicTouchButtonCellPositionFactory()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
        End Sub
    

        Public Sub New()
            Me.jfields_BasicTouchButtonCellPositionFactory()
        Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, Me.f_commonStrings.f_CONSTRUCTOR)
        Dim touchButtonLocationHelper_ As TouchButtonLocationHelper = New TouchButtonLocationHelper()
        Dim cellPositionFactory_ As CellPositionFactory = CellPositionFactory.getInstance()
        cellPositionFactory_.init(touchButtonLocationHelper_.getTotalColumns(), touchButtonLocationHelper_.getTotalRows())
        Me.f_TOP_LEFT = cellPositionFactory_.getInstanceColRow(0, 0)
        Me.f_TOP_RIGHT = cellPositionFactory_.getInstanceColRow(touchButtonLocationHelper_.getTotalColumns() - 1, 0)
        Me.f_BOTTOM_LEFT = cellPositionFactory_.getInstanceColRow(0, touchButtonLocationHelper_.getTotalRows() - 1)
        Me.f_BOTTOM_RIGHT = cellPositionFactory_.getInstanceColRow(touchButtonLocationHelper_.getTotalColumns() - 1, touchButtonLocationHelper_.getTotalRows() - 1)
        Me.f_BOTTOM_SECOND_FROM_RIGHT = cellPositionFactory_.getInstanceColRow(touchButtonLocationHelper_.getTotalColumns() - 2, touchButtonLocationHelper_.getTotalRows() - 1)
        Me.f_SECOND_FROM_BOTTOM_RIGHT = cellPositionFactory_.getInstanceColRow(touchButtonLocationHelper_.getTotalColumns() - 1, touchButtonLocationHelper_.getTotalRows() - 2)
        Me.f_SECOND_FROM_BOTTOM_SECOND_FROM_RIGHT = cellPositionFactory_.getInstanceColRow(touchButtonLocationHelper_.getTotalColumns() - 2, touchButtonLocationHelper_.getTotalRows() - 2)
        Me.f_BOTTOM_SECOND_FROM_LEFT = cellPositionFactory_.getInstanceColRow(1, touchButtonLocationHelper_.getTotalRows() - 1)
        Me.f_SECOND_FROM_BOTTOM_LEFT = cellPositionFactory_.getInstanceColRow(0, touchButtonLocationHelper_.getTotalRows() - 2)
        Me.f_SECOND_FROM_BOTTOM_SECOND_FROM_LEFT = cellPositionFactory_.getInstanceColRow(1, touchButtonLocationHelper_.getTotalRows() - 2)
        If touchButtonLocationHelper_.getTotalRows() > 2 Then
            Me.f_SECOND_FROM_TOP_LEFT = cellPositionFactory_.getInstanceColRow(0, 1)
            Me.f_SECOND_FROM_TOP_RIGHT = cellPositionFactory_.getInstanceColRow(touchButtonLocationHelper_.getTotalColumns() - 1, 1)
        Else
            Me.f_SECOND_FROM_TOP_LEFT = cellPositionFactory_.f_NONE
            Me.f_SECOND_FROM_TOP_RIGHT = cellPositionFactory_.f_NONE
        End If
        If touchButtonLocationHelper_.getTotalRows() >= 4 Then
            Me.f_THIRD_FROM_BOTTOM_RIGHT = cellPositionFactory_.getInstanceColRow(touchButtonLocationHelper_.getTotalColumns() - 1, touchButtonLocationHelper_.getTotalRows() - 3)
            Me.f_FOURTH_FROM_BOTTOM_RIGHT = cellPositionFactory_.getInstanceColRow(touchButtonLocationHelper_.getTotalColumns() - 1, touchButtonLocationHelper_.getTotalRows() - 4)
            Me.f_THIRD_FROM_BOTTOM_LEFT = cellPositionFactory_.getInstanceColRow(0, touchButtonLocationHelper_.getTotalRows() - 3)
        Else
            Me.f_THIRD_FROM_BOTTOM_RIGHT = cellPositionFactory_.f_NONE
            Me.f_FOURTH_FROM_BOTTOM_RIGHT = cellPositionFactory_.f_NONE
            Me.f_THIRD_FROM_BOTTOM_LEFT = cellPositionFactory_.f_NONE
        End If
        If touchButtonLocationHelper_.getTotalColumns() >= 4 Then
            Me.f_SECOND_FROM_BOTTOM_THIRD_FROM_RIGHT = cellPositionFactory_.getInstanceColRow(touchButtonLocationHelper_.getTotalColumns() - 3, touchButtonLocationHelper_.getTotalRows() - 2)
            Me.f_SECOND_FROM_BOTTOM_FOURTH_FROM_RIGHT = cellPositionFactory_.getInstanceColRow(touchButtonLocationHelper_.getTotalColumns() - 4, touchButtonLocationHelper_.getTotalRows() - 2)
            Me.f_BOTTOM_THIRD_FROM_RIGHT = cellPositionFactory_.getInstanceColRow(touchButtonLocationHelper_.getTotalColumns() - 3, touchButtonLocationHelper_.getTotalRows() - 1)
            Me.f_BOTTOM_FOURTH_FROM_RIGHT = cellPositionFactory_.getInstanceColRow(touchButtonLocationHelper_.getTotalColumns() - 4, touchButtonLocationHelper_.getTotalRows() - 1)
            Me.f_TOP_SECOND_FROM_LEFT = cellPositionFactory_.getInstanceColRow(1, 0)
            Me.f_TOP_SECOND_FROM_RIGHT = cellPositionFactory_.getInstanceColRow(touchButtonLocationHelper_.getTotalColumns() - 2, 0)
        Else
            Me.f_SECOND_FROM_BOTTOM_THIRD_FROM_RIGHT = cellPositionFactory_.f_NONE
            Me.f_SECOND_FROM_BOTTOM_FOURTH_FROM_RIGHT = cellPositionFactory_.f_NONE
            Me.f_BOTTOM_THIRD_FROM_RIGHT = cellPositionFactory_.f_NONE
            Me.f_BOTTOM_FOURTH_FROM_RIGHT = cellPositionFactory_.f_NONE
            Me.f_TOP_SECOND_FROM_LEFT = cellPositionFactory_.f_NONE
            Me.f_TOP_SECOND_FROM_RIGHT = cellPositionFactory_.f_NONE
        End If
        End Sub
    End Class

End Namespace

