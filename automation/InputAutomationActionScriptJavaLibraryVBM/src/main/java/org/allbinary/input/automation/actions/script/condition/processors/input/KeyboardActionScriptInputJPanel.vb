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

    Public Class KeyboardActionScriptInputJPanel
        Inherits JPanel
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_keyActionScriptInputInterface As KeyboardActionScriptInputInterface
        Public f_addKeyJLabel As JLabel
        Public f_delayBetweenJLabel As JLabel
        Public f_delayJTextField As JTextField
        Public f_holdTimeJLabel As JLabel
        Public f_inputAutomationTypeJComboBox As JComboBox
        Public f_inputTypeJLabel As JLabel
        Public f_jLabel1 As JLabel
        Public f_jPanel1 As JPanel
        Public f_keyActionJButton As JButton
        Public f_keyActionJDialog As JDialog
        Public f_keyIntegerJComboBox As JComboBox
        Public f_keyNameJComboBox As JComboBox
        Public f_normalJRadioButton As JRadioButton
        Public f_okJButton As JButton
        Public f_pressJRadioButton As JRadioButton
        Public f_releaseJRadioButton As JRadioButton
        Public f_sequenceJRadioButton As JRadioButton
        Public f_simultaneousJRadioButton As JRadioButton
        Public f_testJLabel As JLabel
        Public f_textJTextField As JTextField
        Public f_timeJTextField As JTextField
        Public f_titleJLabel As JLabel

        Private Sub jfields_KeyboardActionScriptInputJPanel()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
        End Sub
    

        Public Sub New(ByVal keyActionScriptInputInterface As KeyboardActionScriptInputInterface)
            Me.jfields_KeyboardActionScriptInputJPanel()
        Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, Me.f_commonStrings.f_CONSTRUCTOR)
        Me.initComponents()
        Me.f_keyActionScriptInputInterface = keyActionScriptInputInterface
        Dim defaultComboBoxModel As DefaultComboBoxModel = New DefaultComboBoxModel()
        defaultComboBoxModel.addElement(TempInputRobotNames.f_DX_NAME)
        defaultComboBoxModel.addElement(InputRobot.f_NAME)
        Me.f_inputAutomationTypeJComboBox.setModel(defaultComboBoxModel)
        Me.f_keyNameJComboBox.setModel(KeyNameDefaultComboBoxModelFactory.getInstance())
        Me.f_keyIntegerJComboBox.setModel(KeyCharDefaultComboBoxModelFactory.getInstance())
        If Me.f_keyActionScriptInputInterface.isNormal() Then
            Me.f_normalJRadioButton.setSelected(True)
            Me.f_pressJRadioButton.setSelected(False)
            Me.f_releaseJRadioButton.setSelected(False)
        ElseIf Me.f_keyActionScriptInputInterface.isPress() Then
            Me.f_normalJRadioButton.setSelected(False)
            Me.f_pressJRadioButton.setSelected(True)
            Me.f_releaseJRadioButton.setSelected(False)
        ElseIf Me.f_keyActionScriptInputInterface.isRelease() Then
            Me.f_normalJRadioButton.setSelected(False)
            Me.f_pressJRadioButton.setSelected(False)
            Me.f_releaseJRadioButton.setSelected(True)
        End If
        Me.[set]()
        End Sub
    

        Public Overloads Sub [set]()
        Dim inputTypeComboBoxModel As ComboBoxModel = Me.f_inputAutomationTypeJComboBox.getModel()
        inputTypeComboBoxModel.setSelectedItem(Me.f_keyActionScriptInputInterface.getInputRobotInterface().getName())
        Me.f_textJTextField.setText(Me.f_keyActionScriptInputInterface.getText())
        Me.f_delayJTextField.setText(JInteger.toString(Me.f_keyActionScriptInputInterface.getDelayBetweenKeys()))
        Me.f_timeJTextField.setText(JInteger.toString(Me.f_keyActionScriptInputInterface.getTime()))
        Me.f_keyActionScriptInputInterface.log()
        End Sub
    

        Public Overloads Sub updateInputType()
        Dim comboBoxModel As ComboBoxModel = Me.f_inputAutomationTypeJComboBox.getModel()
        Dim selectedItem As String = CType(comboBoxModel.getSelectedItem(), String)
        If Not (StringValidationUtil.getInstance().isEmpty(selectedItem)) Then
            Me.f_keyActionScriptInputInterface.setInputRobotInterface(InputRobotFactory.getInstance().[get](selectedItem))
        End If
        End Sub
    

        Public Overloads Function getSelectedKey() As Object
        Dim comboBoxModel As ComboBoxModel = Me.f_keyNameJComboBox.getModel()
        Dim selectedItem As String = CType(comboBoxModel.getSelectedItem(), String)
        If Not (StringValidationUtil.getInstance().isEmpty(selectedItem)) Then
            Return CObj(KeySingletonFactory.getHashtable().[get](selectedItem))
        End If
        Return Nothing
        End Function
    

        Public Overloads Sub updateKeys()
        Dim text As String = Me.f_textJTextField.getText()
        Me.f_keyActionScriptInputInterface.setText(text)
        End Sub
    

        Public Overloads Sub update()
        Me.updateInputType()
        Me.updateKeys()
        Me.f_keyActionScriptInputInterface.setTime(JInteger.valueOf(Me.f_timeJTextField.getText()).intValue())
        Me.f_keyActionScriptInputInterface.log()
        End Sub
    

        Public Overridable Overloads Function getKeyActionJDialog() As JDialog
        Return Me.f_keyActionJDialog
        End Function
    

        Public Overridable Overloads Sub setKeyActionJDialog(ByVal keyActionJDialog As JDialog)
        Me.f_keyActionJDialog = keyActionJDialog
        End Sub
    

        Public Overloads Sub initComponents()
        Me.f_keyActionJDialog = New JDialog()
        Me.f_titleJLabel = New JLabel()
        Me.f_addKeyJLabel = New JLabel()
        Me.f_keyNameJComboBox = New JComboBox()
        Me.f_timeJTextField = New JTextField()
        Me.f_holdTimeJLabel = New JLabel()
        Me.f_inputAutomationTypeJComboBox = New JComboBox()
        Me.f_inputTypeJLabel = New JLabel()
        Me.f_delayJTextField = New JTextField()
        Me.f_delayBetweenJLabel = New JLabel()
        Me.f_testJLabel = New JLabel()
        Me.f_textJTextField = New JTextField()
        Me.f_pressJRadioButton = New JRadioButton()
        Me.f_releaseJRadioButton = New JRadioButton()
        Me.f_normalJRadioButton = New JRadioButton()
        Me.f_simultaneousJRadioButton = New JRadioButton()
        Me.f_sequenceJRadioButton = New JRadioButton()
        Me.f_jPanel1 = New JPanel()
        Me.f_okJButton = New JButton()
        Me.f_keyIntegerJComboBox = New JComboBox()
        Me.f_keyActionJButton = New JButton()
        Me.f_jLabel1 = New JLabel()
        Me.f_keyActionJDialog.setMinimumSize(New Dimension(255, 280))
        Me.f_titleJLabel.setHorizontalAlignment(SwingConstants.f_CENTER)
        Me.f_titleJLabel.setText("Keyboard Input Options")
        Me.f_addKeyJLabel.setText("Add Key:")
        Me.f_keyNameJComboBox.addActionListener(New KeyboardActionScriptInputJPanel_jAnon1(Me))
        Me.f_timeJTextField.setText(CommonPhoneStrings.getInstance().f_ZERO)
        Me.f_holdTimeJLabel.setText("Hold Time (ms):")
        Me.f_inputTypeJLabel.setText("Input Type:")
        Me.f_delayJTextField.setText(CommonPhoneStrings.getInstance().f_ZERO)
        Me.f_delayBetweenJLabel.setText("Delay Between Keys (ms):")
        Me.f_testJLabel.setText("Text:")
        Me.f_textJTextField.setText(CommonPhoneStrings.getInstance().f_ZERO)
        Me.f_pressJRadioButton.setText("Press")
        Me.f_pressJRadioButton.setBorder(BorderFactory.createEmptyBorder(0, 0, 0, 0))
        Me.f_pressJRadioButton.setMargin(New Insets(0, 0, 0, 0))
        Me.f_pressJRadioButton.addActionListener(New KeyboardActionScriptInputJPanel_jAnon2(Me))
        Me.f_releaseJRadioButton.setText("Release")
        Me.f_releaseJRadioButton.setBorder(BorderFactory.createEmptyBorder(0, 0, 0, 0))
        Me.f_releaseJRadioButton.setMargin(New Insets(0, 0, 0, 0))
        Me.f_releaseJRadioButton.addActionListener(New KeyboardActionScriptInputJPanel_jAnon3(Me))
        Me.f_normalJRadioButton.setSelected(True)
        Me.f_normalJRadioButton.setText("Normal")
        Me.f_normalJRadioButton.setBorder(BorderFactory.createEmptyBorder(0, 0, 0, 0))
        Me.f_normalJRadioButton.setMargin(New Insets(0, 0, 0, 0))
        Me.f_normalJRadioButton.addActionListener(New KeyboardActionScriptInputJPanel_jAnon4(Me))
        Me.f_simultaneousJRadioButton.setSelected(True)
        Me.f_simultaneousJRadioButton.setText("Simultaneous")
        Me.f_simultaneousJRadioButton.setBorder(BorderFactory.createEmptyBorder(0, 0, 0, 0))
        Me.f_simultaneousJRadioButton.setMargin(New Insets(0, 0, 0, 0))
        Me.f_simultaneousJRadioButton.addActionListener(New KeyboardActionScriptInputJPanel_jAnon5(Me))
        Me.f_sequenceJRadioButton.setText("Sequence")
        Me.f_sequenceJRadioButton.setBorder(BorderFactory.createEmptyBorder(0, 0, 0, 0))
        Me.f_sequenceJRadioButton.setMargin(New Insets(0, 0, 0, 0))
        Me.f_sequenceJRadioButton.addActionListener(New KeyboardActionScriptInputJPanel_jAnon6(Me))
        Me.f_okJButton.setText("OK")
        Me.f_okJButton.setHorizontalTextPosition(SwingConstants.f_CENTER)
        Me.f_okJButton.addActionListener(New KeyboardActionScriptInputJPanel_jAnon7(Me))
        Me.f_jPanel1.add(Me.f_okJButton)
        Me.f_keyIntegerJComboBox.addActionListener(New KeyboardActionScriptInputJPanel_jAnon8(Me))
        Dim keyActionJDialogLayout As GroupLayout = New GroupLayout(Me.f_keyActionJDialog.getContentPane())
        Me.f_keyActionJDialog.getContentPane().setLayout(keyActionJDialogLayout)
        keyActionJDialogLayout.setHorizontalGroup(keyActionJDialogLayout.createParallelGroup(GroupLayout.f_Alignment.f_LEADING).addGroup(keyActionJDialogLayout.createSequentialGroup().addContainerGap().addGroup(keyActionJDialogLayout.createParallelGroup(GroupLayout.f_Alignment.f_LEADING).addGroup(keyActionJDialogLayout.createSequentialGroup().addGroup(keyActionJDialogLayout.createParallelGroup(GroupLayout.f_Alignment.f_LEADING, False).addComponent(Me.f_addKeyJLabel, GroupLayout.f_DEFAULT_SIZE, GroupLayout.f_DEFAULT_SIZE, JShort.f_MAX_VALUE).addComponent(Me.f_inputTypeJLabel, GroupLayout.f_DEFAULT_SIZE, GroupLayout.f_DEFAULT_SIZE, JShort.f_MAX_VALUE)).addPreferredGap(LayoutStyle.f_ComponentPlacement.f_RELATED).addGroup(keyActionJDialogLayout.createParallelGroup(GroupLayout.f_Alignment.f_TRAILING).addComponent(Me.f_inputAutomationTypeJComboBox, 0, 148, JShort.f_MAX_VALUE).addComponent(Me.f_textJTextField, GroupLayout.f_Alignment.f_LEADING, GroupLayout.f_DEFAULT_SIZE, 148, JShort.f_MAX_VALUE).addGroup(keyActionJDialogLayout.createSequentialGroup().addComponent(Me.f_keyNameJComboBox, 0, 101, JShort.f_MAX_VALUE).addPreferredGap(LayoutStyle.f_ComponentPlacement.f_RELATED).addComponent(Me.f_keyIntegerJComboBox, GroupLayout.f_PREFERRED_SIZE, 41, GroupLayout.f_PREFERRED_SIZE)))).addComponent(Me.f_testJLabel, GroupLayout.f_PREFERRED_SIZE, 60, GroupLayout.f_PREFERRED_SIZE).addGroup(keyActionJDialogLayout.createSequentialGroup().addComponent(Me.f_normalJRadioButton).addPreferredGap(LayoutStyle.f_ComponentPlacement.f_RELATED).addComponent(Me.f_pressJRadioButton).addPreferredGap(LayoutStyle.f_ComponentPlacement.f_RELATED).addComponent(Me.f_releaseJRadioButton).addPreferredGap(LayoutStyle.f_ComponentPlacement.f_RELATED, 48, GroupLayout.f_PREFERRED_SIZE)).addGroup(GroupLayout.f_Alignment.f_TRAILING, keyActionJDialogLayout.createSequentialGroup().addComponent(Me.f_holdTimeJLabel).addGap(22, 22, 22).addComponent(Me.f_timeJTextField, GroupLayout.f_DEFAULT_SIZE, 113, JShort.f_MAX_VALUE)).addGroup(keyActionJDialogLayout.createSequentialGroup().addComponent(Me.f_delayBetweenJLabel).addPreferredGap(LayoutStyle.f_ComponentPlacement.f_RELATED, 15, JShort.f_MAX_VALUE).addComponent(Me.f_delayJTextField, GroupLayout.f_PREFERRED_SIZE, 68, GroupLayout.f_PREFERRED_SIZE)).addGroup(keyActionJDialogLayout.createSequentialGroup().addComponent(Me.f_simultaneousJRadioButton).addPreferredGap(LayoutStyle.f_ComponentPlacement.f_RELATED).addComponent(Me.f_sequenceJRadioButton))).addContainerGap()).addComponent(Me.f_titleJLabel, GroupLayout.f_Alignment.f_TRAILING, GroupLayout.f_DEFAULT_SIZE, 229, JShort.f_MAX_VALUE).addComponent(Me.f_jPanel1, GroupLayout.f_DEFAULT_SIZE, 229, JShort.f_MAX_VALUE))
        keyActionJDialogLayout.setVerticalGroup(keyActionJDialogLayout.createParallelGroup(GroupLayout.f_Alignment.f_LEADING).addGroup(keyActionJDialogLayout.createSequentialGroup().addComponent(Me.f_titleJLabel).addPreferredGap(LayoutStyle.f_ComponentPlacement.f_RELATED).addGroup(keyActionJDialogLayout.createParallelGroup(GroupLayout.f_Alignment.f_BASELINE).addComponent(Me.f_inputTypeJLabel).addComponent(Me.f_inputAutomationTypeJComboBox, GroupLayout.f_PREFERRED_SIZE, GroupLayout.f_DEFAULT_SIZE, GroupLayout.f_PREFERRED_SIZE)).addPreferredGap(LayoutStyle.f_ComponentPlacement.f_RELATED).addGroup(keyActionJDialogLayout.createParallelGroup(GroupLayout.f_Alignment.f_BASELINE).addComponent(Me.f_addKeyJLabel).addComponent(Me.f_keyIntegerJComboBox, GroupLayout.f_PREFERRED_SIZE, GroupLayout.f_DEFAULT_SIZE, GroupLayout.f_PREFERRED_SIZE).addComponent(Me.f_keyNameJComboBox, GroupLayout.f_PREFERRED_SIZE, GroupLayout.f_DEFAULT_SIZE, GroupLayout.f_PREFERRED_SIZE)).addPreferredGap(LayoutStyle.f_ComponentPlacement.f_RELATED).addGroup(keyActionJDialogLayout.createParallelGroup(GroupLayout.f_Alignment.f_BASELINE).addComponent(Me.f_testJLabel).addComponent(Me.f_textJTextField, GroupLayout.f_PREFERRED_SIZE, GroupLayout.f_DEFAULT_SIZE, GroupLayout.f_PREFERRED_SIZE)).addPreferredGap(LayoutStyle.f_ComponentPlacement.f_RELATED).addGroup(keyActionJDialogLayout.createParallelGroup(GroupLayout.f_Alignment.f_BASELINE).addComponent(Me.f_pressJRadioButton).addComponent(Me.f_normalJRadioButton).addComponent(Me.f_releaseJRadioButton)).addPreferredGap(LayoutStyle.f_ComponentPlacement.f_RELATED).addGroup(keyActionJDialogLayout.createParallelGroup(GroupLayout.f_Alignment.f_BASELINE).addComponent(Me.f_holdTimeJLabel).addComponent(Me.f_timeJTextField, GroupLayout.f_PREFERRED_SIZE, GroupLayout.f_DEFAULT_SIZE, GroupLayout.f_PREFERRED_SIZE)).addPreferredGap(LayoutStyle.f_ComponentPlacement.f_RELATED).addGroup(keyActionJDialogLayout.createParallelGroup(GroupLayout.f_Alignment.f_BASELINE).addComponent(Me.f_delayBetweenJLabel).addComponent(Me.f_delayJTextField, GroupLayout.f_PREFERRED_SIZE, GroupLayout.f_DEFAULT_SIZE, GroupLayout.f_PREFERRED_SIZE)).addPreferredGap(LayoutStyle.f_ComponentPlacement.f_RELATED).addGroup(keyActionJDialogLayout.createParallelGroup(GroupLayout.f_Alignment.f_BASELINE).addComponent(Me.f_simultaneousJRadioButton).addComponent(Me.f_sequenceJRadioButton)).addPreferredGap(LayoutStyle.f_ComponentPlacement.f_RELATED).addComponent(Me.f_jPanel1, GroupLayout.f_PREFERRED_SIZE, GroupLayout.f_DEFAULT_SIZE, GroupLayout.f_PREFERRED_SIZE).addContainerGap()))
        Me.setMinimumSize(New Dimension(100, 0))
        Me.f_keyActionJButton.setText("Edit")
        Me.f_keyActionJButton.addActionListener(New KeyboardActionScriptInputJPanel_jAnon9(Me))
        Me.f_jLabel1.setText("Key:")
        Dim layout_ As GroupLayout = New GroupLayout(Me)
        Me.setLayout(layout_)
        layout_.setHorizontalGroup(layout_.createParallelGroup(GroupLayout.f_Alignment.f_LEADING).addGroup(layout_.createSequentialGroup().addComponent(Me.f_jLabel1).addPreferredGap(LayoutStyle.f_ComponentPlacement.f_RELATED, 49, JShort.f_MAX_VALUE).addComponent(Me.f_keyActionJButton)))
        layout_.setVerticalGroup(layout_.createParallelGroup(GroupLayout.f_Alignment.f_LEADING).addGroup(layout_.createParallelGroup(GroupLayout.f_Alignment.f_BASELINE).addComponent(Me.f_jLabel1).addComponent(Me.f_keyActionJButton)))
        End Sub
    

        Public Overloads Sub prependText(ByVal integer_ As Object)
        If integer_ IsNot Nothing Then
            Dim newKey As String = "&#" & JR.str(JR.toString(integer_)) & ";"
            Me.f_textJTextField.setText(JR.str(newKey) & JR.str(Me.f_textJTextField.getText()))
        End If
        End Sub
    

        Public Overloads Sub keyIntegerJComboBoxActionPerformed(ByVal evt As ActionEvent)
        Me.f_keyIntegerJComboBox.getSelectedIndex()
        Me.f_keyNameJComboBox.setSelectedIndex(Me.f_keyIntegerJComboBox.getSelectedIndex())
        End Sub
    

        Public Overloads Sub sequenceJRadioButtonActionPerformed(ByVal evt As ActionEvent)
        If Me.f_sequenceJRadioButton.isSelected() Then
            Me.f_delayJTextField.setText(CommonPhoneStrings.getInstance().f_ONE)
            Me.f_simultaneousJRadioButton.setSelected(False)
        End If
        End Sub
    

        Public Overloads Sub simultaneousJRadioButtonActionPerformed(ByVal evt As ActionEvent)
        If Me.f_simultaneousJRadioButton.isSelected() Then
            Me.f_delayJTextField.setText(CommonPhoneStrings.getInstance().f_ZERO)
            Me.f_sequenceJRadioButton.setSelected(False)
        End If
        End Sub
    

        Public Overloads Sub keyNameJComboBoxActionPerformed(ByVal evt As ActionEvent)
        Dim integer_ As Object = Me.getSelectedKey()
        Me.prependText(integer_)
        Me.f_keyIntegerJComboBox.setSelectedIndex(Me.f_keyNameJComboBox.getSelectedIndex())
        End Sub
    

        Public Overloads Sub okJButtonActionPerformed(ByVal evt As ActionEvent)
        Try
            Me.update()
            Me.getKeyActionJDialog().setVisible(False)
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "okButtonActionPerformed", e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overloads Sub keyActionJButtonActionPerformed(ByVal evt As ActionEvent)
        Me.getKeyActionJDialog().setVisible(True)
        End Sub
    

        Public Overloads Sub normalJRadioButtonActionPerformed(ByVal evt As ActionEvent)
        If Me.f_normalJRadioButton.isSelected() Then
            Me.f_keyActionScriptInputInterface.setNormal()
            Me.f_pressJRadioButton.setSelected(False)
            Me.f_releaseJRadioButton.setSelected(False)
        End If
        End Sub
    

        Public Overloads Sub releaseJRadioButtonActionPerformed(ByVal evt As ActionEvent)
        If Me.f_releaseJRadioButton.isSelected() Then
            Me.f_keyActionScriptInputInterface.setRelease(True)
            Me.f_keyActionScriptInputInterface.setPress(False)
            Me.f_pressJRadioButton.setSelected(False)
            Me.f_normalJRadioButton.setSelected(False)
        End If
        End Sub
    

        Public Overloads Sub pressJRadioButtonActionPerformed(ByVal evt As ActionEvent)
        If Me.f_pressJRadioButton.isSelected() Then
            Me.f_keyActionScriptInputInterface.setPress(True)
            Me.f_keyActionScriptInputInterface.setRelease(False)
            Me.f_releaseJRadioButton.setSelected(False)
            Me.f_normalJRadioButton.setSelected(False)
        End If
        End Sub
    End Class

    Public Class KeyboardActionScriptInputJPanel_jAnon1
        Inherits ActionListener
        Public jouter As KeyboardActionScriptInputJPanel

        Public Sub New(ByVal jouter As KeyboardActionScriptInputJPanel)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Sub actionPerformed(ByVal evt As ActionEvent)
                Me.jouter.keyNameJComboBoxActionPerformed(evt)
        End Sub
    End Class

    Public Class KeyboardActionScriptInputJPanel_jAnon2
        Inherits ActionListener
        Public jouter As KeyboardActionScriptInputJPanel

        Public Sub New(ByVal jouter As KeyboardActionScriptInputJPanel)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Sub actionPerformed(ByVal evt As ActionEvent)
                Me.jouter.pressJRadioButtonActionPerformed(evt)
        End Sub
    End Class

    Public Class KeyboardActionScriptInputJPanel_jAnon3
        Inherits ActionListener
        Public jouter As KeyboardActionScriptInputJPanel

        Public Sub New(ByVal jouter As KeyboardActionScriptInputJPanel)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Sub actionPerformed(ByVal evt As ActionEvent)
                Me.jouter.releaseJRadioButtonActionPerformed(evt)
        End Sub
    End Class

    Public Class KeyboardActionScriptInputJPanel_jAnon4
        Inherits ActionListener
        Public jouter As KeyboardActionScriptInputJPanel

        Public Sub New(ByVal jouter As KeyboardActionScriptInputJPanel)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Sub actionPerformed(ByVal evt As ActionEvent)
                Me.jouter.normalJRadioButtonActionPerformed(evt)
        End Sub
    End Class

    Public Class KeyboardActionScriptInputJPanel_jAnon5
        Inherits ActionListener
        Public jouter As KeyboardActionScriptInputJPanel

        Public Sub New(ByVal jouter As KeyboardActionScriptInputJPanel)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Sub actionPerformed(ByVal evt As ActionEvent)
                Me.jouter.simultaneousJRadioButtonActionPerformed(evt)
        End Sub
    End Class

    Public Class KeyboardActionScriptInputJPanel_jAnon6
        Inherits ActionListener
        Public jouter As KeyboardActionScriptInputJPanel

        Public Sub New(ByVal jouter As KeyboardActionScriptInputJPanel)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Sub actionPerformed(ByVal evt As ActionEvent)
                Me.jouter.sequenceJRadioButtonActionPerformed(evt)
        End Sub
    End Class

    Public Class KeyboardActionScriptInputJPanel_jAnon7
        Inherits ActionListener
        Public jouter As KeyboardActionScriptInputJPanel

        Public Sub New(ByVal jouter As KeyboardActionScriptInputJPanel)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Sub actionPerformed(ByVal evt As ActionEvent)
                Me.jouter.okJButtonActionPerformed(evt)
        End Sub
    End Class

    Public Class KeyboardActionScriptInputJPanel_jAnon8
        Inherits ActionListener
        Public jouter As KeyboardActionScriptInputJPanel

        Public Sub New(ByVal jouter As KeyboardActionScriptInputJPanel)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Sub actionPerformed(ByVal evt As ActionEvent)
                Me.jouter.keyIntegerJComboBoxActionPerformed(evt)
        End Sub
    End Class

    Public Class KeyboardActionScriptInputJPanel_jAnon9
        Inherits ActionListener
        Public jouter As KeyboardActionScriptInputJPanel

        Public Sub New(ByVal jouter As KeyboardActionScriptInputJPanel)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Sub actionPerformed(ByVal evt As ActionEvent)
                Me.jouter.keyActionJButtonActionPerformed(evt)
        End Sub
    End Class

End Namespace

