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

    Public Class OneRowSpriteIndexedAnimationFactory
        Inherits BaseImageAnimationFactory
        Public f_animationFactorySpriteScaleUtil As AnimationFactorySpriteScaleUtil

        Private Sub jfields_OneRowSpriteIndexedAnimationFactory()
            Me.f_animationFactorySpriteScaleUtil = AnimationFactorySpriteScaleUtil.getInstance()
        End Sub
    

        Public Shared Overloads Function createFactoryDX(ByVal image_ As Image, ByVal dx As Integer, ByVal animationBehaviorFactory_ As AnimationBehaviorFactory) As OneRowSpriteIndexedAnimationFactory
        Dim oneRowSpriteIndexedAnimationFactory_ As OneRowSpriteIndexedAnimationFactory = New OneRowSpriteIndexedAnimationFactory(image_, PrimitiveIntUtil.getArrayInstance(), image_.getHeight(), image_.getHeight(), 0, 0, animationBehaviorFactory_)
        oneRowSpriteIndexedAnimationFactory_.initW(dx)
        Return oneRowSpriteIndexedAnimationFactory_
        End Function
    

        Public Shared Overloads Function createFactoryDXY(ByVal image_ As Image, ByVal dx As Integer, ByVal dy As Integer, ByVal animationBehaviorFactory_ As AnimationBehaviorFactory) As OneRowSpriteIndexedAnimationFactory
        Dim oneRowSpriteIndexedAnimationFactory_ As OneRowSpriteIndexedAnimationFactory = New OneRowSpriteIndexedAnimationFactory(image_, PrimitiveIntUtil.getArrayInstance(), image_.getHeight(), image_.getHeight(), 0, 0, animationBehaviorFactory_)
        oneRowSpriteIndexedAnimationFactory_.init(dx, dy)
        Return oneRowSpriteIndexedAnimationFactory_
        End Function
    

        Public Shared Overloads Function createFactoryWH(ByVal image_ As Image, ByVal width As Integer, ByVal height As Integer, ByVal animationBehaviorFactory_ As AnimationBehaviorFactory) As OneRowSpriteIndexedAnimationFactory
        Return New OneRowSpriteIndexedAnimationFactory(image_, PrimitiveIntUtil.getArrayInstance(), width, height, 0, 0, animationBehaviorFactory_)
        End Function
    

        Public Shared Overloads Function createFactory(ByVal image_ As Image, ByVal animationBehaviorFactory_ As AnimationBehaviorFactory) As OneRowSpriteIndexedAnimationFactory
        Return New OneRowSpriteIndexedAnimationFactory(image_, PrimitiveIntUtil.getArrayInstance(), image_.getHeight(), image_.getHeight(), 0, 0, animationBehaviorFactory_)
        End Function
    

        Public Sub New(ByVal image_ As Image, ByVal sequenceArray As Integer(), ByVal width As Integer, ByVal height As Integer, ByVal dx As Integer, ByVal dy As Integer, ByVal animationBehaviorFactory_ As AnimationBehaviorFactory)
            MyBase.New(image_, sequenceArray, width, height, dx, dy, animationBehaviorFactory_)
            Me.jfields_OneRowSpriteIndexedAnimationFactory()
        
        End Sub
    

        Public Overridable Overloads Sub init(ByVal dx As Integer, ByVal dy As Integer)
        Me.f_animationFactoryInitializationVisitor.f_dx = dx
        Me.f_animationFactoryInitializationVisitor.f_dy = dy
        End Sub
    

        Public Overridable Overloads Sub initW(ByVal dx As Integer)
        Me.init(dx, 0)
        Me.f_animationFactoryInitializationVisitor.f_dx = Me.f_animationFactoryInitializationVisitor.f_dx + (-((Me.f_animationFactoryInitializationVisitor.f_width >> 2)))
        End Sub
    

        Public Overloads Overrides Function getInstance(ByVal instanceId As Integer) As Animation
        Dim sprite_ As Sprite = Me.f_animationFactorySpriteScaleUtil.createImage(Me.getImage(), Me.f_animationFactoryInitializationVisitor.f_width, Me.f_animationFactoryInitializationVisitor.f_height, Me.f_scaleProperties.f_scaleWidth, Me.f_scaleProperties.f_scaleHeight)
        If (Me.f_animationFactoryInitializationVisitor.f_dx <> 0) OrElse (Me.f_animationFactoryInitializationVisitor.f_dy <> 0) Then
            Return New AdjustedSpriteIndexedAnimation(sprite_, Me.getImage(), BasicColorUtil.getInstance().f_ZERO_ARRAY, Me.f_animationFactoryInitializationVisitor.f_dx, Me.f_animationFactoryInitializationVisitor.f_dy, Me.f_animationBehaviorFactory.getOrCreateInstance())
        Else
            Return New SpriteIndexedAnimation(sprite_, Me.getImage(), BasicColorUtil.getInstance().f_ZERO_ARRAY, Me.f_animationBehaviorFactory.getOrCreateInstance())
        End If
        End Function
    End Class

End Namespace

