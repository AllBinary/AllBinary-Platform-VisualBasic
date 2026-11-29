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
    

        Public Overloads Overrides Function isCollision(ByVal ownerLayer As CollidableCompositeLayer, ByVal collidableInterfaceCompositeInterface As CollidableCompositeLayer) As Boolean
        Dim collisionTypeFactory As CollisionTypeFactory = CollisionTypeFactory.getInstance()
        Dim collisionType As CollisionType = collidableInterfaceCompositeInterface.getCollidableInferface().getCollisionTypeWith(ownerLayer)
        If JR.same(collisionType, collisionTypeFactory.f_PICKUP) Then
        ElseIf JR.same(collisionType, collisionTypeFactory.f_COLLISION) Then
            Return MyBase.isCollision(ownerLayer, collidableInterfaceCompositeInterface)
        Else
            If (((collidableInterfaceCompositeInterface.getX2() <= ownerLayer.getXP()) OrElse (collidableInterfaceCompositeInterface.getY2() <= ownerLayer.getYP())) OrElse (collidableInterfaceCompositeInterface.getYP() >= ownerLayer.getY2())) OrElse (collidableInterfaceCompositeInterface.getXP() >= ownerLayer.getX2()) Then
                Return False
            Else
                Return True
            End If
        End If
        Return False
        End Function
    

        Public Overloads Overrides Sub collide(ByVal ownerLayer As CollidableCompositeLayer, ByVal collidableInterfaceCompositeInterface As CollidableCompositeLayer)
        Dim collisionTypeFactory As CollisionTypeFactory = CollisionTypeFactory.getInstance()
        Dim collisionType As CollisionType = collidableInterfaceCompositeInterface.getCollidableInferface().getCollisionTypeWith(ownerLayer)
        If JR.same(collisionType, collisionTypeFactory.f_PICKUP) Then
        ElseIf JR.same(collisionType, collisionTypeFactory.f_COLLISION) Then
            MyBase.collide(ownerLayer, collidableInterfaceCompositeInterface)
        Else
            Me.collideNone(ownerLayer, collidableInterfaceCompositeInterface)
        End If
        End Sub
    

        Public Overridable Overloads Sub collideNone(ByVal ownerLayer As CollidableCompositeLayer, ByVal collidableInterface As CollidableCompositeLayer)
        End Sub
    End Class

End Namespace

