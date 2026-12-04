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

    Public Class RemoveActionScriptItemJPanel
        Inherits Panel
        Public f_logUtil As LogUtil
        Public f_genericProfileActionJPanel As GenericProfileActionJPanel
        Public f_profileActionScriptConditionInterface As ProfileActionScriptConditionInterface
        Public f_removeJButton As JButton

        Private Sub jfields_RemoveActionScriptItemJPanel()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New(ByVal genericProfileActionJPanel_ As GenericProfileActionJPanel, ByVal profileActionScriptConditionInterface_ As ProfileActionScriptConditionInterface)
            Me.jfields_RemoveActionScriptItemJPanel()
        Me.initComponents()
        Me.f_genericProfileActionJPanel = genericProfileActionJPanel_
        Me.f_profileActionScriptConditionInterface = profileActionScriptConditionInterface_
        End Sub
    

        Public Overloads Sub initComponents()
        Me.f_removeJButton = New JButton()
        Me.setLayout(New GridLayout())
        Me.f_removeJButton.setText("Remove")
        Me.f_removeJButton.addActionListener(New RemoveActionScriptItemJPanel_jAnon1(Me))
        Me.add(Me.f_removeJButton)
        End Sub
    

        Public Overloads Sub removeJButtonActionPerformed(ByVal evt As ActionEvent)
        Dim genericProfileAction_ As GenericProfileAction = Me.f_genericProfileActionJPanel.getGenericProfileAction()
        If genericProfileAction_ Is Nothing Then
            Me.f_logUtil.putF("GenericProfileAction was null", Me, "removeJButtonActionPerformed")
            Return
        End If
        genericProfileAction_.getGenericProfileActionScript().removeCondition(Me.f_profileActionScriptConditionInterface)
        Me.f_genericProfileActionJPanel.updateProfileActionUI()
        End Sub
    End Class

    Public Class RemoveActionScriptItemJPanel_jAnon1
        Inherits ActionListener
        Public jouter As RemoveActionScriptItemJPanel

        Public Sub New(ByVal jouter As RemoveActionScriptItemJPanel)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Sub actionPerformed(ByVal evt As ActionEvent)
                Me.jouter.removeJButtonActionPerformed(evt)
        End Sub
    End Class

End Namespace

