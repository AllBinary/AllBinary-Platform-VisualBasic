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
    

        Public Overridable Overloads Sub doPickup(ByVal pickupProcessorInterface_ As PickupProcessorInterface)
        Try
            Dim healthInterfaceCompositeInterface_ As HealthInterfaceCompositeInterface = CType(Me.f_ownerLayerInterface, HealthInterfaceCompositeInterface)
            If healthInterfaceCompositeInterface_.getHealthInterface().isAlive() Then
                pickupProcessorInterface_.process(Me.f_ownerLayerInterface)
            End If
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
            Me.f_logUtil.put(commonStrings_.f_EXCEPTION, Me, "doPickup", e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Sub doPickupLayer(ByVal pickupLayerInterface As PickedUpLayerInterface)
        Try
            Dim pickedUpLayerInterfaceFactoryInterface_ As PickedUpLayerInterfaceFactoryInterface = pickupLayerInterface.getPickedUpLayerInterfaceFactoryInterface()
            Dim pickedUpLayerType_ As PickedUpLayerType = pickedUpLayerInterfaceFactoryInterface_.getPickedUpLayerType()
            Dim pickedUpLayerTypeFactory_ As PickedUpLayerTypeFactory = PickedUpLayerTypeFactory.getInstance()
            If (((JR.same(pickedUpLayerType_, pickedUpLayerTypeFactory_.f_BEAM)) OrElse (JR.same(pickedUpLayerType_, pickedUpLayerTypeFactory_.f_MINE))) OrElse (JR.same(pickedUpLayerType_, pickedUpLayerTypeFactory_.f_PROJECTILE))) OrElse (JR.same(pickedUpLayerType_, pickedUpLayerTypeFactory_.f_ENHANCEMENT)) Then
                Me.add(CType(pickedUpLayerInterfaceFactoryInterface_, CountedPickedUpLayerInterfaceFactoryInterface))
            ElseIf JR.same(pickedUpLayerInterfaceFactoryInterface_.getPickedUpLayerType(), pickedUpLayerTypeFactory_.f_PART) Then
                Dim collidableDestroyableDamageableLayer_ As CollidableDestroyableDamageableLayer = CType(Me.f_ownerLayerInterface, CollidableDestroyableDamageableLayer)
                collidableDestroyableDamageableLayer_.addPart(pickedUpLayerInterfaceFactoryInterface_)
            ElseIf JR.same(pickedUpLayerType_, pickedUpLayerTypeFactory_.f_NONE) Then
            Else
                Dim pickupProcessorInterface_ As PickupProcessorInterface = CType(pickedUpLayerInterfaceFactoryInterface_, PickupProcessorInterface)
                Me.doPickup(pickupProcessorInterface_)
            End If
            pickupLayerInterface.setPickedUp()
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
            PreLogUtil.putOE(commonStrings_.f_EXCEPTION, Me, "doPickup", e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Sub add(ByVal countedPickedUpLayerInterfaceFactoryInterface_ As CountedPickedUpLayerInterfaceFactoryInterface)
        Dim partIndex As Integer = countedPickedUpLayerInterfaceFactoryInterface_.getId() + Me.f_countedIndex
        Me.addAt(countedPickedUpLayerInterfaceFactoryInterface_, partIndex)
        End Sub
    

        Public Overridable Overloads Sub addAt(ByVal countedPickedUpLayerInterfaceFactoryInterface_ As CountedPickedUpLayerInterfaceFactoryInterface, ByVal partIndex As Integer)
        Dim collidableDestroyableDamageableLayer_ As CollidableDestroyableDamageableLayer = CType(Me.f_ownerLayerInterface, CollidableDestroyableDamageableLayer)
        Dim countedLayerInterfaceFactory As CountedLayerInterfaceFactoryPart = CType(collidableDestroyableDamageableLayer_.getPartInterfaceArray()(partIndex), CountedLayerInterfaceFactoryPart)
        countedLayerInterfaceFactory.setTotal(countedLayerInterfaceFactory.getTotal() + countedPickedUpLayerInterfaceFactoryInterface_.getTotal())
        End Sub
    

        Public Overridable Overloads Function getFirstAvailableCountedLayerInterfaceFactory(ByVal pickedUpLayerTypeArray As PickedUpLayerType()) As CountedLayerInterfaceFactoryPart
        Dim collidableDestroyableDamageableLayer_ As CollidableDestroyableDamageableLayer = CType(Me.f_ownerLayerInterface, CollidableDestroyableDamageableLayer)
        Dim partInterfaceArray As PartInterface() = collidableDestroyableDamageableLayer_.getPartInterfaceArray()
        Dim size As Integer = partInterfaceArray.Length
        Dim nextCountedLayerInterfaceFactory As CountedLayerInterfaceFactoryPart = Nothing
        Dim countedPickedUpLayerInterfaceFactory_ As CountedPickedUpLayerInterfaceFactory = Nothing
        If True Then
        Dim index As Integer = Me.f_countedIndex
        Do While index < size
            nextCountedLayerInterfaceFactory = CType(collidableDestroyableDamageableLayer_.getPartInterfaceArray()(index), CountedLayerInterfaceFactoryPart)
            countedPickedUpLayerInterfaceFactory_ = nextCountedLayerInterfaceFactory.getCountedPickedUpLayerInterfaceFactory()
            If True Then
            Dim index2 As Integer = pickedUpLayerTypeArray.Length
            Do While (JR.preDec(index2)) >= 0
                If JR.same(countedPickedUpLayerInterfaceFactory_.getPickedUpLayerType(), pickedUpLayerTypeArray(index2)) Then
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
        Dim collidableDestroyableDamageableLayer_ As CollidableDestroyableDamageableLayer = CType(Me.f_ownerLayerInterface, CollidableDestroyableDamageableLayer)
        Dim partInterfaceArray As PartInterface() = collidableDestroyableDamageableLayer_.getPartInterfaceArray()
        Dim size As Integer = partInterfaceArray.Length
        Dim nextCountedLayerInterfaceFactory As CountedLayerInterfaceFactoryPart = Nothing
        If True Then
        Dim index As Integer = Me.f_countedIndex
        Do While index < size
            nextCountedLayerInterfaceFactory = CType(collidableDestroyableDamageableLayer_.getPartInterfaceArray()(index), CountedLayerInterfaceFactoryPart)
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

