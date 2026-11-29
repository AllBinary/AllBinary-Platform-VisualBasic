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

    Public Class SpriteIndexedAnimationFactory
        Inherits BaseImageAnimationFactory
        Implements ProceduralAnimationInterfaceFactoryInterface
        Public f_animationFactorySpriteScaleUtil As AnimationFactorySpriteScaleUtil
        Public f_basicColorArray As BasicColor()

        Private Sub jfields_SpriteIndexedAnimationFactory()
            Me.f_animationFactorySpriteScaleUtil = AnimationFactorySpriteScaleUtil.getInstance()
            Me.f_basicColorArray = BasicColorUtil.getInstance().f_ZERO_ARRAY
        End Sub
    

        Public Shared Overloads Function createCWHDXY(ByVal image As Image, ByVal basicColorArray As BasicColor(), ByVal width As Integer, ByVal height As Integer, ByVal dx As Integer, ByVal dy As Integer, ByVal animationBehaviorFactory As AnimationBehaviorFactory) As SpriteIndexedAnimationFactory
        Return New SpriteIndexedAnimationFactory(image, basicColorArray, PrimitiveIntUtil.getArrayInstance(), width, height, dx, dy, animationBehaviorFactory)
        End Function
    

        Public Shared Overloads Function createCWH(ByVal image As Image, ByVal basicColorArray As BasicColor(), ByVal width As Integer, ByVal height As Integer, ByVal animationBehaviorFactory As AnimationBehaviorFactory) As SpriteIndexedAnimationFactory
        Dim spriteIndexedAnimationFactory As SpriteIndexedAnimationFactory = New SpriteIndexedAnimationFactory(image, basicColorArray, PrimitiveIntUtil.getArrayInstance(), width, height, 0, 0, animationBehaviorFactory)
        spriteIndexedAnimationFactory.initHWH()
        Return spriteIndexedAnimationFactory
        End Function
    

        Public Shared Overloads Function createWH(ByVal image As Image, ByVal width As Integer, ByVal height As Integer, ByVal animationBehaviorFactory As AnimationBehaviorFactory) As SpriteIndexedAnimationFactory
        Return New SpriteIndexedAnimationFactory(image, BasicColorUtil.getInstance().f_ZERO_ARRAY, PrimitiveIntUtil.getArrayInstance(), width, height, 0, 0, animationBehaviorFactory)
        End Function
    

        Public Sub New(ByVal image As Image, ByVal basicColorArray As BasicColor(), ByVal sequenceArray As Integer(), ByVal width As Integer, ByVal height As Integer, ByVal dx As Integer, ByVal dy As Integer, ByVal animationBehaviorFactory As AnimationBehaviorFactory)
            MyBase.New(image, sequenceArray, width, height, dx, dy, animationBehaviorFactory)
            Me.jfields_SpriteIndexedAnimationFactory()
        
        Me.f_basicColorArray = basicColorArray
        End Sub
    

        Public Overloads Sub initHWH()
        Me.f_animationFactoryInitializationVisitor.f_dx = -((Me.f_animationFactoryInitializationVisitor.f_width >> 2))
        Me.f_animationFactoryInitializationVisitor.f_dy = -((Me.f_animationFactoryInitializationVisitor.f_height >> 2))
        If AndroidUtil.isAndroid() Then
            Me.f_animationFactoryInitializationVisitor.f_dx = Me.f_animationFactoryInitializationVisitor.f_dx + 3
        End If
        End Sub
    

        Public Overloads Overrides Function getInstance(ByVal instanceId As Integer) As Animation
        Dim sprite As Sprite = Me.f_animationFactorySpriteScaleUtil.createImage(Me.getImage(), Me.f_animationFactoryInitializationVisitor.f_width, Me.f_animationFactoryInitializationVisitor.f_height, Me.f_scaleProperties.f_scaleWidth, Me.f_scaleProperties.f_scaleHeight)
        If (Me.f_animationFactoryInitializationVisitor.f_dx <> 0) OrElse (Me.f_animationFactoryInitializationVisitor.f_dy <> 0) Then
            Return New AdjustedSpriteIndexedAnimation(sprite, Me.getImage(), Me.f_basicColorArray, Me.f_animationFactoryInitializationVisitor.f_dx, Me.f_animationFactoryInitializationVisitor.f_dy, Me.f_animationBehaviorFactory.getOrCreateInstance())
        Else
            Return New SpriteIndexedAnimation(sprite, Me.getImage(), Me.f_basicColorArray, Me.f_animationBehaviorFactory.getOrCreateInstance())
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

