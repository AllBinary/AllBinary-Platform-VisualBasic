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

    Public Class BlankModuleConfigurationJPanel
        Inherits JPanel
        Public f_jLabel1 As JLabel
    

        Public Sub New()
        Me.initComponents()
        End Sub
    

        Public Overloads Sub initComponents()
        Me.f_jLabel1 = New JLabel()
        Me.f_jLabel1.setText("No Configuration Available")
        Dim layout_ As GroupLayout = New GroupLayout(Me)
        Me.setLayout(layout_)
        layout_.setHorizontalGroup(layout_.createParallelGroup(GroupLayout.f_Alignment.f_LEADING).addGroup(GroupLayout.f_Alignment.f_TRAILING, layout_.createSequentialGroup().addContainerGap(231, JShort.f_MAX_VALUE).addComponent(Me.f_jLabel1).addGap(225, 225, 225)))
        layout_.setVerticalGroup(layout_.createParallelGroup(GroupLayout.f_Alignment.f_LEADING).addGroup(layout_.createSequentialGroup().addContainerGap().addComponent(Me.f_jLabel1).addContainerGap(362, JShort.f_MAX_VALUE)))
        End Sub
    End Class

End Namespace

