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

    Public Class ImageRotationAnimationFactory
        Inherits BaseImageAnimationFactory
        Public f_angleIncrement As Short
    

        Public Sub New(ByVal image_ As Image, ByVal width As Integer, ByVal height As Integer, ByVal dx As Integer, ByVal dy As Integer, ByVal angleIncrement As Short, ByVal animationBehaviorFactory_ As AnimationBehaviorFactory)
            MyBase.New(image_, PrimitiveIntUtil.getArrayInstance(), width, height, 0, 0, animationBehaviorFactory_)
        
        Me.f_angleIncrement = angleIncrement
        Me.f_animationFactoryInitializationVisitor.f_dx = dx
        Me.f_animationFactoryInitializationVisitor.f_dy = dy
        End Sub
    

        Public Overloads Overrides Function getInstance(ByVal instanceId As Integer) As Animation
        If (Me.f_animationFactoryInitializationVisitor.f_dx <> 0) OrElse (Me.f_animationFactoryInitializationVisitor.f_dy <> 0) Then
            Me.f_animationFactoryImageScaleUtil.processAdjust(Me)
            Return New AdjustedImageBaseRotationAnimation(Me.getImage(), AngleInfo.getInstance(Me.f_angleIncrement), AngleFactory.getInstance().f_TOTAL_ANGLE, Me.f_animationFactoryInitializationVisitor.f_dx, Me.f_animationFactoryInitializationVisitor.f_dy, Me.f_animationBehaviorFactory.getOrCreateInstance())
        Else
            Return New ImageBaseRotationAnimation(Me.getImage(), AngleInfo.getInstance(Me.f_angleIncrement), AngleFactory.getInstance().f_TOTAL_ANGLE, Me.f_animationBehaviorFactory.getOrCreateInstance())
        End If
        End Function
    

        Public Overridable Overloads Function getAngleIncrementP() As Short
        Return Me.f_angleIncrement
        End Function
    End Class

End Namespace

