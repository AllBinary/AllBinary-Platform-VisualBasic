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

    Public Class CollisionTypeFactory
        Public f_NONE As CollisionType
        Public f_DAMAGE As CollisionType
        Public f_PICKUP As CollisionType
        Public f_COLLISION As CollisionType
        Public Shared f_SINGLETON As CollisionTypeFactory

        Shared Sub New()
            CollisionTypeFactory.f_SINGLETON = New CollisionTypeFactory()
        End Sub

        Public Sub New()
            Me.jfields_CollisionTypeFactory()
        End Sub

        Private Sub jfields_CollisionTypeFactory()
            Me.f_NONE = New CollisionType("None")
            Me.f_DAMAGE = New CollisionType("Damage")
            Me.f_PICKUP = New CollisionType("Pickup")
            Me.f_COLLISION = New CollisionType("Collision")
        End Sub
    

        Public Shared Overloads Function getInstance() As CollisionTypeFactory
        Return CollisionTypeFactory.f_SINGLETON
        End Function
    End Class

End Namespace

