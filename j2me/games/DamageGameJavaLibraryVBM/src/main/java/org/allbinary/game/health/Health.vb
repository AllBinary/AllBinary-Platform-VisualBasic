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

    Public Class Health
        Implements HealthInterface
        Public f_health As Integer
        Public f_maxHealth As Integer
        Public f_healthListenerInterface As HealthListenerInterface
        Public Shared f_NULL_HEALTH As Health
        Public Const f_NAME As String = "Health Resource"
        Public Const f_HEALTH_LABEL As String = "Health: "
        Public Const f_MAX_HEALTH_LABEL As String = " Max: "

        Shared Sub New()
            Health.f_NULL_HEALTH = New Health(0)
        End Sub

        Private Sub jfields_Health()
            Me.f_healthListenerInterface = NullHealthListener.f_NULL_HEALTH_LISTENER
        End Sub
    

        Public Sub New(ByVal maxHealth As Integer)
            Me.jfields_Health()
        Me.setMaxHealth(maxHealth)
        Me.setHealth(maxHealth)
        End Sub
    

        Public Overridable Overloads Sub heal(ByVal ahealth As Integer)
        Dim newHealth As Integer = Me.getHealth() + ahealth
        If newHealth > Me.getMaxHealth() Then
            Me.setHealth(Me.getMaxHealth())
        Else
            Me.setHealth(newHealth)
        End If
        End Sub
    

        Public Overridable Overloads Sub healMax()
        Me.setHealth(Me.getMaxHealth())
        End Sub
    

        Public Overridable Overloads Function isDamaged() As Boolean
        If Me.getHealth() <> Me.getMaxHealth() Then
            Return True
        Else
            Return False
        End If
        End Function
    

        Public Overridable Overloads Sub damage(ByVal ahealth As Integer)
        If ahealth < 0 Then
            Dim stringBuffer As StringMaker = New StringMaker()
            stringBuffer.append("******* Trying to heal when damaging. Damage: ")
            stringBuffer.appendint(ahealth)
            stringBuffer.append(CommonSeps.getInstance().f_SPACE)
            stringBuffer.append(JR.toString(Me))
            ForcedLogUtil.log(JR.toString(stringBuffer), Me)
            Return
        End If
        Dim health_ As Integer = Me.getHealth() - ahealth
        Me.setHealth(health_)
        End Sub
    

        Public Overridable Overloads Function isAlive() As Boolean
        If Me.getHealth() <= 0 Then
            Return False
        Else
            Return True
        End If
        End Function
    

        Public Overridable Overloads Function getMaxHealth() As Integer
        Return Me.f_maxHealth
        End Function
    

        Public Overridable Overloads Sub setMaxHealth(ByVal maxHealth As Integer)
        Me.f_maxHealth = maxHealth
        End Sub
    

        Public Overridable Overloads Sub setHealth(ByVal health_ As Integer)
        If health_ > Me.getMaxHealth() Then
            Me.f_health = Me.getMaxHealth()
        ElseIf health_ < 0 Then
            Me.f_health = 0
        Else
            Me.f_health = health_
        End If
        If Me.f_healthListenerInterface IsNot Nothing Then
            Me.f_healthListenerInterface.onHealthChange()
        End If
        End Sub
    

        Public Overridable Overloads Function getHealth() As Integer
        Return Me.f_health
        End Function
    

        Public Overridable Overloads Sub addListener(ByVal healthGraphic As HealthListenerInterface)
        Me.f_healthListenerInterface = healthGraphic
        End Sub
    

        Public Overrides Function ToString() As String
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append(Health.f_HEALTH_LABEL)
        stringBuffer.appendint(Me.f_health)
        stringBuffer.append(Health.f_MAX_HEALTH_LABEL)
        stringBuffer.appendint(Me.f_maxHealth)
        Return JR.toString(stringBuffer)
        End Function

        Private Function jimpl_HealthInterface_isAlive_1() As Boolean Implements HealthInterface.isAlive
            Return Me.isAlive()
        End Function

        Private Sub jimpl_HealthInterface_damage_2(ByVal jp0 As Integer) Implements HealthInterface.damage
            Me.damage(jp0)
        End Sub

        Private Sub jimpl_HealthInterface_heal_3(ByVal jp0 As Integer) Implements HealthInterface.heal
            Me.heal(jp0)
        End Sub

        Private Sub jimpl_HealthInterface_healMax_4() Implements HealthInterface.healMax
            Me.healMax()
        End Sub

        Private Function jimpl_HealthInterface_getMaxHealth_5() As Integer Implements HealthInterface.getMaxHealth
            Return Me.getMaxHealth()
        End Function

        Private Sub jimpl_HealthInterface_setMaxHealth_6(ByVal jp0 As Integer) Implements HealthInterface.setMaxHealth
            Me.setMaxHealth(jp0)
        End Sub

        Private Function jimpl_HealthInterface_getHealth_7() As Integer Implements HealthInterface.getHealth
            Return Me.getHealth()
        End Function

        Private Sub jimpl_HealthInterface_addListener_8(ByVal jp0 As HealthListenerInterface) Implements HealthInterface.addListener
            Me.addListener(jp0)
        End Sub
    End Class

End Namespace

