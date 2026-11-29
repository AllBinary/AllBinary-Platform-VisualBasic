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
        Dim touchButtonLocationHelper As TouchButtonLocationHelper = New TouchButtonLocationHelper()
        Dim cellPositionFactory As CellPositionFactory = CellPositionFactory.getInstance()
        cellPositionFactory.init(touchButtonLocationHelper.getTotalColumns(), touchButtonLocationHelper.getTotalRows())
        Me.f_TOP_LEFT = cellPositionFactory.getInstanceColRow(0, 0)
        Me.f_TOP_RIGHT = cellPositionFactory.getInstanceColRow(touchButtonLocationHelper.getTotalColumns() - 1, 0)
        Me.f_BOTTOM_LEFT = cellPositionFactory.getInstanceColRow(0, touchButtonLocationHelper.getTotalRows() - 1)
        Me.f_BOTTOM_RIGHT = cellPositionFactory.getInstanceColRow(touchButtonLocationHelper.getTotalColumns() - 1, touchButtonLocationHelper.getTotalRows() - 1)
        Me.f_BOTTOM_SECOND_FROM_RIGHT = cellPositionFactory.getInstanceColRow(touchButtonLocationHelper.getTotalColumns() - 2, touchButtonLocationHelper.getTotalRows() - 1)
        Me.f_SECOND_FROM_BOTTOM_RIGHT = cellPositionFactory.getInstanceColRow(touchButtonLocationHelper.getTotalColumns() - 1, touchButtonLocationHelper.getTotalRows() - 2)
        Me.f_SECOND_FROM_BOTTOM_SECOND_FROM_RIGHT = cellPositionFactory.getInstanceColRow(touchButtonLocationHelper.getTotalColumns() - 2, touchButtonLocationHelper.getTotalRows() - 2)
        Me.f_BOTTOM_SECOND_FROM_LEFT = cellPositionFactory.getInstanceColRow(1, touchButtonLocationHelper.getTotalRows() - 1)
        Me.f_SECOND_FROM_BOTTOM_LEFT = cellPositionFactory.getInstanceColRow(0, touchButtonLocationHelper.getTotalRows() - 2)
        Me.f_SECOND_FROM_BOTTOM_SECOND_FROM_LEFT = cellPositionFactory.getInstanceColRow(1, touchButtonLocationHelper.getTotalRows() - 2)
        If touchButtonLocationHelper.getTotalRows() > 2 Then
            Me.f_SECOND_FROM_TOP_LEFT = cellPositionFactory.getInstanceColRow(0, 1)
            Me.f_SECOND_FROM_TOP_RIGHT = cellPositionFactory.getInstanceColRow(touchButtonLocationHelper.getTotalColumns() - 1, 1)
        Else
            Me.f_SECOND_FROM_TOP_LEFT = cellPositionFactory.f_NONE
            Me.f_SECOND_FROM_TOP_RIGHT = cellPositionFactory.f_NONE
        End If
        If touchButtonLocationHelper.getTotalRows() >= 4 Then
            Me.f_THIRD_FROM_BOTTOM_RIGHT = cellPositionFactory.getInstanceColRow(touchButtonLocationHelper.getTotalColumns() - 1, touchButtonLocationHelper.getTotalRows() - 3)
            Me.f_FOURTH_FROM_BOTTOM_RIGHT = cellPositionFactory.getInstanceColRow(touchButtonLocationHelper.getTotalColumns() - 1, touchButtonLocationHelper.getTotalRows() - 4)
            Me.f_THIRD_FROM_BOTTOM_LEFT = cellPositionFactory.getInstanceColRow(0, touchButtonLocationHelper.getTotalRows() - 3)
        Else
            Me.f_THIRD_FROM_BOTTOM_RIGHT = cellPositionFactory.f_NONE
            Me.f_FOURTH_FROM_BOTTOM_RIGHT = cellPositionFactory.f_NONE
            Me.f_THIRD_FROM_BOTTOM_LEFT = cellPositionFactory.f_NONE
        End If
        If touchButtonLocationHelper.getTotalColumns() >= 4 Then
            Me.f_SECOND_FROM_BOTTOM_THIRD_FROM_RIGHT = cellPositionFactory.getInstanceColRow(touchButtonLocationHelper.getTotalColumns() - 3, touchButtonLocationHelper.getTotalRows() - 2)
            Me.f_SECOND_FROM_BOTTOM_FOURTH_FROM_RIGHT = cellPositionFactory.getInstanceColRow(touchButtonLocationHelper.getTotalColumns() - 4, touchButtonLocationHelper.getTotalRows() - 2)
            Me.f_BOTTOM_THIRD_FROM_RIGHT = cellPositionFactory.getInstanceColRow(touchButtonLocationHelper.getTotalColumns() - 3, touchButtonLocationHelper.getTotalRows() - 1)
            Me.f_BOTTOM_FOURTH_FROM_RIGHT = cellPositionFactory.getInstanceColRow(touchButtonLocationHelper.getTotalColumns() - 4, touchButtonLocationHelper.getTotalRows() - 1)
            Me.f_TOP_SECOND_FROM_LEFT = cellPositionFactory.getInstanceColRow(1, 0)
            Me.f_TOP_SECOND_FROM_RIGHT = cellPositionFactory.getInstanceColRow(touchButtonLocationHelper.getTotalColumns() - 2, 0)
        Else
            Me.f_SECOND_FROM_BOTTOM_THIRD_FROM_RIGHT = cellPositionFactory.f_NONE
            Me.f_SECOND_FROM_BOTTOM_FOURTH_FROM_RIGHT = cellPositionFactory.f_NONE
            Me.f_BOTTOM_THIRD_FROM_RIGHT = cellPositionFactory.f_NONE
            Me.f_BOTTOM_FOURTH_FROM_RIGHT = cellPositionFactory.f_NONE
            Me.f_TOP_SECOND_FROM_LEFT = cellPositionFactory.f_NONE
            Me.f_TOP_SECOND_FROM_RIGHT = cellPositionFactory.f_NONE
        End If
        End Sub
    End Class

End Namespace

