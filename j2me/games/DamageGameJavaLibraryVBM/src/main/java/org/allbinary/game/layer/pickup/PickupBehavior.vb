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

    Public Class PickupBehavior
        Implements PickupBehaviorInterface
        Public f_logUtil As LogUtil
        Public f_countedIndex As Integer
        Public f_ownerLayerInterface As CollidableCompositeLayer
        Public Shared f_NULL_PICKUP_BEHAVIOR As Object

        Shared Sub New()
            PickupBehavior.f_NULL_PICKUP_BEHAVIOR = NullUtil.getInstance().f_NULL_OBJECT
        End Sub

        Private Sub jfields_PickupBehavior()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Shared Overloads Function getNullInstance() As PickupBehavior
        If JR.same(PickupBehavior.f_NULL_PICKUP_BEHAVIOR, NullUtil.getInstance().f_NULL_OBJECT) Then
            PickupBehavior.f_NULL_PICKUP_BEHAVIOR = New PickupBehavior(CollidableCompositeLayer.getNullInstance(), 0)
        End If
        Return CType(PickupBehavior.f_NULL_PICKUP_BEHAVIOR, PickupBehavior)
        End Function
    

        Public Sub New(ByVal ownerLayerInterface As CollidableCompositeLayer, ByVal countedIndex As Integer)
            Me.jfields_PickupBehavior()
        Me.f_ownerLayerInterface = ownerLayerInterface
        Me.f_countedIndex = countedIndex
        End Sub
    

        Public Overridable Overloads Sub doPickup(ByVal pickupProcessorInterface As PickupProcessorInterface)
        Try
            Dim healthInterfaceCompositeInterface As HealthInterfaceCompositeInterface = CType(Me.f_ownerLayerInterface, HealthInterfaceCompositeInterface)
            If healthInterfaceCompositeInterface.getHealthInterface().isAlive() Then
                pickupProcessorInterface.process(Me.f_ownerLayerInterface)
            End If
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Dim commonStrings As CommonStrings = CommonStrings.getInstance()
            Me.f_logUtil.put(commonStrings.f_EXCEPTION, Me, "doPickup", e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Sub doPickupLayer(ByVal pickupLayerInterface As PickedUpLayerInterface)
        Try
            Dim pickedUpLayerInterfaceFactoryInterface As PickedUpLayerInterfaceFactoryInterface = pickupLayerInterface.getPickedUpLayerInterfaceFactoryInterface()
            Dim pickedUpLayerType As PickedUpLayerType = pickedUpLayerInterfaceFactoryInterface.getPickedUpLayerType()
            Dim pickedUpLayerTypeFactory As PickedUpLayerTypeFactory = PickedUpLayerTypeFactory.getInstance()
            If (((JR.same(pickedUpLayerType, pickedUpLayerTypeFactory.f_BEAM)) OrElse (JR.same(pickedUpLayerType, pickedUpLayerTypeFactory.f_MINE))) OrElse (JR.same(pickedUpLayerType, pickedUpLayerTypeFactory.f_PROJECTILE))) OrElse (JR.same(pickedUpLayerType, pickedUpLayerTypeFactory.f_ENHANCEMENT)) Then
                Me.add(CType(pickedUpLayerInterfaceFactoryInterface, CountedPickedUpLayerInterfaceFactoryInterface))
            ElseIf JR.same(pickedUpLayerInterfaceFactoryInterface.getPickedUpLayerType(), pickedUpLayerTypeFactory.f_PART) Then
                Dim collidableDestroyableDamageableLayer As CollidableDestroyableDamageableLayer = CType(Me.f_ownerLayerInterface, CollidableDestroyableDamageableLayer)
                collidableDestroyableDamageableLayer.addPart(pickedUpLayerInterfaceFactoryInterface)
            ElseIf JR.same(pickedUpLayerType, pickedUpLayerTypeFactory.f_NONE) Then
            Else
                Dim pickupProcessorInterface As PickupProcessorInterface = CType(pickedUpLayerInterfaceFactoryInterface, PickupProcessorInterface)
                Me.doPickup(pickupProcessorInterface)
            End If
            pickupLayerInterface.setPickedUp()
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            Dim commonStrings As CommonStrings = CommonStrings.getInstance()
            PreLogUtil.putOE(commonStrings.f_EXCEPTION, Me, "doPickup", e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Sub add(ByVal countedPickedUpLayerInterfaceFactoryInterface As CountedPickedUpLayerInterfaceFactoryInterface)
        Dim partIndex As Integer = countedPickedUpLayerInterfaceFactoryInterface.getId() + Me.f_countedIndex
        Me.addAt(countedPickedUpLayerInterfaceFactoryInterface, partIndex)
        End Sub
    

        Public Overridable Overloads Sub addAt(ByVal countedPickedUpLayerInterfaceFactoryInterface As CountedPickedUpLayerInterfaceFactoryInterface, ByVal partIndex As Integer)
        Dim collidableDestroyableDamageableLayer As CollidableDestroyableDamageableLayer = CType(Me.f_ownerLayerInterface, CollidableDestroyableDamageableLayer)
        Dim countedLayerInterfaceFactory As CountedLayerInterfaceFactoryPart = CType(collidableDestroyableDamageableLayer.getPartInterfaceArray()(partIndex), CountedLayerInterfaceFactoryPart)
        countedLayerInterfaceFactory.setTotal(countedLayerInterfaceFactory.getTotal() + countedPickedUpLayerInterfaceFactoryInterface.getTotal())
        End Sub
    

        Public Overridable Overloads Function getFirstAvailableCountedLayerInterfaceFactory(ByVal pickedUpLayerTypeArray As PickedUpLayerType()) As CountedLayerInterfaceFactoryPart
        Dim collidableDestroyableDamageableLayer As CollidableDestroyableDamageableLayer = CType(Me.f_ownerLayerInterface, CollidableDestroyableDamageableLayer)
        Dim partInterfaceArray As PartInterface() = collidableDestroyableDamageableLayer.getPartInterfaceArray()
        Dim size As Integer = partInterfaceArray.Length
        Dim nextCountedLayerInterfaceFactory As CountedLayerInterfaceFactoryPart = Nothing
        Dim countedPickedUpLayerInterfaceFactory As CountedPickedUpLayerInterfaceFactory = Nothing
        If True Then
        Dim index As Integer = Me.f_countedIndex
        Do While index < size
            nextCountedLayerInterfaceFactory = CType(collidableDestroyableDamageableLayer.getPartInterfaceArray()(index), CountedLayerInterfaceFactoryPart)
            countedPickedUpLayerInterfaceFactory = nextCountedLayerInterfaceFactory.getCountedPickedUpLayerInterfaceFactory()
            If True Then
            Dim index2 As Integer = pickedUpLayerTypeArray.Length
            Do While (JR.preDec(index2)) >= 0
                If JR.same(countedPickedUpLayerInterfaceFactory.getPickedUpLayerType(), pickedUpLayerTypeArray(index2)) Then
                    If nextCountedLayerInterfaceFactory.getTotal() > 0 Then
                        Return nextCountedLayerInterfaceFactory
                    End If
                End If
            jcontinue2:
            Loop
            End If
            jbreak2:
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        Return CountedLayerInterfaceFactoryPart.f_NULL_COUNTED_LAYER_INTERFACE_FACTORY
        End Function
    

        Public Overridable Overloads Function getCountedLayerInterfaceFactoryForSlot(ByVal slotIndex As Integer) As CountedLayerInterfaceFactoryPart
        Dim currentSlot As Integer = 0
        Dim collidableDestroyableDamageableLayer As CollidableDestroyableDamageableLayer = CType(Me.f_ownerLayerInterface, CollidableDestroyableDamageableLayer)
        Dim partInterfaceArray As PartInterface() = collidableDestroyableDamageableLayer.getPartInterfaceArray()
        Dim size As Integer = partInterfaceArray.Length
        Dim nextCountedLayerInterfaceFactory As CountedLayerInterfaceFactoryPart = Nothing
        If True Then
        Dim index As Integer = Me.f_countedIndex
        Do While index < size
            nextCountedLayerInterfaceFactory = CType(collidableDestroyableDamageableLayer.getPartInterfaceArray()(index), CountedLayerInterfaceFactoryPart)
            If nextCountedLayerInterfaceFactory.getTotal() > 0 Then
                If currentSlot = slotIndex Then
                    Return nextCountedLayerInterfaceFactory
                Else
                    currentSlot += 1
                End If
            End If
        jcontinue3:
            index += 1
        Loop
        End If
        jbreak3:
        Return CountedLayerInterfaceFactoryPart.f_NULL_COUNTED_LAYER_INTERFACE_FACTORY
        End Function
    

        Public Overridable Overloads Function getCountedIndex() As Integer
        Return Me.f_countedIndex
        End Function

        Private Sub jimpl_PickupBehaviorInterface_doPickup_1(ByVal jp0 As PickupProcessorInterface) Implements PickupBehaviorInterface.doPickup
            Me.doPickup(jp0)
        End Sub

        Private Sub jimpl_PickupBehaviorInterface_doPickupLayer_2(ByVal jp0 As PickedUpLayerInterface) Implements PickupBehaviorInterface.doPickupLayer
            Me.doPickupLayer(jp0)
        End Sub
    End Class

End Namespace

