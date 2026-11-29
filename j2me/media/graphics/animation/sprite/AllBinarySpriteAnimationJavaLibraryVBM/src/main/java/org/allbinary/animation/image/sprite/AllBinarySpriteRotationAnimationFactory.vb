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

    Public Class AllBinarySpriteRotationAnimationFactory
        Inherits BaseImageAnimationFactory
        Implements ProceduralAnimationInterfaceFactoryInterface
        Public f_animationFactorySpriteScaleUtil As AnimationFactorySpriteScaleUtil

        Private Sub jfields_AllBinarySpriteRotationAnimationFactory()
            Me.f_animationFactorySpriteScaleUtil = AnimationFactorySpriteScaleUtil.getInstance()
        End Sub
    

        Public Shared Overloads Function createWHDY(ByVal image As Image, ByVal dx As Integer, ByVal dy As Integer, ByVal animationBehaviorFactory As AnimationBehaviorFactory) As AllBinarySpriteRotationAnimationFactory
        Dim spriteRotationAnimationFactory As AllBinarySpriteRotationAnimationFactory = New AllBinarySpriteRotationAnimationFactory(image, PrimitiveIntUtil.getArrayInstance(), (image.getHeight() >> 2), (image.getHeight() >> 2), 0, 0, animationBehaviorFactory)
        spriteRotationAnimationFactory.initWH(dx, dy)
        Return spriteRotationAnimationFactory
        End Function
    

        Public Shared Overloads Function createWH(ByVal image As Image, ByVal animationBehaviorFactory As AnimationBehaviorFactory) As AllBinarySpriteRotationAnimationFactory
        Return AllBinarySpriteRotationAnimationFactory.createWHDY(image, 0, 0, animationBehaviorFactory)
        End Function
    

        Public Shared Overloads Function createDXY(ByVal image As Image, ByVal dx As Integer, ByVal dy As Integer, ByVal animationBehaviorFactory As AnimationBehaviorFactory) As AllBinarySpriteRotationAnimationFactory
        Dim spriteRotationAnimationFactory As AllBinarySpriteRotationAnimationFactory = New AllBinarySpriteRotationAnimationFactory(image, PrimitiveIntUtil.getArrayInstance(), image.getHeight(), image.getHeight(), 0, 0, animationBehaviorFactory)
        spriteRotationAnimationFactory.init(dx, dy)
        Return spriteRotationAnimationFactory
        End Function
    

        Public Shared Overloads Function createDXYQ(ByVal image As Image, ByVal dx As Integer, ByVal dy As Integer, ByVal animationBehaviorFactory As AnimationBehaviorFactory) As AllBinarySpriteRotationAnimationFactory
        Dim spriteRotationAnimationFactory As AllBinarySpriteRotationAnimationFactory = New AllBinarySpriteRotationAnimationFactory(image, PrimitiveIntUtil.getArrayInstance(), (image.getHeight() >> 2), (image.getHeight() >> 2), 0, 0, animationBehaviorFactory)
        spriteRotationAnimationFactory.init(dx, dy)
        Return spriteRotationAnimationFactory
        End Function
    

        Public Shared Overloads Function createQ(ByVal image As Image, ByVal animationBehaviorFactory As AnimationBehaviorFactory) As AllBinarySpriteRotationAnimationFactory
        Return New AllBinarySpriteRotationAnimationFactory(image, PrimitiveIntUtil.getArrayInstance(), (image.getHeight() >> 2), (image.getHeight() >> 2), 0, 0, animationBehaviorFactory)
        End Function
    

        Public Shared Overloads Function createWHF(ByVal image As Image, ByVal animationBehaviorFactory As AnimationBehaviorFactory) As AllBinarySpriteRotationAnimationFactory
        Return New AllBinarySpriteRotationAnimationFactory(image, PrimitiveIntUtil.getArrayInstance(), image.getHeight(), image.getHeight(), 0, 0, animationBehaviorFactory)
        End Function
    

        Public Sub New(ByVal image As Image, ByVal sequenceArray As Integer(), ByVal width As Integer, ByVal height As Integer, ByVal dx As Integer, ByVal dy As Integer, ByVal animationBehaviorFactory As AnimationBehaviorFactory)
            MyBase.New(image, sequenceArray, width, height, dx, dy, animationBehaviorFactory)
            Me.jfields_AllBinarySpriteRotationAnimationFactory()
        
        If JR.same(animationBehaviorFactory, AnimationBehaviorFactory.getInstance()) Then
            ForcedLogUtil.log("Using default AnimationBehaviorFactory with IndexedAnimationFactory", Me)
        End If
        End Sub
    

        Public Overridable Overloads Sub init(ByVal dx As Integer, ByVal dy As Integer)
        Me.f_animationFactoryInitializationVisitor.f_dx = dx
        Me.f_animationFactoryInitializationVisitor.f_dy = dy
        End Sub
    

        Public Overloads Sub initWH(ByVal dx As Integer, ByVal dy As Integer)
        Me.init(dx, dy)
        Me.f_animationFactoryInitializationVisitor.f_dx = Me.f_animationFactoryInitializationVisitor.f_dx + ((-(Me.f_animationFactoryInitializationVisitor.f_width)) \ 5)
        Me.f_animationFactoryInitializationVisitor.f_dy = Me.f_animationFactoryInitializationVisitor.f_dy + ((-(Me.f_animationFactoryInitializationVisitor.f_height)) \ 5)
        End Sub
    

        Public Overloads Overrides Function getInstance(ByVal instanceId As Integer) As Animation
        Dim sprite As Sprite = Me.f_animationFactorySpriteScaleUtil.createImage(Me.getImage(), Me.f_animationFactoryInitializationVisitor.f_width, Me.f_animationFactoryInitializationVisitor.f_height, Me.f_scaleProperties.f_scaleWidth, Me.f_scaleProperties.f_scaleHeight)
        If (Me.f_animationFactoryInitializationVisitor.f_dx <> 0) OrElse (Me.f_animationFactoryInitializationVisitor.f_dy <> 0) Then
            Return New AllBinaryAdjustedSpriteRotationAnimation(sprite, Me.getImage(), Me.f_animationFactoryInitializationVisitor.f_dx, Me.f_animationFactoryInitializationVisitor.f_dy, Me.f_animationBehaviorFactory.getOrCreateInstance())
        Else
            Return New AllBinarySpriteRotationAnimation(sprite, Me.getImage(), Me.f_animationBehaviorFactory.getOrCreateInstance())
        End If
        End Function
    

        Public Overridable Overloads Function getInstanceAnimation(ByVal animationInterface As Animation) As Animation
        Return Me.getInstance(0)
        End Function

        Private Function jimpl_ProceduralAnimationInterfaceFactoryInterface_getInstanceAnimation_1(ByVal jp0 As Animation) As Animation Implements ProceduralAnimationInterfaceFactoryInterface.getInstanceAnimation
            Return Me.getInstanceAnimation(jp0)
        End Function
    End Class

End Namespace

