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

    Public Class TimeIntervalActionScriptConditionJPanel
        Inherits JPanel
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_timeIntervalActionScriptConditionInterface As TimeIntervalActionScriptConditionInterface
        Public f_jLabel1 As JLabel
        Public f_jLabel2 As JLabel
        Public f_okJButton As JButton
        Public f_timeIntervalActionJButton As JButton
        Public f_timeIntervalActionJDialog As JDialog
        Public f_timeIntervalJTextField As JTextField
        Public f_titleJLabel As JLabel

        Private Sub jfields_TimeIntervalActionScriptConditionJPanel()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
        End Sub
    

        Public Sub New(ByVal timeIntervalActionScriptConditionInterface_ As TimeIntervalActionScriptConditionInterface)
            Me.jfields_TimeIntervalActionScriptConditionJPanel()
        Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, Me.f_commonStrings.f_CONSTRUCTOR)
        Me.initComponents()
        Me.f_timeIntervalActionScriptConditionInterface = timeIntervalActionScriptConditionInterface_
        Me.[set]()
        End Sub
    

        Public Overloads Sub [set]()
        Me.getTimeIntervalJTextField().setText(JInteger.toString(Me.f_timeIntervalActionScriptConditionInterface.getTimeDelayHelper().f_delay))
        Me.f_timeIntervalActionScriptConditionInterface.log()
        End Sub
    

        Public Overloads Sub update()
        Me.f_timeIntervalActionScriptConditionInterface.getTimeDelayHelper().f_delay = JInteger.valueOf(Me.getTimeIntervalJTextField().getText())
        Me.f_timeIntervalActionScriptConditionInterface.log()
        End Sub
    

        Public Overridable Overloads Function getTimeIntervalJTextField() As JTextField
        Return Me.f_timeIntervalJTextField
        End Function
    

        Public Overridable Overloads Sub setTimeIntervalJTextField(ByVal timeIntervalJTextField As JTextField)
        Me.f_timeIntervalJTextField = timeIntervalJTextField
        End Sub
    

        Public Overridable Overloads Function getTimeIntervalActionJDialog() As JDialog
        Return Me.f_timeIntervalActionJDialog
        End Function
    

        Public Overridable Overloads Sub setTimeIntervalActionJDialog(ByVal timeIntervalActionJDialog As JDialog)
        Me.f_timeIntervalActionJDialog = timeIntervalActionJDialog
        End Sub
    

        Public Overloads Sub initComponents()
        Me.f_timeIntervalActionJDialog = New JDialog()
        Me.f_titleJLabel = New JLabel()
        Me.f_okJButton = New JButton()
        Me.f_jLabel2 = New JLabel()
        Me.f_timeIntervalJTextField = New JTextField()
        Me.f_timeIntervalActionJButton = New JButton()
        Me.f_jLabel1 = New JLabel()
        Me.f_timeIntervalActionJDialog.setMinimumSize(New Dimension(250, 150))
        Me.f_titleJLabel.setText("Time Interval Condition Options")
        Me.f_okJButton.setText("OK")
        Me.f_okJButton.addActionListener(New TimeIntervalActionScriptConditionJPanel_jAnon1(Me))
        Me.f_jLabel2.setText("Time (ms):")
        Dim timeIntervalActionJDialogLayout As GroupLayout = New GroupLayout(Me.f_timeIntervalActionJDialog.getContentPane())
        Me.f_timeIntervalActionJDialog.getContentPane().setLayout(timeIntervalActionJDialogLayout)
        timeIntervalActionJDialogLayout.setHorizontalGroup(timeIntervalActionJDialogLayout.createParallelGroup(GroupLayout.f_Alignment.f_LEADING).addGroup(timeIntervalActionJDialogLayout.createSequentialGroup().addGroup(timeIntervalActionJDialogLayout.createParallelGroup(GroupLayout.f_Alignment.f_TRAILING).addGroup(GroupLayout.f_Alignment.f_LEADING, timeIntervalActionJDialogLayout.createSequentialGroup().addGap(82, 82, 82).addComponent(Me.f_okJButton)).addGroup(GroupLayout.f_Alignment.f_LEADING, timeIntervalActionJDialogLayout.createSequentialGroup().addGap(32, 32, 32).addGroup(timeIntervalActionJDialogLayout.createParallelGroup(GroupLayout.f_Alignment.f_LEADING).addGroup(timeIntervalActionJDialogLayout.createSequentialGroup().addComponent(Me.f_jLabel2).addGap(16, 16, 16).addComponent(Me.f_timeIntervalJTextField, GroupLayout.f_DEFAULT_SIZE, 85, JShort.f_MAX_VALUE)).addComponent(Me.f_titleJLabel)))).addContainerGap(36, JShort.f_MAX_VALUE)))
        timeIntervalActionJDialogLayout.setVerticalGroup(timeIntervalActionJDialogLayout.createParallelGroup(GroupLayout.f_Alignment.f_LEADING).addGroup(timeIntervalActionJDialogLayout.createSequentialGroup().addContainerGap().addComponent(Me.f_titleJLabel).addGap(20, 20, 20).addGroup(timeIntervalActionJDialogLayout.createParallelGroup(GroupLayout.f_Alignment.f_BASELINE).addComponent(Me.f_jLabel2).addComponent(Me.f_timeIntervalJTextField, GroupLayout.f_PREFERRED_SIZE, GroupLayout.f_DEFAULT_SIZE, GroupLayout.f_PREFERRED_SIZE)).addGap(15, 15, 15).addComponent(Me.f_okJButton).addContainerGap()))
        Me.setMinimumSize(New Dimension(100, 0))
        Me.f_timeIntervalActionJButton.setText("Edit")
        Me.f_timeIntervalActionJButton.addActionListener(New TimeIntervalActionScriptConditionJPanel_jAnon2(Me))
        Me.f_jLabel1.setText("Time Interval:")
        Dim layout_ As GroupLayout = New GroupLayout(Me)
        Me.setLayout(layout_)
        layout_.setHorizontalGroup(layout_.createParallelGroup(GroupLayout.f_Alignment.f_LEADING).addGroup(layout_.createSequentialGroup().addComponent(Me.f_jLabel1).addPreferredGap(LayoutStyle.f_ComponentPlacement.f_RELATED, GroupLayout.f_DEFAULT_SIZE, JShort.f_MAX_VALUE).addComponent(Me.f_timeIntervalActionJButton)))
        layout_.setVerticalGroup(layout_.createParallelGroup(GroupLayout.f_Alignment.f_LEADING).addGroup(layout_.createParallelGroup(GroupLayout.f_Alignment.f_BASELINE).addComponent(Me.f_jLabel1).addComponent(Me.f_timeIntervalActionJButton)))
        End Sub
    

        Public Overloads Sub okJButtonActionPerformed(ByVal evt As ActionEvent)
        Me.update()
        Me.getTimeIntervalActionJDialog().setVisible(False)
        End Sub
    

        Public Overloads Sub timeIntervalActionJButtonActionPerformed(ByVal evt As ActionEvent)
        Me.getTimeIntervalActionJDialog().setVisible(True)
        End Sub
    End Class

    Public Class TimeIntervalActionScriptConditionJPanel_jAnon1
        Inherits ActionListener
        Public jouter As TimeIntervalActionScriptConditionJPanel

        Public Sub New(ByVal jouter As TimeIntervalActionScriptConditionJPanel)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Sub actionPerformed(ByVal evt As ActionEvent)
                Me.jouter.okJButtonActionPerformed(evt)
        End Sub
    End Class

    Public Class TimeIntervalActionScriptConditionJPanel_jAnon2
        Inherits ActionListener
        Public jouter As TimeIntervalActionScriptConditionJPanel

        Public Sub New(ByVal jouter As TimeIntervalActionScriptConditionJPanel)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Sub actionPerformed(ByVal evt As ActionEvent)
                Me.jouter.timeIntervalActionJButtonActionPerformed(evt)
        End Sub
    End Class

End Namespace

