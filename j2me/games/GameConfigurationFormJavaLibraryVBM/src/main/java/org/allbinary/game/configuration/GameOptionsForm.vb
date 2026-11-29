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
    

        Public Sub New(ByVal commandListener As CommandListener, ByVal title As String, ByVal backgrounBasicColor As BasicColor, ByVal foregroundBasicColor As BasicColor)
            MyBase.New(commandListener, title, backgrounBasicColor, foregroundBasicColor)
            Me.jfields_GameOptionsForm()
        
        Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, Me.f_commonStrings.f_CONSTRUCTOR)
        Me.addConfiguration()
        Dim gameFeatureFormUtil As GameFeatureFormUtil = GameFeatureFormUtil.getInstance()
        gameFeatureFormUtil.addChoiceGroup(Me, GameFeatureChoiceGroups.getExclusiveInstance().[get](), Choice.JStatic.f_EXCLUSIVE)
        gameFeatureFormUtil.addChoiceGroup(Me, GameFeatureChoiceGroups.getMultipleInstance().[get](), Choice.JStatic.f_MULTIPLE)
        Me.initCommands(commandListener)
        Me.setItemStateListener(New GameFeatureItemStateListener(Me))
        Me.addTextFieldsIfSimulated()
        End Sub
    

        Public Overridable Overloads Sub closeClientInformation(ByVal abeClientInformation As AbeClientInformationInterface)
        MyBase.close()
        Me.save(abeClientInformation)
        End Sub
    

        Public Overloads Sub addTextFieldsIfSimulated()
        Dim key As String = OrientationData.getInstance().f_ORIENTATION_SENSOR_INPUT
        Dim hashtable As ABHashtable = GameFeatureChoiceGroups.getExclusiveInstance().[get]()
        If hashtable IsNot Nothing Then
            Dim listCanBeNull As Object = hashtable.[get](key)
            If listCanBeNull IsNot Nothing Then
                Dim list As BasicArrayList = CType(listCanBeNull, BasicArrayList)
                If list.contains(SensorFeatureFactory.getInstance().f_SIMULATED_ORIENTATION_SENSORS) Then
                    Me.addTextFields()
                End If
            End If
        End If
        End Sub
    

        Public Overloads Sub addTextFields()
        Dim hashtable As ABHashtable = GameConfigurationTextInput.getHashtable()
        Dim size As Integer = hashtable.size()
        Dim objectArray As Object() = HashtableUtil.getInstance().getKeysAsArray(hashtable)
        Dim gameConfigurationTextInput As GameConfigurationTextInput = Nothing
        Dim textField As TextField = Nothing
        If True Then
        Dim index As Integer = 0
        Do While index < size
            gameConfigurationTextInput = CType(hashtable.[get](CObj(objectArray(index))), GameConfigurationTextInput)
            textField = New TextField(gameConfigurationTextInput.getLabel(), gameConfigurationTextInput.getText(), 30, TextField.f_ANY)
            Me.f_meUtil.appendItem(Me, textField)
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
        Dim stringMaker As StringMaker = New StringMaker()
        Dim size As Integer = list.size()
        Dim gameConfiguration As GameConfiguration = Nothing
        Dim gauge As GameConfigurationGauge = Nothing
        If True Then
        Dim index As Integer = 0
        Do While index < size
            gameConfiguration = CType(list.f_objectArray(index), GameConfiguration)
            stringMaker.delete(0, stringMaker.length())
            Me.f_logUtil.putF(JR.toString(stringMaker.append(NAME).append(JR.toString(gameConfiguration))), Me, METHOD_NAME)
            gauge = New GameConfigurationGauge(gameConfiguration)
            gauge.setDefaultCommand(GAUGE_CHANGE)
            gauge.setItemCommandListener(New GameFeatureItemCommandListener(Me))
            Me.f_meUtil.appendItem(Me, gauge)
        jcontinue2:
            index += 1
        Loop
        End If
        jbreak2:
        End Sub
    

        Public Overloads Overrides Sub initCommands(ByVal cmdListener As CommandListener)
        Dim gameCommandsFactory As GameCommandsFactory = GameCommandsFactory.getInstance()
        Me.removeAllCommands()
        Me.addCommand(gameCommandsFactory.f_CLOSE_OPTIONS)
        Me.addCommand(gameCommandsFactory.f_DEFAULT_OPTIONS)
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
        Dim hashtable As ABHashtable = StdUtil.getInstance().createHashtable()
        Dim SCALE As GameConfiguration = GameConfigurationCentral.getInstance().f_SCALE
        hashtable.put(SCALE.getName(), JInteger.toString(SCALE.getValue().intValue()))
        Dim keyValuePersistance As KeyValuePersistance = GameConfigurationPersistanceSingleton.getInstance()
        keyValuePersistance.clear()
        keyValuePersistance.loadAll(abeClientInformation)
        Dim list As BasicArrayList = keyValuePersistance.getIds()
        keyValuePersistance.save(abeClientInformation, hashtable)
        Dim size2 As Integer = list.size()
        Dim [integer] As Object = Nothing
        If True Then
        Dim index As Integer = 0
        Do While index < size2
            [integer] = CObj(list.f_objectArray(index))
            keyValuePersistance.delete(abeClientInformation, JR.intValue([integer]))
        jcontinue4:
            index += 1
        Loop
        End If
        jbreak4:
        End Sub
    End Class

End Namespace

