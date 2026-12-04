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

    Public Class BasicTextJDialog
        Inherits JDialog
        Public f_closeListenerInterface As CloseJDialogListenerInterface
        Public f_jButton1 As JButton
        Public f_textJLabel As JLabel
    

        Public Sub New(ByVal parent As Frame, ByVal modal As Boolean, ByVal text As String)
            MyBase.New(parent, modal)
        
        Me.initComponents()
        Me.setText(text)
        End Sub
    

        Public Overridable Overloads Sub setText(ByVal text As String)
        Me.f_textJLabel.setText(text)
        End Sub
    

        Public Overridable Overloads Sub addCloseListener(ByVal closeListenerInterface As CloseJDialogListenerInterface)
        Me.f_closeListenerInterface = closeListenerInterface
        End Sub
    

        Public Sub New(ByVal text As String)
        Me.initComponents()
        Me.f_textJLabel.setText(text)
        End Sub
    

        Public Overloads Sub initComponents()
        Me.f_jButton1 = New JButton()
        Me.f_textJLabel = New JLabel()
        Me.setDefaultCloseOperation(WindowConstants.f_DISPOSE_ON_CLOSE)
        Me.f_jButton1.setText("OK")
        Me.f_jButton1.addActionListener(New BasicTextJDialog_jAnon1(Me))
        Me.f_textJLabel.setText("No Text Set")
        Dim layout_ As GroupLayout = New GroupLayout(Me.getContentPane())
        Me.getContentPane().setLayout(layout_)
        layout_.setHorizontalGroup(layout_.createParallelGroup(GroupLayout.f_Alignment.f_LEADING).addGroup(layout_.createSequentialGroup().addGroup(layout_.createParallelGroup(GroupLayout.f_Alignment.f_LEADING).addGroup(layout_.createSequentialGroup().addGap(80, 80, 80).addComponent(Me.f_jButton1)).addGroup(layout_.createSequentialGroup().addContainerGap().addComponent(Me.f_textJLabel, GroupLayout.f_DEFAULT_SIZE, 184, JShort.f_MAX_VALUE))).addContainerGap()))
        layout_.setVerticalGroup(layout_.createParallelGroup(GroupLayout.f_Alignment.f_LEADING).addGroup(layout_.createSequentialGroup().addGap(20, 20, 20).addComponent(Me.f_textJLabel, GroupLayout.f_PREFERRED_SIZE, 20, GroupLayout.f_PREFERRED_SIZE).addGap(30, 30, 30).addComponent(Me.f_jButton1)))
        Me.pack()
        End Sub
    

        Public Overloads Sub jButton1ActionPerformed(ByVal evt As ActionEvent)
        Me.setVisible(False)
        If Me.f_closeListenerInterface IsNot Nothing Then
            Me.f_closeListenerInterface.onClose()
        End If
        End Sub
    

        Public Shared Overloads Sub main(ByVal args As String())
        EventQueue.invokeLater(New BasicTextJDialog_jAnon2())
        End Sub
    End Class

    Public Class BasicTextJDialog_jAnon1
        Inherits ActionListener
        Public jouter As BasicTextJDialog

        Public Sub New(ByVal jouter As BasicTextJDialog)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Sub actionPerformed(ByVal evt As ActionEvent)
                Me.jouter.jButton1ActionPerformed(evt)
        End Sub
    End Class

    Public Class BasicTextJDialog_jAnon2
        Inherits ARunnable

        Public Sub New()
            MyBase.New()
        End Sub

        Public Overloads Overrides Sub run()
                Call New BasicTextJDialog(New JFrame(), True, "Test").setVisible(True)
        End Sub
    End Class

End Namespace

