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

    Public Class SimpleWeaponProperties
        Public f_damage As Integer
        Public f_dissipation As Short
        Public f_range As Integer

        Public Sub New()
        End Sub
    

        Public Overridable Overloads Sub [set](ByVal simpleWeaponProperties_ As SimpleWeaponProperties)
        Me.setDamage(simpleWeaponProperties_.getDamage())
        Me.setDissipation(simpleWeaponProperties_.getDissipation())
        Me.setRange(simpleWeaponProperties_.getRange())
        End Sub
    

        Public Overridable Overloads Sub setDamage(ByVal damage As Integer)
        Me.f_damage = damage
        End Sub
    

        Public Overridable Overloads Function getDamage() As Integer
        Return Me.f_damage
        End Function
    

        Public Overridable Overloads Sub setDissipation(ByVal dissipation As Short)
        Me.f_dissipation = dissipation
        End Sub
    

        Public Overridable Overloads Function getDissipation() As Short
        Return Me.f_dissipation
        End Function
    

        Public Overridable Overloads Function getRange() As Integer
        Return Me.f_range
        End Function
    

        Public Overridable Overloads Sub setRange(ByVal range As Integer)
        Me.f_range = range
        End Sub
    End Class

End Namespace

