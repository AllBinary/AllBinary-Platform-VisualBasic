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

    Public Class GeographicMapCellPosition
        Inherits CellPosition
        Public f_point As GPoint
        Public f_midPoint As GPoint
    

        Public Sub New(ByVal column As Integer, ByVal row As Integer, ByVal columns As Integer, ByVal rows As Integer, ByVal width As Integer, ByVal height As Integer)
            MyBase.New(column, row, columns, rows)
        
        Dim x As Integer = Me.getColumn() * width
        Dim y As Integer = Me.getRow() * height
        Dim pointFactory_ As PointFactory = PointFactory.getInstance()
        Me.f_point = pointFactory_.createXY(x, y)
        Me.f_midPoint = pointFactory_.createXY(x + (width >> 1), y + (height >> 1))
        End Sub
    

        Public Overridable Overloads Function getPoint() As GPoint
        Return Me.f_point
        End Function
    

        Public Overridable Overloads Function getMidPoint() As GPoint
        Return Me.f_midPoint
        End Function
    

        Public Overridable Overloads Sub setMidPoint(ByVal midPoint As GPoint)
        Me.f_midPoint = midPoint
        End Sub
    End Class

End Namespace

