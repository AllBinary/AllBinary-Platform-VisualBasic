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

    Public Class CollidableWeaponBehavior
        Inherits CollidableDestroyableDamageableBehavior
        Public f_collided As Boolean
        Public f_collisionHelper As CollisionHelper
        Public Shared f_NULL_COLLIDABLE_WEAPON_BEHAVIOR As Object

        Shared Sub New()
            CollidableWeaponBehavior.f_NULL_COLLIDABLE_WEAPON_BEHAVIOR = NullUtil.getInstance().f_NULL_OBJECT
        End Sub
    

        Public Shared Overloads Function getNullInstance() As CollidableWeaponBehavior
        If JR.same(CollidableWeaponBehavior.f_NULL_COLLIDABLE_WEAPON_BEHAVIOR, NullUtil.getInstance().f_NULL_OBJECT) Then
            CollidableWeaponBehavior.f_NULL_COLLIDABLE_WEAPON_BEHAVIOR = New CollidableWeaponBehavior(False)
        End If
        Return CType(CollidableWeaponBehavior.f_NULL_COLLIDABLE_WEAPON_BEHAVIOR, CollidableWeaponBehavior)
        End Function
    

        Public Sub New(ByVal collidable As Boolean)
            MyBase.New(collidable)
        
        Me.setCollided(False)
        Me.setCollidable(True)
        Me.f_collisionHelper = CollidableHelperFactory.getInstance()
        End Sub
    

        Public Overridable Overloads Sub init(ByVal sourceLayerInterface As AllBinaryLayer)
        Me.setCollided(False)
        Me.f_collisionHelper.setOwnerLayerInterface(sourceLayerInterface)
        End Sub
    

        Public Overloads Overrides Function isCollision(ByVal ownerLayer As CollidableCompositeLayer, ByVal collisionLayer As CollidableCompositeLayer) As Boolean
        If Me.f_collisionHelper.isCollidable(collisionLayer) Then
            If Not JR.same(ownerLayer.getGroupInterface()(0), collisionLayer.getGroupInterface()(0)) Then
                Return MyBase.isCollision(ownerLayer, collisionLayer)
            End If
        End If
        Return False
        End Function
    

        Public Overloads Overrides Sub collide(ByVal ownerLayer As CollidableCompositeLayer, ByVal collisionLayer As CollidableCompositeLayer)
        MyBase.collide(ownerLayer, collisionLayer)
        Me.f_collided = True
        End Sub
    

        Public Overloads Overrides Function isCollisionInterface(ByVal ownerLayer As CollidableCompositeLayer, ByVal collidableInterfaceCompositeInterface_ As CollidableInterfaceCompositeInterface) As Boolean
        If Me.f_collisionHelper.isCollidable(CType(collidableInterfaceCompositeInterface_, CollidableCompositeLayer)) Then
            Dim layerInterface_ As AllBinaryLayer = CType(collidableInterfaceCompositeInterface_, AllBinaryLayer)
            If Not JR.same(ownerLayer.getGroupInterface()(0), layerInterface_.getGroupInterface()(0)) Then
                If Me.f_layerCollisionUtil.isCollision(ownerLayer, layerInterface_) Then
                    Return True
                End If
            End If
        End If
        Return False
        End Function
    

        Public Overloads Overrides Sub collideInterface(ByVal ownerLayer As CollidableCompositeLayer, ByVal collidableInterfaceCompositeInterface_ As CollidableInterfaceCompositeInterface)
        Dim ownerDamageableInterface As DamageableInterface = CType(ownerLayer, DamageableInterface)
        Dim damageableInterface_ As DamageableInterface = CType(collidableInterfaceCompositeInterface_, DamageableInterface)
        Me.f_damageUtil.process(ownerDamageableInterface, damageableInterface_)
        Me.f_collided = True
        End Sub
    

        Public Overloads Overrides Function getCollisionTypeWith(ByVal layerInterface_ As AllBinaryLayer) As CollisionType
        Return CollisionTypeFactory.getInstance().f_COLLISION
        End Function
    

        Public Overridable Overloads Function isCollided() As Boolean
        Return Me.f_collided
        End Function
    

        Public Overloads Sub setCollided(ByVal collided As Boolean)
        Me.f_collided = collided
        End Sub
    End Class

End Namespace

