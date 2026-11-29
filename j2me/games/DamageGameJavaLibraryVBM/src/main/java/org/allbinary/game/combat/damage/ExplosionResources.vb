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

    Public Class ExplosionResources
        Public f_EXPLOSION_90_RESOURCE As String
        Public f_EXPLOSION_60_RESOURCE As String
        Public f_HALF_EXPLOSION_RESOURCE As String
        Public f_THIRD_EXPLOSION_RESOURCE As String
        Public Shared f_instance As ExplosionResources

        Shared Sub New()
            ExplosionResources.f_instance = New ExplosionResources()
        End Sub

        Private Sub jfields_ExplosionResources()
            Me.f_EXPLOSION_90_RESOURCE = "/explosion_sprite_90_by_90.png"
            Me.f_EXPLOSION_60_RESOURCE = "/explosion_sprite_60_by_60.png"
            Me.f_HALF_EXPLOSION_RESOURCE = "/explosion_sprite_30_by_30.png"
            Me.f_THIRD_EXPLOSION_RESOURCE = "/explosion_sprite_15_by_15.png"
        End Sub
    

        Public Shared Overloads Function getInstance() As ExplosionResources
        Return ExplosionResources.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_ExplosionResources()
        End Sub
    End Class

End Namespace

