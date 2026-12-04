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

    Public Class PointFactory
        Public Shared f_pointArray As Point()()

        Shared Sub New()
            PointFactory.f_pointArray = JR.newArray2(Of Point)(3000, 3000)
        End Sub
    

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance(ByVal x As Integer, ByVal y As Integer) As Point
        Dim point_ As Point = PointFactory.f_pointArray(x)(y)
        If point_ Is Nothing Then
            PointFactory.f_pointArray(x)(y) = New Point(x, y)
            point_ = PointFactory.f_pointArray(x)(y)
        End If
        Return point_
        End Function
    End Class

End Namespace

