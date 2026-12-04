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

    Public Class CollidableBaseBehavior
        Implements CollidableInterface
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_layerCollisionUtil As LayerCollisionUtil
        Public f_collidable As Boolean

        Private Sub jfields_CollidableBaseBehavior()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
            Me.f_layerCollisionUtil = LayerCollisionUtil.getInstance()
            Me.f_collidable = True
        End Sub
    

        Public Sub New(ByVal collidable As Boolean)
            Me.jfields_CollidableBaseBehavior()
        Me.f_collidable = collidable
        End Sub
    

        Public Overridable Overloads Sub update()
        End Sub
    

        Public Overridable Overloads Function getName() As String
        Return JR.getClass(Me)
        End Function
    

        Public Overridable Overloads Sub setCollidable(ByVal collidable As Boolean)
        Me.f_collidable = collidable
        End Sub
    

        Public Overridable Overloads Function isCollidable(ByVal ownerLayer As CollidableCompositeLayer) As Boolean
        Return Me.f_collidable
        End Function
    

        Public Overridable Overloads Sub collide(ByVal ownerLayer As CollidableCompositeLayer, ByVal allbinaryCollidableLayer As CollidableCompositeLayer)
        Throw JR.toThrow(New JException(JR.toString(New StringMaker().append(Me.f_commonStrings.f_NOT_IMPLEMENTED).append(CommonLabels.getInstance().f_COLON_SEP).append(JR.getClass(Me)))))
        End Sub
    

        Public Overridable Overloads Function isCollision(ByVal ownerLayer As CollidableCompositeLayer, ByVal collisionLayer As CollidableCompositeLayer) As Boolean
        Return Me.f_layerCollisionUtil.isCollision(ownerLayer, collisionLayer)
        End Function
    

        Public Overridable Overloads Function isCollisionInterface(ByVal ownerLayer As CollidableCompositeLayer, ByVal collidableInterfaceCompositeInterface_ As CollidableInterfaceCompositeInterface) As Boolean
        Return Me.f_layerCollisionUtil.isCollision(ownerLayer, CType(collidableInterfaceCompositeInterface_, AllBinaryLayer))
        End Function
    

        Public Overridable Overloads Sub collideInterface(ByVal ownerLayer As CollidableCompositeLayer, ByVal collidableInterfaceCompositeInterface_ As CollidableInterfaceCompositeInterface)
        Throw JR.toThrow(New JException(Me.f_commonStrings.f_NOT_IMPLEMENTED))
        End Sub
    

        Public Overridable Overloads Sub paint(ByVal ownerLayer As CollidableCompositeLayer, ByVal graphics_ As Graphics)
        End Sub
    

        Public Overridable Overloads Function getCollisionTypeWith(ByVal layerInterface_ As AllBinaryLayer) As CollisionType
        Return CollisionTypeFactory.getInstance().f_NONE
        End Function

        Private Function jimpl_CollidableInterface_isCollidable_1(ByVal jp0 As CollidableCompositeLayer) As Boolean Implements CollidableInterface.isCollidable
            Return Me.isCollidable(jp0)
        End Function

        Private Function jimpl_CollidableInterface_isCollision_2(ByVal jp0 As CollidableCompositeLayer, ByVal jp1 As CollidableCompositeLayer) As Boolean Implements CollidableInterface.isCollision
            Return Me.isCollision(jp0, jp1)
        End Function

        Private Sub jimpl_CollidableInterface_collide_3(ByVal jp0 As CollidableCompositeLayer, ByVal jp1 As CollidableCompositeLayer) Implements CollidableInterface.collide
            Me.collide(jp0, jp1)
        End Sub

        Private Function jimpl_CollidableInterface_getCollisionTypeWith_4(ByVal jp0 As AllBinaryLayer) As CollisionType Implements CollidableInterface.getCollisionTypeWith
            Return Me.getCollisionTypeWith(jp0)
        End Function

        Private Function jimpl_NamedInterface_getName_1() As String Implements NamedInterface.getName
            Return Me.getName()
        End Function
    End Class

End Namespace

