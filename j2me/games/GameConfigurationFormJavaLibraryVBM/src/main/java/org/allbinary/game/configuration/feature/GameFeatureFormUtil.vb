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

    Public Class GameFeatureFormUtil
        Public f_logUtil As LogUtil
        Public f_meUtil As MIDPUtil
        Public Shared f_instance As GameFeatureFormUtil

        Shared Sub New()
            GameFeatureFormUtil.f_instance = New GameFeatureFormUtil()
        End Sub

        Public Sub New()
            Me.jfields_GameFeatureFormUtil()
        End Sub

        Private Sub jfields_GameFeatureFormUtil()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_meUtil = MIDPUtil.getInstance()
        End Sub
    

        Public Shared Overloads Function getInstance() As GameFeatureFormUtil
        Return GameFeatureFormUtil.f_instance
        End Function
    

        Public Overridable Overloads Function getChoiceGroup(ByVal hashtable As ABHashtable, ByVal name As String, ByVal [option] As Integer) As ChoiceGroup
        Dim stringMaker As StringMaker = New StringMaker()
        Dim choiceGroup As ChoiceGroup = New ChoiceGroup(name, [option], StringUtil.getInstance().getArrayInstance(), NullImage.f_NULL_IMAGE_ARRAY)
        Dim list As BasicArrayList = CType(hashtable.[get](CObj(name)), BasicArrayList)
        Dim features As Features = Features.getInstance()
        Dim ADD_CHOICE As String = ": Adding Choice: "
        Dim GET_CHOICE_GROUP As String = "getChoiceGroup"
        Dim size As Integer = list.size()
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Dim gameFeature As Feature = CType(list.f_objectArray(index), Feature)
            stringMaker.delete(0, stringMaker.length())
            Me.f_logUtil.putF(JR.toString(stringMaker.append(name).append(ADD_CHOICE).append(JR.toString(gameFeature))), Me, GET_CHOICE_GROUP)
            choiceGroup.append(JR.toString(gameFeature), NullImage.f_NULL_IMAGE)
            If features.isFeature(gameFeature) Then
                choiceGroup.setSelectedIndex(index, True)
            End If
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        Return choiceGroup
        End Function
    

        Public Overridable Overloads Sub addChoiceGroup(ByVal form As CommandForm, ByVal hashtable As ABHashtable, ByVal [option] As Integer)
        Dim stringMaker As StringMaker = New StringMaker()
        Dim ADDING_CHOICE_GROUP As String = "Adding Choice Group: "
        Dim ADD_CHOICE_GROUP As String = "addChoiceGroup"
        Dim size As Integer = hashtable.size()
        Dim objectArray As Object() = HashtableUtil.getInstance().getKeysAsArray(hashtable)
        Dim name As String = Nothing
        If True Then
        Dim index As Integer = 0
        Do While index < size
            name = CType(objectArray(index), String)
            stringMaker.delete(0, stringMaker.length())
            Me.f_logUtil.putF(JR.toString(stringMaker.append(ADDING_CHOICE_GROUP).append(name)), Me, ADD_CHOICE_GROUP)
            Me.f_meUtil.appendItem(form, Me.getChoiceGroup(hashtable, name, [option]))
        jcontinue2:
            index += 1
        Loop
        End If
        jbreak2:
        End Sub
    

        Public Overridable Overloads Sub setDefault(ByVal form As CommandForm)
        Dim size As Integer = form.size()
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Dim item As LcduiItem = form.[get](index)
            If TypeOf item Is GameConfigurationGauge Then
                GameConfigurationUtil.getInstance().setDefault(CType(item, GameConfigurationGauge))
            ElseIf TypeOf item Is ChoiceGroup Then
                GameFeatureUtil.getInstance().setDefault(CType(item, ChoiceGroup))
            End If
        jcontinue3:
            index += 1
        Loop
        End If
        jbreak3:
        End Sub
    End Class

End Namespace

