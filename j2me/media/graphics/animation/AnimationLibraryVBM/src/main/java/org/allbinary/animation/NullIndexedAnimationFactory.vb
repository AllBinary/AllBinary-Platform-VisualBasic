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

    Public Class NullIndexedAnimationFactory
        Implements AnimationInterfaceFactoryInterface, ProceduralAnimationInterfaceFactoryInterface
        Public f_NULL_ANIMATION As Animation
        Public Shared f_NULL_INDEXED_ANIMATION_ARRAY As IndexedAnimation()
        Public Shared f_NULL_INDEXED_ANIMATION_FACTORY As NullIndexedAnimationFactory

        Shared Sub New()
            NullIndexedAnimationFactory.f_NULL_INDEXED_ANIMATION_ARRAY = New IndexedAnimation((0) - 1) {}
            NullIndexedAnimationFactory.f_NULL_INDEXED_ANIMATION_FACTORY = New NullIndexedAnimationFactory()
        End Sub

        Private Sub jfields_NullIndexedAnimationFactory()
            Me.f_NULL_ANIMATION = New NullIndexedAnimationInner()
        End Sub
    

        Public Sub New()
            Me.jfields_NullIndexedAnimationFactory()
        End Sub
    

        Public Shared Overloads Function getFactoryInstance() As NullIndexedAnimationFactory
        Return NullIndexedAnimationFactory.f_NULL_INDEXED_ANIMATION_FACTORY
        End Function
    

        Public Overridable Overloads Function getInstance(ByVal instanceId As Integer) As Animation
        Return Me.f_NULL_ANIMATION
        End Function
    

        Public Overridable Overloads Function getInstanceAnimation(ByVal animationInterface_ As Animation) As Animation
        Return Me.f_NULL_ANIMATION
        End Function
    

        Public Overridable Overloads Sub setInitialScale(ByVal scaleProperties_ As ScaleProperties)
        End Sub

        Private Function jimpl_AnimationInterfaceFactoryInterface_getInstance_1(ByVal jp0 As Integer) As Animation Implements AnimationInterfaceFactoryInterface.getInstance
            Return Me.getInstance(jp0)
        End Function

        Private Sub jimpl_AnimationInterfaceFactoryInterface_setInitialScale_2(ByVal jp0 As ScaleProperties) Implements AnimationInterfaceFactoryInterface.setInitialScale
            Me.setInitialScale(jp0)
        End Sub

        Private Function jimpl_ProceduralAnimationInterfaceFactoryInterface_getInstanceAnimation_1(ByVal jp0 As Animation) As Animation Implements ProceduralAnimationInterfaceFactoryInterface.getInstanceAnimation
            Return Me.getInstanceAnimation(jp0)
        End Function
    End Class

End Namespace

