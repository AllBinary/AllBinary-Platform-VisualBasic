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

    Public Class MouseActionScriptInputJPanel
        Inherits JPanel
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_mouseActionScriptInputInterface As MouseActionScriptInputInterface
        Public f_button1JCheckBox As JCheckBox
        Public f_button2JCheckBox As JCheckBox
        Public f_inputAutomationTypeJComboBox As JComboBox
        Public f_inputTypeJLabel As JLabel
        Public f_jLabel1 As JLabel
        Public f_jLabel2 As JLabel
        Public f_jLabel3 As JLabel
        Public f_jLabel4 As JLabel
        Public f_jLabel5 As JLabel
        Public f_jLabel6 As JLabel
        Public f_mouseActionJButton As JButton
        Public f_mouseActionJDialog As JDialog
        Public f_mouseDelayJTextField As JTextField
        Public f_mouseXJTextField As JTextField
        Public f_mouseYJTextField As JTextField
        Public f_okJButton As JButton
        Public f_titleJLabel As JLabel

        Private Sub jfields_MouseActionScriptInputJPanel()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
        End Sub
    

        Public Sub New(ByVal mouseActionScriptInputInterface_ As MouseActionScriptInputInterface)
            Me.jfields_MouseActionScriptInputJPanel()
        Me.f_logUtil.putF(JR.str(CommonLabels.getInstance().f_START) & JR.str(mouseActionScriptInputInterface_), Me, Me.f_commonStrings.f_CONSTRUCTOR)
        Me.initComponents()
        Me.f_mouseActionScriptInputInterface = mouseActionScriptInputInterface_
        Dim defaultComboBoxModel As DefaultComboBoxModel = New DefaultComboBoxModel()
        defaultComboBoxModel.addElement(TempInputRobotNames.f_LOW_NAME)
        defaultComboBoxModel.addElement(TempInputRobotNames.f_SYS_NAME)
        defaultComboBoxModel.addElement(InputRobot.f_NAME)
        Me.f_inputAutomationTypeJComboBox.setModel(defaultComboBoxModel)
        Me.[set]()
        End Sub
    

        Public Overloads Sub [set]()
        Dim inputTypeComboBoxModel As ComboBoxModel = Me.f_inputAutomationTypeJComboBox.getModel()
        inputTypeComboBoxModel.setSelectedItem(Me.f_mouseActionScriptInputInterface.getInputRobotInterface().getName())
        If (Me.f_mouseActionScriptInputInterface.getButtonClicks() And InputEvent.f_BUTTON1_MASK) <> 0 Then
            Me.f_button1JCheckBox.setSelected(True)
        Else
            Me.f_button1JCheckBox.setSelected(False)
        End If
        If (Me.f_mouseActionScriptInputInterface.getButtonClicks() And InputEvent.f_BUTTON2_MASK) <> 0 Then
            Me.f_button2JCheckBox.setSelected(True)
        Else
            Me.f_button2JCheckBox.setSelected(False)
        End If
        Me.f_mouseDelayJTextField.setText(JInteger.toString(Me.f_mouseActionScriptInputInterface.getTime()))
        Me.f_mouseXJTextField.setText(JInteger.toString(Me.f_mouseActionScriptInputInterface.getPoint().f_x))
        Me.f_mouseYJTextField.setText(JInteger.toString(Me.f_mouseActionScriptInputInterface.getPoint().f_y))
        Me.f_mouseActionScriptInputInterface.log()
        End Sub
    

        Public Overloads Sub updateInputType()
        Dim comboBoxModel As ComboBoxModel = Me.f_inputAutomationTypeJComboBox.getModel()
        Dim selectedItem As String = CType(comboBoxModel.getSelectedItem(), String)
        If Not (StringValidationUtil.getInstance().isEmpty(selectedItem)) Then
            Me.f_mouseActionScriptInputInterface.setInputRobotInterface(InputRobotFactory.getInstance().[get](selectedItem))
        End If
        End Sub
    

        Public Overloads Sub update()
        Me.updateInputType()
        Me.f_mouseActionScriptInputInterface.setTime(JInteger.valueOf(Me.f_mouseDelayJTextField.getText()))
        Me.f_logUtil.putF("Button State: " & JR.str(Me.f_mouseActionScriptInputInterface.getButtonClicks()), Me, "update")
        If Me.f_button1JCheckBox.isSelected() Then
            If (Me.f_mouseActionScriptInputInterface.getButtonClicks() And InputEvent.f_BUTTON1_MASK) = 0 Then
                Me.f_mouseActionScriptInputInterface.setButtonClicks(Me.f_mouseActionScriptInputInterface.getButtonClicks() Or InputEvent.f_BUTTON1_MASK)
                Me.f_logUtil.putF("Button 1 Selected: " & JR.str(Me.f_mouseActionScriptInputInterface.getButtonClicks()), Me, "update")
            End If
        Else
            If (Me.f_mouseActionScriptInputInterface.getButtonClicks() And InputEvent.f_BUTTON1_MASK) <> 0 Then
                Me.f_mouseActionScriptInputInterface.setButtonClicks(Me.f_mouseActionScriptInputInterface.getButtonClicks() Xor InputEvent.f_BUTTON1_MASK)
                Me.f_logUtil.putF("Button 1 Deselected: " & JR.str(Me.f_mouseActionScriptInputInterface.getButtonClicks()), Me, "update")
            End If
        End If
        If Me.f_button2JCheckBox.isSelected() Then
            If (Me.f_mouseActionScriptInputInterface.getButtonClicks() And InputEvent.f_BUTTON2_MASK) = 0 Then
                Me.f_mouseActionScriptInputInterface.setButtonClicks(Me.f_mouseActionScriptInputInterface.getButtonClicks() Or InputEvent.f_BUTTON2_MASK)
                Me.f_logUtil.putF("Button 2 Selected: " & JR.str(Me.f_mouseActionScriptInputInterface.getButtonClicks()), Me, "update")
            End If
        Else
            If (Me.f_mouseActionScriptInputInterface.getButtonClicks() And InputEvent.f_BUTTON2_MASK) <> 0 Then
                Me.f_mouseActionScriptInputInterface.setButtonClicks(Me.f_mouseActionScriptInputInterface.getButtonClicks() Xor InputEvent.f_BUTTON2_MASK)
                Me.f_logUtil.putF("Button 2 Deselected: " & JR.str(Me.f_mouseActionScriptInputInterface.getButtonClicks()), Me, "update")
            End If
        End If
        Dim mouseXString As String = Me.f_mouseXJTextField.getText()
        If (Not (StringValidationUtil.getInstance().isEmpty(mouseXString))) AndAlso StringValidationUtil.getInstance().isNumber(mouseXString) Then
            Me.f_mouseActionScriptInputInterface.getPoint().f_x = JInteger.parseInt(mouseXString)
        End If
        Dim mouseYString As String = Me.f_mouseYJTextField.getText()
        If (Not (StringValidationUtil.getInstance().isEmpty(mouseYString))) AndAlso StringValidationUtil.getInstance().isNumber(mouseYString) Then
            Me.f_mouseActionScriptInputInterface.getPoint().f_y = JInteger.parseInt(mouseYString)
        End If
        Me.f_mouseActionScriptInputInterface.log()
        End Sub
    

        Public Overridable Overloads Function getMouseActionJDialog() As JDialog
        Return Me.f_mouseActionJDialog
        End Function
    

        Public Overridable Overloads Sub setMouseActionJDialog(ByVal mouseActionJDialog As JDialog)
        Me.f_mouseActionJDialog = mouseActionJDialog
        End Sub
    

        Public Overloads Sub initComponents()
        Me.f_mouseActionJDialog = New JDialog()
        Me.f_titleJLabel = New JLabel()
        Me.f_okJButton = New JButton()
        Me.f_jLabel2 = New JLabel()
        Me.f_jLabel3 = New JLabel()
        Me.f_button1JCheckBox = New JCheckBox()
        Me.f_button2JCheckBox = New JCheckBox()
        Me.f_jLabel4 = New JLabel()
        Me.f_mouseXJTextField = New JTextField()
        Me.f_jLabel5 = New JLabel()
        Me.f_mouseYJTextField = New JTextField()
        Me.f_inputTypeJLabel = New JLabel()
        Me.f_inputAutomationTypeJComboBox = New JComboBox()
        Me.f_jLabel6 = New JLabel()
        Me.f_mouseDelayJTextField = New JTextField()
        Me.f_mouseActionJButton = New JButton()
        Me.f_jLabel1 = New JLabel()
        Me.f_mouseActionJDialog.setMinimumSize(New Dimension(275, 185))
        Me.f_titleJLabel.setText("Mouse Input Options")
        Me.f_okJButton.setText("OK")
        Me.f_okJButton.addActionListener(New MouseActionScriptInputJPanel_jAnon1(Me))
        Me.f_jLabel2.setText("Buttons:")
        Me.f_jLabel3.setText("Move To:")
        Me.f_button1JCheckBox.setText(CommonPhoneStrings.getInstance().f_ONE)
        Me.f_button1JCheckBox.setBorder(BorderFactory.createEmptyBorder(0, 0, 0, 0))
        Me.f_button1JCheckBox.setMargin(New Insets(0, 0, 0, 0))
        Me.f_button2JCheckBox.setText(CommonPhoneStrings.getInstance().f_TWO)
        Me.f_button2JCheckBox.setBorder(BorderFactory.createEmptyBorder(0, 0, 0, 0))
        Me.f_button2JCheckBox.setMargin(New Insets(0, 0, 0, 0))
        Me.f_button2JCheckBox.addActionListener(New MouseActionScriptInputJPanel_jAnon2(Me))
        Me.f_jLabel4.setText("x:")
        Me.f_mouseXJTextField.setText(CommonPhoneStrings.getInstance().f_ZERO)
        Me.f_jLabel5.setText("y:")
        Me.f_mouseYJTextField.setText(CommonPhoneStrings.getInstance().f_ZERO)
        Me.f_inputTypeJLabel.setText("Input Type:")
        Me.f_jLabel6.setText("Delay:")
        Me.f_mouseDelayJTextField.setText("100")
        Dim mouseActionJDialogLayout As GroupLayout = New GroupLayout(Me.f_mouseActionJDialog.getContentPane())
        Me.f_mouseActionJDialog.getContentPane().setLayout(mouseActionJDialogLayout)
        mouseActionJDialogLayout.setHorizontalGroup(mouseActionJDialogLayout.createParallelGroup(GroupLayout.f_Alignment.f_LEADING).addGroup(mouseActionJDialogLayout.createSequentialGroup().addContainerGap().addGroup(mouseActionJDialogLayout.createParallelGroup(GroupLayout.f_Alignment.f_LEADING).addComponent(Me.f_inputTypeJLabel).addGroup(GroupLayout.f_Alignment.f_TRAILING, mouseActionJDialogLayout.createSequentialGroup().addGroup(mouseActionJDialogLayout.createParallelGroup(GroupLayout.f_Alignment.f_LEADING).addGroup(GroupLayout.f_Alignment.f_TRAILING, mouseActionJDialogLayout.createSequentialGroup().addComponent(Me.f_jLabel2).addGap(25, 25, 25)).addGroup(mouseActionJDialogLayout.createSequentialGroup().addGroup(mouseActionJDialogLayout.createParallelGroup(GroupLayout.f_Alignment.f_LEADING).addComponent(Me.f_jLabel3).addComponent(Me.f_jLabel6)).addPreferredGap(LayoutStyle.f_ComponentPlacement.f_RELATED))).addGroup(mouseActionJDialogLayout.createParallelGroup(GroupLayout.f_Alignment.f_LEADING).addComponent(Me.f_mouseDelayJTextField, GroupLayout.f_Alignment.f_TRAILING, GroupLayout.f_DEFAULT_SIZE, 154, JShort.f_MAX_VALUE).addGroup(mouseActionJDialogLayout.createSequentialGroup().addComponent(Me.f_titleJLabel).addGap(45, 45, 45)).addGroup(GroupLayout.f_Alignment.f_TRAILING, mouseActionJDialogLayout.createSequentialGroup().addPreferredGap(LayoutStyle.f_ComponentPlacement.f_RELATED).addComponent(Me.f_inputAutomationTypeJComboBox, 0, 154, JShort.f_MAX_VALUE)).addGroup(mouseActionJDialogLayout.createSequentialGroup().addComponent(Me.f_button1JCheckBox).addPreferredGap(LayoutStyle.f_ComponentPlacement.f_RELATED).addComponent(Me.f_button2JCheckBox)).addGroup(mouseActionJDialogLayout.createSequentialGroup().addGroup(mouseActionJDialogLayout.createParallelGroup(GroupLayout.f_Alignment.f_TRAILING).addGroup(mouseActionJDialogLayout.createSequentialGroup().addPreferredGap(LayoutStyle.f_ComponentPlacement.f_RELATED).addComponent(Me.f_okJButton)).addGroup(mouseActionJDialogLayout.createSequentialGroup().addComponent(Me.f_jLabel4).addPreferredGap(LayoutStyle.f_ComponentPlacement.f_RELATED, 5, JShort.f_MAX_VALUE).addComponent(Me.f_mouseXJTextField, GroupLayout.f_PREFERRED_SIZE, 59, GroupLayout.f_PREFERRED_SIZE))).addPreferredGap(LayoutStyle.f_ComponentPlacement.f_RELATED).addComponent(Me.f_jLabel5).addPreferredGap(LayoutStyle.f_ComponentPlacement.f_RELATED).addComponent(Me.f_mouseYJTextField, GroupLayout.f_DEFAULT_SIZE, 62, JShort.f_MAX_VALUE))))).addContainerGap()))
        mouseActionJDialogLayout.setVerticalGroup(mouseActionJDialogLayout.createParallelGroup(GroupLayout.f_Alignment.f_LEADING).addGroup(mouseActionJDialogLayout.createSequentialGroup().addComponent(Me.f_titleJLabel).addPreferredGap(LayoutStyle.f_ComponentPlacement.f_RELATED).addGroup(mouseActionJDialogLayout.createParallelGroup(GroupLayout.f_Alignment.f_BASELINE).addComponent(Me.f_inputTypeJLabel).addComponent(Me.f_inputAutomationTypeJComboBox, GroupLayout.f_PREFERRED_SIZE, GroupLayout.f_DEFAULT_SIZE, GroupLayout.f_PREFERRED_SIZE)).addPreferredGap(LayoutStyle.f_ComponentPlacement.f_RELATED).addGroup(mouseActionJDialogLayout.createParallelGroup(GroupLayout.f_Alignment.f_LEADING).addComponent(Me.f_jLabel2, GroupLayout.f_PREFERRED_SIZE, 15, GroupLayout.f_PREFERRED_SIZE).addGroup(mouseActionJDialogLayout.createParallelGroup(GroupLayout.f_Alignment.f_BASELINE).addComponent(Me.f_button1JCheckBox).addComponent(Me.f_button2JCheckBox))).addPreferredGap(LayoutStyle.f_ComponentPlacement.f_RELATED).addGroup(mouseActionJDialogLayout.createParallelGroup(GroupLayout.f_Alignment.f_BASELINE).addComponent(Me.f_jLabel6).addComponent(Me.f_mouseDelayJTextField, GroupLayout.f_PREFERRED_SIZE, GroupLayout.f_DEFAULT_SIZE, GroupLayout.f_PREFERRED_SIZE)).addPreferredGap(LayoutStyle.f_ComponentPlacement.f_RELATED).addGroup(mouseActionJDialogLayout.createParallelGroup(GroupLayout.f_Alignment.f_BASELINE).addComponent(Me.f_jLabel3).addComponent(Me.f_jLabel4).addComponent(Me.f_jLabel5).addComponent(Me.f_mouseYJTextField, GroupLayout.f_PREFERRED_SIZE, GroupLayout.f_DEFAULT_SIZE, GroupLayout.f_PREFERRED_SIZE).addComponent(Me.f_mouseXJTextField, GroupLayout.f_PREFERRED_SIZE, GroupLayout.f_DEFAULT_SIZE, GroupLayout.f_PREFERRED_SIZE)).addPreferredGap(LayoutStyle.f_ComponentPlacement.f_RELATED, GroupLayout.f_DEFAULT_SIZE, JShort.f_MAX_VALUE).addComponent(Me.f_okJButton).addContainerGap()))
        Me.setMinimumSize(New Dimension(100, 0))
        Me.f_mouseActionJButton.setText("Edit")
        Me.f_mouseActionJButton.addActionListener(New MouseActionScriptInputJPanel_jAnon3(Me))
        Me.f_jLabel1.setText("Mouse:")
        Dim layout_ As GroupLayout = New GroupLayout(Me)
        Me.setLayout(layout_)
        layout_.setHorizontalGroup(layout_.createParallelGroup(GroupLayout.f_Alignment.f_LEADING).addGroup(layout_.createSequentialGroup().addComponent(Me.f_jLabel1).addPreferredGap(LayoutStyle.f_ComponentPlacement.f_RELATED, 36, JShort.f_MAX_VALUE).addComponent(Me.f_mouseActionJButton)))
        layout_.setVerticalGroup(layout_.createParallelGroup(GroupLayout.f_Alignment.f_LEADING).addGroup(layout_.createParallelGroup(GroupLayout.f_Alignment.f_BASELINE).addComponent(Me.f_jLabel1).addComponent(Me.f_mouseActionJButton)))
        End Sub
    

        Public Overloads Sub button2JCheckBoxActionPerformed(ByVal evt As ActionEvent)
        End Sub
    

        Public Overloads Sub okJButtonActionPerformed(ByVal evt As ActionEvent)
        Try
            Me.update()
            Me.getMouseActionJDialog().setVisible(False)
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
    

        Public Overloads Sub mouseActionJButtonActionPerformed(ByVal evt As ActionEvent)
        Me.getMouseActionJDialog().setVisible(True)
        End Sub
    End Class

    Public Class MouseActionScriptInputJPanel_jAnon1
        Inherits ActionListener
        Public jouter As MouseActionScriptInputJPanel

        Public Sub New(ByVal jouter As MouseActionScriptInputJPanel)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Sub actionPerformed(ByVal evt As ActionEvent)
                Me.jouter.okJButtonActionPerformed(evt)
        End Sub
    End Class

    Public Class MouseActionScriptInputJPanel_jAnon2
        Inherits ActionListener
        Public jouter As MouseActionScriptInputJPanel

        Public Sub New(ByVal jouter As MouseActionScriptInputJPanel)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Sub actionPerformed(ByVal evt As ActionEvent)
                Me.jouter.button2JCheckBoxActionPerformed(evt)
        End Sub
    End Class

    Public Class MouseActionScriptInputJPanel_jAnon3
        Inherits ActionListener
        Public jouter As MouseActionScriptInputJPanel

        Public Sub New(ByVal jouter As MouseActionScriptInputJPanel)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Sub actionPerformed(ByVal evt As ActionEvent)
                Me.jouter.mouseActionJButtonActionPerformed(evt)
        End Sub
    End Class

End Namespace

