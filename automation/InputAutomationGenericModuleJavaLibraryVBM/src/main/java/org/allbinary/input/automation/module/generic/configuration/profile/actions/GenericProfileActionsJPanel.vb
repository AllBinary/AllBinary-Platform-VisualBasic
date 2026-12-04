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

    Public Class GenericProfileActionsJPanel
        Inherits JPanel
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_genericProfileActions As GenericProfileActions
        Public f_genericProfileActionJPanel As GenericProfileActionJPanel
        Public f_blankGenericProfileActionJPanel As JPanel
        Public f_deleteActionJButton As JButton
        Public f_genericProfileActionsJList As JList
        Public f_genericProfileActionsJPanel As JPanel
        Public f_genericProfileActionsJScrollPane As JScrollPane
        Public f_newActionJButton As JButton
        Public f_newProfileActionJDialog As JDialog
        Public f_newProfileActionJLabel As JLabel
        Public f_newProfileActionJTextField As JTextField
        Public f_okNewProfileActionJButton As JButton
        Public f_saveJButton As JButton

        Private Sub jfields_GenericProfileActionsJPanel()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
        End Sub
    

        Public Sub New()
            Me.jfields_GenericProfileActionsJPanel()
        Me.initComponents()
        End Sub
    

        Public Overloads Sub initComponents()
        Me.f_newProfileActionJDialog = New JDialog()
        Me.f_newProfileActionJLabel = New JLabel()
        Me.f_okNewProfileActionJButton = New JButton()
        Me.f_newProfileActionJTextField = New JTextField()
        Me.f_genericProfileActionsJPanel = New JPanel()
        Me.f_genericProfileActionsJScrollPane = New JScrollPane()
        Me.f_genericProfileActionsJList = New JList()
        Me.f_newActionJButton = New JButton()
        Me.f_deleteActionJButton = New JButton()
        Me.f_saveJButton = New JButton()
        Me.f_blankGenericProfileActionJPanel = New JPanel()
        Me.f_newProfileActionJDialog.setMinimumSize(New Dimension(250, 150))
        Me.f_newProfileActionJDialog.setResizable(False)
        Me.f_newProfileActionJLabel.setText("New Action Name")
        Me.f_okNewProfileActionJButton.setText("Ok")
        Me.f_okNewProfileActionJButton.addActionListener(New GenericProfileActionsJPanel_jAnon1(Me))
        Dim newProfileActionJDialogLayout As GroupLayout = New GroupLayout(Me.f_newProfileActionJDialog.getContentPane())
        Me.f_newProfileActionJDialog.getContentPane().setLayout(newProfileActionJDialogLayout)
        newProfileActionJDialogLayout.setHorizontalGroup(newProfileActionJDialogLayout.createParallelGroup(GroupLayout.f_Alignment.f_LEADING).addGroup(newProfileActionJDialogLayout.createSequentialGroup().addGroup(newProfileActionJDialogLayout.createParallelGroup(GroupLayout.f_Alignment.f_LEADING).addGroup(newProfileActionJDialogLayout.createSequentialGroup().addGap(93, 93, 93).addComponent(Me.f_okNewProfileActionJButton)).addGroup(newProfileActionJDialogLayout.createSequentialGroup().addGap(75, 75, 75).addComponent(Me.f_newProfileActionJLabel)).addGroup(newProfileActionJDialogLayout.createSequentialGroup().addGap(29, 29, 29).addComponent(Me.f_newProfileActionJTextField, GroupLayout.f_PREFERRED_SIZE, 178, GroupLayout.f_PREFERRED_SIZE))).addContainerGap(34, JShort.f_MAX_VALUE)))
        newProfileActionJDialogLayout.setVerticalGroup(newProfileActionJDialogLayout.createParallelGroup(GroupLayout.f_Alignment.f_LEADING).addGroup(GroupLayout.f_Alignment.f_TRAILING, newProfileActionJDialogLayout.createSequentialGroup().addContainerGap().addComponent(Me.f_newProfileActionJLabel).addGap(21, 21, 21).addComponent(Me.f_newProfileActionJTextField, GroupLayout.f_PREFERRED_SIZE, GroupLayout.f_DEFAULT_SIZE, GroupLayout.f_PREFERRED_SIZE).addPreferredGap(LayoutStyle.f_ComponentPlacement.f_RELATED, 20, JShort.f_MAX_VALUE).addComponent(Me.f_okNewProfileActionJButton).addContainerGap()))
        Me.f_genericProfileActionsJPanel.setPreferredSize(New Dimension(10000, 10000))
        Me.f_genericProfileActionsJList.addListSelectionListener(New GenericProfileActionsJPanel_jAnon2(Me))
        Me.f_genericProfileActionsJScrollPane.setViewportView(Me.f_genericProfileActionsJList)
        Me.f_newActionJButton.setText("New")
        Me.f_newActionJButton.addActionListener(New GenericProfileActionsJPanel_jAnon3(Me))
        Me.f_deleteActionJButton.setText("Delete")
        Me.f_deleteActionJButton.addActionListener(New GenericProfileActionsJPanel_jAnon4(Me))
        Me.f_saveJButton.setText("Save")
        Me.f_saveJButton.addActionListener(New GenericProfileActionsJPanel_jAnon5(Me))
        Me.f_blankGenericProfileActionJPanel.setMinimumSize(New Dimension(500, 300))
        Dim blankGenericProfileActionJPanelLayout As GroupLayout = New GroupLayout(Me.f_blankGenericProfileActionJPanel)
        Me.f_blankGenericProfileActionJPanel.setLayout(blankGenericProfileActionJPanelLayout)
        blankGenericProfileActionJPanelLayout.setHorizontalGroup(blankGenericProfileActionJPanelLayout.createParallelGroup(GroupLayout.f_Alignment.f_LEADING).addGap(0, 500, JShort.f_MAX_VALUE))
        blankGenericProfileActionJPanelLayout.setVerticalGroup(blankGenericProfileActionJPanelLayout.createParallelGroup(GroupLayout.f_Alignment.f_LEADING).addGap(0, 296, JShort.f_MAX_VALUE))
        Dim genericProfileActionsJPanelLayout As GroupLayout = New GroupLayout(Me.f_genericProfileActionsJPanel)
        Me.f_genericProfileActionsJPanel.setLayout(genericProfileActionsJPanelLayout)
        genericProfileActionsJPanelLayout.setHorizontalGroup(genericProfileActionsJPanelLayout.createParallelGroup(GroupLayout.f_Alignment.f_LEADING).addGroup(genericProfileActionsJPanelLayout.createSequentialGroup().addComponent(Me.f_genericProfileActionsJScrollPane, GroupLayout.f_PREFERRED_SIZE, 95, GroupLayout.f_PREFERRED_SIZE).addPreferredGap(LayoutStyle.f_ComponentPlacement.f_RELATED).addComponent(Me.f_blankGenericProfileActionJPanel, GroupLayout.f_DEFAULT_SIZE, GroupLayout.f_DEFAULT_SIZE, JShort.f_MAX_VALUE)).addGroup(genericProfileActionsJPanelLayout.createSequentialGroup().addComponent(Me.f_newActionJButton).addPreferredGap(LayoutStyle.f_ComponentPlacement.f_RELATED).addComponent(Me.f_deleteActionJButton).addPreferredGap(LayoutStyle.f_ComponentPlacement.f_RELATED).addComponent(Me.f_saveJButton).addContainerGap()))
        genericProfileActionsJPanelLayout.setVerticalGroup(genericProfileActionsJPanelLayout.createParallelGroup(GroupLayout.f_Alignment.f_LEADING).addGroup(genericProfileActionsJPanelLayout.createSequentialGroup().addGroup(genericProfileActionsJPanelLayout.createParallelGroup(GroupLayout.f_Alignment.f_BASELINE).addComponent(Me.f_newActionJButton).addComponent(Me.f_deleteActionJButton).addComponent(Me.f_saveJButton)).addPreferredGap(LayoutStyle.f_ComponentPlacement.f_RELATED).addGroup(genericProfileActionsJPanelLayout.createParallelGroup(GroupLayout.f_Alignment.f_LEADING, False).addComponent(Me.f_blankGenericProfileActionJPanel, 0, 296, JShort.f_MAX_VALUE).addComponent(Me.f_genericProfileActionsJScrollPane, GroupLayout.f_DEFAULT_SIZE, 296, JShort.f_MAX_VALUE)).addContainerGap(GroupLayout.f_DEFAULT_SIZE, JShort.f_MAX_VALUE)))
        Dim layout_ As GroupLayout = New GroupLayout(Me)
        Me.setLayout(layout_)
        layout_.setHorizontalGroup(layout_.createParallelGroup(GroupLayout.f_Alignment.f_LEADING).addGroup(layout_.createSequentialGroup().addComponent(Me.f_genericProfileActionsJPanel, GroupLayout.f_PREFERRED_SIZE, 596, GroupLayout.f_PREFERRED_SIZE).addContainerGap(GroupLayout.f_DEFAULT_SIZE, JShort.f_MAX_VALUE)))
        layout_.setVerticalGroup(layout_.createParallelGroup(GroupLayout.f_Alignment.f_LEADING).addComponent(Me.f_genericProfileActionsJPanel, GroupLayout.f_PREFERRED_SIZE, 336, GroupLayout.f_PREFERRED_SIZE))
        End Sub
    

        Public Overridable Overloads Sub setModel()
        Dim defaultListModelHelper_ As DefaultListModelHelper = Me.getGenericProfileActions().getDefaultListModelHelper()
        If defaultListModelHelper_.getListModel().getSize() > 0 Then
            Me.f_genericProfileActionsJList.setModel(defaultListModelHelper_.getListModel())
        End If
        End Sub
    

        Public Overloads Sub saveJButtonActionPerformed(ByVal evt As ActionEvent)
        Try
            Me.getGenericProfileActions().save()
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "saveJButtonActionPerformed", e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overloads Sub updateProfileActionUI(ByVal profileActionNameString As String)
        Me.f_blankGenericProfileActionJPanel.removeAll()
        If profileActionNameString IsNot Nothing Then
            Dim genericProfileAction_ As GenericProfileAction = Me.getGenericProfileActions().getAction(profileActionNameString)
            Me.setGenericProfileActionJPanel(New GenericProfileActionJPanel())
            Me.getGenericProfileActionJPanel().setGenericProfileAction(genericProfileAction_)
            Me.getGenericProfileActionJPanel().updateProfileActionUI()
            Dim layout_ As GroupLayout = CType(Me.f_blankGenericProfileActionJPanel.getLayout(), GroupLayout)
            layout_.setHorizontalGroup(layout_.createParallelGroup(GroupLayout.f_Alignment.f_LEADING).addGap(0, 395, JShort.f_MAX_VALUE).addComponent(Me.getGenericProfileActionJPanel(), GroupLayout.f_PREFERRED_SIZE, GroupLayout.f_DEFAULT_SIZE, GroupLayout.f_PREFERRED_SIZE))
            layout_.setVerticalGroup(layout_.createParallelGroup(GroupLayout.f_Alignment.f_LEADING).addGap(0, 256, JShort.f_MAX_VALUE).addComponent(Me.getGenericProfileActionJPanel(), GroupLayout.f_PREFERRED_SIZE, GroupLayout.f_DEFAULT_SIZE, GroupLayout.f_PREFERRED_SIZE))
            Me.f_logUtil.putF("Setting Configuration Profile Actions JPanel", Me, "genericProfileActionsJListValueChanged")
        End If
        End Sub
    

        Public Overloads Sub genericProfileActionsJListValueChanged(ByVal evt As ListSelectionEvent)
        Try
            Dim profileActionNameString As String = CType(Me.f_genericProfileActionsJList.getSelectedValue(), String)
            Me.updateProfileActionUI(profileActionNameString)
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "genericProfileActionsJListValueChanged", e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overloads Sub okNewProfileActionJButtonActionPerformed(ByVal evt As ActionEvent)
        Try
            Dim newActionName As String = Me.f_newProfileActionJTextField.getText()
            Me.getGenericProfileActions().add(newActionName)
            Me.setModel()
            Me.f_genericProfileActionsJList.setSelectedValue(newActionName, True)
            Me.f_newProfileActionJDialog.setVisible(False)
            Me.updateProfileActionUI(newActionName)
        Catch jex3 As System.Exception
            Dim jt3 As Object = JR.throwable(jex3)
            If TypeOf jt3 Is JException Then
                Dim e As JException = jt3
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "okNewProfileActionJButtonActionPerformed", e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overloads Sub deleteActionJButtonActionPerformed(ByVal evt As ActionEvent)
        Try
            Dim anyType As Object() = Me.f_genericProfileActionsJList.getSelectedValues()
            If True Then
            Dim index As Integer = 0
            Do While index < anyType.Length
                Dim nextSelectedValueString As String = CType(anyType(index), String)
                Me.getGenericProfileActions().remove(nextSelectedValueString)
            jcontinue1:
                index += 1
            Loop
            End If
            jbreak1:
            Me.selectFirstElement()
        Catch jex4 As System.Exception
            Dim jt4 As Object = JR.throwable(jex4)
            If TypeOf jt4 Is JException Then
                Dim e As JException = jt4
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "deleteActionJButtonActionPerformed", e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Sub selectFirstElement()
        Me.setModel()
        If Me.f_genericProfileActionsJList.getModel().getSize() > 0 Then
            Me.f_genericProfileActionsJList.setSelectedValue(Me.f_genericProfileActionsJList.getModel().getElementAt(0), True)
            Me.updateProfileActionUI(CType(Me.f_genericProfileActionsJList.getModel().getElementAt(0), String))
        Else
            Me.f_blankGenericProfileActionJPanel.removeAll()
            Me.f_blankGenericProfileActionJPanel.repaint()
        End If
        End Sub
    

        Public Overridable Overloads Function getGenericProfileActionJPanel() As GenericProfileActionJPanel
        Return Me.f_genericProfileActionJPanel
        End Function
    

        Public Overridable Overloads Sub setGenericProfileActionJPanel(ByVal genericProfileActionJPanel_ As GenericProfileActionJPanel)
        Me.f_genericProfileActionJPanel = genericProfileActionJPanel_
        End Sub
    

        Public Overridable Overloads Function getGenericProfileActions() As GenericProfileActions
        Return Me.f_genericProfileActions
        End Function
    

        Public Overridable Overloads Sub setGenericProfileActions(ByVal genericProfileActions_ As GenericProfileActions)
        Me.f_genericProfileActions = genericProfileActions_
        End Sub
    

        Public Overloads Sub newActionJButtonActionPerformed(ByVal evt As ActionEvent)
        Me.f_newProfileActionJDialog.setVisible(True)
        End Sub
    End Class

    Public Class GenericProfileActionsJPanel_jAnon1
        Inherits ActionListener
        Public jouter As GenericProfileActionsJPanel

        Public Sub New(ByVal jouter As GenericProfileActionsJPanel)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Sub actionPerformed(ByVal evt As ActionEvent)
                Me.jouter.okNewProfileActionJButtonActionPerformed(evt)
        End Sub
    End Class

    Public Class GenericProfileActionsJPanel_jAnon2
        Inherits ListSelectionListener
        Public jouter As GenericProfileActionsJPanel

        Public Sub New(ByVal jouter As GenericProfileActionsJPanel)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Sub valueChanged(ByVal evt As ListSelectionEvent)
                Me.jouter.genericProfileActionsJListValueChanged(evt)
        End Sub
    End Class

    Public Class GenericProfileActionsJPanel_jAnon3
        Inherits ActionListener
        Public jouter As GenericProfileActionsJPanel

        Public Sub New(ByVal jouter As GenericProfileActionsJPanel)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Sub actionPerformed(ByVal evt As ActionEvent)
                Me.jouter.newActionJButtonActionPerformed(evt)
        End Sub
    End Class

    Public Class GenericProfileActionsJPanel_jAnon4
        Inherits ActionListener
        Public jouter As GenericProfileActionsJPanel

        Public Sub New(ByVal jouter As GenericProfileActionsJPanel)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Sub actionPerformed(ByVal evt As ActionEvent)
                Me.jouter.deleteActionJButtonActionPerformed(evt)
        End Sub
    End Class

    Public Class GenericProfileActionsJPanel_jAnon5
        Inherits ActionListener
        Public jouter As GenericProfileActionsJPanel

        Public Sub New(ByVal jouter As GenericProfileActionsJPanel)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Sub actionPerformed(ByVal evt As ActionEvent)
                Me.jouter.saveJButtonActionPerformed(evt)
        End Sub
    End Class

End Namespace

