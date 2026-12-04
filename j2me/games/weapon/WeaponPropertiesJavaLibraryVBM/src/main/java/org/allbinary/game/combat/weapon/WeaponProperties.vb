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

    Public Class WeaponProperties
        Inherits SimpleWeaponProperties
        Public f_reloadTime As Long
        Public f_targetingTime As Long
        Public f_speed As BasicDecimal
        Public f_MAX As Long
        Public f_ZERO As Short
        Public Shared f_NULL_WEAPON_PROPERTIES As WeaponProperties
        Public Shared f_messageSent As Boolean
        Public Const f_DAMAGE As String = "Damage: "
        Public Const f_RANGE As String = "Range: "
        Public Const f_RELOAD As String = "Reload: "

        Shared Sub New()
            WeaponProperties.f_NULL_WEAPON_PROPERTIES = New WeaponProperties(0L, 0L, 0L, 0, CShort(0))
            WeaponProperties.f_messageSent = False
        End Sub

        Private Sub jfields_WeaponProperties()
            Me.f_speed = BasicDecimal.f_ZERO_BIGDECIMAL
            Me.f_MAX = 10240L
            Me.f_ZERO = 0
        End Sub
    

        Public Sub New(ByVal reloadTime As Long, ByVal targetingTime As Long, ByVal speed As Long, ByVal damage As Integer, ByVal dissipation As Short)
            Me.jfields_WeaponProperties()
        If ((speed < Me.f_MAX) AndAlso (speed <> 0L)) AndAlso (Not (WeaponProperties.f_messageSent)) Then
            Dim MESSAGE As String = "Danger Danger Danger: Speed probably to slow if using 1 degree calculations as velocity for a single axis could be below 1024: "
            Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
            PreLogUtil.put(JR.toString(New StringMaker().append(MESSAGE).appendlong(speed)), Me, commonStrings_.f_CONSTRUCTOR)
            WeaponProperties.f_messageSent = True
        End If
        Me.setReloadTime(reloadTime)
        Me.setTargetingTime(targetingTime)
        Me.setDamage(damage)
        Me.setDissipation(dissipation)
        Me.setSpeed(New BasicDecimal(speed))
        If dissipation <> Me.f_ZERO Then
            Dim unscaledDamage As Long = Me.f_speed.getUnscaled() * damage
            Dim scaledDissipation As Integer = CInt(dissipation) * Me.f_speed.getScaledFactorValue()
            Dim value As Long = (unscaledDamage \ scaledDissipation)
            Me.setRange((CInt((value * 9))) \ 10)
        End If
        End Sub
    

        Public Overloads Sub setReloadTime(ByVal reloadTime As Long)
        Me.f_reloadTime = reloadTime
        End Sub
    

        Public Overridable Overloads Function getReloadTime() As Long
        Return Me.f_reloadTime
        End Function
    

        Public Overloads Sub setTargetingTime(ByVal targetingTime As Long)
        Me.f_targetingTime = targetingTime
        End Sub
    

        Public Overridable Overloads Function getTargetingTime() As Long
        Return Me.f_targetingTime
        End Function
    

        Public Overridable Overloads Function getSpeed() As BasicDecimal
        Return Me.f_speed
        End Function
    

        Public Overridable Overloads Sub setSpeed(ByVal speed As BasicDecimal)
        Me.f_speed = speed
        End Sub
    

        Public Overridable Overloads Function getDamageI(ByVal range As Integer) As Integer
        Return Me.getDamage() - ((CInt(Me.getDissipation()) * range) \ Me.f_speed.getScaled())
        End Function
    

        Public Overridable Overloads Function toStringArray() As String()
        Dim index As Integer = 0
        Dim stringArray As String() = New String((3) - 1) {}
        Dim stringBuffer As StringMaker = New StringMaker()
        stringArray(JR.postInc(index)) = JR.toString(stringBuffer.append(WeaponProperties.f_DAMAGE).appendint(Me.getDamage()))
        stringBuffer.delete(0, stringBuffer.length())
        stringArray(JR.postInc(index)) = JR.toString(stringBuffer.append(WeaponProperties.f_RANGE).appendint(Me.getRange()))
        stringBuffer.delete(0, stringBuffer.length())
        stringArray(JR.postInc(index)) = JR.toString(stringBuffer.append(WeaponProperties.f_RELOAD).appendlong(Me.getReloadTime()))
        Return stringArray
        End Function
    

        Public Overrides Function ToString() As String
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append(WeaponProperties.f_DAMAGE).appendint(Me.getDamage())
        stringBuffer.append(CommonSeps.getInstance().f_SPACE)
        stringBuffer.append(WeaponProperties.f_RANGE).appendint(Me.getRange())
        stringBuffer.append(CommonSeps.getInstance().f_SPACE)
        stringBuffer.append(WeaponProperties.f_RELOAD).appendlong(Me.getReloadTime())
        Return JR.toString(stringBuffer)
        End Function
    End Class

End Namespace

