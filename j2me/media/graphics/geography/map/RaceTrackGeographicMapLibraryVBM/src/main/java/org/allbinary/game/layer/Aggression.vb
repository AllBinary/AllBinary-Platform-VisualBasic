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

    Public Class Aggression
        Public f_ram As Object
        Public f_projectile As Object
        Public f_drops As Object

        Private Sub jfields_Aggression()
            Me.f_ram = SmallIntegerSingletonFactory.getInstance().getAt(0)
            Me.f_projectile = SmallIntegerSingletonFactory.getInstance().getAt(0)
            Me.f_drops = SmallIntegerSingletonFactory.getInstance().getAt(0)
        End Sub
    

        Public Sub New(ByVal ram As Object, ByVal projectile As Object, ByVal drops As Object)
            Me.jfields_Aggression()
        Me.setRam(ram)
        Me.setProjectile(projectile)
        Me.setDrops(drops)
        End Sub
    

        Public Overridable Overloads Function getRam() As Object
        Return Me.f_ram
        End Function
    

        Public Overridable Overloads Sub setRam(ByVal ram As Object)
        Me.f_ram = ram
        End Sub
    

        Public Overridable Overloads Function getProjectile() As Object
        Return Me.f_projectile
        End Function
    

        Public Overridable Overloads Sub setProjectile(ByVal projectile As Object)
        Me.f_projectile = projectile
        End Sub
    

        Public Overridable Overloads Function getDrops() As Object
        Return Me.f_drops
        End Function
    

        Public Overridable Overloads Sub setDrops(ByVal drops As Object)
        Me.f_drops = drops
        End Sub
    End Class

End Namespace

