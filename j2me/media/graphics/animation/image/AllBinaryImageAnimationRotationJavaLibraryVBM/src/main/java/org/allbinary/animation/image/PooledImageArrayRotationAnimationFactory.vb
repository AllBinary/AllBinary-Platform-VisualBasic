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

    Public Class PooledImageArrayRotationAnimationFactory
        Implements AnimationInterfaceFactoryInterface
        Public f_allBinaryImageRotationAnimationInfo As Object
        Public f_animationBehaviorFactory As AnimationBehaviorFactory

        Private Sub jfields_PooledImageArrayRotationAnimationFactory()
            Me.f_allBinaryImageRotationAnimationInfo = NullUtil.getInstance().f_NULL_OBJECT
        End Sub
    

        Public Shared Overloads Function createFactory(ByVal image_ As Image, ByVal animationBehaviorFactory_ As AnimationBehaviorFactory) As PooledImageArrayRotationAnimationFactory
        Dim totalAngle As Integer = CInt(AngleFactory.getInstance().f_TOTAL_ANGLE)
        Dim angleIncrement As Integer = (totalAngle \ GameConfigurationCentral.getInstance().getGameControlFidelity())
        Return New PooledImageArrayRotationAnimationFactory(image_, image_.getWidth(), image_.getHeight(), -((image_.getWidth() >> 2)), -((image_.getHeight() >> 2)), angleIncrement, animationBehaviorFactory_)
        End Function
    

        Public Shared Overloads Function createDXY(ByVal image_ As Image, ByVal dx As Integer, ByVal dy As Integer, ByVal animationBehaviorFactory_ As AnimationBehaviorFactory) As PooledImageArrayRotationAnimationFactory
        Dim totalAngle As Integer = CInt(AngleFactory.getInstance().f_TOTAL_ANGLE)
        Dim angleIncrement As Integer = (totalAngle \ GameConfigurationCentral.getInstance().getGameControlFidelity())
        Return New PooledImageArrayRotationAnimationFactory(image_, image_.getWidth(), image_.getHeight(), dx, dy, angleIncrement, animationBehaviorFactory_)
        End Function
    

        Public Sub New(ByVal image_ As Image, ByVal width As Integer, ByVal height As Integer, ByVal dx As Integer, ByVal dy As Integer, ByVal angleIncrement As Integer, ByVal animationBehaviorFactory_ As AnimationBehaviorFactory)
            Me.jfields_PooledImageArrayRotationAnimationFactory()
        Me.f_animationBehaviorFactory = animationBehaviorFactory_
        Dim totalAngle As Integer = CInt(AngleFactory.getInstance().f_TOTAL_ANGLE)
        Dim imageArray As Image() = ImageToRotationImageArrayUtil.getInstance().generate(image_, angleIncrement, totalAngle)
        Me.f_allBinaryImageRotationAnimationInfo = New ImageArrayRotationAnimationInfo(imageArray, angleIncrement, totalAngle, dx, dy)
        End Sub
    

        Public Overridable Overloads Function getInstance(ByVal instanceId As Integer) As Animation
        Return AdjustedImageArrayRotationAnimation.createAdjustedImageArrayRotationAnimationInfo(Me.f_allBinaryImageRotationAnimationInfo, Me.f_animationBehaviorFactory.getOrCreateInstance())
        End Function
    

        Public Overridable Overloads Sub setInitialScale(ByVal scaleProperties_ As ScaleProperties)
        End Sub

        Private Function jimpl_AnimationInterfaceFactoryInterface_getInstance_1(ByVal jp0 As Integer) As Animation Implements AnimationInterfaceFactoryInterface.getInstance
            Return Me.getInstance(jp0)
        End Function

        Private Sub jimpl_AnimationInterfaceFactoryInterface_setInitialScale_2(ByVal jp0 As ScaleProperties) Implements AnimationInterfaceFactoryInterface.setInitialScale
            Me.setInitialScale(jp0)
        End Sub
    End Class

End Namespace

