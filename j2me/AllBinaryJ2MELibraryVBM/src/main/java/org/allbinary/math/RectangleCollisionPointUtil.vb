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

    Public Class RectangleCollisionPointUtil
    

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function allPointsInside(ByVal rectX1 As Integer, ByVal rectY1 As Integer, ByVal rectX2 As Integer, ByVal rectY2 As Integer, ByVal list As BasicArrayList) As Boolean
        Dim rectangleCollisionUtil_ As RectangleCollisionUtil = RectangleCollisionUtil.getInstance()
        Dim point As GPoint = Nothing
        If True Then
        Dim index As Integer = list.size()
        Do While (JR.preDec(index)) >= 0
            point = CType(list.f_objectArray(index), GPoint)
            If Not (rectangleCollisionUtil_.isInside(rectX1, rectY1, rectX2, rectY2, point.getX(), point.getY())) Then
                Return False
            End If
        jcontinue1:
        Loop
        End If
        jbreak1:
        Return True
        End Function
    

        Public Shared Overloads Function allPointsInsideCell(ByVal rectX1 As Integer, ByVal rectY1 As Integer, ByVal rectX2 As Integer, ByVal rectY2 As Integer, ByVal list As BasicArrayList, ByVal xCellSize As Integer, ByVal yCellSize As Integer) As Boolean
        Dim rectangleCollisionUtil_ As RectangleCollisionUtil = RectangleCollisionUtil.getInstance()
        Dim point As GPoint = Nothing
        If True Then
        Dim index As Integer = list.size()
        Do While (JR.preDec(index)) >= 0
            point = CType(list.f_objectArray(index), GPoint)
            If Not (rectangleCollisionUtil_.isInside(rectX1, rectY1, rectX2, rectY2, point.getX() * xCellSize, point.getY() * yCellSize)) Then
                Return False
            End If
        jcontinue2:
        Loop
        End If
        jbreak2:
        Return True
        End Function
    End Class

End Namespace

