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

    Public Class AllBinaryAndroidImageRotationAnimationFactory
        Inherits BaseImageAnimationFactory
        Public f_angleIncrement As Short
        Public f_resizeCanvasForRotation As Boolean
    

        Public Shared Overloads Function createFactory(ByVal image As Image, ByVal width As Integer, ByVal height As Integer, ByVal animationBehaviorFactory As AnimationBehaviorFactory) As AllBinaryAndroidImageRotationAnimationFactory
        Return New AllBinaryAndroidImageRotationAnimationFactory(image, width, height, CShort((CInt(AngleFactory.getInstance().f_TOTAL_ANGLE) \ GameConfigurationCentral.getInstance().getGameControlFidelity())), animationBehaviorFactory, False)
        End Function
    

        Public Shared Overloads Function createFactoryA(ByVal image As Image, ByVal width As Integer, ByVal height As Integer, ByVal angleIncrement As Short, ByVal animationBehaviorFactory As AnimationBehaviorFactory) As AllBinaryAndroidImageRotationAnimationFactory
        Return New AllBinaryAndroidImageRotationAnimationFactory(image, width, height, angleIncrement, animationBehaviorFactory, False)
        End Function
    

        Public Shared Overloads Function createFactoryU(ByVal image As Image, ByVal animationBehaviorFactory As AnimationBehaviorFactory) As AllBinaryAndroidImageRotationAnimationFactory
        Dim androidImageRotationAnimationFactory As AllBinaryAndroidImageRotationAnimationFactory = New AllBinaryAndroidImageRotationAnimationFactory(image, image.getWidth(), image.getHeight(), CShort((CInt(AngleFactory.getInstance().f_TOTAL_ANGLE) \ GameConfigurationCentral.getInstance().getGameControlFidelity())), animationBehaviorFactory, False)
        androidImageRotationAnimationFactory.init(-((image.getWidth() >> 2)), -((image.getHeight() >> 2)))
        Return androidImageRotationAnimationFactory
        End Function
    

        Public Shared Overloads Function createFactoryDXYU(ByVal image As Image, ByVal dx As Integer, ByVal dy As Integer, ByVal animationBehaviorFactory As AnimationBehaviorFactory) As AllBinaryAndroidImageRotationAnimationFactory
        Dim androidImageRotationAnimationFactory As AllBinaryAndroidImageRotationAnimationFactory = New AllBinaryAndroidImageRotationAnimationFactory(image, image.getWidth(), image.getHeight(), CShort((CInt(AngleFactory.getInstance().f_TOTAL_ANGLE) \ GameConfigurationCentral.getInstance().getGameControlFidelity())), animationBehaviorFactory, False)
        androidImageRotationAnimationFactory.init(dx, dy)
        Return androidImageRotationAnimationFactory
        End Function
    

        Public Shared Overloads Function createFactoryADXY(ByVal image As Image, ByVal width As Integer, ByVal height As Integer, ByVal dx As Integer, ByVal dy As Integer, ByVal angleIncrement As Short, ByVal animationBehaviorFactory As AnimationBehaviorFactory, ByVal resizeCanvasForRotation As Boolean) As AllBinaryAndroidImageRotationAnimationFactory
        Dim androidImageRotationAnimationFactory As AllBinaryAndroidImageRotationAnimationFactory = New AllBinaryAndroidImageRotationAnimationFactory(image, width, height, angleIncrement, animationBehaviorFactory, resizeCanvasForRotation)
        androidImageRotationAnimationFactory.init(dx, dy)
        Return androidImageRotationAnimationFactory
        End Function
    

        Public Overridable Overloads Sub init(ByVal dx As Integer, ByVal dy As Integer)
        Me.f_animationFactoryInitializationVisitor.f_dx = dx
        Me.f_animationFactoryInitializationVisitor.f_dy = dy
        Me.f_animationFactoryInitializationVisitor.f_originalDx = dx
        Me.f_animationFactoryInitializationVisitor.f_originalDy = dy
        End Sub
    

        Public Sub New(ByVal image As Image, ByVal width As Integer, ByVal height As Integer, ByVal angleIncrement As Short, ByVal animationBehaviorFactory As AnimationBehaviorFactory, ByVal resizeCanvasForRotation As Boolean)
            MyBase.New(image, PrimitiveIntUtil.getArrayInstance(), width, height, 0, 0, animationBehaviorFactory)
        
        Me.f_angleIncrement = angleIncrement
        Me.f_resizeCanvasForRotation = resizeCanvasForRotation
        End Sub
    

        Public Overloads Function getCanvasImage() As Image
        Dim features As Features = Features.getInstance()
        If Me.f_resizeCanvasForRotation AndAlso (Not (features.isDefault(OpenGLFeatureFactory.getInstance().f_OPENGL))) Then
            Return ImageCopyUtil.getInstance().createImageScale(Me.getImage(), 1.44F, False)
        Else
            Return Me.getImage()
        End If
        End Function
    

        Public Overloads Overrides Function getInstance(ByVal instanceId As Integer) As Animation
        Dim canvasImage As Image = Me.getCanvasImage()
        Dim scaledImage As Image = Me.f_animationFactoryImageScaleUtil.createImage(canvasImage, Me.f_animationFactoryInitializationVisitor.f_width, Me.f_animationFactoryInitializationVisitor.f_height, Me.f_scaleProperties.f_scaleWidth, Me.f_scaleProperties.f_scaleHeight)
        Dim copyOfScaledImage As Image = ImageCopyUtil.getInstance().createImage(scaledImage)
        If (Me.f_animationFactoryInitializationVisitor.f_dx <> 0) OrElse (Me.f_animationFactoryInitializationVisitor.f_dy <> 0) Then
            Me.f_animationFactoryImageScaleUtil.processAdjust(Me)
            Return New AllBinaryAdjustedAndroidImageRotationAnimation(scaledImage, copyOfScaledImage, AngleInfo.getInstance(Me.f_angleIncrement), AngleFactory.getInstance().f_TOTAL_ANGLE, Me.f_animationFactoryInitializationVisitor.f_dx, Me.f_animationFactoryInitializationVisitor.f_dy, Me.f_animationBehaviorFactory.getOrCreateInstance())
        Else
            Return New AllBinaryFlickerAndroidImageRotationAnimation(scaledImage, copyOfScaledImage, AngleInfo.getInstance(Me.f_angleIncrement), AngleFactory.getInstance().f_TOTAL_ANGLE, Me.f_animationBehaviorFactory.getOrCreateInstance())
        End If
        End Function
    End Class

End Namespace

