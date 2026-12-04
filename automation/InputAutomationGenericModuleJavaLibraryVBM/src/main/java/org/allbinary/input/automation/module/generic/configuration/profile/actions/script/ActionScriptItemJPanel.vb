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

    Public Class ActionScriptItemJPanel
        Inherits JPanel
        Public f_childActionScriptConditionJPanel As JPanel
        Public f_newActionScriptConditionJPanel As JPanel
        Public f_newActionScriptInputJPanel As JPanel
        Public f_removeJPanel As JPanel
        Public f_scriptItemJPanel As JPanel
    

        Public Sub New()
        Me.initComponents()
        End Sub
    

        Public Overridable Overloads Function getNewActionScriptInputJPanel() As JPanel
        Return Me.f_newActionScriptInputJPanel
        End Function
    

        Public Overridable Overloads Sub setNewActionScriptInputJPanel(ByVal newActionScriptInputJPanel As JPanel)
        Me.f_newActionScriptInputJPanel = newActionScriptInputJPanel
        End Sub
    

        Public Overridable Overloads Function getRemoveJPanel() As JPanel
        Return Me.f_removeJPanel
        End Function
    

        Public Overridable Overloads Sub setRemoveJPanel(ByVal removeJPanel As JPanel)
        Me.f_removeJPanel = removeJPanel
        End Sub
    

        Public Overridable Overloads Function getScriptItemJPanel() As JPanel
        Return Me.f_scriptItemJPanel
        End Function
    

        Public Overridable Overloads Sub setScriptItemJPanel(ByVal scriptItemJPanel As JPanel)
        Me.f_scriptItemJPanel = scriptItemJPanel
        End Sub
    

        Public Overridable Overloads Function getNewActionScriptConditionJPanel() As JPanel
        Return Me.f_newActionScriptConditionJPanel
        End Function
    

        Public Overridable Overloads Sub setNewActionScriptConditionJPanel(ByVal newActionScriptConditionJPanel As JPanel)
        Me.f_newActionScriptConditionJPanel = newActionScriptConditionJPanel
        End Sub
    

        Public Overridable Overloads Function getChildActionScriptConditionJPanel() As JPanel
        Return Me.f_childActionScriptConditionJPanel
        End Function
    

        Public Overridable Overloads Sub setChildActionScriptConditionJPanel(ByVal childActionScriptConditionJPanel As JPanel)
        Me.f_childActionScriptConditionJPanel = childActionScriptConditionJPanel
        End Sub
    

        Public Overloads Sub initComponents()
        Me.f_newActionScriptInputJPanel = New JPanel()
        Me.f_childActionScriptConditionJPanel = New JPanel()
        Me.f_newActionScriptConditionJPanel = New JPanel()
        Me.f_scriptItemJPanel = New JPanel()
        Me.f_removeJPanel = New JPanel()
        Me.f_newActionScriptInputJPanel.setLayout(New GridLayout(1, 0))
        Dim childActionScriptConditionJPanelLayout As GroupLayout = New GroupLayout(Me.f_childActionScriptConditionJPanel)
        Me.f_childActionScriptConditionJPanel.setLayout(childActionScriptConditionJPanelLayout)
        childActionScriptConditionJPanelLayout.setHorizontalGroup(childActionScriptConditionJPanelLayout.createParallelGroup(GroupLayout.f_Alignment.f_LEADING).addGap(0, 229, JShort.f_MAX_VALUE))
        childActionScriptConditionJPanelLayout.setVerticalGroup(childActionScriptConditionJPanelLayout.createParallelGroup(GroupLayout.f_Alignment.f_LEADING).addGap(0, 8, JShort.f_MAX_VALUE))
        Me.f_newActionScriptConditionJPanel.setLayout(New GridLayout(1, 0))
        Me.f_scriptItemJPanel.setLayout(New GridLayout(1, 1))
        Me.f_removeJPanel.setLayout(New GridLayout(1, 1))
        Me.f_removeJPanel.setMinimumSize(New Dimension(30, 20))
        Dim layout_ As GroupLayout = New GroupLayout(Me)
        Me.setLayout(layout_)
        layout_.setHorizontalGroup(layout_.createParallelGroup(GroupLayout.f_Alignment.f_LEADING).addGroup(layout_.createSequentialGroup().addComponent(Me.f_scriptItemJPanel, GroupLayout.f_PREFERRED_SIZE, 167, GroupLayout.f_PREFERRED_SIZE).addPreferredGap(LayoutStyle.f_ComponentPlacement.f_RELATED).addComponent(Me.f_removeJPanel, GroupLayout.f_DEFAULT_SIZE, 56, JShort.f_MAX_VALUE)).addComponent(Me.f_newActionScriptInputJPanel, GroupLayout.f_DEFAULT_SIZE, 229, JShort.f_MAX_VALUE).addComponent(Me.f_newActionScriptConditionJPanel, GroupLayout.f_DEFAULT_SIZE, 229, JShort.f_MAX_VALUE).addComponent(Me.f_childActionScriptConditionJPanel, GroupLayout.f_DEFAULT_SIZE, GroupLayout.f_DEFAULT_SIZE, JShort.f_MAX_VALUE))
        layout_.setVerticalGroup(layout_.createParallelGroup(GroupLayout.f_Alignment.f_LEADING).addGroup(layout_.createSequentialGroup().addGroup(layout_.createParallelGroup(GroupLayout.f_Alignment.f_LEADING).addComponent(Me.f_scriptItemJPanel, GroupLayout.f_DEFAULT_SIZE, 31, JShort.f_MAX_VALUE).addComponent(Me.f_removeJPanel, GroupLayout.f_Alignment.f_TRAILING, GroupLayout.f_DEFAULT_SIZE, 31, JShort.f_MAX_VALUE)).addPreferredGap(LayoutStyle.f_ComponentPlacement.f_RELATED).addComponent(Me.f_childActionScriptConditionJPanel, GroupLayout.f_PREFERRED_SIZE, GroupLayout.f_DEFAULT_SIZE, GroupLayout.f_PREFERRED_SIZE).addPreferredGap(LayoutStyle.f_ComponentPlacement.f_RELATED).addComponent(Me.f_newActionScriptConditionJPanel, GroupLayout.f_PREFERRED_SIZE, 28, GroupLayout.f_PREFERRED_SIZE).addPreferredGap(LayoutStyle.f_ComponentPlacement.f_RELATED).addComponent(Me.f_newActionScriptInputJPanel, GroupLayout.f_PREFERRED_SIZE, 30, GroupLayout.f_PREFERRED_SIZE)))
        End Sub
    End Class

End Namespace

