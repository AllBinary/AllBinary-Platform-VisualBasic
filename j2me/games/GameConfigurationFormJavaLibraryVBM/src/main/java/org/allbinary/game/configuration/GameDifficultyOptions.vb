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
    

        Public Sub New(ByVal commandListener As CommandListener, ByVal title As String, ByVal list As BasicArrayList, ByVal backgrounBasicColor As BasicColor, ByVal foregroundBasicColor As BasicColor)
            MyBase.New(commandListener, title, backgrounBasicColor, foregroundBasicColor)
            Me.jfields_GameDifficultyOptions()
        
        Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, Me.f_commonStrings.f_CONSTRUCTOR)
        Me.f_list = list
        Me.update()
        Me.initCommands(commandListener)
        Dim gameDifficultyFactory As GameDifficultyFactory = GameDifficultyFactory.getInstance()
        Me.setSelectedId(gameDifficultyFactory.getLevel())
        End Sub
    

        Public Overloads Overrides Sub open()
        MyBase.open()
        End Sub
    

        Public Overloads Overrides Sub close()
        MyBase.close()
        Me.save()
        End Sub
    

        Public Overridable Overloads Sub save()
        Dim gameDifficultyFactory As GameDifficultyFactory = GameDifficultyFactory.getInstance()
        gameDifficultyFactory.setLevel(Me.getSelectedId())
        End Sub
    

        Public Overloads Overrides Sub initCommands(ByVal cmdListener As CommandListener)
        Dim gameCommandsFactory As GameCommandsFactory = GameCommandsFactory.getInstance()
        Me.removeAllCommands()
        Me.addCommand(gameCommandsFactory.f_CLOSE_AND_SHOW_GAME_CANVAS)
        Me.setCommandListener(cmdListener)
        End Sub
    

        Public Overloads Overrides Sub update()
        Me.deleteAll()
        Me.add(Me.f_list, "Difficulty", Choice.JStatic.f_EXCLUSIVE)
        MyBase.update()
        End Sub
    

        Public Overloads Sub add(ByVal list As BasicArrayList, ByVal name As String, ByVal [option] As Integer)
        Dim choiceGroup As ChoiceGroup = Me.getChoiceGroup(list, name, [option])
        If list.size() > 0 Then
            choiceGroup.setSelectedIndex(0, True)
        End If
        Me.f_meUtil.appendItem(Me, choiceGroup)
        End Sub
    

        Public Overloads Function getChoiceGroup(ByVal list As BasicArrayList, ByVal name As String, ByVal [option] As Integer) As ChoiceGroup
        Dim METHOD_NAME As String = "addChoiceGroup"
        Dim NAME As String = "Adding Choice: "
        Dim choiceGroup As ChoiceGroup = New ChoiceGroup(name, [option], StringUtil.getInstance().getArrayInstance(), NullImage.f_NULL_IMAGE_ARRAY)
        Dim size As Integer = list.size()
        Dim anyType As Object = Nothing
        If True Then
        Dim index As Integer = 0
        Do While index < size
            anyType = list.f_objectArray(index)
            Me.f_logUtil.putF(JR.toString(New StringMaker().append(NAME).append(JR.toString(anyType))), Me, METHOD_NAME)
            choiceGroup.append(JR.toString(anyType), NullImage.f_NULL_IMAGE)
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        Return choiceGroup
        End Function
    

        Public Overridable Overloads Sub setSelectedId(ByVal id As Integer)
        Dim choiceGroup As ChoiceGroup = CType(Me.[get](0), ChoiceGroup)
        choiceGroup.setSelectedIndex(id, True)
        End Sub
    

        Public Overridable Overloads Function getSelectedId() As Integer
        Dim choiceGroup As ChoiceGroup = CType(Me.[get](0), ChoiceGroup)
        Return choiceGroup.getSelectedIndex()
        End Function
    

        Public Overridable Overloads Function getSelectedText() As Integer
        Dim choiceGroup As ChoiceGroup = CType(Me.[get](0), ChoiceGroup)
        Dim value As Integer = JInteger.valueOf(choiceGroup.getString(choiceGroup.getSelectedIndex())).intValue()
        Return value
        End Function
    End Class

End Namespace

