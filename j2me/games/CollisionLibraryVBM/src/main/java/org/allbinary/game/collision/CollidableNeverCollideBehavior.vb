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

    Public Class CollidableNeverCollideBehavior
        Inherits CollidableBaseBehavior
    

        Public Sub New(ByVal isCollidable As Boolean)
            MyBase.New(isCollidable)
        
        End Sub
    

        Public Overloads Overrides Function isCollision(ByVal ownerLayer As CollidableCompositeLayer, ByVal allbinaryCollidableLayer As CollidableCompositeLayer) As Boolean
        Return False
        End Function
    

        Public Overloads Overrides Sub collide(ByVal ownerLayer As CollidableCompositeLayer, ByVal allbinaryCollidableLayer As CollidableCompositeLayer)
        End Sub
    

        Public Overloads Overrides Sub collideInterface(ByVal ownerLayer As CollidableCompositeLayer, ByVal collidableInterfaceCompositeInterface_ As CollidableInterfaceCompositeInterface)
        End Sub
    

        Public Overloads Overrides Function isCollisionInterface(ByVal ownerLayer As CollidableCompositeLayer, ByVal collidableInterfaceCompositeInterface_ As CollidableInterfaceCompositeInterface) As Boolean
        Return False
        End Function
    End Class

End Namespace

