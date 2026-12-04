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

    Public Interface CollidableInterface
        Inherits NamedInterface
        Overloads Function isCollidable(ByVal ownerLayer As CollidableCompositeLayer) As Boolean
        Overloads Function isCollision(ByVal ownerLayer As CollidableCompositeLayer, ByVal collidableInterfaceCompositeInterface_ As CollidableCompositeLayer) As Boolean
        Overloads Sub collide(ByVal ownerLayer As CollidableCompositeLayer, ByVal collidableInterfaceCompositeInterface_ As CollidableCompositeLayer)
        Overloads Function getCollisionTypeWith(ByVal layerInterface_ As AllBinaryLayer) As CollisionType
    End Interface

End Namespace

