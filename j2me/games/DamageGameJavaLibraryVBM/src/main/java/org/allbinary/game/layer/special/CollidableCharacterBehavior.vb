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

    Public Class CollidableCharacterBehavior
        Inherits CollidableDestroyableDamageableBehavior
    

        Public Sub New(ByVal collidable As Boolean)
            MyBase.New(collidable)
        
        End Sub
    

        Public Overloads Overrides Sub collide(ByVal ownerLayer As CollidableCompositeLayer, ByVal collidableInterfaceCompositeInterface As CollidableCompositeLayer)
        Dim collisionTypeFactory As CollisionTypeFactory = CollisionTypeFactory.getInstance()
        Dim collisionType As CollisionType = collidableInterfaceCompositeInterface.getCollidableInferface().getCollisionTypeWith(ownerLayer)
        If JR.same(collisionType, collisionTypeFactory.f_PICKUP) Then
            Dim collidableDestroyableDamageableLayer As CollidableDestroyableDamageableLayer = CType(ownerLayer, CollidableDestroyableDamageableLayer)
            collidableDestroyableDamageableLayer.getPickupBehavior().doPickupLayer(CType(collidableInterfaceCompositeInterface, PickedUpLayerInterface))
        Else
            MyBase.collide(ownerLayer, collidableInterfaceCompositeInterface)
        End If
        End Sub
    

        Public Overloads Overrides Sub collideInterface(ByVal ownerLayer As CollidableCompositeLayer, ByVal collidableInterfaceCompositeInterface As CollidableInterfaceCompositeInterface)
        ForcedLogUtil.log(Me.f_commonStrings.f_NOT_IMPLEMENTED, Me)
        End Sub
    End Class

End Namespace

