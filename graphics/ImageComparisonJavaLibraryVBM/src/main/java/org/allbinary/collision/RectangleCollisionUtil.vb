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

    Public Class RectangleCollisionUtil
    

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function isCollision(ByVal rectangle_ As Rectangle, ByVal point As GPoint) As Boolean
        If (((point.getX() > ((rectangle_.f_x) + rectangle_.getWidth())) OrElse (point.getY() > ((rectangle_.f_y) + rectangle_.getHeight()))) OrElse (point.getX() < rectangle_.f_x)) OrElse (point.getY() < rectangle_.f_y) Then
            Return False
        Else
            Return True
        End If
        End Function
    

        Public Shared Overloads Function isCollision(ByVal rectangle1 As Rectangle, ByVal rectangle2 As Rectangle) As Boolean
        Return RectangleCollisionUtil.isCollision(rectangle1.f_x, rectangle1.f_y, rectangle1.f_x + rectangle1.f_width, rectangle1.f_y + rectangle1.f_height, rectangle2.f_x, rectangle2.f_y, rectangle2.f_x + rectangle2.f_width, rectangle2.f_y + rectangle2.f_height)
        End Function
    

        Public Shared Overloads Function isCollision(ByVal rectX1 As Integer, ByVal rectY1 As Integer, ByVal rectX2 As Integer, ByVal rectY2 As Integer, ByVal rect2X1 As Integer, ByVal rect2Y1 As Integer, ByVal rect2X2 As Integer, ByVal rect2Y2 As Integer) As Boolean
        If (((rect2X1 >= rectX2) OrElse (rect2Y1 >= rectY2)) OrElse (rect2X2 <= rectX1)) OrElse (rect2Y2 <= rectY1) Then
            Return False
        Else
            Return True
        End If
        End Function
    End Class

End Namespace

