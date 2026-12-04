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

    Public Class SimpleWeaponLayer
        Inherits WeaponLayer
    

        Public Shared Overloads Function createDestroyed() As Animation
        Return FeaturedAnimationInterfaceFactoryInterfaceFactory.getInstance().getProcedural(ExplosionResources.getInstance().f_THIRD_EXPLOSION_RESOURCE).getInstanceAnimation(NullIndexedAnimationFactory.getFactoryInstance().getInstance(0))
        End Function
    

        Public Sub New(ByVal name As String, ByVal remoteInfo_ As RemoteInfo, ByVal multiPlayerType As Integer, ByVal movement_ As Movement, ByVal animationInterface_ As Animation, ByVal destroyedAnimationInterface As Animation, ByVal rectangle_ As Rectangle, ByVal viewPosition As ViewPositionBase)
            MyBase.New(name, remoteInfo_, multiPlayerType, movement_, animationInterface_, destroyedAnimationInterface, rectangle_, viewPosition)
        
        Me.setCollidableInferface(New CollidableWeaponBehavior(True))
        End Sub
    End Class

End Namespace

