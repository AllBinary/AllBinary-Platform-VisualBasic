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

    Public Class GeographicMapDirectionUtil
        Public f_MESSAGE As String
        Public f_ERROR As String
        Public f_EQUAL As String
        Public Shared f_instance As GeographicMapDirectionUtil

        Shared Sub New()
            GeographicMapDirectionUtil.f_instance = New GeographicMapDirectionUtil()
        End Sub

        Private Sub jfields_GeographicMapDirectionUtil()
            Me.f_MESSAGE = "Cell Position should have been cached!!!"
            Me.f_ERROR = "Error: "
            Me.f_EQUAL = " == "
        End Sub
    

        Public Shared Overloads Function getInstance() As GeographicMapDirectionUtil
        Return GeographicMapDirectionUtil.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_GeographicMapDirectionUtil()
        End Sub
    

        Public Overridable Overloads Function getDirectionFromCellPositionToAdjacentCellPosition(ByVal fromGeographicMapCellPosition As GeographicMapCellPosition, ByVal toGeographicMapCellPosition As GeographicMapCellPosition) As Direction
        Dim fromColumn As Integer = fromGeographicMapCellPosition.getColumn()
        Dim fromRow As Integer = fromGeographicMapCellPosition.getRow()
        Dim goColumn As Integer = toGeographicMapCellPosition.getColumn()
        Dim goRow As Integer = toGeographicMapCellPosition.getRow()
        Dim directionFactory_ As DirectionFactory = DirectionFactory.getInstance()
        If (fromColumn - 1) = goColumn Then
            Return directionFactory_.f_LEFT
        ElseIf (fromColumn + 1) = goColumn Then
            Return directionFactory_.f_RIGHT
        ElseIf (fromRow - 1) = goRow Then
            Return directionFactory_.f_UP
        ElseIf (fromRow + 1) = goRow Then
            Return directionFactory_.f_DOWN
        ElseIf JR.same(fromGeographicMapCellPosition, toGeographicMapCellPosition) Then
            Return directionFactory_.f_NO_DIRECTION
        ElseIf (fromRow = goRow) AndAlso (fromColumn = goColumn) Then
            Throw JR.toThrow(New JException(Me.f_MESSAGE))
        End If
        Return directionFactory_.f_NOT_BORDERED_WITH
        End Function
    

        Public Overridable Overloads Function getEightDirectionFromCellPositionToAdjacentCellPosition(ByVal fromGeographicMapCellPosition As GeographicMapCellPosition, ByVal toGeographicMapCellPosition As GeographicMapCellPosition) As Direction
        Dim fromColumn As Integer = fromGeographicMapCellPosition.getColumn()
        Dim fromRow As Integer = fromGeographicMapCellPosition.getRow()
        Dim goColumn As Integer = toGeographicMapCellPosition.getColumn()
        Dim goRow As Integer = toGeographicMapCellPosition.getRow()
        Dim directionFactory_ As DirectionFactory = DirectionFactory.getInstance()
        If fromRow = goRow Then
            If (fromColumn - 1) = goColumn Then
                Return directionFactory_.f_LEFT
            ElseIf (fromColumn + 1) = goColumn Then
                Return directionFactory_.f_RIGHT
            End If
        ElseIf (fromRow - 1) = goRow Then
            If fromColumn = goColumn Then
                Return directionFactory_.f_UP
            End If
            If (fromColumn - 1) = goColumn Then
                Return directionFactory_.f_UP_LEFT
            ElseIf (fromColumn + 1) = goColumn Then
                Return directionFactory_.f_UP_RIGHT
            End If
        ElseIf (fromRow + 1) = goRow Then
            If fromColumn = goColumn Then
                Return directionFactory_.f_DOWN
            End If
            If (fromColumn - 1) = goColumn Then
                Return directionFactory_.f_DOWN_LEFT
            ElseIf (fromColumn + 1) = goColumn Then
                Return directionFactory_.f_DOWN_RIGHT
            End If
        ElseIf JR.same(fromGeographicMapCellPosition, toGeographicMapCellPosition) Then
            Return directionFactory_.f_NO_DIRECTION
        ElseIf (fromRow = goRow) AndAlso (fromColumn = goColumn) Then
            Throw JR.toThrow(New JException(Me.f_MESSAGE))
        End If
        Return directionFactory_.f_NOT_BORDERED_WITH
        End Function
    

        Public Overridable Overloads Function getDirectionFromCellPositionToCellPosition(ByVal fromGeographicMapCellPosition As GeographicMapCellPosition, ByVal toGeographicMapCellPosition As GeographicMapCellPosition) As Direction
        Dim fromColumn As Integer = fromGeographicMapCellPosition.getColumn()
        Dim fromRow As Integer = fromGeographicMapCellPosition.getRow()
        Dim goColumn As Integer = toGeographicMapCellPosition.getColumn()
        Dim goRow As Integer = toGeographicMapCellPosition.getRow()
        Dim directionFactory_ As DirectionFactory = DirectionFactory.getInstance()
        If fromColumn > goColumn Then
            Return directionFactory_.f_LEFT
        ElseIf fromColumn < goColumn Then
            Return directionFactory_.f_RIGHT
        ElseIf fromRow > goRow Then
            Return directionFactory_.f_UP
        ElseIf fromRow < goRow Then
            Return directionFactory_.f_DOWN
        End If
        Dim stringMaker_ As StringMaker = New StringMaker()
        Dim string_ As String = JR.toString(stringMaker_.append(CellPosition.toStringCellPosition(fromGeographicMapCellPosition)).append(" == ").append(CellPosition.toStringCellPosition(toGeographicMapCellPosition)))
        stringMaker_.delete(0, stringMaker_.length())
        Throw JR.toThrow(New JException(JR.toString(stringMaker_.append("Error: ").append(string_))))
        End Function
    

        Public Overridable Overloads Function getEightDirectionFromCellPositionToCellPosition(ByVal fromGeographicMapCellPosition As GeographicMapCellPosition, ByVal toGeographicMapCellPosition As GeographicMapCellPosition) As Direction
        Dim fromColumn As Integer = fromGeographicMapCellPosition.getColumn()
        Dim fromRow As Integer = fromGeographicMapCellPosition.getRow()
        Dim goColumn As Integer = toGeographicMapCellPosition.getColumn()
        Dim goRow As Integer = toGeographicMapCellPosition.getRow()
        Dim directionFactory_ As DirectionFactory = DirectionFactory.getInstance()
        If JR.same(fromGeographicMapCellPosition, toGeographicMapCellPosition) Then
            Return directionFactory_.f_NO_DIRECTION
        ElseIf fromRow = goRow Then
            If fromColumn > goColumn Then
                Return directionFactory_.f_LEFT
            ElseIf fromColumn < goColumn Then
                Return directionFactory_.f_RIGHT
            End If
        ElseIf fromRow > goRow Then
            If fromColumn > goColumn Then
                Return directionFactory_.f_UP_LEFT
            ElseIf fromColumn < goColumn Then
                Return directionFactory_.f_UP_RIGHT
            ElseIf fromColumn = goColumn Then
                Return directionFactory_.f_UP
            End If
        ElseIf fromRow < goRow Then
            If fromColumn > goColumn Then
                Return directionFactory_.f_DOWN_LEFT
            ElseIf fromColumn < goColumn Then
                Return directionFactory_.f_DOWN_RIGHT
            ElseIf fromColumn = goColumn Then
                Return directionFactory_.f_DOWN
            End If
        End If
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append(Me.f_ERROR)
        stringBuffer.append(CellPosition.toStringCellPosition(fromGeographicMapCellPosition))
        stringBuffer.append(Me.f_EQUAL)
        stringBuffer.append(CellPosition.toStringCellPosition(toGeographicMapCellPosition))
        Throw JR.toThrow(New JException(JR.toString(stringBuffer)))
        End Function
    End Class

End Namespace

