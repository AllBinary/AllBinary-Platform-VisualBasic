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
    

        Public Overloads Overrides Sub collide(ByVal ownerLayer As CollidableCompositeLayer, ByVal collidableInterfaceCompositeInterface_ As CollidableCompositeLayer)
        Dim collisionTypeFactory_ As CollisionTypeFactory = CollisionTypeFactory.getInstance()
        Dim collisionType_ As CollisionType = collidableInterfaceCompositeInterface_.getCollidableInferface().getCollisionTypeWith(ownerLayer)
        If JR.same(collisionType_, collisionTypeFactory_.f_PICKUP) Then
            Dim collidableDestroyableDamageableLayer_ As CollidableDestroyableDamageableLayer = (CType(ownerLayer, CollidableDestroyableDamageableLayer))
            collidableDestroyableDamageableLayer_.getPickupBehavior().doPickupLayer(CType(collidableInterfaceCompositeInterface_, PickedUpLayerInterface))
        ElseIf JR.same(collisionType_, collisionTypeFactory_.f_COLLISION) Then
            MyBase.collide(ownerLayer, collidableInterfaceCompositeInterface_)
        Else
            Me.collideVehicle(ownerLayer, CType(collidableInterfaceCompositeInterface_, VehiclePropertiesCompositeInterface))
        End If
        End Sub
    

        Public Overloads Overrides Sub collideInterface(ByVal ownerLayer As CollidableCompositeLayer, ByVal collidableInterfaceCompositeInterface_ As CollidableInterfaceCompositeInterface)
        ForcedLogUtil.log("Don't Use Interface Version It Is Slower", Me)
        End Sub
    

        Public Overridable Overloads Sub collideVehicle(ByVal ownerLayer As CollidableCompositeLayer, ByVal vehiclePropertiesCompositeInterface_ As VehiclePropertiesCompositeInterface)
        Dim ownerVehicleLayerInterface As VehiclePropertiesCompositeInterface = (CType(ownerLayer, VehiclePropertiesCompositeInterface))
        Dim ownerVehicleProperties As VehicleProperties = ownerVehicleLayerInterface.getVehicleProperties()
        Dim vehicleProperties_ As VehicleProperties = vehiclePropertiesCompositeInterface_.getVehicleProperties()
        Dim impactVelocityX As Long = ownerVehicleProperties.getVelocityProperties().getVelocityXBasicDecimalP().getUnscaled() - vehicleProperties_.getVelocityProperties().getVelocityXBasicDecimalP().getUnscaled()
        Dim impactVelocityY As Long = ownerVehicleProperties.getVelocityProperties().getVelocityYBasicDecimalP().getUnscaled() - vehicleProperties_.getVelocityProperties().getVelocityYBasicDecimalP().getUnscaled()
        If impactVelocityX <> 0L Then
            Me.f_halfImpactVelocityX = (impactVelocityX >> 1)
            ownerVehicleProperties.getVelocityProperties().getVelocityXBasicDecimalP().addlong(Me.f_halfImpactVelocityX)
            vehicleProperties_.getVelocityProperties().getVelocityXBasicDecimalP().addlong(Me.f_halfImpactVelocityX)
        Else
        End If
        If impactVelocityY <> 0L Then
            Me.f_halfImpactVelocityY = (impactVelocityY >> 1)
            ownerVehicleProperties.getVelocityProperties().getVelocityYBasicDecimalP().addlong(Me.f_halfImpactVelocityY)
            vehicleProperties_.getVelocityProperties().getVelocityXBasicDecimalP().addlong(Me.f_halfImpactVelocityY)
        Else
        End If
        Me.collideFriction(ownerVehicleLayerInterface)
        Me.collideFriction(vehiclePropertiesCompositeInterface_)
        Me.f_totalImpactVelocity = impactVelocityX + impactVelocityY
        End Sub
    

        Public Overloads Sub collideFriction(ByVal vehiclePropertiesCompositeInterface_ As VehiclePropertiesCompositeInterface)
        Dim vehicleFrictionProperties_ As VehicleFrictionProperties = vehiclePropertiesCompositeInterface_.getVehicleProperties().getVehicleFrictionProperties()
        vehiclePropertiesCompositeInterface_.getVehicleProperties().getVehicleFrictionProperties().friction(vehiclePropertiesCompositeInterface_.getVehicleProperties().getVelocityProperties(), vehicleFrictionProperties_.getCrashFrictionNominator())
        End Sub
    End Class

End Namespace

