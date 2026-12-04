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
    

        Public Overridable Overloads Sub change(ByVal gameOptionsForm_ As GameOptionsForm, ByVal gauge_ As GameConfigurationGauge)
        Me.update(gauge_)
        Dim gameConfigurationSingleton_ As GameConfigurationSingleton = GameConfigurationSingleton.getInstance()
        Dim gameConfiguration_ As GameConfiguration = gameConfigurationSingleton_.getInstanceByName(gauge_.getLabel())
        Me.updateChallange(gameOptionsForm_, gameConfiguration_)
        End Sub
    

        Public Overridable Overloads Sub update(ByVal gauge_ As GameConfigurationGauge)
        Dim gameConfigurationSingleton_ As GameConfigurationSingleton = GameConfigurationSingleton.getInstance()
        Dim gameConfiguration_ As GameConfiguration = gameConfigurationSingleton_.getInstanceByName(gauge_.getLabel())
        Dim smallIntegerSingletonFactory_ As SmallIntegerSingletonFactory = SmallIntegerSingletonFactory.getInstance()
        Dim value As Object = smallIntegerSingletonFactory_.getAt(gauge_.getValue() + gameConfiguration_.getMinValue().intValue())
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append(Me.f_GAUGE_UPDATE)
        stringBuffer.append(gameConfiguration_.getName())
        stringBuffer.append(Me.f_FROM)
        stringBuffer.appendint(gameConfiguration_.getValue().intValue())
        stringBuffer.append(Me.f_TO)
        stringBuffer.appendint(JR.intValue(value))
        Me.f_logUtil.putF(JR.toString(stringBuffer), Me, Me.f_commonStrings.f_UPDATE)
        gameConfiguration_.setValue(value)
        End Sub
    

        Public Overridable Overloads Sub setDefault(ByVal gauge_ As GameConfigurationGauge)
        Dim gameConfigurationSingleton_ As GameConfigurationSingleton = GameConfigurationSingleton.getInstance()
        Dim gameConfiguration_ As GameConfiguration = gameConfigurationSingleton_.getInstanceByName(gauge_.getLabel())
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append("Gauge Default: ")
        stringBuffer.append(gameConfiguration_.getName())
        stringBuffer.append(Me.f_TO)
        stringBuffer.appendint(gameConfiguration_.getDefaultValue().intValue())
        Me.f_logUtil.putF(JR.toString(stringBuffer), Me, "setDefault")
        gauge_.setValue(gameConfiguration_.getDefaultValue().intValue() - gameConfiguration_.getMinValue().intValue())
        gameConfiguration_.setValue(gameConfiguration_.getDefaultValue())
        End Sub
    

        Public Overridable Overloads Sub updateChallange(ByVal gameOptionsForm_ As GameOptionsForm, ByVal gameConfiguration_ As GameConfiguration)
        Dim gameConfigurationSingleton_ As GameConfigurationSingleton = GameConfigurationSingleton.getInstance()
        Dim gameConfigurationCentral_ As GameConfigurationCentral = GameConfigurationCentral.getInstance()
        If JR.same(gameConfiguration_, gameConfigurationCentral_.f_CHALLENGE_LEVEL) Then
            Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, "updateChallange")
            gameConfigurationCentral_.f_COLLIDE_DAMAGE.setValue(gameConfiguration_.getValue())
            gameConfigurationCentral_.f_ATTACK_CHALLENGE_LEVEL.setValue(gameConfiguration_.getValue())
            gameConfigurationCentral_.f_DURABILITY_CHALLENGE_LEVEL.setValue(gameConfiguration_.getValue())
            gameConfigurationCentral_.f_SPEED_CHALLENGE_LEVEL.setValue(gameConfiguration_.getValue())
            Dim size As Integer = gameOptionsForm_.size()
            If True Then
            Dim index As Integer = 0
            Do While index < size
                Dim item As LcduiItem = gameOptionsForm_.[get](index)
                If TypeOf item Is GameConfigurationGauge Then
                    Dim gauge_ As GameConfigurationGauge = CType(item, GameConfigurationGauge)
                    Dim name As String = item.getLabel()
                    Dim nextGameConfiguration As GameConfiguration = gameConfigurationSingleton_.getInstanceByName(name)
                    If JR.same(nextGameConfiguration, gameConfigurationCentral_.f_COLLIDE_DAMAGE) Then
                        gauge_.setValue(gameConfigurationCentral_.f_COLLIDE_DAMAGE.getValue().intValue() - gameConfiguration_.getMinValue().intValue())
                    ElseIf JR.same(nextGameConfiguration, gameConfigurationCentral_.f_DURABILITY_CHALLENGE_LEVEL) Then
                        gauge_.setValue(gameConfigurationCentral_.f_DURABILITY_CHALLENGE_LEVEL.getValue().intValue() - gameConfiguration_.getMinValue().intValue())
                    ElseIf JR.same(nextGameConfiguration, gameConfigurationCentral_.f_ATTACK_CHALLENGE_LEVEL) Then
                        gauge_.setValue(gameConfigurationCentral_.f_ATTACK_CHALLENGE_LEVEL.getValue().intValue() - gameConfiguration_.getMinValue().intValue())
                    ElseIf JR.same(nextGameConfiguration, gameConfigurationCentral_.f_SPEED_CHALLENGE_LEVEL) Then
                        gauge_.setValue(gameConfigurationCentral_.f_SPEED_CHALLENGE_LEVEL.getValue().intValue() - gameConfiguration_.getMinValue().intValue())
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
        Dim gameConfigurationCentral_ As GameConfigurationCentral = GameConfigurationCentral.getInstance()
        Me.f_COMPETITION_VALUE = ((gameConfigurationCentral_.f_COLLIDE_DAMAGE.getValue().intValue() + gameConfigurationCentral_.f_ATTACK_CHALLENGE_LEVEL.getValue().intValue()) + gameConfigurationCentral_.f_DURABILITY_CHALLENGE_LEVEL.getValue().intValue()) + gameConfigurationCentral_.f_SPEED_CHALLENGE_LEVEL.getValue().intValue()
        Me.f_COMPETITION_VALUE = (Me.f_COMPETITION_VALUE >> 2)
        End Sub
    

        Public Overridable Overloads Function getCompetitionValue() As Integer
        Return Me.f_COMPETITION_VALUE
        End Function
    End Class

End Namespace

