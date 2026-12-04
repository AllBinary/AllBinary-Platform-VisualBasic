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

    Public Class BasicTouchInputFactory
        Public f_logUtil As LogUtil
        Public f_SPECIAL_BUTTON_SEVEN_TESTING_ONLY As TouchButtonInput
        Public f_SPECIAL_BUTTON_EIGHT_TESTING_ONLY As TouchButtonInput
        Public f_SPECIAL_BUTTON_SIX As TouchButtonInput
        Public f_SPECIAL_BUTTON_FIVE As TouchButtonInput
        Public f_SPECIAL_BUTTON_FOUR As TouchButtonInput
        Public f_SPECIAL_BUTTON_THREE As TouchButtonInput
        Public f_SPECIAL_BUTTON_TWO As TouchButtonInput
        Public f_SPECIAL_BUTTON_ONE As TouchButtonInput
        Public f_UP As TouchButtonInput
        Public f_LEFT As TouchButtonInput
        Public f_RIGHT As TouchButtonInput
        Public f_DOWN As TouchButtonInput
        Public f_NONE As TouchButtonInput
        Public f_initialized As Boolean
        Public f_list As BasicArrayList
        Public Shared f_instance As Object

        Shared Sub New()
            BasicTouchInputFactory.f_instance = NullUtil.getInstance().f_NULL_OBJECT
        End Sub

        Private Sub jfields_BasicTouchInputFactory()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_initialized = False
            Me.f_list = New BasicArrayListD()
        End Sub
    

        Public Shared Overloads Function getInstance() As BasicTouchInputFactory
        If JR.same(BasicTouchInputFactory.f_instance, NullUtil.getInstance().f_NULL_OBJECT) Then
            BasicTouchInputFactory.f_instance = New BasicTouchInputFactory()
        End If
        Return CType(BasicTouchInputFactory.f_instance, BasicTouchInputFactory)
        End Function
    

        Public Sub New()
            Me.jfields_BasicTouchInputFactory()
        Dim MAX As Integer = InputFactory.getInstance().f_MAX
        Me.f_SPECIAL_BUTTON_SEVEN_TESTING_ONLY = New TouchButtonInput(MAX - 41, "Button 7 - Testing Only May Cross Over Key Values")
        Me.f_SPECIAL_BUTTON_EIGHT_TESTING_ONLY = New TouchButtonInput(MAX - 42, "Button 8 - Testing Only May Cross Over Key Values")
        Me.f_SPECIAL_BUTTON_SIX = New TouchButtonInput(MAX - 30, "Button 6")
        Me.f_SPECIAL_BUTTON_FIVE = New TouchButtonInput(MAX - 31, "Button 5")
        Me.f_SPECIAL_BUTTON_FOUR = New TouchButtonInput(MAX - 32, "Button 4")
        Me.f_SPECIAL_BUTTON_THREE = New TouchButtonInput(MAX - 33, "Button 3")
        Me.f_SPECIAL_BUTTON_TWO = New TouchButtonInput(MAX - 34, "Button 2")
        Me.f_SPECIAL_BUTTON_ONE = New TouchButtonInput(MAX - 35, "Button 1")
        Me.f_UP = New TouchButtonInput(MAX - 36, "Up Button")
        Me.f_LEFT = New TouchButtonInput(MAX - 37, "Left Button")
        Me.f_RIGHT = New TouchButtonInput(MAX - 38, "Right Button")
        Me.f_DOWN = New TouchButtonInput(MAX - 39, "Down Button")
        Me.f_NONE = New TouchButtonInput(MAX - 40, "No Button")
        End Sub
    

        Public Overridable Overloads Sub init(ByVal inputToGameKeyMapping_ As InputToGameKeyMapping)
        If Not (Me.f_initialized) Then
            Me.f_initialized = True
            Me.f_list.add(Me.f_UP)
            Me.f_list.add(Me.f_LEFT)
            Me.f_list.add(Me.f_RIGHT)
            Me.f_list.add(Me.f_DOWN)
            Me.f_list.add(Me.f_SPECIAL_BUTTON_TWO)
            Me.f_list.add(Me.f_SPECIAL_BUTTON_FOUR)
            Me.f_list.add(Me.f_SPECIAL_BUTTON_THREE)
            Me.f_list.add(Me.f_SPECIAL_BUTTON_ONE)
            Me.f_list.add(Me.f_SPECIAL_BUTTON_FIVE)
            Me.f_list.add(Me.f_SPECIAL_BUTTON_SIX)
            Me.f_list.add(Me.f_SPECIAL_BUTTON_SIX)
            Me.f_list.add(Me.f_SPECIAL_BUTTON_SEVEN_TESTING_ONLY)
            Me.f_list.add(Me.f_SPECIAL_BUTTON_EIGHT_TESTING_ONLY)
            Me.updateAllFromList(Me.f_list, inputToGameKeyMapping_)
        End If
        End Sub
    

        Public Overridable Overloads Sub updateAll(ByVal inputToGameKeyMapping_ As InputToGameKeyMapping)
        Me.updateAllFromList(Me.f_list, inputToGameKeyMapping_)
        End Sub
    

        Public Overridable Overloads Sub updateAllFromList(ByVal list As BasicArrayList, ByVal inputToGameKeyMapping_ As InputToGameKeyMapping)
        Me.f_logUtil.putF(JR.toString(New StringMaker().append(CommonLabels.getInstance().f_START_LABEL).appendint(list.size())), Me, "updateAll")
        Dim touchButtonInput_ As TouchButtonInput = Nothing
        If True Then
        Dim index As Integer = list.size() - 1
        Do While index >= 0
            touchButtonInput_ = CType(list.f_objectArray(index), TouchButtonInput)
            touchButtonInput_.update(inputToGameKeyMapping_)
        jcontinue1:
            index -= 1
        Loop
        End If
        jbreak1:
        End Sub
    

        Public Overridable Overloads Function getList() As BasicArrayList
        Return Me.f_list
        End Function
    End Class

End Namespace

