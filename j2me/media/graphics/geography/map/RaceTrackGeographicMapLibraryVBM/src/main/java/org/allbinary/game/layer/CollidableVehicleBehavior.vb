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

    Public Class CollidableVehicleBehavior
        Inherits CollidableDestroyableDamageableBehavior
        Public f_totalImpactVelocity As Long
        Public f_halfImpactVelocityX As Long
        Public f_halfImpactVelocityY As Long

        Private Sub jfields_CollidableVehicleBehavior()
            Me.f_totalImpactVelocity = 0
        End Sub
    

        Public Sub New(ByVal collidable As Boolean)
            MyBase.New(collidable)
            Me.jfields_CollidableVehicleBehavior()
        
        End Sub
    

        Public Overloads Overrides Sub collide(ByVal ownerLayer As CollidableCompositeLayer, ByVal collidableInterfaceCompositeInterface As CollidableCompositeLayer)
        Dim collisionTypeFactory As CollisionTypeFactory = CollisionTypeFactory.getInstance()
        Dim collisionType As CollisionType = collidableInterfaceCompositeInterface.getCollidableInferface().getCollisionTypeWith(ownerLayer)
        If JR.same(collisionType, collisionTypeFactory.f_PICKUP) Then
            Dim collidableDestroyableDamageableLayer As CollidableDestroyableDamageableLayer = (CType(ownerLayer, CollidableDestroyableDamageableLayer))
            collidableDestroyableDamageableLayer.getPickupBehavior().doPickupLayer(CType(collidableInterfaceCompositeInterface, PickedUpLayerInterface))
        ElseIf JR.same(collisionType, collisionTypeFactory.f_COLLISION) Then
            MyBase.collide(ownerLayer, collidableInterfaceCompositeInterface)
        Else
            Me.collideVehicle(ownerLayer, CType(collidableInterfaceCompositeInterface, VehiclePropertiesCompositeInterface))
        End If
        End Sub
    

        Public Overloads Overrides Sub collideInterface(ByVal ownerLayer As CollidableCompositeLayer, ByVal collidableInterfaceCompositeInterface As CollidableInterfaceCompositeInterface)
        ForcedLogUtil.log("Don't Use Interface Version It Is Slower", Me)
        End Sub
    

        Public Overridable Overloads Sub collideVehicle(ByVal ownerLayer As CollidableCompositeLayer, ByVal vehiclePropertiesCompositeInterface As VehiclePropertiesCompositeInterface)
        Dim ownerVehicleLayerInterface As VehiclePropertiesCompositeInterface = (CType(ownerLayer, VehiclePropertiesCompositeInterface))
        Dim ownerVehicleProperties As VehicleProperties = ownerVehicleLayerInterface.getVehicleProperties()
        Dim vehicleProperties As VehicleProperties = vehiclePropertiesCompositeInterface.getVehicleProperties()
        Dim impactVelocityX As Long = ownerVehicleProperties.getVelocityProperties().getVelocityXBasicDecimalP().getUnscaled() - vehicleProperties.getVelocityProperties().getVelocityXBasicDecimalP().getUnscaled()
        Dim impactVelocityY As Long = ownerVehicleProperties.getVelocityProperties().getVelocityYBasicDecimalP().getUnscaled() - vehicleProperties.getVelocityProperties().getVelocityYBasicDecimalP().getUnscaled()
        If impactVelocityX <> 0L Then
            Me.f_halfImpactVelocityX = (impactVelocityX >> 1)
            ownerVehicleProperties.getVelocityProperties().getVelocityXBasicDecimalP().addlong(Me.f_halfImpactVelocityX)
            vehicleProperties.getVelocityProperties().getVelocityXBasicDecimalP().addlong(Me.f_halfImpactVelocityX)
        Else
        End If
        If impactVelocityY <> 0L Then
            Me.f_halfImpactVelocityY = (impactVelocityY >> 1)
            ownerVehicleProperties.getVelocityProperties().getVelocityYBasicDecimalP().addlong(Me.f_halfImpactVelocityY)
            vehicleProperties.getVelocityProperties().getVelocityXBasicDecimalP().addlong(Me.f_halfImpactVelocityY)
        Else
        End If
        Me.collideFriction(ownerVehicleLayerInterface)
        Me.collideFriction(vehiclePropertiesCompositeInterface)
        Me.f_totalImpactVelocity = impactVelocityX + impactVelocityY
        End Sub
    

        Public Overloads Sub collideFriction(ByVal vehiclePropertiesCompositeInterface As VehiclePropertiesCompositeInterface)
        Dim vehicleFrictionProperties As VehicleFrictionProperties = vehiclePropertiesCompositeInterface.getVehicleProperties().getVehicleFrictionProperties()
        vehiclePropertiesCompositeInterface.getVehicleProperties().getVehicleFrictionProperties().friction(vehiclePropertiesCompositeInterface.getVehicleProperties().getVelocityProperties(), vehicleFrictionProperties.getCrashFrictionNominator())
        End Sub
    End Class

End Namespace

