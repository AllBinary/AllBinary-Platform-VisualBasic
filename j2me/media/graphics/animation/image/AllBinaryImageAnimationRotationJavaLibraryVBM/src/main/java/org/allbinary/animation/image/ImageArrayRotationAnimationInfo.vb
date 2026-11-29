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

    Public Class ImageArrayRotationAnimationInfo
        Public f_imageArray As Image()
        Public f_angleIncrement As Integer
        Public f_totalAngle As Integer
        Public f_dx As Integer
        Public f_dy As Integer
    

        Public Sub New(ByVal imageArray As Image(), ByVal angleIncrement As Integer, ByVal totalAngle As Integer, ByVal dx As Integer, ByVal dy As Integer)
        Me.f_imageArray = imageArray
        Me.f_angleIncrement = angleIncrement
        Me.f_totalAngle = totalAngle
        Me.f_dx = dx
        Me.f_dy = dy
        End Sub
    

        Public Overridable Overloads Sub setImageArray(ByVal imageArray As Image())
        Me.f_imageArray = imageArray
        End Sub
    

        Public Overridable Overloads Function getImageArray() As Image()
        Return Me.f_imageArray
        End Function
    

        Public Overridable Overloads Function getAngleInfoP() As AngleInfo
        Return AngleInfo.getInstance(CShort(Me.f_angleIncrement))
        End Function
    

        Public Overridable Overloads Sub setTotalAngle(ByVal totalAngle As Integer)
        Me.f_totalAngle = totalAngle
        End Sub
    

        Public Overridable Overloads Function getTotalAngle() As Integer
        Return Me.f_totalAngle
        End Function
    

        Public Overridable Overloads Sub setDx(ByVal dx As Integer)
        Me.f_dx = dx
        End Sub
    

        Public Overridable Overloads Function getDx() As Integer
        Return Me.f_dx
        End Function
    

        Public Overridable Overloads Sub setDy(ByVal dy As Integer)
        Me.f_dy = dy
        End Sub
    

        Public Overridable Overloads Function getDy() As Integer
        Return Me.f_dy
        End Function
    End Class

End Namespace

