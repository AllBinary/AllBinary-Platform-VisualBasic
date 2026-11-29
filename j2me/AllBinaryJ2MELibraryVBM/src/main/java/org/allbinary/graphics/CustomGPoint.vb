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

    Public Class CustomGPoint
        Inherits GPoint
        Public f_cx As Integer
        Public f_cy As Integer
        Public f_cz As Integer
        Public Shared f_NULL_CUSTOM_POINT As CustomGPoint

        Shared Sub New()
            CustomGPoint.f_NULL_CUSTOM_POINT = New CustomGPoint(0, 0, 0)
        End Sub
    

        Public Shared Overloads Function getInstance(ByVal point As GPoint) As CustomGPoint
        Return New CustomGPoint(point.getX(), point.getY(), point.getZ())
        End Function
    

        Public Shared Overloads Function getInstance3(ByVal x As Integer, ByVal y As Integer) As CustomGPoint
        Return New CustomGPoint(x, y, 3)
        End Function
    

        Public Sub New(ByVal x As Integer, ByVal y As Integer, ByVal z As Integer)
            MyBase.New(x, y, z)
        
        End Sub
    

        Public Overridable Overloads Sub setX(ByVal x As Integer)
        Me.f_cx = x
        End Sub
    

        Public Overloads Overrides Function getX() As Integer
        Return Me.f_cx
        End Function
    

        Public Overridable Overloads Sub setY(ByVal y As Integer)
        Me.f_cy = y
        End Sub
    

        Public Overloads Overrides Function getY() As Integer
        Return Me.f_cy
        End Function
    

        Public Overridable Overloads Sub setZ(ByVal z As Integer)
        Me.f_cz = z
        End Sub
    

        Public Overloads Overrides Function getZ() As Integer
        Return Me.f_cz
        End Function
    End Class

End Namespace

