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

    Public Class DestroyableSimpleBehavior
        Inherits DestroyableBaseBehavior
        Public f_ownerLayer As CollidableCompositeLayer
        Public f_destroyed As Boolean

        Private Sub jfields_DestroyableSimpleBehavior()
            Me.f_destroyed = False
        End Sub
    

        Public Sub New(ByVal ownerLayer As CollidableCompositeLayer)
            Me.jfields_DestroyableSimpleBehavior()
        Me.f_ownerLayer = ownerLayer
        End Sub
    

        Public Overloads Overrides Function isDestroyed() As Boolean
        Return Me.f_destroyed
        End Function
    

        Public Overloads Overrides Sub setDestroyed(ByVal destroyed As Boolean)
        Me.f_destroyed = destroyed
        If Me.isDestroyed() Then
            DestroyedLayerProcessor.getInstance().add(Me.f_ownerLayer)
        End If
        End Sub
    End Class

End Namespace

