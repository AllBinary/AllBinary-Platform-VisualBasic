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

    Public Class ProfileActionScriptItem
        Inherits DefaultMutableTreeNode
        Implements ProfileActionScriptItemInterface, ActionListener
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_jPopupMenu As JPopupMenu
        Public Const f_EDIT As String = "Edit"
        Public Const f_DELETE As String = "Delete"
        Public Const f_NEW_CONDITION As String = "New Condition"
        Public Const f_NEW_INPUT As String = "New Input"
        Public Const f_NEW_OUTPUT As String = "New Output"
        Public Const f_NEW_COLOR_AT As String = "Color At"
        Public Const f_NEW_TIME_INTERVAL As String = "Time Interval"
        Public Const f_NEW_ALWAYS As String = "Always On/Off"
        Public Const f_NEW_KEY_INPUT As String = "Key"
        Public Const f_NEW_MOUSE_INPUT As String = "Mouse"
        Public Const f_NEW_JOYSTICK_INPUT As String = "Joystick"
        Public Const f_NEW_IMAGE_OUTPUT As String = "Image"

        Private Sub jfields_ProfileActionScriptItem()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
        End Sub
    

        Public Sub New(ByVal label As String, ByVal node_ As Node)
            MyBase.New(label)
            Me.jfields_ProfileActionScriptItem()
        
        Me.init()
        Me.f_logUtil.putF("Label: " & JR.str(label), Me, Me.f_commonStrings.f_CONSTRUCTOR)
        End Sub
    

        Public Sub New(ByVal label As String)
            MyBase.New(label)
            Me.jfields_ProfileActionScriptItem()
        
        Me.init()
        Me.f_logUtil.putF("Label: " & JR.str(label), Me, Me.f_commonStrings.f_CONSTRUCTOR)
        End Sub
    

        Public Overloads Sub init()
        Me.setJPopupMenu(New JPopupMenu())
        Dim jMenuItemEdit As JMenuItem = New JMenuItem(ProfileActionScriptItem.f_EDIT)
        Dim jMenuItemDelete As JMenuItem = New JMenuItem(ProfileActionScriptItem.f_DELETE)
        jMenuItemEdit.addActionListener(Me)
        jMenuItemDelete.addActionListener(Me)
        Me.getJPopupMenu().add(jMenuItemEdit)
        Me.getJPopupMenu().add(jMenuItemDelete)
        End Sub
    

        Public Overridable Overloads Sub process(ByVal frame As Object)
        Throw JR.toThrow(New JRuntimeException())
        End Sub
    

        Public Overridable Overloads Function getJPopupMenu() As JPopupMenu
        Return Me.f_jPopupMenu
        End Function
    

        Public Overridable Overloads Sub showDialog()
        Throw JR.toThrow(New JRuntimeException())
        End Sub
    

        Public Overridable Overloads Sub actionPerformed(ByVal actionEvent As ActionEvent)
        If actionEvent.getActionCommand().compareTo(ProfileActionScriptItem.f_EDIT) = 0 Then
            Me.showDialog()
        End If
        End Sub
    

        Public Overridable Overloads Sub setJPopupMenu(ByVal jPopupMenu As JPopupMenu)
        Me.f_jPopupMenu = jPopupMenu
        End Sub

        Private Sub jimpl_ProfileActionScriptItemInterface_process_1(ByVal jp0 As Object) Implements ProfileActionScriptItemInterface.process
            Me.process(jp0)
        End Sub
    End Class

End Namespace

