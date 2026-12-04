' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2003 AllBinary 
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

    Public Class CollidableRTSBehavior
        Inherits CollidableDestroyableDamageableBehavior
    

        Public Sub New(ByVal collidable As Boolean)
            MyBase.New(collidable)
        
        End Sub
    

        Public Overloads Overrides Function isCollision(ByVal ownerLayer As CollidableCompositeLayer, ByVal collidableInterfaceCompositeInterface_ As CollidableCompositeLayer) As Boolean
        Dim collisionTypeFactory_ As CollisionTypeFactory = CollisionTypeFactory.getInstance()
        Dim collisionType_ As CollisionType = collidableInterfaceCompositeInterface_.getCollidableInferface().getCollisionTypeWith(ownerLayer)
        If JR.same(collisionType_, collisionTypeFactory_.f_PICKUP) Then
        ElseIf JR.same(collisionType_, collisionTypeFactory_.f_COLLISION) Then
            Return MyBase.isCollision(ownerLayer, collidableInterfaceCompositeInterface_)
        Else
            If (((collidableInterfaceCompositeInterface_.getX2() <= ownerLayer.getXP()) OrElse (collidableInterfaceCompositeInterface_.getY2() <= ownerLayer.getYP())) OrElse (collidableInterfaceCompositeInterface_.getYP() >= ownerLayer.getY2())) OrElse (collidableInterfaceCompositeInterface_.getXP() >= ownerLayer.getX2()) Then
                Return False
            Else
                Return True
            End If
        End If
        Return False
        End Function
    

        Public Overloads Overrides Sub collide(ByVal ownerLayer As CollidableCompositeLayer, ByVal collidableInterfaceCompositeInterface_ As CollidableCompositeLayer)
        Dim collisionTypeFactory_ As CollisionTypeFactory = CollisionTypeFactory.getInstance()
        Dim collisionType_ As CollisionType = collidableInterfaceCompositeInterface_.getCollidableInferface().getCollisionTypeWith(ownerLayer)
        If JR.same(collisionType_, collisionTypeFactory_.f_PICKUP) Then
        ElseIf JR.same(collisionType_, collisionTypeFactory_.f_COLLISION) Then
            MyBase.collide(ownerLayer, collidableInterfaceCompositeInterface_)
        Else
            Me.collideNone(ownerLayer, collidableInterfaceCompositeInterface_)
        End If
        End Sub
    

        Public Overridable Overloads Sub collideNone(ByVal ownerLayer As CollidableCompositeLayer, ByVal collidableInterface_ As CollidableCompositeLayer)
        End Sub
    End Class

End Namespace

