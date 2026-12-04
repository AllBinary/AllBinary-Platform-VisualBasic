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

    Public Class AdjustedImageArrayRotationAnimation
        Inherits ImageArrayRotationAnimation
        Public f_dx As Integer
        Public f_dy As Integer
    

        Public Shared Overloads Function createAdjustedImageArrayRotationAnimationInfo(ByVal anyType As Object, ByVal animationBehavior_ As AnimationBehavior) As AdjustedImageArrayRotationAnimation
        Dim imageRotationAnimationInfo As ImageArrayRotationAnimationInfo = CType(anyType, ImageArrayRotationAnimationInfo)
        Return New AdjustedImageArrayRotationAnimation(imageRotationAnimationInfo.getImageArray(), imageRotationAnimationInfo.getAngleInfoP(), imageRotationAnimationInfo.getTotalAngle(), imageRotationAnimationInfo.getDx(), imageRotationAnimationInfo.getDy(), animationBehavior_)
        End Function
    

        Public Shared Overloads Function createAnimation(ByVal imageArray As Image(), ByVal angleInfo_ As AngleInfo, ByVal totalAngle As Integer, ByVal animationBehavior_ As AnimationBehavior) As AdjustedImageArrayRotationAnimation
        Return New AdjustedImageArrayRotationAnimation(imageArray, angleInfo_, totalAngle, -((imageArray(0).getWidth() >> 2)), -((imageArray(0).getHeight() >> 2)), animationBehavior_)
        End Function
    

        Public Sub New(ByVal imageArray As Image(), ByVal angleInfo_ As AngleInfo, ByVal totalAngle As Integer, ByVal dx As Integer, ByVal dy As Integer, ByVal animationBehavior_ As AnimationBehavior)
            MyBase.New(imageArray, angleInfo_, totalAngle, animationBehavior_)
        
        Me.init(dx, dy)
        End Sub
    

        Public Overridable Overloads Sub init(ByVal dx As Integer, ByVal dy As Integer)
        Me.setDx(dx)
        Me.setDy(dy)
        End Sub
    

        Public Overloads Overrides Sub paintXY(ByVal graphics_ As Graphics, ByVal x As Integer, ByVal y As Integer)
        MyBase.paintXY(graphics_, x + Me.f_dx, y + Me.f_dy)
        End Sub
    

        Public Overloads Overrides Sub setDx(ByVal dx As Integer)
        Me.f_dx = dx
        End Sub
    

        Public Overloads Overrides Function getDx() As Integer
        Return Me.f_dx
        End Function
    

        Public Overloads Overrides Sub setDy(ByVal dy As Integer)
        Me.f_dy = dy
        End Sub
    

        Public Overloads Overrides Function getDy() As Integer
        Return Me.f_dy
        End Function
    End Class

End Namespace

