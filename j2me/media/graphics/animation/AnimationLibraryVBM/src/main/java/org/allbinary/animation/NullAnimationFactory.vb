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

    Public Class NullAnimationFactory
        Implements AnimationInterfaceFactoryInterface, ProceduralAnimationInterfaceFactoryInterface
        Public f_NULL_ANIMATION As Animation
        Public f_EMPTY_ARRAY As Animation()
        Public Shared f_NULL_NOT_FOR_USE_ANIMATION_FACTORY As NullAnimationFactory
        Public Shared f_NULL_ANIMATION_FACTORY As NullAnimationFactory

        Shared Sub New()
            NullAnimationFactory.f_NULL_NOT_FOR_USE_ANIMATION_FACTORY = New NullAnimationFactory()
            NullAnimationFactory.f_NULL_ANIMATION_FACTORY = New NullAnimationFactory()
        End Sub

        Private Sub jfields_NullAnimationFactory()
            Me.f_NULL_ANIMATION = New NullAnimationFactory_jAnon1(Me)
            Me.f_EMPTY_ARRAY = New Animation((0) - 1) {}
        End Sub
    

        Public Sub New()
            Me.jfields_NullAnimationFactory()
        End Sub
    

        Public Shared Overloads Function getFactoryInstance() As NullAnimationFactory
        Return NullAnimationFactory.f_NULL_ANIMATION_FACTORY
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

    Public Class NullAnimationFactory_jAnon1
        Inherits Animation
        Public jouter As NullAnimationFactory

        Public Sub New(ByVal jouter As NullAnimationFactory)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Overrides Sub paintXY(ByVal graphics_ As Graphics, ByVal x As Integer, ByVal y As Integer)
        End Sub
    End Class

End Namespace

