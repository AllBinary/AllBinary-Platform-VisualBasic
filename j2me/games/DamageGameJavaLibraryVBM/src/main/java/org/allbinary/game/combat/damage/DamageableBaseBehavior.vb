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

    Public Class DamageableBaseBehavior
        Implements DamageableInterface
        Public Shared f_instance As DamageableBaseBehavior

        Shared Sub New()
            DamageableBaseBehavior.f_instance = New DamageableBaseBehavior()
        End Sub

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance() As DamageableBaseBehavior
        Return DamageableBaseBehavior.f_instance
        End Function
    

        Public Overridable Overloads Function getName() As String
        Return JR.getClass(Me)
        End Function
    

        Public Overridable Overloads Sub damage(ByVal damage_ As Integer, ByVal damageType As Integer)
        End Sub
    

        Public Overridable Overloads Function getDamage(ByVal damageType As Integer) As Integer
        Return 6000
        End Function

        Private Sub jimpl_DamageableInterface_damage_1(ByVal jp0 As Integer, ByVal jp1 As Integer) Implements DamageableInterface.damage
            Me.damage(jp0, jp1)
        End Sub

        Private Function jimpl_DamageableInterface_getDamage_2(ByVal jp0 As Integer) As Integer Implements DamageableInterface.getDamage
            Return Me.getDamage(jp0)
        End Function

        Private Function jimpl_NamedInterface_getName_1() As String Implements NamedInterface.getName
            Return Me.getName()
        End Function
    End Class

End Namespace

