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
        Public Shared f_instance As RectangleCollisionUtil

        Shared Sub New()
            RectangleCollisionUtil.f_instance = New RectangleCollisionUtil()
        End Sub
    

        Public Shared Overloads Function getInstance() As RectangleCollisionUtil
        Return RectangleCollisionUtil.f_instance
        End Function
    

        Public Sub New()
        End Sub
    

        Public Overridable Overloads Function isCollision(ByVal rectX1 As Integer, ByVal rectY1 As Integer, ByVal rectX2 As Integer, ByVal rectY2 As Integer, ByVal rect2X1 As Integer, ByVal rect2Y1 As Integer, ByVal rect2X2 As Integer, ByVal rect2Y2 As Integer) As Boolean
        If (((rect2X1 >= rectX2) OrElse (rect2Y1 >= rectY2)) OrElse (rect2X2 <= rectX1)) OrElse (rect2Y2 <= rectY1) Then
            Return False
        Else
            Return True
        End If
        End Function
    

        Public Overridable Overloads Function isInside(ByVal rectX1 As Integer, ByVal rectY1 As Integer, ByVal rectX2 As Integer, ByVal rectY2 As Integer, ByVal x As Integer, ByVal y As Integer) As Boolean
        If (((x >= rectX2) OrElse (y >= rectY2)) OrElse (x <= rectX1)) OrElse (y <= rectY1) Then
            Return False
        Else
            Return True
        End If
        End Function
    End Class

End Namespace

