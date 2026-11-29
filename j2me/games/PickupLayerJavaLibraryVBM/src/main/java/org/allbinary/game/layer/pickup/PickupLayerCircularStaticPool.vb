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

    Public Class PickupLayerCircularStaticPool
        Inherits AllBinaryLayerCircularPool
        Public Shared f_SINGLETON As PickupLayerCircularStaticPool

        Shared Sub New()
            PickupLayerCircularStaticPool.f_SINGLETON = New PickupLayerCircularStaticPool()
        End Sub
    

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance() As PickupLayerCircularStaticPool
        Return PickupLayerCircularStaticPool.f_SINGLETON
        End Function
    

        Public Overridable Overloads Function getInstanceXYZ(ByVal pickedUpLayerInterfaceFactoryInterface As PickedUpLayerInterfaceFactoryInterface, ByVal x As Integer, ByVal y As Integer, ByVal z As Integer) As PickedUpLayerInterface
        Dim pickupLayer As PickupLayer = CType(Me.getNextInstance(), PickupLayer)
        pickupLayer.initXYZ(x, y, z)
        pickupLayer.init(pickedUpLayerInterfaceFactoryInterface, pickedUpLayerInterfaceFactoryInterface.getAnimationInterface())
        Return pickupLayer
        End Function
    End Class

End Namespace

