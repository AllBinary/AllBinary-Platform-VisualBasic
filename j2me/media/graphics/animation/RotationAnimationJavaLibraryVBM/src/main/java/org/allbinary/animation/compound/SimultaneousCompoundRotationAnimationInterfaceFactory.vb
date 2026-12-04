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

    Public Class SimultaneousCompoundRotationAnimationInterfaceFactory
        Inherits CompoundAnimationInterfaceFactory
    

        Public Sub New(ByVal basicAnimationInterfaceFactoryInterfaceArray As AnimationInterfaceFactoryInterface(), ByVal animationBehaviorFactory_ As AnimationBehaviorFactory)
            MyBase.New(basicAnimationInterfaceFactoryInterfaceArray, animationBehaviorFactory_)
        
        If JR.same(animationBehaviorFactory_, AnimationBehaviorFactory.getInstance()) Then
            ForcedLogUtil.log("Using default AnimationBehaviorFactory with IndexedAnimationFactory", Me)
        End If
        End Sub
    

        Public Overloads Overrides Function createArray(ByVal size As Integer) As Animation()
        Return New RotationAnimation((size) - 1) {}
        End Function
    

        Public Overloads Overrides Function createAnimation(ByVal animationInterfaceArray As Animation()) As Animation
        Return New SimultaneousCompoundRotationAnimation(CType(animationInterfaceArray, RotationAnimation()), Me.f_animationBehaviorFactory.getOrCreateInstance())
        End Function
    End Class

End Namespace

