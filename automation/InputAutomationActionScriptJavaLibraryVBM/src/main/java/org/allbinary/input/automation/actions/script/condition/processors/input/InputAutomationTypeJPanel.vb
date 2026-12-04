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

    Public Class InputAutomationTypeJPanel
        Inherits JPanel
        Public f_inputAutomationTypeJComboBox As JComboBox
        Public f_jLabel1 As JLabel
    

        Public Sub New()
        Me.initComponents()
        End Sub
    

        Public Overridable Overloads Function getInputAutomationTypeJComboBox() As JComboBox
        Return Me.f_inputAutomationTypeJComboBox
        End Function
    

        Public Overridable Overloads Sub setInputAutomationTypeJComboBox(ByVal inputAutomationTypeJComboBox As JComboBox)
        Me.f_inputAutomationTypeJComboBox = inputAutomationTypeJComboBox
        End Sub
    

        Public Overloads Sub initComponents()
        Me.f_inputAutomationTypeJComboBox = New JComboBox()
        Me.f_jLabel1 = New JLabel()
        Me.f_inputAutomationTypeJComboBox.setModel(New DefaultComboBoxModel(New String() {"DirectX", "DirectX 8", "Low Level", "Java Robot"}))
        Me.f_jLabel1.setText("Input Type:")
        Dim layout_ As GroupLayout = New GroupLayout(Me)
        Me.setLayout(layout_)
        layout_.setHorizontalGroup(layout_.createParallelGroup(GroupLayout.f_Alignment.f_LEADING).addGroup(layout_.createSequentialGroup().addComponent(Me.f_jLabel1).addPreferredGap(LayoutStyle.f_ComponentPlacement.f_RELATED).addComponent(Me.f_inputAutomationTypeJComboBox, 0, 98, JShort.f_MAX_VALUE)))
        layout_.setVerticalGroup(layout_.createParallelGroup(GroupLayout.f_Alignment.f_LEADING).addGroup(layout_.createParallelGroup(GroupLayout.f_Alignment.f_BASELINE).addComponent(Me.f_jLabel1).addComponent(Me.f_inputAutomationTypeJComboBox, GroupLayout.f_PREFERRED_SIZE, GroupLayout.f_DEFAULT_SIZE, GroupLayout.f_PREFERRED_SIZE)))
        End Sub
    End Class

End Namespace

