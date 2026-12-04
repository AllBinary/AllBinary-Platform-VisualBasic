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
    

        Public Shared Overloads Function createWHDY(ByVal image_ As Image, ByVal dx As Integer, ByVal dy As Integer, ByVal animationBehaviorFactory_ As AnimationBehaviorFactory) As AllBinarySpriteRotationAnimationFactory
        Dim spriteRotationAnimationFactory As AllBinarySpriteRotationAnimationFactory = New AllBinarySpriteRotationAnimationFactory(image_, PrimitiveIntUtil.getArrayInstance(), (image_.getHeight() >> 2), (image_.getHeight() >> 2), 0, 0, animationBehaviorFactory_)
        spriteRotationAnimationFactory.initWH(dx, dy)
        Return spriteRotationAnimationFactory
        End Function
    

        Public Shared Overloads Function createWH(ByVal image_ As Image, ByVal animationBehaviorFactory_ As AnimationBehaviorFactory) As AllBinarySpriteRotationAnimationFactory
        Return AllBinarySpriteRotationAnimationFactory.createWHDY(image_, 0, 0, animationBehaviorFactory_)
        End Function
    

        Public Shared Overloads Function createDXY(ByVal image_ As Image, ByVal dx As Integer, ByVal dy As Integer, ByVal animationBehaviorFactory_ As AnimationBehaviorFactory) As AllBinarySpriteRotationAnimationFactory
        Dim spriteRotationAnimationFactory As AllBinarySpriteRotationAnimationFactory = New AllBinarySpriteRotationAnimationFactory(image_, PrimitiveIntUtil.getArrayInstance(), image_.getHeight(), image_.getHeight(), 0, 0, animationBehaviorFactory_)
        spriteRotationAnimationFactory.init(dx, dy)
        Return spriteRotationAnimationFactory
        End Function
    

        Public Shared Overloads Function createDXYQ(ByVal image_ As Image, ByVal dx As Integer, ByVal dy As Integer, ByVal animationBehaviorFactory_ As AnimationBehaviorFactory) As AllBinarySpriteRotationAnimationFactory
        Dim spriteRotationAnimationFactory As AllBinarySpriteRotationAnimationFactory = New AllBinarySpriteRotationAnimationFactory(image_, PrimitiveIntUtil.getArrayInstance(), (image_.getHeight() >> 2), (image_.getHeight() >> 2), 0, 0, animationBehaviorFactory_)
        spriteRotationAnimationFactory.init(dx, dy)
        Return spriteRotationAnimationFactory
        End Function
    

        Public Shared Overloads Function createQ(ByVal image_ As Image, ByVal animationBehaviorFactory_ As AnimationBehaviorFactory) As AllBinarySpriteRotationAnimationFactory
        Return New AllBinarySpriteRotationAnimationFactory(image_, PrimitiveIntUtil.getArrayInstance(), (image_.getHeight() >> 2), (image_.getHeight() >> 2), 0, 0, animationBehaviorFactory_)
        End Function
    

        Public Shared Overloads Function createWHF(ByVal image_ As Image, ByVal animationBehaviorFactory_ As AnimationBehaviorFactory) As AllBinarySpriteRotationAnimationFactory
        Return New AllBinarySpriteRotationAnimationFactory(image_, PrimitiveIntUtil.getArrayInstance(), image_.getHeight(), image_.getHeight(), 0, 0, animationBehaviorFactory_)
        End Function
    

        Public Sub New(ByVal image_ As Image, ByVal sequenceArray As Integer(), ByVal width As Integer, ByVal height As Integer, ByVal dx As Integer, ByVal dy As Integer, ByVal animationBehaviorFactory_ As AnimationBehaviorFactory)
            MyBase.New(image_, sequenceArray, width, height, dx, dy, animationBehaviorFactory_)
            Me.jfields_AllBinarySpriteRotationAnimationFactory()
        
        If JR.same(animationBehaviorFactory_, AnimationBehaviorFactory.getInstance()) Then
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
        Dim sprite_ As Sprite = Me.f_animationFactorySpriteScaleUtil.createImage(Me.getImage(), Me.f_animationFactoryInitializationVisitor.f_width, Me.f_animationFactoryInitializationVisitor.f_height, Me.f_scaleProperties.f_scaleWidth, Me.f_scaleProperties.f_scaleHeight)
        If (Me.f_animationFactoryInitializationVisitor.f_dx <> 0) OrElse (Me.f_animationFactoryInitializationVisitor.f_dy <> 0) Then
            Return New AllBinaryAdjustedSpriteRotationAnimation(sprite_, Me.getImage(), Me.f_animationFactoryInitializationVisitor.f_dx, Me.f_animationFactoryInitializationVisitor.f_dy, Me.f_animationBehaviorFactory.getOrCreateInstance())
        Else
            Return New AllBinarySpriteRotationAnimation(sprite_, Me.getImage(), Me.f_animationBehaviorFactory.getOrCreateInstance())
        End If
        End Function
    

        Public Overridable Overloads Function getInstanceAnimation(ByVal animationInterface_ As Animation) As Animation
        Return Me.getInstance(0)
        End Function

        Private Function jimpl_ProceduralAnimationInterfaceFactoryInterface_getInstanceAnimation_1(ByVal jp0 As Animation) As Animation Implements ProceduralAnimationInterfaceFactoryInterface.getInstanceAnimation
            Return Me.getInstanceAnimation(jp0)
        End Function
    End Class

End Namespace

