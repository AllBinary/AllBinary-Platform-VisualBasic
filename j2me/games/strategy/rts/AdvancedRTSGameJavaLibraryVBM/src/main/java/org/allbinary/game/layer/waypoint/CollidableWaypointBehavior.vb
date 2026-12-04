' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2006 AllBinary 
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

    Public Class CollidableWaypointBehavior
        Inherits CollidableRTSBehavior
    

        Public Sub New(ByVal collidable As Boolean)
            MyBase.New(collidable)
        
        End Sub
    

        Public Overloads Overrides Function isCollision(ByVal ownerLayer As CollidableCompositeLayer, ByVal collisionLayer As CollidableCompositeLayer) As Boolean
        Return False
        End Function
    

        Public Overloads Overrides Sub collide(ByVal ownerLayer As CollidableCompositeLayer, ByVal collisionLayer As CollidableCompositeLayer)
        End Sub
    

        Public Overloads Overrides Function isCollisionInterface(ByVal ownerLayer As CollidableCompositeLayer, ByVal collidableInterface_ As CollidableInterfaceCompositeInterface) As Boolean
        Return False
        End Function
    

        Public Overloads Overrides Sub collideInterface(ByVal ownerLayer As CollidableCompositeLayer, ByVal collidableInterface_ As CollidableInterfaceCompositeInterface)
        End Sub
    End Class

End Namespace

