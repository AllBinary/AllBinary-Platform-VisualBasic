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

    Public Class GameFeatureUtil
        Public f_logUtil As LogUtil
        Public f_tsUtil As TsUtil
        Public f_enumerationUtil As EnumerationUtil
        Public f_ON_GAME_FEATURE_CHANGE As String
        Public f_GAME_FEATURE_CHANGED As String
        Public Shared f_instance As GameFeatureUtil

        Shared Sub New()
            GameFeatureUtil.f_instance = New GameFeatureUtil()
        End Sub

        Public Sub New()
            Me.jfields_GameFeatureUtil()
        End Sub

        Private Sub jfields_GameFeatureUtil()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_tsUtil = TsUtil.getInstance()
            Me.f_enumerationUtil = EnumerationUtil.getInstance()
            Me.f_ON_GAME_FEATURE_CHANGE = "onGameFeatureChange"
            Me.f_GAME_FEATURE_CHANGED = "Game Feature Changed: "
        End Sub
    

        Public Shared Overloads Function getInstance() As GameFeatureUtil
        Return GameFeatureUtil.f_instance
        End Function
    

        Public Overridable Overloads Sub setDefault(ByVal choiceGroup_ As ChoiceGroup)
        Dim stringBuffer As StringMaker = New StringMaker()
        Dim METHOD_NAME As String = "setDefault"
        Dim SELECTED_ARRAY_RETURN As String = "selectedArray_return["
        Dim SELECTED_SEP As String = "] = "
        Dim selectedArray_return As Boolean() = New Boolean((choiceGroup_.size()) - 1) {}
        Dim total As Integer = choiceGroup_.getSelectedFlags(selectedArray_return)
        stringBuffer.append("Multiple Total Choices: ")
        stringBuffer.appendint(total)
        Me.f_logUtil.putF(JR.toString(stringBuffer), Me, METHOD_NAME)
        Dim features_ As Features = Features.getInstance()
        If True Then
        Dim index As Integer = 0
        Do While index < selectedArray_return.Length
            Dim isSelected As Boolean = selectedArray_return(index)
            stringBuffer.delete(0, stringBuffer.length())
            stringBuffer.append(SELECTED_ARRAY_RETURN)
            stringBuffer.appendint(index)
            stringBuffer.append(SELECTED_SEP)
            stringBuffer.appendboolean(isSelected)
            Me.f_logUtil.putF(JR.toString(stringBuffer), Me, METHOD_NAME)
            Dim selectedChoiceLabel As String = choiceGroup_.getString(index)
            Dim gameFeature As Feature = Feature.getInstance(selectedChoiceLabel)
            If features_.isDefault(gameFeature) Then
                features_.add(gameFeature)
                choiceGroup_.setSelectedIndex(index, True)
            Else
                features_.remove(gameFeature)
                choiceGroup_.setSelectedIndex(index, False)
            End If
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        End Sub
    

        Public Overridable Overloads Sub updateMultiple(ByVal choiceGroup_ As ChoiceGroup)
        Dim stringBuffer As StringMaker = New StringMaker()
        Dim METHOD_NAME As String = "updateMultiple"
        Dim SELECTED_ARRAY_RETURN As String = "selectedArray_return["
        Dim SELECTED_SEP As String = "] = "
        Dim selectedArray_return As Boolean() = New Boolean((choiceGroup_.size()) - 1) {}
        Dim total As Integer = choiceGroup_.getSelectedFlags(selectedArray_return)
        stringBuffer.append("Multiple Total Choices: ")
        stringBuffer.appendint(total)
        Me.f_logUtil.putF(JR.toString(stringBuffer), Me, METHOD_NAME)
        Dim features_ As Features = Features.getInstance()
        If True Then
        Dim index As Integer = 0
        Do While index < selectedArray_return.Length
            Dim isSelected As Boolean = selectedArray_return(index)
            stringBuffer.delete(0, stringBuffer.length())
            stringBuffer.append(SELECTED_ARRAY_RETURN)
            stringBuffer.appendint(index)
            stringBuffer.append(SELECTED_SEP)
            stringBuffer.appendboolean(isSelected)
            Me.f_logUtil.putF(JR.toString(stringBuffer), Me, METHOD_NAME)
            Dim selectedChoiceLabel As String = choiceGroup_.getString(index)
            Dim gameFeature As Feature = Feature.getInstance(selectedChoiceLabel)
            If (Not (isSelected)) AndAlso features_.isFeature(gameFeature) Then
                features_.remove(gameFeature)
            ElseIf isSelected AndAlso (Not (features_.isFeature(gameFeature))) Then
                features_.add(gameFeature)
            End If
        jcontinue2:
            index += 1
        Loop
        End If
        jbreak2:
        End Sub
    

        Public Overridable Overloads Sub updateExclusiveForChoiceGroup(ByVal choiceGroup_ As ChoiceGroup)
        Dim stringBuffer As StringMaker = New StringMaker()
        Dim METHOD_NAME As String = "updateExclusive"
        Dim SELECTED_ARRAY_RETURN As String = "selectedArray_return["
        Dim SELECTED_SEP As String = "] = "
        Dim selectedArray_return As Boolean() = New Boolean((choiceGroup_.size()) - 1) {}
        Dim total As Integer = choiceGroup_.getSelectedFlags(selectedArray_return)
        stringBuffer.append("Exclusive Total Choices: 1==")
        stringBuffer.appendint(total)
        Me.f_logUtil.putF(JR.toString(stringBuffer), Me, METHOD_NAME)
        If True Then
        Dim index As Integer = 0
        Do While index < selectedArray_return.Length
            Dim isSelected As Boolean = selectedArray_return(index)
            stringBuffer.delete(0, stringBuffer.length())
            stringBuffer.append(SELECTED_ARRAY_RETURN)
            stringBuffer.appendint(index)
            stringBuffer.append(SELECTED_SEP)
            stringBuffer.appendboolean(isSelected)
            Me.f_logUtil.putF(JR.toString(stringBuffer), Me, METHOD_NAME)
            If isSelected Then
                Dim selectedChoiceLabel As String = choiceGroup_.getString(index)
                Me.updateExclusive(selectedChoiceLabel)
            End If
        jcontinue3:
            index += 1
        Loop
        End If
        jbreak3:
        End Sub
    

        Public Overridable Overloads Function isExclusive(ByVal itemLabel As String) As Boolean
        Dim enumeration_ As Enumeration = GameFeatureChoiceGroups.getExclusiveInstance().[get]().keys()
        Dim name As String = Nothing
        Do While Me.f_enumerationUtil.hasMoreElements(enumeration_)
            name = CType(Me.f_enumerationUtil.nextElement(enumeration_), String)
            If Me.f_tsUtil.compareTo(itemLabel, name) = 0 Then
                Return True
            End If
        jcontinue4:
        Loop
        jbreak4:
        Return False
        End Function
    

        Public Overloads Sub updateExclusive(ByVal selectedChoiceLabel As String)
        Me.f_logUtil.putF(JR.toString(New StringMaker().append(CommonLabels.getInstance().f_ITEM_LABEL).append(selectedChoiceLabel)), Me, "updateExclusive")
        Dim gameFeature As Feature = Feature.getInstance(selectedChoiceLabel)
        Dim hashtable_ As ABHashtable = GameFeatureChoiceGroups.getExclusiveInstance().[get]()
        Dim objectArray As Object() = HashtableUtil.getInstance().getKeysAsArray(hashtable_)
        Dim basicArrayList_ As BasicArrayList = Nothing
        Dim anyType As Object = Nothing
        Dim size As Integer = objectArray.Length
        If True Then
        Dim index As Integer = 0
        Do While index < size
            anyType = CObj(objectArray(index))
            basicArrayList_ = CType(hashtable_.[get](anyType), BasicArrayList)
            Me.updateExclusiveList(gameFeature, basicArrayList_)
        jcontinue5:
            index += 1
        Loop
        End If
        jbreak5:
        End Sub
    

        Public Overridable Overloads Sub updateExclusiveList(ByVal gameFeature As Feature, ByVal list_ As BasicArrayList)
        If list_.contains(gameFeature) Then
            Dim features_ As Features = Features.getInstance()
            Dim addIndex As Integer = list_.indexOf(gameFeature)
            Dim size As Integer = list_.size()
            If True Then
            Dim index As Integer = 0
            Do While index < size
                If addIndex <> index Then
                    features_.remove(CType(list_.f_objectArray(index), Feature))
                Else
                    features_.add(CType(list_.f_objectArray(index), Feature))
                End If
            jcontinue6:
                index += 1
            Loop
            End If
            jbreak6:
        End If
        End Sub
    End Class

End Namespace

