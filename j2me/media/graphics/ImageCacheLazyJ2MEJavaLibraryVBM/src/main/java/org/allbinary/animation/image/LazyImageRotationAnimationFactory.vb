' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2022 AllBinary 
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

    Public Class LazyImageRotationAnimationFactory
        Implements AnimationInterfaceFactoryInterface
        Public f_layoutIndex As Integer
        Public f_animationInterfaceFactoryInterface As BaseImageAnimationFactory
        Public f_scaleProperties As ScaleProperties

        Private Sub jfields_LazyImageRotationAnimationFactory()
            Me.f_scaleProperties = ScaleProperties.f_instance
        End Sub
    

        Public Sub New(ByVal layoutIndex As Integer, ByVal associatedLazyAnimationId As Integer, ByVal animationInterfaceFactoryInterface_ As BaseImageAnimationFactory)
            Me.jfields_LazyImageRotationAnimationFactory()
        Me.f_layoutIndex = layoutIndex
        Me.f_animationInterfaceFactoryInterface = animationInterfaceFactoryInterface_
        ImageCacheFactory.getInstance().f_hasAnyLazyAnimationFactories = True
        If JR.same(Me.f_animationInterfaceFactoryInterface.f_animationBehaviorFactory, AnimationBehaviorFactory.getInstance()) Then
            ForcedLogUtil.log("Using default AnimationBehaviorFactory with IndexedAnimationFactory", Me)
        End If
        End Sub
    

        Public Overridable Overloads Function getInstance(ByVal instanceId As Integer) As Animation
        If Me.f_animationInterfaceFactoryInterface.getImage().isReady() Then
            Me.f_animationInterfaceFactoryInterface.setInitialScale(Me.f_scaleProperties)
            Return Me.f_animationInterfaceFactoryInterface.getInstance(instanceId)
        Else
            Return New LazyImageRotationAnimation(Me.f_layoutIndex, instanceId, Me.f_scaleProperties, Me.f_animationInterfaceFactoryInterface, Me.f_animationInterfaceFactoryInterface.f_animationBehaviorFactory.getOrCreateInstance())
        End If
        End Function
    

        Public Overridable Overloads Sub setInitialScale(ByVal scaleProperties_ As ScaleProperties)
        Me.f_scaleProperties = scaleProperties_
        End Sub

        Private Function jimpl_AnimationInterfaceFactoryInterface_getInstance_1(ByVal jp0 As Integer) As Animation Implements AnimationInterfaceFactoryInterface.getInstance
            Return Me.getInstance(jp0)
        End Function

        Private Sub jimpl_AnimationInterfaceFactoryInterface_setInitialScale_2(ByVal jp0 As ScaleProperties) Implements AnimationInterfaceFactoryInterface.setInitialScale
            Me.setInitialScale(jp0)
        End Sub
    End Class

End Namespace

