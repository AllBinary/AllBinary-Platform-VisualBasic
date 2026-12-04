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

    Public Class CollidableDestroyableDamageableBehavior
        Inherits CollidableBaseBehavior
        Public f_damageUtil As DamageUtil

        Private Sub jfields_CollidableDestroyableDamageableBehavior()
            Me.f_damageUtil = DamageUtil.getInstance()
        End Sub
    

        Public Sub New(ByVal collidable As Boolean)
            MyBase.New(collidable)
            Me.jfields_CollidableDestroyableDamageableBehavior()
        
        End Sub
    

        Public Overloads Overrides Function isCollision(ByVal ownerLayer As CollidableCompositeLayer, ByVal collisionLayer As CollidableCompositeLayer) As Boolean
        If Not JR.same(ownerLayer.getGroupInterface()(0), collisionLayer.getGroupInterface()(0)) Then
            Return MyBase.isCollision(ownerLayer, collisionLayer)
        End If
        Return False
        End Function
    

        Public Overloads Overrides Sub collide(ByVal ownerLayer As CollidableCompositeLayer, ByVal collidableInterfaceCompositeInterface_ As CollidableCompositeLayer)
        Dim ownerCollidableDestroyableDamageableLayer As CollidableDestroyableDamageableLayer = CType(ownerLayer, CollidableDestroyableDamageableLayer)
        Dim collidableDestroyableDamageableLayer_ As CollidableDestroyableDamageableLayer = CType(collidableInterfaceCompositeInterface_, CollidableDestroyableDamageableLayer)
        ownerCollidableDestroyableDamageableLayer.damage(collidableDestroyableDamageableLayer_.getDamage(0), 0)
        End Sub
    

        Public Overloads Overrides Function isCollisionInterface(ByVal ownerLayer As CollidableCompositeLayer, ByVal collidableInterfaceCompositeInterface_ As CollidableInterfaceCompositeInterface) As Boolean
        ForcedLogUtil.log("No Longer Used", Me)
        Return False
        End Function
    

        Public Overloads Overrides Sub collideInterface(ByVal ownerLayer As CollidableCompositeLayer, ByVal collidableInterfaceCompositeInterface_ As CollidableInterfaceCompositeInterface)
        ForcedLogUtil.log("No Longer Used", Me)
        End Sub
    End Class

End Namespace

