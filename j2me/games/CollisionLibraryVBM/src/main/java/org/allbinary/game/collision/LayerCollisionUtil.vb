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

    Public Class LayerCollisionUtil
        Public f_collisionProcessor As CollisionProcessor
        Public Shared f_instance As LayerCollisionUtil

        Shared Sub New()
            LayerCollisionUtil.f_instance = New LayerCollisionUtil()
        End Sub
    

        Public Shared Overloads Function getInstance() As LayerCollisionUtil
        Return LayerCollisionUtil.f_instance
        End Function
    

        Public Sub New()
        Dim features_ As Features = Features.getInstance()
        Dim gameFeatureFactory_ As GameFeatureFactory = GameFeatureFactory.getInstance()
        If OpenGLFeatureUtil.getInstance().isAnyThreed() AndAlso (Not (features_.isFeature(gameFeatureFactory_.f_COLLISIONS_FORCED_TWO_DIMENSIONAL))) Then
            Me.f_collisionProcessor = New CollisionThreedProcessor()
        Else
            Me.f_collisionProcessor = New Collision2DProcessor()
        End If
        End Sub
    

        Public Overridable Overloads Function isCollision(ByVal myLayer As AllBinaryLayer, ByVal myLayer2 As AllBinaryLayer) As Boolean
        Return Me.f_collisionProcessor.isCollision(myLayer, myLayer2)
        End Function
    End Class

End Namespace

