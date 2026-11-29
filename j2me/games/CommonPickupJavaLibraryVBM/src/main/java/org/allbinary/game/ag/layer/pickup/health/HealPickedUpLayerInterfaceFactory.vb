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

    Public Class HealPickedUpLayerInterfaceFactory
        Inherits PickedUpLayerInterfaceFactory
        Implements PickupProcessorInterface
        Public f_pool As HealLayerCircularStaticPool
        Public Shared f_pickedUpLayerInterfaceFactoryInterface As PickedUpLayerInterfaceFactoryInterface

        Shared Sub New()
            HealPickedUpLayerInterfaceFactory.f_pickedUpLayerInterfaceFactoryInterface = CountedPickedUpLayerInterfaceFactory.f_NULL_COUNTED_PICKUP_LAYER_FACTORY
        End Sub

        Private Sub jfields_HealPickedUpLayerInterfaceFactory()
            Me.f_pool = New HealLayerCircularStaticPool(New HealLayerFactory(), 1)
        End Sub
    

        Public Shared Overloads Sub init()
        HealPickedUpLayerInterfaceFactory.f_pickedUpLayerInterfaceFactoryInterface = New HealPickedUpLayerInterfaceFactory()
        End Sub
    

        Public Sub New()
            MyBase.New(PickedUpLayerTypeFactory.getInstance().f_HEAL, IconLayerFactory.getInstance(FeaturedAnimationInterfaceFactoryInterfaceFactory.getInstance().[get](HealthResources.getInstance().f_RESOURCE).getInstance(0), 10, 10), FeaturedAnimationInterfaceFactoryInterfaceFactory.getInstance().[get](HealthResources.getInstance().f_RESOURCE).getInstance(0))
            Me.jfields_HealPickedUpLayerInterfaceFactory()
        
        End Sub
    

        Public Overridable Overloads Function getTotal() As Integer
        Return 1
        End Function
    

        Public Shared Overloads Function getInstance() As PickedUpLayerInterfaceFactoryInterface
        Return HealPickedUpLayerInterfaceFactory.f_pickedUpLayerInterfaceFactoryInterface
        End Function
    

        Public Overridable Overloads Sub process(ByVal sourceLayerInterface As AllBinaryLayer)
        Me.f_pool.visit(sourceLayerInterface)
        End Sub

        Private Sub jimpl_PickupProcessorInterface_process_1(ByVal jp0 As AllBinaryLayer) Implements PickupProcessorInterface.process
            Me.process(jp0)
        End Sub
    End Class

End Namespace

