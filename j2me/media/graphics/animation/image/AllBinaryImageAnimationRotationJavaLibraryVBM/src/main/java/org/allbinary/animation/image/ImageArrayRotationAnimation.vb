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

    Public Class ImageArrayRotationAnimation
        Inherits ImageArrayBaseRotationAnimation
        Public f_expectedTotalFrames As Integer
    

        Public Shared Overloads Function createAnimation(ByVal anyType As Object, ByVal animationBehavior_ As AnimationBehavior) As ImageArrayRotationAnimation
        Dim imageRotationAnimationInfo As ImageArrayRotationAnimationInfo = CType(anyType, ImageArrayRotationAnimationInfo)
        Return New ImageArrayRotationAnimation(imageRotationAnimationInfo.getImageArray(), imageRotationAnimationInfo.getAngleInfoP(), imageRotationAnimationInfo.getTotalAngle(), animationBehavior_)
        End Function
    

        Public Sub New(ByVal imageArray As Image(), ByVal angleInfo_ As AngleInfo, ByVal totalAngle As Integer, ByVal animationBehavior_ As AnimationBehavior)
            MyBase.New(imageArray, angleInfo_, animationBehavior_)
        
        Me.initImageArray(imageArray, angleInfo_, totalAngle)
        End Sub
    

        Public Overloads Sub initImageArray(ByVal imageArray As Image(), ByVal angleInfo_ As AngleInfo, ByVal totalAngle As Integer)
        Me.f_expectedTotalFrames = totalAngle \ CInt(Me.f_angleInfo.getAngleIncrementInfo().getAngleIncrement())
        Me.f_angleInfo.adjustAngle(0)
        If Me.f_expectedTotalFrames <> Me.getSize() Then
            Throw JR.toThrow(New JException("Wrong Number of Frames"))
        End If
        End Sub
    

        Public Overloads Overrides Sub setImageArray(ByVal imageArray As Image())
        MyBase.setImageArray(imageArray)
        Me.f_angleInfo.adjustAngle(0)
        End Sub
    End Class

End Namespace

