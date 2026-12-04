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

    Public Class SimultaneousCompoundIndexAnimationInterfaceFactory
        Implements AnimationInterfaceFactoryInterface
        Public f_basicAnimationInterfaceFactoryInterfaceArray As AnimationInterfaceFactoryInterface()
        Public f_animationBehaviorFactory As AnimationBehaviorFactory
    

        Public Sub New(ByVal basicAnimationInterfaceFactoryInterfaceArray As AnimationInterfaceFactoryInterface(), ByVal animationBehaviorFactory_ As AnimationBehaviorFactory)
        Me.f_basicAnimationInterfaceFactoryInterfaceArray = basicAnimationInterfaceFactoryInterfaceArray
        Me.f_animationBehaviorFactory = animationBehaviorFactory_
        End Sub
    

        Public Overridable Overloads Function getInstance(ByVal instanceId As Integer) As Animation
        Dim size As Integer = Me.f_basicAnimationInterfaceFactoryInterfaceArray.Length
        Dim animationInterfaceArray As IndexedAnimation() = New IndexedAnimation((size) - 1) {}
        If True Then
        Dim index As Integer = 0
        Do While index < size
            animationInterfaceArray(index) = CType(Me.f_basicAnimationInterfaceFactoryInterfaceArray(index).getInstance(instanceId), IndexedAnimation)
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        Return Me.getOrCreate(animationInterfaceArray)
        End Function
    

        Public Overridable Overloads Function getOrCreate(ByVal animationInterfaceArray As IndexedAnimation()) As Animation
        Return New SimultaneousCompoundIndexAnimation(animationInterfaceArray, Me.f_animationBehaviorFactory.getOrCreateInstance())
        End Function
    

        Public Overridable Overloads Function getBasicAnimationInterfaceFactoryInterfaceArray() As AnimationInterfaceFactoryInterface()
        Return Me.f_basicAnimationInterfaceFactoryInterfaceArray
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

