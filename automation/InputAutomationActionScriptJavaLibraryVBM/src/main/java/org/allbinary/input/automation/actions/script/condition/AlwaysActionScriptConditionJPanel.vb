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

    Public Class AlwaysActionScriptConditionJPanel
        Inherits JPanel
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_alwaysActionScriptConditionInterface As AlwaysActionScriptConditionInterface
        Public f_alwaysActionJButton As JButton
        Public f_alwaysActionJDialog As JDialog
        Public f_alwaysJComboBox As JComboBox
        Public f_jLabel1 As JLabel
        Public f_jLabel2 As JLabel
        Public f_okJButton As JButton
        Public f_titleJLabel As JLabel

        Private Sub jfields_AlwaysActionScriptConditionJPanel()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
        End Sub
    

        Public Sub New(ByVal alwaysActionScriptConditionInterface_ As AlwaysActionScriptConditionInterface)
            Me.jfields_AlwaysActionScriptConditionJPanel()
        Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, Me.f_commonStrings.f_CONSTRUCTOR)
        Me.initComponents()
        Me.f_alwaysActionScriptConditionInterface = alwaysActionScriptConditionInterface_
        Me.[set]()
        End Sub
    

        Public Overloads Sub [set]()
        If Me.f_alwaysActionScriptConditionInterface.isIsOn() Then
            Me.f_alwaysJComboBox.setSelectedIndex(0)
        Else
            Me.f_alwaysJComboBox.setSelectedIndex(1)
        End If
        Me.f_alwaysActionScriptConditionInterface.log()
        End Sub
    

        Public Overloads Sub update()
        If Me.f_alwaysJComboBox.getSelectedIndex() = 0 Then
            Me.f_alwaysActionScriptConditionInterface.setIsOn(True)
        Else
            Me.f_alwaysActionScriptConditionInterface.setIsOn(False)
        End If
        Me.f_alwaysActionScriptConditionInterface.log()
        End Sub
    

        Public Overridable Overloads Function getAlwaysActionJDialog() As JDialog
        Return Me.f_alwaysActionJDialog
        End Function
    

        Public Overridable Overloads Sub setAlwaysActionJDialog(ByVal alwaysActionJDialog As JDialog)
        Me.f_alwaysActionJDialog = alwaysActionJDialog
        End Sub
    

        Public Overloads Sub initComponents()
        Me.f_alwaysActionJDialog = New JDialog()
        Me.f_titleJLabel = New JLabel()
        Me.f_okJButton = New JButton()
        Me.f_jLabel2 = New JLabel()
        Me.f_alwaysJComboBox = New JComboBox()
        Me.f_alwaysActionJButton = New JButton()
        Me.f_jLabel1 = New JLabel()
        Me.f_alwaysActionJDialog.setMinimumSize(New Dimension(250, 150))
        Me.f_titleJLabel.setText("Always Condition Options")
        Me.f_okJButton.setText("OK")
        Me.f_okJButton.addActionListener(New AlwaysActionScriptConditionJPanel_jAnon1(Me))
        Me.f_jLabel2.setText("On:")
        Me.f_alwaysJComboBox.setModel(New DefaultComboBoxModel(New String() {"true", "false"}))
        Dim alwaysActionJDialogLayout As GroupLayout = New GroupLayout(Me.f_alwaysActionJDialog.getContentPane())
        Me.f_alwaysActionJDialog.getContentPane().setLayout(alwaysActionJDialogLayout)
        alwaysActionJDialogLayout.setHorizontalGroup(alwaysActionJDialogLayout.createParallelGroup(GroupLayout.f_Alignment.f_LEADING).addGroup(alwaysActionJDialogLayout.createSequentialGroup().addGroup(alwaysActionJDialogLayout.createParallelGroup(GroupLayout.f_Alignment.f_LEADING).addGroup(alwaysActionJDialogLayout.createSequentialGroup().addGap(47, 47, 47).addGroup(alwaysActionJDialogLayout.createParallelGroup(GroupLayout.f_Alignment.f_LEADING, False).addGroup(GroupLayout.f_Alignment.f_TRAILING, alwaysActionJDialogLayout.createSequentialGroup().addComponent(Me.f_jLabel2).addPreferredGap(LayoutStyle.f_ComponentPlacement.f_RELATED, GroupLayout.f_DEFAULT_SIZE, JShort.f_MAX_VALUE).addComponent(Me.f_alwaysJComboBox, GroupLayout.f_PREFERRED_SIZE, GroupLayout.f_DEFAULT_SIZE, GroupLayout.f_PREFERRED_SIZE)).addComponent(Me.f_titleJLabel))).addGroup(alwaysActionJDialogLayout.createSequentialGroup().addGap(79, 79, 79).addComponent(Me.f_okJButton))).addContainerGap(45, JShort.f_MAX_VALUE)))
        alwaysActionJDialogLayout.setVerticalGroup(alwaysActionJDialogLayout.createParallelGroup(GroupLayout.f_Alignment.f_LEADING).addGroup(alwaysActionJDialogLayout.createSequentialGroup().addContainerGap().addComponent(Me.f_titleJLabel).addGap(20, 20, 20).addGroup(alwaysActionJDialogLayout.createParallelGroup(GroupLayout.f_Alignment.f_BASELINE).addComponent(Me.f_alwaysJComboBox, GroupLayout.f_PREFERRED_SIZE, GroupLayout.f_DEFAULT_SIZE, GroupLayout.f_PREFERRED_SIZE).addComponent(Me.f_jLabel2)).addGap(15, 15, 15).addComponent(Me.f_okJButton).addContainerGap()))
        Me.setMinimumSize(New Dimension(100, 0))
        Me.f_alwaysActionJButton.setText("Edit")
        Me.f_alwaysActionJButton.addActionListener(New AlwaysActionScriptConditionJPanel_jAnon2(Me))
        Me.f_jLabel1.setText("Always:")
        Dim layout_ As GroupLayout = New GroupLayout(Me)
        Me.setLayout(layout_)
        layout_.setHorizontalGroup(layout_.createParallelGroup(GroupLayout.f_Alignment.f_LEADING).addGroup(layout_.createSequentialGroup().addComponent(Me.f_jLabel1).addPreferredGap(LayoutStyle.f_ComponentPlacement.f_RELATED, 33, JShort.f_MAX_VALUE).addComponent(Me.f_alwaysActionJButton)))
        layout_.setVerticalGroup(layout_.createParallelGroup(GroupLayout.f_Alignment.f_LEADING).addGroup(layout_.createParallelGroup(GroupLayout.f_Alignment.f_BASELINE).addComponent(Me.f_jLabel1).addComponent(Me.f_alwaysActionJButton)))
        End Sub
    

        Public Overloads Sub okJButtonActionPerformed(ByVal evt As ActionEvent)
        Me.update()
        Me.getAlwaysActionJDialog().setVisible(False)
        End Sub
    

        Public Overloads Sub alwaysActionJButtonActionPerformed(ByVal evt As ActionEvent)
        Me.getAlwaysActionJDialog().setVisible(True)
        End Sub
    End Class

    Public Class AlwaysActionScriptConditionJPanel_jAnon1
        Inherits ActionListener
        Public jouter As AlwaysActionScriptConditionJPanel

        Public Sub New(ByVal jouter As AlwaysActionScriptConditionJPanel)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Sub actionPerformed(ByVal evt As ActionEvent)
                Me.jouter.okJButtonActionPerformed(evt)
        End Sub
    End Class

    Public Class AlwaysActionScriptConditionJPanel_jAnon2
        Inherits ActionListener
        Public jouter As AlwaysActionScriptConditionJPanel

        Public Sub New(ByVal jouter As AlwaysActionScriptConditionJPanel)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Sub actionPerformed(ByVal evt As ActionEvent)
                Me.jouter.alwaysActionJButtonActionPerformed(evt)
        End Sub
    End Class

End Namespace

