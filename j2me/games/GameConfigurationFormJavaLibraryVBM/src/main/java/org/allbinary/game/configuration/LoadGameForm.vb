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

    Public Class LoadGameForm
        Inherits CommandForm
        Public f_meUtil As MIDPUtil
        Public f_areChoices As Boolean

        Private Sub jfields_LoadGameForm()
            Me.f_meUtil = MIDPUtil.getInstance()
        End Sub
    

        Public Sub New(ByVal commandListener As CommandListener, ByVal title As String, ByVal backgrounBasicColor As BasicColor, ByVal foregroundBasicColor As BasicColor)
            MyBase.New(commandListener, title, backgrounBasicColor, foregroundBasicColor)
            Me.jfields_LoadGameForm()
        
        Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, Me.f_commonStrings.f_CONSTRUCTOR)
        Me.update()
        Me.initCommands(commandListener)
        End Sub
    

        Public Overloads Overrides Sub initCommands(ByVal cmdListener As CommandListener)
        Dim gameCommandsFactory As GameCommandsFactory = GameCommandsFactory.getInstance()
        Me.removeAllCommands()
        Me.addCommand(gameCommandsFactory.f_LOAD_FILE)
        Me.addCommand(gameCommandsFactory.f_DELETE_FILE)
        Me.addCommand(gameCommandsFactory.f_CLOSE_AND_SHOW_GAME_CANVAS)
        Me.setCommandListener(cmdListener)
        End Sub
    

        Public Overloads Overrides Sub update()
        Dim list As BasicArrayList = GamePersistanceSingleton.getInstance().getIds()
        Me.deleteAll()
        If list.size() > 0 Then
            Me.add(list, "Select A Saved Game", Choice.JStatic.f_EXCLUSIVE)
            Me.f_areChoices = True
        Else
            Me.f_meUtil.appendItem(Me, New StringItem("No Saved Games", StringUtil.getInstance().f_EMPTY_STRING, LcduiItem.f_PLAIN))
            Me.f_areChoices = False
        End If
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
        Dim METHOD_NAME As String = "getChoiceGroup"
        Dim ADDING_CHOICE As String = "Adding Choice: "
        Dim choiceGroup As ChoiceGroup = New ChoiceGroup(name, [option], StringUtil.getInstance().getArrayInstance(), NullImage.f_NULL_IMAGE_ARRAY)
        Dim size As Integer = list.size()
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Dim anyType As Object = list.f_objectArray(index)
            Me.f_logUtil.putF(JR.toString(New StringMaker().append(ADDING_CHOICE).append(JR.toString(anyType))), Me, METHOD_NAME)
            choiceGroup.append(JR.toString(anyType), NullImage.f_NULL_IMAGE)
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        Return choiceGroup
        End Function
    

        Public Overridable Overloads Function getSelectedId() As Integer
        If Me.f_areChoices Then
            Dim choiceGroup As ChoiceGroup = CType(Me.[get](0), ChoiceGroup)
            Return choiceGroup.getSelectedIndex()
        Else
            Return -1
        End If
        End Function
    

        Public Overridable Overloads Function getSelectedText() As Integer
        If Me.f_areChoices Then
            Dim choiceGroup As ChoiceGroup = CType(Me.[get](0), ChoiceGroup)
            Dim value As Integer = JInteger.valueOf(choiceGroup.getString(choiceGroup.getSelectedIndex())).intValue()
            Return value
        Else
            Return -1
        End If
        End Function
    End Class

End Namespace

