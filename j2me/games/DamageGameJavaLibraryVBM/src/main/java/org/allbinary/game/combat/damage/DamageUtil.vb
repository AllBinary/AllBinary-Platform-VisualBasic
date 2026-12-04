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

    Public Class DamageUtil
        Public f_logUtil As LogUtil
        Public f_COLLIDE As String
        Public Shared f_instance As DamageUtil

        Shared Sub New()
            DamageUtil.f_instance = New DamageUtil()
        End Sub

        Private Sub jfields_DamageUtil()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_COLLIDE = "collide"
        End Sub
    

        Public Shared Overloads Function getInstance() As DamageUtil
        Return DamageUtil.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_DamageUtil()
        End Sub
    

        Public Overridable Overloads Sub process(ByVal damageableInterface_ As DamageableInterface, ByVal damageableInterface2 As DamageableInterface)
        damageableInterface_.damage(damageableInterface2.getDamage(0), 0)
        End Sub
    

        Public Overridable Overloads Sub debugDamage(ByVal collidableInterfaceCompositeInterface1 As CollidableCompositeLayer, ByVal collidableInterfaceCompositeInterface_ As CollidableCompositeLayer)
        Dim collidableDestroyableDamageableLayer_ As CollidableDestroyableDamageableLayer = CType(collidableInterfaceCompositeInterface_, CollidableDestroyableDamageableLayer)
        Dim damage As Integer = collidableDestroyableDamageableLayer_.getDamage(0)
        If damage > 20000 Then
            Dim stringBuffer As StringMaker = New StringMaker()
            stringBuffer.append("Collision ")
            stringBuffer.append(JR.toString(collidableInterfaceCompositeInterface1))
            stringBuffer.append(" with: ")
            stringBuffer.append(JR.toString(collidableInterfaceCompositeInterface_))
            stringBuffer.append(" damage: ")
            stringBuffer.appendint(damage)
            Me.f_logUtil.putF(JR.toString(stringBuffer), collidableInterfaceCompositeInterface1, Me.f_COLLIDE)
        End If
        End Sub
    End Class

End Namespace

