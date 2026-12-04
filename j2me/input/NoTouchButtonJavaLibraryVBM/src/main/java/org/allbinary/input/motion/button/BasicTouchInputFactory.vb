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

        Public Sub New()
            Me.jfields_BasicTouchInputFactory()
        End Sub

        Private Sub jfields_BasicTouchInputFactory()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_SPECIAL_BUTTON_SIX = New TouchButtonInput(InputFactory.getInstance().f_MAX - 30, "Button 6")
            Me.f_SPECIAL_BUTTON_FIVE = New TouchButtonInput(InputFactory.getInstance().f_MAX - 31, "Button 5")
            Me.f_SPECIAL_BUTTON_FOUR = New TouchButtonInput(InputFactory.getInstance().f_MAX - 32, "Button 4")
            Me.f_SPECIAL_BUTTON_THREE = New TouchButtonInput(InputFactory.getInstance().f_MAX - 33, "Button 3")
            Me.f_SPECIAL_BUTTON_TWO = New TouchButtonInput(InputFactory.getInstance().f_MAX - 34, "Button 2")
            Me.f_SPECIAL_BUTTON_ONE = New TouchButtonInput(InputFactory.getInstance().f_MAX - 35, "Button 1")
            Me.f_UP = New TouchButtonInput(InputFactory.getInstance().f_MAX - 36, "Up Button")
            Me.f_LEFT = New TouchButtonInput(InputFactory.getInstance().f_MAX - 37, "Left Button")
            Me.f_RIGHT = New TouchButtonInput(InputFactory.getInstance().f_MAX - 38, "Right Button")
            Me.f_DOWN = New TouchButtonInput(InputFactory.getInstance().f_MAX - 39, "Down Button")
            Me.f_NONE = New TouchButtonInput(InputFactory.getInstance().f_MAX - 40, "No Button")
            Me.f_initialized = False
            Me.f_list = New BasicArrayListD()
        End Sub
    

        Public Shared Overloads Function getInstance() As BasicTouchInputFactory
        If JR.same(BasicTouchInputFactory.f_instance, NullUtil.getInstance().f_NULL_OBJECT) Then
            BasicTouchInputFactory.f_instance = New BasicTouchInputFactory()
        End If
        Return CType(BasicTouchInputFactory.f_instance, BasicTouchInputFactory)
        End Function
    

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
            Me.updateAllList(Me.f_list, inputToGameKeyMapping_)
        End If
        End Sub
    

        Public Overridable Overloads Sub updateAll(ByVal inputToGameKeyMapping_ As InputToGameKeyMapping)
        Me.updateAllList(Me.getList(), inputToGameKeyMapping_)
        End Sub
    

        Public Overridable Overloads Sub updateAllList(ByVal list As BasicArrayList, ByVal inputToGameKeyMapping_ As InputToGameKeyMapping)
        Me.f_logUtil.putF(JR.toString(New StringMaker().append(CommonLabels.getInstance().f_START).appendint(list.size())), Me, "updateAll")
        If True Then
        Dim index As Integer = list.size() - 1
        Do While index >= 0
            Dim touchButtonInput_ As TouchButtonInput = CType(list.[get](index), TouchButtonInput)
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

