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

    Public Class CombatBaseBehavior
        Public f_damageableBaseBehavior As DamageableBaseBehavior
        Public f_destroyableBaseBehavior As DestroyableBaseBehavior
        Public f_readyForExplosion As Boolean
        Public Shared f_NULL_COMBAT_BEHAVIOR As CombatBaseBehavior

        Shared Sub New()
            CombatBaseBehavior.f_NULL_COMBAT_BEHAVIOR = New CombatBaseBehavior(DamageableBaseBehavior.getInstance(), DestroyableBaseBehavior.getInstance())
        End Sub
    

        Public Sub New(ByVal damageableBaseBehavior_ As DamageableBaseBehavior, ByVal destroyableBaseBehavior_ As DestroyableBaseBehavior)
        Me.f_damageableBaseBehavior = damageableBaseBehavior_
        Me.f_destroyableBaseBehavior = destroyableBaseBehavior_
        End Sub
    

        Public Overridable Overloads Function getDamageableBaseBehavior() As DamageableBaseBehavior
        Return Me.f_damageableBaseBehavior
        End Function
    

        Public Overridable Overloads Function getDestroyableBaseBehavior() As DestroyableBaseBehavior
        Return Me.f_destroyableBaseBehavior
        End Function
    

        Public Overloads Function isReadyForExplosion() As Boolean
        Return Me.f_readyForExplosion
        End Function
    

        Public Overloads Sub setReadyForExplosion(ByVal readyForExplosion As Boolean)
        Me.f_readyForExplosion = readyForExplosion
        End Sub
    End Class

End Namespace

