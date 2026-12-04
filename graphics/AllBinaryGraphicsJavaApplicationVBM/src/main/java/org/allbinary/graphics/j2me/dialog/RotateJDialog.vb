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

    Public Class RotateJDialog
        Inherits JDialog
        Public f_logUtil As LogUtil
        Public f_hashMap As HashMap
        Public f_angleIncrementJTextField As JTextField
        Public f_jButton1 As JButton
        Public f_jLabel1 As JLabel
        Public f_jLabel2 As JLabel
        Public f_jPanel1 As JPanel
        Public f_totalRotationJTextField As JTextField

        Private Sub jfields_RotateJDialog()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_hashMap = StdUtil.getInstance().createHashMap()
        End Sub
    

        Public Sub New(ByVal parent As Frame, ByVal modal As Boolean)
            MyBase.New(parent, modal)
            Me.jfields_RotateJDialog()
        
        Me.initComponents()
        End Sub
    

        Public Overloads Sub initComponents()
        Me.f_angleIncrementJTextField = New JTextField()
        Me.f_jLabel1 = New JLabel()
        Me.f_totalRotationJTextField = New JTextField()
        Me.f_jLabel2 = New JLabel()
        Me.f_jPanel1 = New JPanel()
        Me.f_jButton1 = New JButton()
        Me.setDefaultCloseOperation(WindowConstants.f_DISPOSE_ON_CLOSE)
        Me.f_angleIncrementJTextField.setText("36")
        Me.f_jLabel1.setText("Angle Increment:")
        Me.f_totalRotationJTextField.setText("360")
        Me.f_jLabel2.setText("Total Angular Rotation:")
        Me.f_jButton1.setText("OK")
        Me.f_jButton1.addActionListener(New RotateJDialog_jAnon1(Me))
        Dim jPanel1Layout As GroupLayout = New GroupLayout(Me.f_jPanel1)
        Me.f_jPanel1.setLayout(jPanel1Layout)
        jPanel1Layout.setHorizontalGroup(jPanel1Layout.createParallelGroup(GroupLayout.f_Alignment.f_LEADING).addGroup(jPanel1Layout.createSequentialGroup().addGap(62, 62, 62).addComponent(Me.f_jButton1).addContainerGap(62, JShort.f_MAX_VALUE)))
        jPanel1Layout.setVerticalGroup(jPanel1Layout.createParallelGroup(GroupLayout.f_Alignment.f_LEADING).addComponent(Me.f_jButton1))
        Dim layout_ As GroupLayout = New GroupLayout(Me.getContentPane())
        Me.getContentPane().setLayout(layout_)
        layout_.setHorizontalGroup(layout_.createParallelGroup(GroupLayout.f_Alignment.f_LEADING).addGroup(layout_.createSequentialGroup().addContainerGap().addGroup(layout_.createParallelGroup(GroupLayout.f_Alignment.f_TRAILING).addComponent(Me.f_jLabel1).addComponent(Me.f_jLabel2)).addPreferredGap(LayoutStyle.f_ComponentPlacement.f_UNRELATED).addGroup(layout_.createParallelGroup(GroupLayout.f_Alignment.f_LEADING).addComponent(Me.f_totalRotationJTextField, GroupLayout.f_Alignment.f_TRAILING, GroupLayout.f_DEFAULT_SIZE, 31, JShort.f_MAX_VALUE).addComponent(Me.f_angleIncrementJTextField, GroupLayout.f_Alignment.f_TRAILING, GroupLayout.f_PREFERRED_SIZE, 31, GroupLayout.f_PREFERRED_SIZE)).addContainerGap()).addComponent(Me.f_jPanel1, GroupLayout.f_Alignment.f_TRAILING, GroupLayout.f_DEFAULT_SIZE, GroupLayout.f_DEFAULT_SIZE, JShort.f_MAX_VALUE))
        layout_.setVerticalGroup(layout_.createParallelGroup(GroupLayout.f_Alignment.f_LEADING).addGroup(layout_.createSequentialGroup().addContainerGap().addGroup(layout_.createParallelGroup(GroupLayout.f_Alignment.f_BASELINE).addComponent(Me.f_angleIncrementJTextField, GroupLayout.f_PREFERRED_SIZE, GroupLayout.f_DEFAULT_SIZE, GroupLayout.f_PREFERRED_SIZE).addComponent(Me.f_jLabel1)).addPreferredGap(LayoutStyle.f_ComponentPlacement.f_RELATED).addGroup(layout_.createParallelGroup(GroupLayout.f_Alignment.f_BASELINE).addComponent(Me.f_totalRotationJTextField, GroupLayout.f_PREFERRED_SIZE, GroupLayout.f_DEFAULT_SIZE, GroupLayout.f_PREFERRED_SIZE).addComponent(Me.f_jLabel2)).addPreferredGap(LayoutStyle.f_ComponentPlacement.f_RELATED, 16, JShort.f_MAX_VALUE).addComponent(Me.f_jPanel1, GroupLayout.f_PREFERRED_SIZE, GroupLayout.f_DEFAULT_SIZE, GroupLayout.f_PREFERRED_SIZE).addContainerGap()))
        Me.pack()
        End Sub
    

        Public Overloads Sub jButton1ActionPerformed(ByVal evt As ActionEvent)
        Try
            Me.f_hashMap.put(JInteger.valueOf(0), JInteger.valueOf(Me.f_angleIncrementJTextField.getText()))
            Me.f_hashMap.put(JInteger.valueOf(1), JInteger.valueOf(Me.f_totalRotationJTextField.getText()))
            Call (CType(Me.getParent(), HashMapJDialogListenerInterface)).onHashMap(Me.f_hashMap)
            Me.setVisible(False)
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
            Me.f_logUtil.putF(commonStrings_.f_EXCEPTION, Me, "jButton1ActionPerformed")
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Shared Overloads Sub main(ByVal args As String())
        EventQueue.invokeLater(New RotateJDialog_jAnon2())
        End Sub
    End Class

    Public Class RotateJDialog_jAnon1
        Inherits ActionListener
        Public jouter As RotateJDialog

        Public Sub New(ByVal jouter As RotateJDialog)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Sub actionPerformed(ByVal evt As ActionEvent)
                Me.jouter.jButton1ActionPerformed(evt)
        End Sub
    End Class

    Public Class RotateJDialog_jAnon2
        Inherits ARunnable

        Public Sub New()
            MyBase.New()
        End Sub

        Public Overloads Overrides Sub run()
                Dim dialog As RotateJDialog = New RotateJDialog(New JFrame(), True)
                dialog.addWindowListener(New RotateJDialog_jAnon3(Me))
                dialog.setVisible(True)
        End Sub
    End Class

    Public Class RotateJDialog_jAnon3
        Inherits WindowAdapter
        Public jouter As RotateJDialog_jAnon2

        Public Sub New(ByVal jouter As RotateJDialog_jAnon2)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Sub windowClosing(ByVal e As WindowEvent)
                        JSystem.[exit](0)
        End Sub
    End Class

End Namespace

