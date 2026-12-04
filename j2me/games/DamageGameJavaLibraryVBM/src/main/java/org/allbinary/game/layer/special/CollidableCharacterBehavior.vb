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
    

        Public Overloads Overrides Sub collide(ByVal ownerLayer As CollidableCompositeLayer, ByVal collidableInterfaceCompositeInterface_ As CollidableCompositeLayer)
        Dim collisionTypeFactory_ As CollisionTypeFactory = CollisionTypeFactory.getInstance()
        Dim collisionType_ As CollisionType = collidableInterfaceCompositeInterface_.getCollidableInferface().getCollisionTypeWith(ownerLayer)
        If JR.same(collisionType_, collisionTypeFactory_.f_PICKUP) Then
            Dim collidableDestroyableDamageableLayer_ As CollidableDestroyableDamageableLayer = CType(ownerLayer, CollidableDestroyableDamageableLayer)
            collidableDestroyableDamageableLayer_.getPickupBehavior().doPickupLayer(CType(collidableInterfaceCompositeInterface_, PickedUpLayerInterface))
        Else
            MyBase.collide(ownerLayer, collidableInterfaceCompositeInterface_)
        End If
        End Sub
    

        Public Overloads Overrides Sub collideInterface(ByVal ownerLayer As CollidableCompositeLayer, ByVal collidableInterfaceCompositeInterface_ As CollidableInterfaceCompositeInterface)
        ForcedLogUtil.log(Me.f_commonStrings.f_NOT_IMPLEMENTED, Me)
        End Sub
    End Class

End Namespace

