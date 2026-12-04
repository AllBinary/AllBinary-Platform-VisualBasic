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

    Public Class GenericModuleConfigurationJPanel
        Inherits JPanel
        Implements GenericModuleConfigurationInterface
        Public f_logUtil As LogUtil
        Public f_stringUtil As StringUtil
        Public f_commonStrings As CommonStrings
        Public f_genericProfiles As GenericProfiles
        Public f_selectedGenericProfile As GenericProfile
        Public f_blankGenericProfileActionsJPanel As JPanel
        Public f_buttonGroup2 As ButtonGroup
        Public f_captureComparisonJCheckBox As JCheckBox
        Public f_captureMotionAnalysisJCheckBox As JCheckBox
        Public f_deleteProfileJButton As JButton
        Public f_genericJTabbedPane As JTabbedPane
        Public f_genericProfilesJList As JList
        Public f_genericProfilesJPanel As JPanel
        Public f_genericProfilesJScrollPane As JScrollPane
        Public f_jLabel1 As JLabel
        Public f_jLabel2 As JLabel
        Public f_jLabel3 As JLabel
        Public f_jPanel1 As JPanel
        Public f_newProfileJButton As JButton
        Public f_newProfileJDialog As JDialog
        Public f_newProfileNameJLabel As JLabel
        Public f_newProfileNameJTextField As JTextField
        Public f_okNewProfileJButton As JButton
        Public f_savedCaptureJRadioButton As JRadioButton
        Public f_screenCaptureJRadioButton As JRadioButton

        Private Sub jfields_GenericModuleConfigurationJPanel()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_stringUtil = StringUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
        End Sub
    

        Public Sub New()
            Me.jfields_GenericModuleConfigurationJPanel()
        Me.initComponents()
        Me.setGenericProfiles(New GenericProfiles(GenericProfiles.f_DEFAULT_FILE))
        Me.selectFirstElement()
        End Sub
    

        Public Overloads Sub initComponents()
        Me.f_newProfileJDialog = New JDialog()
        Me.f_okNewProfileJButton = New JButton()
        Me.f_newProfileNameJLabel = New JLabel()
        Me.f_newProfileNameJTextField = New JTextField()
        Me.f_buttonGroup2 = New ButtonGroup()
        Me.f_genericJTabbedPane = New JTabbedPane()
        Me.f_genericProfilesJPanel = New JPanel()
        Me.f_genericProfilesJScrollPane = New JScrollPane()
        Me.f_genericProfilesJList = New JList()
        Me.f_newProfileJButton = New JButton()
        Me.f_deleteProfileJButton = New JButton()
        Me.f_jPanel1 = New JPanel()
        Me.f_screenCaptureJRadioButton = New JRadioButton()
        Me.f_jLabel1 = New JLabel()
        Me.f_jLabel2 = New JLabel()
        Me.f_savedCaptureJRadioButton = New JRadioButton()
        Me.f_captureMotionAnalysisJCheckBox = New JCheckBox()
        Me.f_captureComparisonJCheckBox = New JCheckBox()
        Me.f_jLabel3 = New JLabel()
        Me.f_blankGenericProfileActionsJPanel = New JPanel()
        Me.f_newProfileJDialog.setMinimumSize(New Dimension(250, 150))
        Me.f_newProfileJDialog.setResizable(False)
        Me.f_okNewProfileJButton.setText("Ok")
        Me.f_okNewProfileJButton.addActionListener(New GenericModuleConfigurationJPanel_jAnon1(Me))
        Me.f_newProfileNameJLabel.setText("New Profile Name")
        Dim newProfileJDialogLayout As GroupLayout = New GroupLayout(Me.f_newProfileJDialog.getContentPane())
        Me.f_newProfileJDialog.getContentPane().setLayout(newProfileJDialogLayout)
        newProfileJDialogLayout.setHorizontalGroup(newProfileJDialogLayout.createParallelGroup(GroupLayout.f_Alignment.f_LEADING).addGroup(newProfileJDialogLayout.createSequentialGroup().addGroup(newProfileJDialogLayout.createParallelGroup(GroupLayout.f_Alignment.f_LEADING).addGroup(newProfileJDialogLayout.createSequentialGroup().addGap(80, 80, 80).addComponent(Me.f_newProfileNameJLabel)).addGroup(newProfileJDialogLayout.createSequentialGroup().addGap(30, 30, 30).addComponent(Me.f_newProfileNameJTextField, GroupLayout.f_PREFERRED_SIZE, 180, GroupLayout.f_PREFERRED_SIZE)).addGroup(newProfileJDialogLayout.createSequentialGroup().addGap(100, 100, 100).addComponent(Me.f_okNewProfileJButton))).addContainerGap(35, JShort.f_MAX_VALUE)))
        newProfileJDialogLayout.setVerticalGroup(newProfileJDialogLayout.createParallelGroup(GroupLayout.f_Alignment.f_LEADING).addGroup(newProfileJDialogLayout.createSequentialGroup().addGap(10, 10, 10).addComponent(Me.f_newProfileNameJLabel).addGap(16, 16, 16).addComponent(Me.f_newProfileNameJTextField, GroupLayout.f_PREFERRED_SIZE, GroupLayout.f_DEFAULT_SIZE, GroupLayout.f_PREFERRED_SIZE).addGap(20, 20, 20).addComponent(Me.f_okNewProfileJButton)))
        Me.setLayout(New GridLayout(1, 0))
        Me.setMinimumSize(New Dimension(400, 300))
        Me.setPreferredSize(New Dimension(700, 700))
        Me.f_genericJTabbedPane.setToolTipText(Me.f_stringUtil.f_EMPTY_STRING)
        Me.f_genericJTabbedPane.setMinimumSize(New Dimension(800, 600))
        Me.f_genericProfilesJPanel.setMinimumSize(New Dimension(400, 300))
        Me.f_genericProfilesJPanel.setPreferredSize(New Dimension(0, 0))
        Me.f_genericProfilesJList.addListSelectionListener(New GenericModuleConfigurationJPanel_jAnon2(Me))
        Me.f_genericProfilesJScrollPane.setViewportView(Me.f_genericProfilesJList)
        Me.f_newProfileJButton.setText("New")
        Me.f_newProfileJButton.setToolTipText("Creates a new profile")
        Me.f_newProfileJButton.addActionListener(New GenericModuleConfigurationJPanel_jAnon3(Me))
        Me.f_deleteProfileJButton.setText("Delete")
        Me.f_deleteProfileJButton.setToolTipText("Deletes the selected profile")
        Me.f_deleteProfileJButton.addActionListener(New GenericModuleConfigurationJPanel_jAnon4(Me))
        Me.f_jPanel1.setPreferredSize(New Dimension(1000, 100))
        Me.f_screenCaptureJRadioButton.setText("Screen Captures")
        Me.f_screenCaptureJRadioButton.setToolTipText("Records the screen into memory for logical processing")
        Me.f_screenCaptureJRadioButton.setBorder(BorderFactory.createEmptyBorder(0, 0, 0, 0))
        Me.f_screenCaptureJRadioButton.setMargin(New Insets(0, 0, 0, 0))
        Me.f_screenCaptureJRadioButton.addActionListener(New GenericModuleConfigurationJPanel_jAnon5(Me))
        Me.f_jLabel1.setText("Profile Options")
        Me.f_jLabel2.setText("Process From:")
        Me.f_savedCaptureJRadioButton.setText("Saved Images")
        Me.f_savedCaptureJRadioButton.setToolTipText("Loads images from files for logical processing.  Usually for debugging your profile actions")
        Me.f_savedCaptureJRadioButton.setBorder(BorderFactory.createEmptyBorder(0, 0, 0, 0))
        Me.f_savedCaptureJRadioButton.setMargin(New Insets(0, 0, 0, 0))
        Me.f_savedCaptureJRadioButton.addActionListener(New GenericModuleConfigurationJPanel_jAnon6(Me))
        Me.f_captureMotionAnalysisJCheckBox.setText("Motion Analysis")
        Me.f_captureMotionAnalysisJCheckBox.setToolTipText("Uses image comparison and contraints to locate moving objects")
        Me.f_captureMotionAnalysisJCheckBox.setBorder(BorderFactory.createEmptyBorder(0, 0, 0, 0))
        Me.f_captureMotionAnalysisJCheckBox.setMargin(New Insets(0, 0, 0, 0))
        Me.f_captureMotionAnalysisJCheckBox.addActionListener(New GenericModuleConfigurationJPanel_jAnon7(Me))
        Me.f_captureComparisonJCheckBox.setText("Comparison")
        Me.f_captureComparisonJCheckBox.setToolTipText("Compares the last two input images for multi image logic")
        Me.f_captureComparisonJCheckBox.setBorder(BorderFactory.createEmptyBorder(0, 0, 0, 0))
        Me.f_captureComparisonJCheckBox.setMargin(New Insets(0, 0, 0, 0))
        Me.f_captureComparisonJCheckBox.addActionListener(New GenericModuleConfigurationJPanel_jAnon8(Me))
        Me.f_jLabel3.setText("Image Processing:")
        Me.f_jLabel3.setToolTipText("Turns on/off various extended image processing")
        Dim jPanel1Layout As GroupLayout = New GroupLayout(Me.f_jPanel1)
        Me.f_jPanel1.setLayout(jPanel1Layout)
        jPanel1Layout.setHorizontalGroup(jPanel1Layout.createParallelGroup(GroupLayout.f_Alignment.f_LEADING).addGroup(jPanel1Layout.createSequentialGroup().addGroup(jPanel1Layout.createParallelGroup(GroupLayout.f_Alignment.f_LEADING).addComponent(Me.f_screenCaptureJRadioButton).addComponent(Me.f_jLabel1).addComponent(Me.f_jLabel2).addComponent(Me.f_savedCaptureJRadioButton).addComponent(Me.f_captureMotionAnalysisJCheckBox).addComponent(Me.f_captureComparisonJCheckBox).addComponent(Me.f_jLabel3)).addContainerGap(22, JShort.f_MAX_VALUE)))
        jPanel1Layout.setVerticalGroup(jPanel1Layout.createParallelGroup(GroupLayout.f_Alignment.f_LEADING).addGroup(jPanel1Layout.createSequentialGroup().addComponent(Me.f_jLabel1).addPreferredGap(LayoutStyle.f_ComponentPlacement.f_RELATED).addComponent(Me.f_jLabel2).addGap(7, 7, 7).addComponent(Me.f_screenCaptureJRadioButton).addPreferredGap(LayoutStyle.f_ComponentPlacement.f_RELATED).addComponent(Me.f_savedCaptureJRadioButton).addPreferredGap(LayoutStyle.f_ComponentPlacement.f_RELATED).addComponent(Me.f_jLabel3).addGap(7, 7, 7).addComponent(Me.f_captureComparisonJCheckBox).addPreferredGap(LayoutStyle.f_ComponentPlacement.f_RELATED).addComponent(Me.f_captureMotionAnalysisJCheckBox).addContainerGap(106, JShort.f_MAX_VALUE)))
        Dim genericProfilesJPanelLayout As GroupLayout = New GroupLayout(Me.f_genericProfilesJPanel)
        Me.f_genericProfilesJPanel.setLayout(genericProfilesJPanelLayout)
        genericProfilesJPanelLayout.setHorizontalGroup(genericProfilesJPanelLayout.createParallelGroup(GroupLayout.f_Alignment.f_LEADING).addGroup(genericProfilesJPanelLayout.createSequentialGroup().addGroup(genericProfilesJPanelLayout.createParallelGroup(GroupLayout.f_Alignment.f_LEADING).addGroup(genericProfilesJPanelLayout.createSequentialGroup().addComponent(Me.f_newProfileJButton).addPreferredGap(LayoutStyle.f_ComponentPlacement.f_RELATED).addComponent(Me.f_deleteProfileJButton)).addGroup(genericProfilesJPanelLayout.createSequentialGroup().addComponent(Me.f_genericProfilesJScrollPane, GroupLayout.f_PREFERRED_SIZE, GroupLayout.f_DEFAULT_SIZE, GroupLayout.f_PREFERRED_SIZE).addPreferredGap(LayoutStyle.f_ComponentPlacement.f_RELATED).addComponent(Me.f_jPanel1, GroupLayout.f_DEFAULT_SIZE, 119, JShort.f_MAX_VALUE))).addContainerGap()))
        genericProfilesJPanelLayout.setVerticalGroup(genericProfilesJPanelLayout.createParallelGroup(GroupLayout.f_Alignment.f_LEADING).addGroup(genericProfilesJPanelLayout.createSequentialGroup().addGroup(genericProfilesJPanelLayout.createParallelGroup(GroupLayout.f_Alignment.f_BASELINE).addComponent(Me.f_newProfileJButton).addComponent(Me.f_deleteProfileJButton)).addPreferredGap(LayoutStyle.f_ComponentPlacement.f_RELATED).addGroup(genericProfilesJPanelLayout.createParallelGroup(GroupLayout.f_Alignment.f_LEADING).addComponent(Me.f_jPanel1, GroupLayout.f_DEFAULT_SIZE, 246, JShort.f_MAX_VALUE).addComponent(Me.f_genericProfilesJScrollPane, GroupLayout.f_DEFAULT_SIZE, 246, JShort.f_MAX_VALUE))))
        Me.f_genericJTabbedPane.addTab("Profiles", Me.f_genericProfilesJPanel)
        Dim blankGenericProfileActionsJPanelLayout As GroupLayout = New GroupLayout(Me.f_blankGenericProfileActionsJPanel)
        Me.f_blankGenericProfileActionsJPanel.setLayout(blankGenericProfileActionsJPanelLayout)
        blankGenericProfileActionsJPanelLayout.setHorizontalGroup(blankGenericProfileActionsJPanelLayout.createParallelGroup(GroupLayout.f_Alignment.f_LEADING).addGap(0, 395, JShort.f_MAX_VALUE))
        blankGenericProfileActionsJPanelLayout.setVerticalGroup(blankGenericProfileActionsJPanelLayout.createParallelGroup(GroupLayout.f_Alignment.f_LEADING).addGap(0, 275, JShort.f_MAX_VALUE))
        Me.f_genericJTabbedPane.addTab("Actions", Me.f_blankGenericProfileActionsJPanel)
        Me.add(Me.f_genericJTabbedPane)
        End Sub
    

        Public Overloads Sub savedCaptureJRadioButtonActionPerformed(ByVal evt As ActionEvent)
        Try
            If Me.f_savedCaptureJRadioButton.isSelected() Then
                Me.f_logUtil.putF("Selected", Me, "savedCaptureJRadioButtonActionPerformed")
                Me.getSelectedGenericProfile().add(GenericProfileDataWorkerType.f_SAVED_CAPTURE)
                Me.getSelectedGenericProfile().remove(GenericProfileDataWorkerType.f_SCREEN_CAPTURE)
                Me.f_screenCaptureJRadioButton.setSelected(False)
                Me.getGenericProfiles().save()
            End If
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "savedCaptureJRadioButtonActionPerformed", e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overloads Sub screenCaptureJRadioButtonActionPerformed(ByVal evt As ActionEvent)
        Try
            If Me.f_screenCaptureJRadioButton.isSelected() Then
                Me.f_logUtil.putF("Selected", Me, "screenCaptureJRadioButtonActionPerformed")
                Me.getSelectedGenericProfile().add(GenericProfileDataWorkerType.f_SCREEN_CAPTURE)
                Me.getSelectedGenericProfile().remove(GenericProfileDataWorkerType.f_SAVED_CAPTURE)
                Me.f_savedCaptureJRadioButton.setSelected(False)
                Me.getGenericProfiles().save()
            End If
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "screenCaptureJRadioButtonActionPerformed", e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overloads Sub captureMotionAnalysisJCheckBoxActionPerformed(ByVal evt As ActionEvent)
        Try
            If Me.f_captureMotionAnalysisJCheckBox.isSelected() Then
                Me.getSelectedGenericProfile().add(GenericProfileDataWorkerType.f_MOTION)
            Else
                Me.getSelectedGenericProfile().remove(GenericProfileDataWorkerType.f_MOTION)
            End If
            Me.getGenericProfiles().save()
        Catch jex3 As System.Exception
            Dim jt3 As Object = JR.throwable(jex3)
            If TypeOf jt3 Is JException Then
                Dim e As JException = jt3
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "captureComparisonJCheckBoxActionPerformed", e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overloads Sub captureComparisonJCheckBoxActionPerformed(ByVal evt As ActionEvent)
        Try
            If Me.f_captureComparisonJCheckBox.isSelected() Then
                Me.getSelectedGenericProfile().add(GenericProfileDataWorkerType.f_COMPARISON)
            Else
                Me.getSelectedGenericProfile().remove(GenericProfileDataWorkerType.f_COMPARISON)
            End If
            Me.getGenericProfiles().save()
        Catch jex4 As System.Exception
            Dim jt4 As Object = JR.throwable(jex4)
            If TypeOf jt4 Is JException Then
                Dim e As JException = jt4
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "captureComparisonJCheckBoxActionPerformed", e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overloads Sub updateProfileUI(ByVal profileNameString As String)
        Me.getBlankGenericProfileActionsJPanel().removeAll()
        If profileNameString IsNot Nothing Then
            Dim genericProfileActionsJPanel_ As GenericProfileActionsJPanel = New GenericProfileActionsJPanel()
            Me.setSelectedGenericProfile(Me.getGenericProfiles().[get](profileNameString))
            Me.getSelectedGenericProfile().setGenericProfileActions(New GenericProfileActions(genericProfileActionsJPanel_, profileNameString))
            genericProfileActionsJPanel_.setGenericProfileActions(Me.getSelectedGenericProfile().getGenericProfileActions())
            genericProfileActionsJPanel_.selectFirstElement()
            Dim layout_ As GroupLayout = CType(Me.getBlankGenericProfileActionsJPanel().getLayout(), GroupLayout)
            layout_.setHorizontalGroup(layout_.createParallelGroup(GroupLayout.f_Alignment.f_LEADING).addGap(0, 395, JShort.f_MAX_VALUE).addComponent(genericProfileActionsJPanel_, GroupLayout.f_PREFERRED_SIZE, GroupLayout.f_DEFAULT_SIZE, GroupLayout.f_PREFERRED_SIZE))
            layout_.setVerticalGroup(layout_.createParallelGroup(GroupLayout.f_Alignment.f_LEADING).addGap(0, 256, JShort.f_MAX_VALUE).addComponent(genericProfileActionsJPanel_, GroupLayout.f_PREFERRED_SIZE, GroupLayout.f_DEFAULT_SIZE, GroupLayout.f_PREFERRED_SIZE))
            Me.updateProfileOptions()
            Me.f_logUtil.putF("Setting Configuration Profile JPanel", Me, "updateProfileUI")
        Else
            Me.f_logUtil.putF("Null Configuration Profile", Me, "updateProfileUI")
        End If
        End Sub
    

        Public Overloads Sub selectFirstElement()
        Me.f_genericProfilesJList.setModel(Me.getGenericProfiles().getDefaultListModelHelper().getListModel())
        If Me.f_genericProfilesJList.getModel().getSize() > 0 Then
            Me.f_genericProfilesJList.setSelectedValue(Me.f_genericProfilesJList.getModel().getElementAt(0), True)
            Me.updateProfileUI(CType(Me.f_genericProfilesJList.getModel().getElementAt(0), String))
        End If
        End Sub
    

        Public Overloads Sub updateProfileOptions()
        Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, "updateProfileOptions")
        Dim genericProfile_ As GenericProfile = Me.getSelectedGenericProfile()
        Dim vector As BasicArrayList = genericProfile_.getGenericProfileDataWorkerTypeVector()
        Me.f_screenCaptureJRadioButton.setSelected(False)
        Me.f_savedCaptureJRadioButton.setSelected(False)
        Me.f_captureComparisonJCheckBox.setSelected(False)
        Me.f_captureMotionAnalysisJCheckBox.setSelected(False)
        Dim size As Integer = vector.size()
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Dim genericProfileDataWorkerType_ As GenericProfileDataWorkerType = CType(vector.[get](index), GenericProfileDataWorkerType)
            Me.f_logUtil.putF(JR.str(genericProfile_.getName()) & " has GenericProfileDataWorkerType: " & JR.str(JR.toString(genericProfileDataWorkerType_)), Me, "updateProfileOptions")
            If JR.same(genericProfileDataWorkerType_, GenericProfileDataWorkerType.f_SCREEN_CAPTURE) Then
                Me.f_logUtil.putF("Screen Capture Selected", Me, "updateProfileOptions")
                Me.f_screenCaptureJRadioButton.setSelected(True)
            ElseIf JR.same(genericProfileDataWorkerType_, GenericProfileDataWorkerType.f_SAVED_CAPTURE) Then
                Me.f_logUtil.putF("Saved Capture Selected", Me, "updateProfileOptions")
                Me.f_savedCaptureJRadioButton.setSelected(True)
            ElseIf JR.same(genericProfileDataWorkerType_, GenericProfileDataWorkerType.f_COMPARISON) Then
                Me.f_logUtil.putF("Checking Comparison Box", Me, "updateProfileOptions")
                Me.f_captureComparisonJCheckBox.setSelected(True)
            ElseIf JR.same(genericProfileDataWorkerType_, GenericProfileDataWorkerType.f_MOTION) Then
                Me.f_logUtil.putF("Checking Motion Box", Me, "updateProfileOptions")
                Me.f_captureMotionAnalysisJCheckBox.setSelected(True)
            End If
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        If (Not (Me.f_screenCaptureJRadioButton.isSelected())) AndAlso (Not (Me.f_savedCaptureJRadioButton.isSelected())) Then
            Me.f_screenCaptureJRadioButton.setSelected(True)
            Me.getSelectedGenericProfile().add(GenericProfileDataWorkerType.f_SCREEN_CAPTURE)
        End If
        Me.f_logUtil.putF(Me.f_commonStrings.f_END, Me, "updateProfileOptions")
        End Sub
    

        Public Overridable Overloads Function getBlankGenericProfileActionsJPanel() As JPanel
        Return Me.f_blankGenericProfileActionsJPanel
        End Function
    

        Public Overridable Overloads Sub setBlankGenericProfileActionsJPanel(ByVal blankGenericProfileActionsJPanel As JPanel)
        Me.f_blankGenericProfileActionsJPanel = blankGenericProfileActionsJPanel
        End Sub
    

        Public Overloads Function getGenericProfiles() As GenericProfiles
        Return Me.f_genericProfiles
        End Function
    

        Public Overloads Sub setGenericProfiles(ByVal genericProfiles_ As GenericProfiles)
        Me.f_genericProfiles = genericProfiles_
        End Sub
    

        Public Overridable Overloads Function getSelectedGenericProfile() As GenericProfile
        Return Me.f_selectedGenericProfile
        End Function
    

        Public Overridable Overloads Sub setSelectedGenericProfile(ByVal selectedGenericProfile As GenericProfile)
        Me.f_selectedGenericProfile = selectedGenericProfile
        End Sub
    

        Public Overloads Sub genericProfilesJListValueChanged(ByVal evt As ListSelectionEvent)
        Try
            Dim profileNameString As String = CType(Me.f_genericProfilesJList.getSelectedValue(), String)
            Me.updateProfileUI(profileNameString)
        Catch jex5 As System.Exception
            Dim jt5 As Object = JR.throwable(jex5)
            If TypeOf jt5 Is JException Then
                Dim e As JException = jt5
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "genericProfilesJListValueChanged", e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overloads Sub deleteProfileJButtonActionPerformed(ByVal evt As ActionEvent)
        Try
            Dim anyType As Object() = Me.f_genericProfilesJList.getSelectedValues()
            If True Then
            Dim index As Integer = 0
            Do While index < anyType.Length
                Dim nextSelectedValueString As String = CType(anyType(index), String)
                Me.getGenericProfiles().remove(nextSelectedValueString)
            jcontinue2:
                index += 1
            Loop
            End If
            jbreak2:
            Me.selectFirstElement()
        Catch jex6 As System.Exception
            Dim jt6 As Object = JR.throwable(jex6)
            If TypeOf jt6 Is JException Then
                Dim e As JException = jt6
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "deleteProfileJButtonActionPerformed", e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overloads Sub okNewProfileJButtonActionPerformed(ByVal evt As ActionEvent)
        Try
            Dim newProfileName As String = Me.f_newProfileNameJTextField.getText()
            Me.getGenericProfiles().add(newProfileName)
            Me.f_genericProfilesJList.setModel(Me.getGenericProfiles().getDefaultListModelHelper().getListModel())
            Me.f_genericProfilesJList.setSelectedValue(newProfileName, True)
            Me.f_newProfileJDialog.setVisible(False)
            Me.updateProfileUI(newProfileName)
        Catch jex7 As System.Exception
            Dim jt7 As Object = JR.throwable(jex7)
            If TypeOf jt7 Is JException Then
                Dim e As JException = jt7
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "okNewProfileJButtonActionPerformed", e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overloads Sub newProfileJButtonActionPerformed(ByVal evt As ActionEvent)
        Me.f_newProfileJDialog.setVisible(True)
        End Sub

        Private Function jimpl_GenericModuleConfigurationInterface_getSelectedGenericProfile_1() As GenericProfile Implements GenericModuleConfigurationInterface.getSelectedGenericProfile
            Return Me.getSelectedGenericProfile()
        End Function

        Private Sub jimpl_GenericModuleConfigurationInterface_setSelectedGenericProfile_2(ByVal jp0 As GenericProfile) Implements GenericModuleConfigurationInterface.setSelectedGenericProfile
            Me.setSelectedGenericProfile(jp0)
        End Sub
    End Class

    Public Class GenericModuleConfigurationJPanel_jAnon1
        Inherits ActionListener
        Public jouter As GenericModuleConfigurationJPanel

        Public Sub New(ByVal jouter As GenericModuleConfigurationJPanel)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Sub actionPerformed(ByVal evt As ActionEvent)
                Me.jouter.okNewProfileJButtonActionPerformed(evt)
        End Sub
    End Class

    Public Class GenericModuleConfigurationJPanel_jAnon2
        Inherits ListSelectionListener
        Public jouter As GenericModuleConfigurationJPanel

        Public Sub New(ByVal jouter As GenericModuleConfigurationJPanel)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Sub valueChanged(ByVal evt As ListSelectionEvent)
                Me.jouter.genericProfilesJListValueChanged(evt)
        End Sub
    End Class

    Public Class GenericModuleConfigurationJPanel_jAnon3
        Inherits ActionListener
        Public jouter As GenericModuleConfigurationJPanel

        Public Sub New(ByVal jouter As GenericModuleConfigurationJPanel)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Sub actionPerformed(ByVal evt As ActionEvent)
                Me.jouter.newProfileJButtonActionPerformed(evt)
        End Sub
    End Class

    Public Class GenericModuleConfigurationJPanel_jAnon4
        Inherits ActionListener
        Public jouter As GenericModuleConfigurationJPanel

        Public Sub New(ByVal jouter As GenericModuleConfigurationJPanel)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Sub actionPerformed(ByVal evt As ActionEvent)
                Me.jouter.deleteProfileJButtonActionPerformed(evt)
        End Sub
    End Class

    Public Class GenericModuleConfigurationJPanel_jAnon5
        Inherits ActionListener
        Public jouter As GenericModuleConfigurationJPanel

        Public Sub New(ByVal jouter As GenericModuleConfigurationJPanel)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Sub actionPerformed(ByVal evt As ActionEvent)
                Me.jouter.screenCaptureJRadioButtonActionPerformed(evt)
        End Sub
    End Class

    Public Class GenericModuleConfigurationJPanel_jAnon6
        Inherits ActionListener
        Public jouter As GenericModuleConfigurationJPanel

        Public Sub New(ByVal jouter As GenericModuleConfigurationJPanel)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Sub actionPerformed(ByVal evt As ActionEvent)
                Me.jouter.savedCaptureJRadioButtonActionPerformed(evt)
        End Sub
    End Class

    Public Class GenericModuleConfigurationJPanel_jAnon7
        Inherits ActionListener
        Public jouter As GenericModuleConfigurationJPanel

        Public Sub New(ByVal jouter As GenericModuleConfigurationJPanel)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Sub actionPerformed(ByVal evt As ActionEvent)
                Me.jouter.captureMotionAnalysisJCheckBoxActionPerformed(evt)
        End Sub
    End Class

    Public Class GenericModuleConfigurationJPanel_jAnon8
        Inherits ActionListener
        Public jouter As GenericModuleConfigurationJPanel

        Public Sub New(ByVal jouter As GenericModuleConfigurationJPanel)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Sub actionPerformed(ByVal evt As ActionEvent)
                Me.jouter.captureComparisonJCheckBoxActionPerformed(evt)
        End Sub
    End Class

End Namespace

