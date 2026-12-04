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

    Public Class CompoundAnimationInterfaceFactory
        Implements AnimationInterfaceFactoryInterface
        Public f_basicAnimationInterfaceFactoryInterfaceArrayP As AnimationInterfaceFactoryInterface()
        Public f_animationBehaviorFactory As AnimationBehaviorFactory
    

        Public Sub New(ByVal basicAnimationInterfaceFactoryInterfaceArray As AnimationInterfaceFactoryInterface(), ByVal animationBehaviorFactory_ As AnimationBehaviorFactory)
        Me.f_basicAnimationInterfaceFactoryInterfaceArrayP = basicAnimationInterfaceFactoryInterfaceArray
        Me.f_animationBehaviorFactory = animationBehaviorFactory_
        End Sub
    

        Public Overridable Overloads Function getInstance(ByVal instanceId As Integer) As Animation
        Dim size As Integer = Me.f_basicAnimationInterfaceFactoryInterfaceArrayP.Length
        Dim animationInterfaceArray As Animation() = Me.createArray(size)
        If True Then
        Dim index As Integer = 0
        Do While index < size
            animationInterfaceArray(index) = Me.f_basicAnimationInterfaceFactoryInterfaceArrayP(index).getInstance(instanceId)
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        Return Me.createAnimation(animationInterfaceArray)
        End Function
    

        Public Overridable Overloads Function createArray(ByVal size As Integer) As Animation()
        Return NullAnimationFactory.getFactoryInstance().f_EMPTY_ARRAY
        End Function
    

        Public Overridable Overloads Function createAnimation(ByVal animationInterfaceArray As Animation()) As Animation
        Return NullAnimationFactory.getFactoryInstance().getInstance(0)
        End Function
    

        Public Overridable Overloads Function getBasicAnimationInterfaceFactoryInterfaceArray() As AnimationInterfaceFactoryInterface()
        Return Me.f_basicAnimationInterfaceFactoryInterfaceArrayP
        End Function
    

        Public Overridable Overloads Sub setInitialScale(ByVal scaleProperties_ As ScaleProperties)
        Dim size As Integer = Me.f_basicAnimationInterfaceFactoryInterfaceArrayP.Length
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Me.f_basicAnimationInterfaceFactoryInterfaceArrayP(index).setInitialScale(scaleProperties_)
        jcontinue2:
            index += 1
        Loop
        End If
        jbreak2:
        End Sub

        Private Function jimpl_AnimationInterfaceFactoryInterface_getInstance_1(ByVal jp0 As Integer) As Animation Implements AnimationInterfaceFactoryInterface.getInstance
            Return Me.getInstance(jp0)
        End Function

        Private Sub jimpl_AnimationInterfaceFactoryInterface_setInitialScale_2(ByVal jp0 As ScaleProperties) Implements AnimationInterfaceFactoryInterface.setInitialScale
            Me.setInitialScale(jp0)
        End Sub
    End Class

End Namespace

