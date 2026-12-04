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

    Public Interface HealthInterface
        Overloads Function isAlive() As Boolean
        Overloads Sub damage(ByVal ahealth As Integer)
        Overloads Sub heal(ByVal ahealth As Integer)
        Overloads Sub healMax()
        Overloads Function getMaxHealth() As Integer
        Overloads Sub setMaxHealth(ByVal maxHealth As Integer)
        Overloads Function getHealth() As Integer
        Overloads Sub addListener(ByVal healthListenerInterface_ As HealthListenerInterface)
    End Interface

End Namespace

