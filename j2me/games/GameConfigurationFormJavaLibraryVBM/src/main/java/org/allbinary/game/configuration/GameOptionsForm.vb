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

    Public Class GameOptionsForm
        Inherits CommandForm
        Public f_meUtil As MIDPUtil

        Private Sub jfields_GameOptionsForm()
            Me.f_meUtil = MIDPUtil.getInstance()
        End Sub
    

        Public Sub New(ByVal commandListener_ As CommandListener, ByVal title As String, ByVal backgrounBasicColor As BasicColor, ByVal foregroundBasicColor As BasicColor)
            MyBase.New(commandListener_, title, backgrounBasicColor, foregroundBasicColor)
            Me.jfields_GameOptionsForm()
        
        Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, Me.f_commonStrings.f_CONSTRUCTOR)
        Me.addConfiguration()
        Dim gameFeatureFormUtil_ As GameFeatureFormUtil = GameFeatureFormUtil.getInstance()
        gameFeatureFormUtil_.addChoiceGroup(Me, GameFeatureChoiceGroups.getExclusiveInstance().[get](), Choice.JStatic.f_EXCLUSIVE)
        gameFeatureFormUtil_.addChoiceGroup(Me, GameFeatureChoiceGroups.getMultipleInstance().[get](), Choice.JStatic.f_MULTIPLE)
        Me.initCommands(commandListener_)
        Me.setItemStateListener(New GameFeatureItemStateListener(Me))
        Me.addTextFieldsIfSimulated()
        End Sub
    

        Public Overridable Overloads Sub closeClientInformation(ByVal abeClientInformation As AbeClientInformationInterface)
        MyBase.close()
        Me.save(abeClientInformation)
        End Sub
    

        Public Overloads Sub addTextFieldsIfSimulated()
        Dim key As String = OrientationData.getInstance().f_ORIENTATION_SENSOR_INPUT
        Dim hashtable_ As ABHashtable = GameFeatureChoiceGroups.getExclusiveInstance().[get]()
        If hashtable_ IsNot Nothing Then
            Dim listCanBeNull As Object = hashtable_.[get](key)
            If listCanBeNull IsNot Nothing Then
                Dim list As BasicArrayList = CType(listCanBeNull, BasicArrayList)
                If list.contains(SensorFeatureFactory.getInstance().f_SIMULATED_ORIENTATION_SENSORS) Then
                    Me.addTextFields()
                End If
            End If
        End If
        End Sub
    

        Public Overloads Sub addTextFields()
        Dim hashtable_ As ABHashtable = GameConfigurationTextInput.getHashtable()
        Dim size As Integer = hashtable_.size()
        Dim objectArray As Object() = HashtableUtil.getInstance().getKeysAsArray(hashtable_)
        Dim gameConfigurationTextInput_ As GameConfigurationTextInput = Nothing
        Dim textField_ As TextField = Nothing
        If True Then
        Dim index As Integer = 0
        Do While index < size
            gameConfigurationTextInput_ = CType(hashtable_.[get](CObj(objectArray(index))), GameConfigurationTextInput)
            textField_ = New TextField(gameConfigurationTextInput_.getLabel(), gameConfigurationTextInput_.getText(), 30, TextField.f_ANY)
            Me.f_meUtil.appendItem(Me, textField_)
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        End Sub
    

        Public Overloads Sub addConfiguration()
        Dim METHOD_NAME As String = "addConfiguration"
        Dim NAME As String = "Name: "
        Dim list As BasicArrayList = GameConfigurationSingleton.getInstance().getOptionsBasicArrayList()
        Dim GAUGE_CHANGE As Command = MyCommandsFactory.getInstance().f_GAUGE_CHANGE
        Dim stringMaker_ As StringMaker = New StringMaker()
        Dim size As Integer = list.size()
        Dim gameConfiguration_ As GameConfiguration = Nothing
        Dim gauge_ As GameConfigurationGauge = Nothing
        If True Then
        Dim index As Integer = 0
        Do While index < size
            gameConfiguration_ = CType(list.f_objectArray(index), GameConfiguration)
            stringMaker_.delete(0, stringMaker_.length())
            Me.f_logUtil.putF(JR.toString(stringMaker_.append(NAME).append(JR.toString(gameConfiguration_))), Me, METHOD_NAME)
            gauge_ = New GameConfigurationGauge(gameConfiguration_)
            gauge_.setDefaultCommand(GAUGE_CHANGE)
            gauge_.setItemCommandListener(New GameFeatureItemCommandListener(Me))
            Me.f_meUtil.appendItem(Me, gauge_)
        jcontinue2:
            index += 1
        Loop
        End If
        jbreak2:
        End Sub
    

        Public Overloads Overrides Sub initCommands(ByVal cmdListener As CommandListener)
        Dim gameCommandsFactory_ As GameCommandsFactory = GameCommandsFactory.getInstance()
        Me.removeAllCommands()
        Me.addCommand(gameCommandsFactory_.f_CLOSE_OPTIONS)
        Me.addCommand(gameCommandsFactory_.f_DEFAULT_OPTIONS)
        Me.setCommandListener(cmdListener)
        End Sub
    

        Public Overridable Overloads Sub save(ByVal abeClientInformation As AbeClientInformationInterface)
        Dim size As Integer = Me.size()
        Dim item As LcduiItem = Nothing
        If True Then
        Dim index As Integer = 0
        Do While index < size
            item = Me.[get](index)
            If TypeOf item Is GameConfigurationGauge Then
                GameConfigurationUtil.getInstance().update(CType(item, GameConfigurationGauge))
            ElseIf TypeOf item Is TextField Then
                GameConfigurationTextInput.update(CType(item, TextField))
            End If
        jcontinue3:
            index += 1
        Loop
        End If
        jbreak3:
        GameConfigurationUtil.getInstance().updateCompetitionValue()
        Dim hashtable_ As ABHashtable = StdUtil.getInstance().createHashtable()
        Dim SCALE As GameConfiguration = GameConfigurationCentral.getInstance().f_SCALE
        hashtable_.put(SCALE.getName(), JInteger.toString(SCALE.getValue().intValue()))
        Dim keyValuePersistance_ As KeyValuePersistance = GameConfigurationPersistanceSingleton.getInstance()
        keyValuePersistance_.clear()
        keyValuePersistance_.loadAll(abeClientInformation)
        Dim list As BasicArrayList = keyValuePersistance_.getIds()
        keyValuePersistance_.save(abeClientInformation, hashtable_)
        Dim size2 As Integer = list.size()
        Dim integer_ As Object = Nothing
        If True Then
        Dim index As Integer = 0
        Do While index < size2
            integer_ = CObj(list.f_objectArray(index))
            keyValuePersistance_.delete(abeClientInformation, JR.intValue(integer_))
        jcontinue4:
            index += 1
        Loop
        End If
        jbreak4:
        End Sub
    End Class

End Namespace

