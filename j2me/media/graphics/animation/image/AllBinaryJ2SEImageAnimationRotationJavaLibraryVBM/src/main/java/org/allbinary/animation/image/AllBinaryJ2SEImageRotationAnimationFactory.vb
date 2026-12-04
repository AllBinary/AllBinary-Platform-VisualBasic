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

    Public Class AllBinaryJ2SEImageRotationAnimationFactory
        Inherits BaseImageAnimationFactory
        Public f_angleIncrementP As Short
        Public f_resizeCanvasForRotation As Boolean
    

        Public Shared Overloads Function createDXY(ByVal image_ As Image, ByVal width As Integer, ByVal height As Integer, ByVal dx As Integer, ByVal dy As Integer, ByVal angleIncrement As Short, ByVal animationBehaviorFactory_ As AnimationBehaviorFactory, ByVal resizeCanvasForRotation As Boolean) As AllBinaryJ2SEImageRotationAnimationFactory
        Dim imageRotationAnimationFactory As AllBinaryJ2SEImageRotationAnimationFactory = New AllBinaryJ2SEImageRotationAnimationFactory(image_, width, height, angleIncrement, animationBehaviorFactory_, resizeCanvasForRotation)
        imageRotationAnimationFactory.f_animationFactoryInitializationVisitor.f_dx = dx
        imageRotationAnimationFactory.f_animationFactoryInitializationVisitor.f_dy = dy
        imageRotationAnimationFactory.f_animationFactoryInitializationVisitor.f_originalDx = dx
        imageRotationAnimationFactory.f_animationFactoryInitializationVisitor.f_originalDy = dy
        Return imageRotationAnimationFactory
        End Function
    

        Public Sub New(ByVal image_ As Image, ByVal width As Integer, ByVal height As Integer, ByVal angleIncrement As Short, ByVal animationBehaviorFactory_ As AnimationBehaviorFactory, ByVal resizeCanvasForRotation As Boolean)
            MyBase.New(image_, PrimitiveIntUtil.getArrayInstance(), width, height, 0, 0, animationBehaviorFactory_)
        
        Me.f_angleIncrementP = angleIncrement
        Me.f_resizeCanvasForRotation = resizeCanvasForRotation
        End Sub
    

        Public Overloads Function getCanvasImage() As Image
        Dim features_ As Features = Features.getInstance()
        If Me.f_resizeCanvasForRotation AndAlso (Not (features_.isDefault(OpenGLFeatureFactory.getInstance().f_OPENGL))) Then
            Return ImageCopyUtil.getInstance().createImageScale(Me.getImage(), 1.44F, False)
        Else
            Return Me.getImage()
        End If
        End Function
    

        Public Overloads Overrides Function getInstance(ByVal instanceId As Integer) As Animation
        Dim imageCopyUtil_ As ImageCopyUtil = ImageCopyUtil.getInstance()
        Dim canvasImage As Image = Me.getCanvasImage()
        Dim scaledImage As Image = Me.f_animationFactoryImageScaleUtil.createImage(canvasImage, Me.f_animationFactoryInitializationVisitor.f_width, Me.f_animationFactoryInitializationVisitor.f_height, Me.f_scaleProperties.f_scaleWidth, Me.f_scaleProperties.f_scaleHeight)
        Dim openGLUtil_ As OpenGLUtil = OpenGLUtil.getInstance()
        scaledImage = openGLUtil_.addImage(scaledImage)
        Dim copyOfScaledImage As Image = imageCopyUtil_.createImageForRotation(scaledImage)
        If (Me.f_animationFactoryInitializationVisitor.f_dx <> 0) OrElse (Me.f_animationFactoryInitializationVisitor.f_dy <> 0) Then
            Me.f_animationFactoryImageScaleUtil.processAdjust(Me)
            Return New AllBinaryAdjustedJ2SEImageRotationAnimation(scaledImage, copyOfScaledImage, AngleInfo.getInstance(Me.f_angleIncrementP), AngleFactory.getInstance().f_TOTAL_ANGLE, Me.f_animationFactoryInitializationVisitor.f_dx, Me.f_animationFactoryInitializationVisitor.f_dy, Me.f_animationBehaviorFactory.getOrCreateInstance())
        Else
            Return New AllBinaryJ2SEImageRotationAnimation(scaledImage, copyOfScaledImage, AngleInfo.getInstance(Me.f_angleIncrementP), AngleFactory.getInstance().f_TOTAL_ANGLE, Me.f_animationBehaviorFactory.getOrCreateInstance())
        End If
        End Function
    

        Public Overridable Overloads Function getAngleIncrement() As Short
        Return Me.f_angleIncrementP
        End Function
    End Class

End Namespace

