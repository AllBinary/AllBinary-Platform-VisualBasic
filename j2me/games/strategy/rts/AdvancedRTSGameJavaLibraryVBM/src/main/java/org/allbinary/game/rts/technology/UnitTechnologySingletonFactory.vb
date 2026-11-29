' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2006 AllBinary 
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

    Public Class UnitTechnologySingletonFactory
        Public f_damage As Integer
        Public f_health As Integer
        Public f_reload As Integer
        Public f_repair As Integer
        Public f_speed As Integer
        Public Shared f_instance As UnitTechnologySingletonFactory

        Shared Sub New()
            UnitTechnologySingletonFactory.f_instance = New UnitTechnologySingletonFactory()
        End Sub
    

        Public Shared Overloads Function getInstance() As UnitTechnologySingletonFactory
        Return UnitTechnologySingletonFactory.f_instance
        End Function
    

        Public Sub New()
        End Sub
    

        Public Overridable Overloads Sub init()
        Me.setDamage(0)
        Me.setHealth(0)
        Me.setReload(0)
        Me.setRepair(0)
        Me.setSpeed(0)
        End Sub
    

        Public Overridable Overloads Function getDamage() As Integer
        Return Me.f_damage
        End Function
    

        Public Overridable Overloads Sub setDamage(ByVal damage As Integer)
        Me.f_damage = damage
        End Sub
    

        Public Overridable Overloads Function getHealth() As Integer
        Return Me.f_health
        End Function
    

        Public Overridable Overloads Sub setHealth(ByVal health As Integer)
        Me.f_health = health
        End Sub
    

        Public Overridable Overloads Function getReload() As Integer
        Return Me.f_reload
        End Function
    

        Public Overridable Overloads Sub setReload(ByVal reload As Integer)
        Me.f_reload = reload
        End Sub
    

        Public Overridable Overloads Function getRepair() As Integer
        Return Me.f_repair
        End Function
    

        Public Overridable Overloads Sub setRepair(ByVal repair As Integer)
        Me.f_repair = repair
        End Sub
    

        Public Overridable Overloads Function getSpeed() As Integer
        Return Me.f_speed
        End Function
    

        Public Overridable Overloads Sub setSpeed(ByVal speed As Integer)
        Me.f_speed = speed
        End Sub
    End Class

End Namespace

