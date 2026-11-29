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

    Public Class GameConfigurationUtil
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_GAUGE_UPDATE As String
        Public f_FROM As String
        Public f_TO As String
        Public f_COMPETITION_VALUE As Integer
        Public Shared f_instance As GameConfigurationUtil

        Shared Sub New()
            GameConfigurationUtil.f_instance = New GameConfigurationUtil()
        End Sub

        Public Sub New()
            Me.jfields_GameConfigurationUtil()
        End Sub

        Private Sub jfields_GameConfigurationUtil()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
            Me.f_GAUGE_UPDATE = "Gauge Update: "
            Me.f_FROM = " from: "
            Me.f_TO = " to: "
            Me.f_COMPETITION_VALUE = 1
        End Sub
    

        Public Shared Overloads Function getInstance() As GameConfigurationUtil
        Return GameConfigurationUtil.f_instance
        End Function
    

        Public Overridable Overloads Sub change(ByVal gameOptionsForm As GameOptionsForm, ByVal gauge As GameConfigurationGauge)
        Me.update(gauge)
        Dim gameConfigurationSingleton As GameConfigurationSingleton = GameConfigurationSingleton.getInstance()
        Dim gameConfiguration As GameConfiguration = gameConfigurationSingleton.getInstanceByName(gauge.getLabel())
        Me.updateChallange(gameOptionsForm, gameConfiguration)
        End Sub
    

        Public Overridable Overloads Sub update(ByVal gauge As GameConfigurationGauge)
        Dim gameConfigurationSingleton As GameConfigurationSingleton = GameConfigurationSingleton.getInstance()
        Dim gameConfiguration As GameConfiguration = gameConfigurationSingleton.getInstanceByName(gauge.getLabel())
        Dim smallIntegerSingletonFactory As SmallIntegerSingletonFactory = SmallIntegerSingletonFactory.getInstance()
        Dim value As Object = smallIntegerSingletonFactory.getAt(gauge.getValue() + gameConfiguration.getMinValue().intValue())
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append(Me.f_GAUGE_UPDATE)
        stringBuffer.append(gameConfiguration.getName())
        stringBuffer.append(Me.f_FROM)
        stringBuffer.appendint(gameConfiguration.getValue().intValue())
        stringBuffer.append(Me.f_TO)
        stringBuffer.appendint(JR.intValue(value))
        Me.f_logUtil.putF(JR.toString(stringBuffer), Me, Me.f_commonStrings.f_UPDATE)
        gameConfiguration.setValue(value)
        End Sub
    

        Public Overridable Overloads Sub setDefault(ByVal gauge As GameConfigurationGauge)
        Dim gameConfigurationSingleton As GameConfigurationSingleton = GameConfigurationSingleton.getInstance()
        Dim gameConfiguration As GameConfiguration = gameConfigurationSingleton.getInstanceByName(gauge.getLabel())
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append("Gauge Default: ")
        stringBuffer.append(gameConfiguration.getName())
        stringBuffer.append(Me.f_TO)
        stringBuffer.appendint(gameConfiguration.getDefaultValue().intValue())
        Me.f_logUtil.putF(JR.toString(stringBuffer), Me, "setDefault")
        gauge.setValue(gameConfiguration.getDefaultValue().intValue() - gameConfiguration.getMinValue().intValue())
        gameConfiguration.setValue(gameConfiguration.getDefaultValue())
        End Sub
    

        Public Overridable Overloads Sub updateChallange(ByVal gameOptionsForm As GameOptionsForm, ByVal gameConfiguration As GameConfiguration)
        Dim gameConfigurationSingleton As GameConfigurationSingleton = GameConfigurationSingleton.getInstance()
        Dim gameConfigurationCentral As GameConfigurationCentral = GameConfigurationCentral.getInstance()
        If JR.same(gameConfiguration, gameConfigurationCentral.f_CHALLENGE_LEVEL) Then
            Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, "updateChallange")
            gameConfigurationCentral.f_COLLIDE_DAMAGE.setValue(gameConfiguration.getValue())
            gameConfigurationCentral.f_ATTACK_CHALLENGE_LEVEL.setValue(gameConfiguration.getValue())
            gameConfigurationCentral.f_DURABILITY_CHALLENGE_LEVEL.setValue(gameConfiguration.getValue())
            gameConfigurationCentral.f_SPEED_CHALLENGE_LEVEL.setValue(gameConfiguration.getValue())
            Dim size As Integer = gameOptionsForm.size()
            If True Then
            Dim index As Integer = 0
            Do While index < size
                Dim item As LcduiItem = gameOptionsForm.[get](index)
                If TypeOf item Is GameConfigurationGauge Then
                    Dim gauge As GameConfigurationGauge = CType(item, GameConfigurationGauge)
                    Dim name As String = item.getLabel()
                    Dim nextGameConfiguration As GameConfiguration = gameConfigurationSingleton.getInstanceByName(name)
                    If JR.same(nextGameConfiguration, gameConfigurationCentral.f_COLLIDE_DAMAGE) Then
                        gauge.setValue(gameConfigurationCentral.f_COLLIDE_DAMAGE.getValue().intValue() - gameConfiguration.getMinValue().intValue())
                    ElseIf JR.same(nextGameConfiguration, gameConfigurationCentral.f_DURABILITY_CHALLENGE_LEVEL) Then
                        gauge.setValue(gameConfigurationCentral.f_DURABILITY_CHALLENGE_LEVEL.getValue().intValue() - gameConfiguration.getMinValue().intValue())
                    ElseIf JR.same(nextGameConfiguration, gameConfigurationCentral.f_ATTACK_CHALLENGE_LEVEL) Then
                        gauge.setValue(gameConfigurationCentral.f_ATTACK_CHALLENGE_LEVEL.getValue().intValue() - gameConfiguration.getMinValue().intValue())
                    ElseIf JR.same(nextGameConfiguration, gameConfigurationCentral.f_SPEED_CHALLENGE_LEVEL) Then
                        gauge.setValue(gameConfigurationCentral.f_SPEED_CHALLENGE_LEVEL.getValue().intValue() - gameConfiguration.getMinValue().intValue())
                    End If
                End If
            jcontinue1:
                index += 1
            Loop
            End If
            jbreak1:
        End If
        End Sub
    

        Public Overridable Overloads Sub updateCompetitionValue()
        Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, "updateCompetitionValue")
        Dim gameConfigurationCentral As GameConfigurationCentral = GameConfigurationCentral.getInstance()
        Me.f_COMPETITION_VALUE = ((gameConfigurationCentral.f_COLLIDE_DAMAGE.getValue().intValue() + gameConfigurationCentral.f_ATTACK_CHALLENGE_LEVEL.getValue().intValue()) + gameConfigurationCentral.f_DURABILITY_CHALLENGE_LEVEL.getValue().intValue()) + gameConfigurationCentral.f_SPEED_CHALLENGE_LEVEL.getValue().intValue()
        Me.f_COMPETITION_VALUE = (Me.f_COMPETITION_VALUE >> 2)
        End Sub
    

        Public Overridable Overloads Function getCompetitionValue() As Integer
        Return Me.f_COMPETITION_VALUE
        End Function
    End Class

End Namespace

