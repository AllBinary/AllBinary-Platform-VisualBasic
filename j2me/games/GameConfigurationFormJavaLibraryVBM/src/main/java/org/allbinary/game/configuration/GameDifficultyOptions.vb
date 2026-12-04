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

    Public Class GameDifficultyOptions
        Inherits CommandForm
        Public f_meUtil As MIDPUtil
        Public f_list As BasicArrayList

        Private Sub jfields_GameDifficultyOptions()
            Me.f_meUtil = MIDPUtil.getInstance()
        End Sub
    

        Public Sub New(ByVal commandListener_ As CommandListener, ByVal title As String, ByVal list_ As BasicArrayList, ByVal backgrounBasicColor As BasicColor, ByVal foregroundBasicColor As BasicColor)
            MyBase.New(commandListener_, title, backgrounBasicColor, foregroundBasicColor)
            Me.jfields_GameDifficultyOptions()
        
        Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, Me.f_commonStrings.f_CONSTRUCTOR)
        Me.f_list = list_
        Me.update()
        Me.initCommands(commandListener_)
        Dim gameDifficultyFactory_ As GameDifficultyFactory = GameDifficultyFactory.getInstance()
        Me.setSelectedId(gameDifficultyFactory_.getLevel())
        End Sub
    

        Public Overloads Overrides Sub open()
        MyBase.open()
        End Sub
    

        Public Overloads Overrides Sub close()
        MyBase.close()
        Me.save()
        End Sub
    

        Public Overridable Overloads Sub save()
        Dim gameDifficultyFactory_ As GameDifficultyFactory = GameDifficultyFactory.getInstance()
        gameDifficultyFactory_.setLevel(Me.getSelectedId())
        End Sub
    

        Public Overloads Overrides Sub initCommands(ByVal cmdListener As CommandListener)
        Dim gameCommandsFactory_ As GameCommandsFactory = GameCommandsFactory.getInstance()
        Me.removeAllCommands()
        Me.addCommand(gameCommandsFactory_.f_CLOSE_AND_SHOW_GAME_CANVAS)
        Me.setCommandListener(cmdListener)
        End Sub
    

        Public Overloads Overrides Sub update()
        Me.deleteAll()
        Me.add(Me.f_list, "Difficulty", Choice.JStatic.f_EXCLUSIVE)
        MyBase.update()
        End Sub
    

        Public Overloads Sub add(ByVal list_ As BasicArrayList, ByVal name As String, ByVal [option] As Integer)
        Dim choiceGroup_ As ChoiceGroup = Me.getChoiceGroup(list_, name, [option])
        If list_.size() > 0 Then
            choiceGroup_.setSelectedIndex(0, True)
        End If
        Me.f_meUtil.appendItem(Me, choiceGroup_)
        End Sub
    

        Public Overloads Function getChoiceGroup(ByVal list_ As BasicArrayList, ByVal name_u0 As String, ByVal [option] As Integer) As ChoiceGroup
        Dim METHOD_NAME As String = "addChoiceGroup"
        Dim NAME_u4 As String = "Adding Choice: "
        Dim choiceGroup_ As ChoiceGroup = New ChoiceGroup(name_u0, [option], StringUtil.getInstance().getArrayInstance(), NullImage.f_NULL_IMAGE_ARRAY)
        Dim size As Integer = list_.size()
        Dim anyType As Object = Nothing
        If True Then
        Dim index As Integer = 0
        Do While index < size
            anyType = list_.f_objectArray(index)
            Me.f_logUtil.putF(JR.toString(New StringMaker().append(NAME_u4).append(JR.toString(anyType))), Me, METHOD_NAME)
            choiceGroup_.append(JR.toString(anyType), NullImage.f_NULL_IMAGE)
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        Return choiceGroup_
        End Function
    

        Public Overridable Overloads Sub setSelectedId(ByVal id_ As Integer)
        Dim choiceGroup_ As ChoiceGroup = CType(Me.[get](0), ChoiceGroup)
        choiceGroup_.setSelectedIndex(id_, True)
        End Sub
    

        Public Overridable Overloads Function getSelectedId() As Integer
        Dim choiceGroup_ As ChoiceGroup = CType(Me.[get](0), ChoiceGroup)
        Return choiceGroup_.getSelectedIndex()
        End Function
    

        Public Overridable Overloads Function getSelectedText() As Integer
        Dim choiceGroup_ As ChoiceGroup = CType(Me.[get](0), ChoiceGroup)
        Dim value As Integer = JInteger.valueOf(choiceGroup_.getString(choiceGroup_.getSelectedIndex())).intValue()
        Return value
        End Function
    End Class

End Namespace

