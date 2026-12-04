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

    Public Class GenericProfileActionJPanel
        Inherits JPanel
        Public f_logUtil As LogUtil
        Public f_genericProfileAction As GenericProfileAction
        Public f_genericProfileActionScriptJPanel As GenericProfileActionScriptJPanel
        Public f_blankProfileActionScriptJPanel As JPanel
        Public f_genericProfileActionScriptJScrollPane As JScrollPane
        Public f_ifJLabel As JLabel
        Public f_newAlwaysJButton As JButton
        Public f_newColorAtJButton As JButton
        Public f_newTimeIntervalJButton As JButton

        Private Sub jfields_GenericProfileActionJPanel()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New()
            Me.jfields_GenericProfileActionJPanel()
        Me.initComponents()
        End Sub
    

        Public Overridable Overloads Sub updateProfileActionUI()
        Me.f_blankProfileActionScriptJPanel.removeAll()
        Dim genericProfileActionScriptJPanel_ As GenericProfileActionScriptJPanel = New GenericProfileActionScriptJPanel()
        JTreeInterfaceFactory.getInstance().[set](genericProfileActionScriptJPanel_)
        Me.setGenericProfileActionScriptJPanel(genericProfileActionScriptJPanel_)
        Me.getGenericProfileActionScriptJPanel().setGenericProfileActionScript(Me.getGenericProfileAction().getGenericProfileActionScript())
        Me.getGenericProfileActionScriptJPanel().updateJTree()
        Dim layout_ As GroupLayout = CType(Me.f_blankProfileActionScriptJPanel.getLayout(), GroupLayout)
        layout_.setHorizontalGroup(layout_.createParallelGroup(GroupLayout.f_Alignment.f_LEADING).addGap(0, 395, JShort.f_MAX_VALUE).addComponent(Me.getGenericProfileActionScriptJPanel(), GroupLayout.f_PREFERRED_SIZE, GroupLayout.f_DEFAULT_SIZE, GroupLayout.f_PREFERRED_SIZE))
        layout_.setVerticalGroup(layout_.createParallelGroup(GroupLayout.f_Alignment.f_LEADING).addGap(0, 256, JShort.f_MAX_VALUE).addComponent(Me.getGenericProfileActionScriptJPanel(), GroupLayout.f_PREFERRED_SIZE, GroupLayout.f_DEFAULT_SIZE, GroupLayout.f_PREFERRED_SIZE))
        Me.f_logUtil.putF("Updated UI", Me, "updateUI")
        End Sub
    

        Public Overridable Overloads Function getGenericProfileAction() As GenericProfileAction
        Return Me.f_genericProfileAction
        End Function
    

        Public Overridable Overloads Sub setGenericProfileAction(ByVal genericProfileAction_ As GenericProfileAction)
        Me.f_genericProfileAction = genericProfileAction_
        End Sub
    

        Public Overridable Overloads Function getGenericProfileActionScriptJPanel() As GenericProfileActionScriptJPanel
        Return Me.f_genericProfileActionScriptJPanel
        End Function
    

        Public Overridable Overloads Sub setGenericProfileActionScriptJPanel(ByVal genericProfileActionScriptJPanel_ As GenericProfileActionScriptJPanel)
        Me.f_genericProfileActionScriptJPanel = genericProfileActionScriptJPanel_
        End Sub
    

        Public Overloads Sub initComponents()
        Me.f_genericProfileActionScriptJScrollPane = New JScrollPane()
        Me.f_blankProfileActionScriptJPanel = New JPanel()
        Me.f_ifJLabel = New JLabel()
        Me.f_newColorAtJButton = New JButton()
        Me.f_newTimeIntervalJButton = New JButton()
        Me.f_newAlwaysJButton = New JButton()
        Me.setMinimumSize(New Dimension(440, 275))
        Me.setPreferredSize(New Dimension(440, 275))
        Me.f_genericProfileActionScriptJScrollPane.setPreferredSize(New Dimension(474, 270))
        Me.f_blankProfileActionScriptJPanel.setMinimumSize(New Dimension(400, 200))
        Dim blankProfileActionScriptJPanelLayout As GroupLayout = New GroupLayout(Me.f_blankProfileActionScriptJPanel)
        Me.f_blankProfileActionScriptJPanel.setLayout(blankProfileActionScriptJPanelLayout)
        blankProfileActionScriptJPanelLayout.setHorizontalGroup(blankProfileActionScriptJPanelLayout.createParallelGroup(GroupLayout.f_Alignment.f_LEADING).addGap(0, 9996, JShort.f_MAX_VALUE))
        blankProfileActionScriptJPanelLayout.setVerticalGroup(blankProfileActionScriptJPanelLayout.createParallelGroup(GroupLayout.f_Alignment.f_LEADING).addGap(0, 9967, JShort.f_MAX_VALUE))
        Me.f_genericProfileActionScriptJScrollPane.setViewportView(Me.f_blankProfileActionScriptJPanel)
        Me.f_ifJLabel.setText("Conditions:")
        Me.f_newColorAtJButton.setText("Color Range At")
        Me.f_newColorAtJButton.addActionListener(New GenericProfileActionJPanel_jAnon1(Me))
        Me.f_newTimeIntervalJButton.setText("Time Interval")
        Me.f_newTimeIntervalJButton.addActionListener(New GenericProfileActionJPanel_jAnon2(Me))
        Me.f_newAlwaysJButton.setText("Always On/Off")
        Me.f_newAlwaysJButton.addActionListener(New GenericProfileActionJPanel_jAnon3(Me))
        Dim layout_ As GroupLayout = New GroupLayout(Me)
        Me.setLayout(layout_)
        layout_.setHorizontalGroup(layout_.createParallelGroup(GroupLayout.f_Alignment.f_LEADING).addGroup(layout_.createSequentialGroup().addComponent(Me.f_ifJLabel).addPreferredGap(LayoutStyle.f_ComponentPlacement.f_RELATED).addComponent(Me.f_newColorAtJButton).addPreferredGap(LayoutStyle.f_ComponentPlacement.f_RELATED).addComponent(Me.f_newTimeIntervalJButton).addPreferredGap(LayoutStyle.f_ComponentPlacement.f_RELATED).addComponent(Me.f_newAlwaysJButton).addContainerGap(61, JShort.f_MAX_VALUE)).addComponent(Me.f_genericProfileActionScriptJScrollPane, GroupLayout.f_DEFAULT_SIZE, 440, JShort.f_MAX_VALUE))
        layout_.setVerticalGroup(layout_.createParallelGroup(GroupLayout.f_Alignment.f_LEADING).addGroup(layout_.createSequentialGroup().addGroup(layout_.createParallelGroup(GroupLayout.f_Alignment.f_BASELINE).addComponent(Me.f_ifJLabel, GroupLayout.f_PREFERRED_SIZE, 14, GroupLayout.f_PREFERRED_SIZE).addComponent(Me.f_newColorAtJButton).addComponent(Me.f_newTimeIntervalJButton).addComponent(Me.f_newAlwaysJButton)).addPreferredGap(LayoutStyle.f_ComponentPlacement.f_RELATED).addComponent(Me.f_genericProfileActionScriptJScrollPane, GroupLayout.f_DEFAULT_SIZE, 246, JShort.f_MAX_VALUE)))
        End Sub
    

        Public Overloads Sub newTimeIntervalJButtonActionPerformed(ByVal evt As ActionEvent)
        Me.f_logUtil.putF("New Time Interval Action Condition", Me, "newTimeIntervalJButtonActionPerformed")
        Me.getGenericProfileAction().getGenericProfileActionScript().addCondition(CType(New TimeIntervalActionScriptCondition(), ProfileActionScriptConditionInterface))
        Me.updateProfileActionUI()
        End Sub
    

        Public Overloads Sub newAlwaysJButtonActionPerformed(ByVal evt As ActionEvent)
        Me.f_logUtil.putF("New EveryTime Action Condition", Me, "newEveryTimeJButtonActionPerformed")
        Me.getGenericProfileAction().getGenericProfileActionScript().addCondition(CType(New AlwaysActionScriptCondition(), ProfileActionScriptConditionInterface))
        Me.updateProfileActionUI()
        End Sub
    

        Public Overloads Sub newColorAtJButtonActionPerformed(ByVal evt As ActionEvent)
        Me.f_logUtil.putF("New Color At Action Condition", Me, "newColorAtJButtonActionPerformed")
        Me.getGenericProfileAction().getGenericProfileActionScript().addCondition(CType(New ColorAtActionScriptCondition(), ProfileActionScriptConditionInterface))
        Me.updateProfileActionUI()
        End Sub
    End Class

    Public Class GenericProfileActionJPanel_jAnon1
        Inherits ActionListener
        Public jouter As GenericProfileActionJPanel

        Public Sub New(ByVal jouter As GenericProfileActionJPanel)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Sub actionPerformed(ByVal evt As ActionEvent)
                Me.jouter.newColorAtJButtonActionPerformed(evt)
        End Sub
    End Class

    Public Class GenericProfileActionJPanel_jAnon2
        Inherits ActionListener
        Public jouter As GenericProfileActionJPanel

        Public Sub New(ByVal jouter As GenericProfileActionJPanel)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Sub actionPerformed(ByVal evt As ActionEvent)
                Me.jouter.newTimeIntervalJButtonActionPerformed(evt)
        End Sub
    End Class

    Public Class GenericProfileActionJPanel_jAnon3
        Inherits ActionListener
        Public jouter As GenericProfileActionJPanel

        Public Sub New(ByVal jouter As GenericProfileActionJPanel)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Sub actionPerformed(ByVal evt As ActionEvent)
                Me.jouter.newAlwaysJButtonActionPerformed(evt)
        End Sub
    End Class

End Namespace

