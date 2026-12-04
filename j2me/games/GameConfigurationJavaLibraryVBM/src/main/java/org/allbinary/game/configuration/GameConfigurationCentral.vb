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

    Public Class GameConfigurationCentral
        Public f_logUtil As LogUtil
        Public f_SCALE As GameConfiguration
        Public f_ORIENTATION As GameConfiguration
        Public f_SENSOR_UPDATE_RATE As GameConfiguration
        Public f_VIBRATION As GameConfiguration
        Public f_CHALLENGE_LEVEL As GameConfiguration
        Public f_COLLIDE_DAMAGE As GameConfiguration
        Public f_DURABILITY_CHALLENGE_LEVEL As GameConfiguration
        Public f_SPEED_CHALLENGE_LEVEL As GameConfiguration
        Public f_ATTACK_CHALLENGE_LEVEL As GameConfiguration
        Public f_CONTROL_LEVEL As GameConfiguration
        Public f_PLAYER_INPUT_WAIT As GameConfiguration
        Public f_SPEED As GameConfiguration
        Public f_SOUND_VOLUME As GameConfiguration
        Public f_MAX_GAME_OBJECTS As GameConfiguration
        Public f_MAX_LAYERS As GameConfiguration
        Public f_gameControlFidelity As Integer
        Public Shared f_SINGLETON As Object

        Shared Sub New()
            GameConfigurationCentral.f_SINGLETON = NullUtil.getInstance().f_NULL_OBJECT
        End Sub

        Private Sub jfields_GameConfigurationCentral()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_gameControlFidelity = 36
        End Sub
    

        Public Shared Overloads Function getInstance() As GameConfigurationCentral
        If JR.same(GameConfigurationCentral.f_SINGLETON, NullUtil.getInstance().f_NULL_OBJECT) Then
            GameConfigurationCentral.f_SINGLETON = New GameConfigurationCentral()
        End If
        Return CType(GameConfigurationCentral.f_SINGLETON, GameConfigurationCentral)
        End Function
    

        Public Sub New()
            Me.jfields_GameConfigurationCentral()
        Dim smallIntegerSingletonFactory_ As SmallIntegerSingletonFactory = SmallIntegerSingletonFactory.getInstance()
        Me.f_SCALE = New GameConfiguration("Scale", smallIntegerSingletonFactory_.getAt(2), smallIntegerSingletonFactory_.getAt(2), smallIntegerSingletonFactory_.getAt(3))
        Me.f_ORIENTATION = New GameConfiguration("Orientation", smallIntegerSingletonFactory_.getAt(0), smallIntegerSingletonFactory_.getAt(0), smallIntegerSingletonFactory_.getAt(8))
        Me.f_SENSOR_UPDATE_RATE = New GameConfiguration("Sensor Update Rate", smallIntegerSingletonFactory_.getAt(0), smallIntegerSingletonFactory_.getAt(0), smallIntegerSingletonFactory_.getAt(3))
        Me.f_VIBRATION = New GameConfiguration("Vibration", smallIntegerSingletonFactory_.getAt(0), smallIntegerSingletonFactory_.getAt(0), smallIntegerSingletonFactory_.getAt(3))
        Me.f_CHALLENGE_LEVEL = New GameConfiguration("Global Challenge Level", smallIntegerSingletonFactory_.getAt(3), smallIntegerSingletonFactory_.getAt(1), smallIntegerSingletonFactory_.getAt(10))
        Me.f_COLLIDE_DAMAGE = New GameConfiguration("Collide Damage Challenge Level", smallIntegerSingletonFactory_.getAt(3), smallIntegerSingletonFactory_.getAt(1), smallIntegerSingletonFactory_.getAt(10))
        Me.f_DURABILITY_CHALLENGE_LEVEL = New GameConfiguration("Enemy Durability Challenge Level", smallIntegerSingletonFactory_.getAt(3), smallIntegerSingletonFactory_.getAt(1), smallIntegerSingletonFactory_.getAt(10))
        Me.f_SPEED_CHALLENGE_LEVEL = New GameConfiguration("Enemy Speed Challenge Level", smallIntegerSingletonFactory_.getAt(3), smallIntegerSingletonFactory_.getAt(1), smallIntegerSingletonFactory_.getAt(10))
        Me.f_ATTACK_CHALLENGE_LEVEL = New GameConfiguration("Enemy Attack Challenge Level", smallIntegerSingletonFactory_.getAt(3), smallIntegerSingletonFactory_.getAt(1), smallIntegerSingletonFactory_.getAt(10))
        Me.f_CONTROL_LEVEL = New GameConfiguration("Control Fidelity", smallIntegerSingletonFactory_.getAt(5), smallIntegerSingletonFactory_.getAt(1), smallIntegerSingletonFactory_.getAt(10))
        Me.f_PLAYER_INPUT_WAIT = New GameConfiguration("Input Wait", smallIntegerSingletonFactory_.getAt(5), smallIntegerSingletonFactory_.getAt(1), smallIntegerSingletonFactory_.getAt(10))
        Me.f_SPEED = New GameConfiguration("Game Speed (Device Specific)", smallIntegerSingletonFactory_.getAt(5), smallIntegerSingletonFactory_.getAt(1), smallIntegerSingletonFactory_.getAt(10))
        Me.f_SOUND_VOLUME = New GameConfiguration("Sound Volume", smallIntegerSingletonFactory_.getAt(6), smallIntegerSingletonFactory_.getAt(0), smallIntegerSingletonFactory_.getAt(10))
        Me.f_MAX_GAME_OBJECTS = New GameConfiguration("Max Game Objects", smallIntegerSingletonFactory_.getAt(20), smallIntegerSingletonFactory_.getAt(1), smallIntegerSingletonFactory_.getAt(50))
        Me.f_MAX_LAYERS = New GameConfiguration("Max Layers", smallIntegerSingletonFactory_.getAt(20), smallIntegerSingletonFactory_.getAt(1), smallIntegerSingletonFactory_.getAt(50))
        End Sub
    

        Public Overridable Overloads Sub load(ByVal abeClientInformation As AbeClientInformationInterface)
        Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
        Try
            Dim smallIntegerSingletonFactory_ As SmallIntegerSingletonFactory = SmallIntegerSingletonFactory.getInstance()
            Dim keyValuePersistance_ As KeyValuePersistance = GameConfigurationPersistanceSingleton.getInstance()
            keyValuePersistance_.clear()
            keyValuePersistance_.loadAll(abeClientInformation)
            Dim list As BasicArrayList = keyValuePersistance_.getIds()
            If list.size() > 0 Then
                Dim hashtable_ As ABHashtable = keyValuePersistance_.[get](0)
                Dim anyType As Object = CObj(Me.f_SCALE.getName())
                Dim value As String = CType(hashtable_.[get](anyType), String)
                Me.f_SCALE.setValue(smallIntegerSingletonFactory_.getAt(JInteger.valueOf(value).intValue()))
            Else
                Me.f_logUtil.putF("No Game Configuration To Load", Me, commonStrings_.f_LOAD)
            End If
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Me.f_logUtil.put(commonStrings_.f_EXCEPTION, Me, commonStrings_.f_LOAD, e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Sub setGameControlFidelity(ByVal gameControlFidelity As Integer)
        Me.f_gameControlFidelity = gameControlFidelity
        End Sub
    

        Public Overridable Overloads Function getGameControlFidelity() As Integer
        Return Me.f_gameControlFidelity
        End Function
    

        Public Overrides Function ToString() As String
        Dim stringBuffer As StringMaker = New StringMaker()
        Dim commonStrings_ As CommonSeps = CommonSeps.getInstance()
        stringBuffer.append(commonStrings_.f_COMMA_SEP)
        stringBuffer.append(Me.f_SCALE.getName())
        stringBuffer.append(commonStrings_.f_EQUALS)
        stringBuffer.appendint(Me.f_SCALE.getValue().intValue())
        stringBuffer.append(commonStrings_.f_COMMA_SEP)
        stringBuffer.append(Me.f_ORIENTATION.getName())
        stringBuffer.append(commonStrings_.f_EQUALS)
        stringBuffer.appendint(Me.f_ORIENTATION.getValue().intValue())
        stringBuffer.append(commonStrings_.f_COMMA_SEP)
        stringBuffer.append(Me.f_SENSOR_UPDATE_RATE.getName())
        stringBuffer.append(commonStrings_.f_EQUALS)
        stringBuffer.appendint(Me.f_SENSOR_UPDATE_RATE.getValue().intValue())
        stringBuffer.append(commonStrings_.f_COMMA_SEP)
        stringBuffer.append(Me.f_VIBRATION.getName())
        stringBuffer.append(commonStrings_.f_EQUALS)
        stringBuffer.appendint(Me.f_VIBRATION.getValue().intValue())
        stringBuffer.append(commonStrings_.f_COMMA_SEP)
        stringBuffer.append(Me.f_CHALLENGE_LEVEL.getName())
        stringBuffer.append(commonStrings_.f_EQUALS)
        stringBuffer.appendint(Me.f_CHALLENGE_LEVEL.getValue().intValue())
        stringBuffer.append(commonStrings_.f_COMMA_SEP)
        stringBuffer.append(Me.f_COLLIDE_DAMAGE.getName())
        stringBuffer.append(commonStrings_.f_EQUALS)
        stringBuffer.appendint(Me.f_COLLIDE_DAMAGE.getValue().intValue())
        stringBuffer.append(commonStrings_.f_COMMA_SEP)
        stringBuffer.append(Me.f_DURABILITY_CHALLENGE_LEVEL.getName())
        stringBuffer.append(commonStrings_.f_EQUALS)
        stringBuffer.appendint(Me.f_DURABILITY_CHALLENGE_LEVEL.getValue().intValue())
        stringBuffer.append(commonStrings_.f_COMMA_SEP)
        stringBuffer.append(Me.f_SPEED_CHALLENGE_LEVEL.getName())
        stringBuffer.append(commonStrings_.f_EQUALS)
        stringBuffer.appendint(Me.f_SPEED_CHALLENGE_LEVEL.getValue().intValue())
        stringBuffer.append(commonStrings_.f_COMMA_SEP)
        stringBuffer.append(Me.f_ATTACK_CHALLENGE_LEVEL.getName())
        stringBuffer.append(commonStrings_.f_EQUALS)
        stringBuffer.appendint(Me.f_ATTACK_CHALLENGE_LEVEL.getValue().intValue())
        stringBuffer.append(commonStrings_.f_COMMA_SEP)
        stringBuffer.append(Me.f_CONTROL_LEVEL.getName())
        stringBuffer.append(commonStrings_.f_EQUALS)
        stringBuffer.appendint(Me.f_CONTROL_LEVEL.getValue().intValue())
        stringBuffer.append(commonStrings_.f_COMMA_SEP)
        stringBuffer.append(Me.f_SPEED.getName())
        stringBuffer.append(commonStrings_.f_EQUALS)
        stringBuffer.appendint(Me.f_SPEED.getValue().intValue())
        stringBuffer.append(commonStrings_.f_COMMA_SEP)
        stringBuffer.append(Me.f_MAX_GAME_OBJECTS.getName())
        stringBuffer.append(commonStrings_.f_EQUALS)
        stringBuffer.appendint(Me.f_MAX_GAME_OBJECTS.getValue().intValue())
        stringBuffer.append(commonStrings_.f_COMMA_SEP)
        stringBuffer.append(Me.f_MAX_LAYERS.getName())
        stringBuffer.append(commonStrings_.f_EQUALS)
        stringBuffer.appendint(Me.f_MAX_LAYERS.getValue().intValue())
        Return JR.toString(stringBuffer)
        End Function
    End Class

End Namespace

