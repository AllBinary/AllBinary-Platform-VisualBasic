' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2006 AllBinary 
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

    Public Class DecalAnimationInterfaceFactory
        Public Shared f_instance As DecalAnimationInterfaceFactory

        Shared Sub New()
            DecalAnimationInterfaceFactory.f_instance = New DecalAnimationInterfaceFactory()
        End Sub

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance() As DecalAnimationInterfaceFactory
        Return DecalAnimationInterfaceFactory.f_instance
        End Function
    

        Public Overridable Overloads Function getAnimationFactory(ByVal basicGameResources_ As BasicGameResources, ByVal basicColor_ As BasicColor) As AnimationInterfaceFactoryInterface
        Dim animationInterfaceFactoryInterface_ As AnimationInterfaceFactoryInterface = Nothing
        If JR.same(basicColor_, BasicColorFactory.getInstance().f_RED) Then
            animationInterfaceFactoryInterface_ = FeaturedAnimationInterfaceFactoryInterfaceFactory.getInstance().[get](basicGameResources_.f_RESOURCE)
        Else
            animationInterfaceFactoryInterface_ = NullRotationAnimationFactory.getFactoryInstance()
        End If
        Return animationInterfaceFactoryInterface_
        End Function
    End Class

End Namespace

