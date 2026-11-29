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

    Public Class PropertiesJPanel
        Inherits JPanel
        Public f_rotateJButton As JButton
        Public f_copyVerticalJButton As JButton
        Public f_leftJButton As JButton
        Public f_rotateJPanel As JPanel
        Public f_angleJTextField As JTextField
        Public f_workAreaPropertiesJPanel As JPanel
        Public f_modifierJPanel As JPanel
        Public f_upJButton As JButton
        Public f_jPanel8 As JPanel
        Public f_downJButton As JButton
        Public f_jPanel7 As JPanel
        Public f_rightJButton As JButton
        Public f_copyHorizontalJButton As JButton
    

        Public Sub New()
        Me.initComponents()
        End Sub
    

        Public Overridable Overloads Sub [set](ByVal panel As JPanel)
        Me.f_workAreaPropertiesJPanel.add(panel)
        Me.repaint()
        End Sub
    

        Public Overloads Sub initComponents()
        Me.f_workAreaPropertiesJPanel = New JPanel()
        Me.f_modifierJPanel = New JPanel()
        Me.f_copyVerticalJButton = New JButton()
        Me.f_copyHorizontalJButton = New JButton()
        Me.f_rotateJPanel = New JPanel()
        Me.f_rotateJButton = New JButton()
        Me.f_angleJTextField = New JTextField()
        Me.f_jPanel7 = New JPanel()
        Me.f_upJButton = New JButton()
        Me.f_downJButton = New JButton()
        Me.f_jPanel8 = New JPanel()
        Me.f_leftJButton = New JButton()
        Me.f_rightJButton = New JButton()
        Me.setLayout(New GridLayout(2, 1))
        Me.f_workAreaPropertiesJPanel.setLayout(New GridLayout())
        Me.add(Me.f_workAreaPropertiesJPanel)
        Me.f_modifierJPanel.setLayout(New GridLayout(6, 0))
        Me.f_copyVerticalJButton.setFont(New Font("Dialog", 0, 10))
        Me.f_copyVerticalJButton.setText("Copy Vertical")
        Me.f_modifierJPanel.add(Me.f_copyVerticalJButton)
        Me.f_copyHorizontalJButton.setFont(New Font("Dialog", 0, 10))
        Me.f_copyHorizontalJButton.setText("Copy Horizontal")
        Me.f_modifierJPanel.add(Me.f_copyHorizontalJButton)
        Me.f_rotateJPanel.setLayout(New GridLayout(1, 2))
        Me.f_rotateJButton.setFont(New Font("Dialog", 0, 10))
        Me.f_rotateJButton.setText("Rotate")
        Me.f_rotateJPanel.add(Me.f_rotateJButton)
        Me.f_angleJTextField.setText("Angle")
        Me.f_rotateJPanel.add(Me.f_angleJTextField)
        Me.f_modifierJPanel.add(Me.f_rotateJPanel)
        Me.f_jPanel7.setLayout(New GridLayout(1, 2))
        Me.f_upJButton.setFont(New Font("Dialog", 0, 10))
        Me.f_upJButton.setText("Up")
        Me.f_jPanel7.add(Me.f_upJButton)
        Me.f_downJButton.setFont(New Font("Dialog", 0, 10))
        Me.f_downJButton.setText("Down")
        Me.f_jPanel7.add(Me.f_downJButton)
        Me.f_modifierJPanel.add(Me.f_jPanel7)
        Me.f_jPanel8.setLayout(New GridLayout(1, 2))
        Me.f_leftJButton.setFont(New Font("Dialog", 0, 10))
        Me.f_leftJButton.setText("Left")
        Me.f_jPanel8.add(Me.f_leftJButton)
        Me.f_rightJButton.setFont(New Font("Dialog", 0, 10))
        Me.f_rightJButton.setText("Right")
        Me.f_jPanel8.add(Me.f_rightJButton)
        Me.f_modifierJPanel.add(Me.f_jPanel8)
        Me.add(Me.f_modifierJPanel)
        End Sub
    End Class

End Namespace

