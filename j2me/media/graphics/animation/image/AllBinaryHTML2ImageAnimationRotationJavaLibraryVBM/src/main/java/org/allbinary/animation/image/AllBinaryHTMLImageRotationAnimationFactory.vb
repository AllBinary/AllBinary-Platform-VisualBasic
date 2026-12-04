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

    Public Class AllBinaryHTMLImageRotationAnimationFactory
        Inherits BaseImageAnimationFactory
        Public f_angleIncrement As Short
    

        Public Shared Overloads Function createFactoryADXY(ByVal image_ As Image, ByVal width As Integer, ByVal height As Integer, ByVal dx As Integer, ByVal dy As Integer, ByVal angleIncrement As Short, ByVal animationBehaviorFactory_ As AnimationBehaviorFactory) As AllBinaryHTMLImageRotationAnimationFactory
        Dim htmlImageRotationAnimationFactory As AllBinaryHTMLImageRotationAnimationFactory = New AllBinaryHTMLImageRotationAnimationFactory(image_, width, height, angleIncrement, animationBehaviorFactory_)
        htmlImageRotationAnimationFactory.init(dx, dy)
        Return htmlImageRotationAnimationFactory
        End Function
    

        Public Sub New(ByVal image_ As Image, ByVal width As Integer, ByVal height As Integer, ByVal angleIncrement As Short, ByVal animationBehaviorFactory_ As AnimationBehaviorFactory)
            MyBase.New(image_, PrimitiveIntUtil.getArrayInstance(), width, height, 0, 0, animationBehaviorFactory_)
        
        Me.f_angleIncrement = angleIncrement
        End Sub
    

        Public Overridable Overloads Sub init(ByVal dx As Integer, ByVal dy As Integer)
        Me.f_animationFactoryInitializationVisitor.f_dx = dx
        Me.f_animationFactoryInitializationVisitor.f_dy = dy
        Me.f_animationFactoryInitializationVisitor.f_originalDx = dx
        Me.f_animationFactoryInitializationVisitor.f_originalDy = dy
        End Sub
    

        Public Overloads Overrides Function getInstance(ByVal instanceId As Integer) As Animation
        Dim scaledImage As Image = Me.f_animationFactoryImageScaleUtil.createImage(Me.getImage(), Me.f_animationFactoryInitializationVisitor.f_width, Me.f_animationFactoryInitializationVisitor.f_height, Me.f_scaleProperties.f_scaleWidth, Me.f_scaleProperties.f_scaleHeight)
        Dim copyOfScaledImage As Image = ImageCopyUtil.getInstance().createImage(scaledImage)
        If (Me.f_animationFactoryInitializationVisitor.f_dx <> 0) OrElse (Me.f_animationFactoryInitializationVisitor.f_dy <> 0) Then
            Me.f_animationFactoryImageScaleUtil.processAdjust(Me)
            Return New AllBinaryAdjustedHTMLImageRotationAnimation(scaledImage, copyOfScaledImage, AngleInfo.getInstance(Me.getAngleIncrement()), AngleFactory.getInstance().f_TOTAL_ANGLE, Me.f_animationFactoryInitializationVisitor.f_dx, Me.f_animationFactoryInitializationVisitor.f_dy, Me.f_animationBehaviorFactory.getOrCreateInstance())
        Else
            Return New AllBinaryHTMLImageRotationAnimation(scaledImage, copyOfScaledImage, AngleInfo.getInstance(Me.f_angleIncrement), AngleFactory.getInstance().f_TOTAL_ANGLE, Me.f_animationBehaviorFactory.getOrCreateInstance())
        End If
        End Function
    

        Public Overridable Overloads Function getAngleIncrement() As Short
        Return Me.f_angleIncrement
        End Function
    End Class

End Namespace

