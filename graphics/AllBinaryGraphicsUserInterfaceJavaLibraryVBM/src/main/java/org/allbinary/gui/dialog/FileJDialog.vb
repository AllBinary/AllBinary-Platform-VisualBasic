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

    Public Class FileJDialog
        Inherits JDialog
        Public f_logUtil As LogUtil
        Public f_finishedListenerInterface As FileJDialogListenerInterface
        Public f_jFileChooser1 As JFileChooser

        Private Sub jfields_FileJDialog()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New()
            MyBase.New()
            Me.jfields_FileJDialog()
        
        Me.initComponents()
        Me.getJFileChooser1().setMultiSelectionEnabled(True)
        End Sub
    

        Public Sub New(ByVal parent As Frame, ByVal modal As Boolean)
            MyBase.New(parent, modal)
            Me.jfields_FileJDialog()
        
        Me.initComponents()
        Me.getJFileChooser1().setMultiSelectionEnabled(True)
        End Sub
    

        Public Overridable Overloads Sub addFinishedListener(ByVal finishedListenerInterface As FileJDialogListenerInterface)
        Me.f_finishedListenerInterface = finishedListenerInterface
        End Sub
    

        Public Overloads Sub initComponents()
        Me.f_jFileChooser1 = New JFileChooser()
        Me.setDefaultCloseOperation(WindowConstants.f_DISPOSE_ON_CLOSE)
        Me.f_jFileChooser1.addActionListener(New FileJDialog_jAnon1(Me))
        Dim layout_ As GroupLayout = New GroupLayout(Me.getContentPane())
        Me.getContentPane().setLayout(layout_)
        layout_.setHorizontalGroup(layout_.createParallelGroup(org.f_jdesktop.f_layout.f_GroupLayout.f_LEADING).add(org.f_jdesktop.f_layout.f_GroupLayout.f_TRAILING, layout_.createSequentialGroup().addContainerGap(org.f_jdesktop.f_layout.f_GroupLayout.f_DEFAULT_SIZE, JShort.f_MAX_VALUE).add(Me.f_jFileChooser1, org.f_jdesktop.f_layout.f_GroupLayout.f_PREFERRED_SIZE, org.f_jdesktop.f_layout.f_GroupLayout.f_DEFAULT_SIZE, org.f_jdesktop.f_layout.f_GroupLayout.f_PREFERRED_SIZE).addContainerGap()))
        layout_.setVerticalGroup(layout_.createParallelGroup(org.f_jdesktop.f_layout.f_GroupLayout.f_LEADING).add(layout_.createSequentialGroup().addContainerGap().add(Me.f_jFileChooser1, org.f_jdesktop.f_layout.f_GroupLayout.f_PREFERRED_SIZE, 357, org.f_jdesktop.f_layout.f_GroupLayout.f_PREFERRED_SIZE).addContainerGap(org.f_jdesktop.f_layout.f_GroupLayout.f_DEFAULT_SIZE, JShort.f_MAX_VALUE)))
        Me.pack()
        End Sub
    

        Public Overloads Sub jFileChooser1ActionPerformed(ByVal evt As ActionEvent)
        Me.f_logUtil.putF("Starting Action Command: " & JR.str(evt.getActionCommand()), Me, "ActionPerformed")
        Dim files As File() = Me.getJFileChooser1().getSelectedFiles()
        If JR.same(evt.getActionCommand(), Me.getJFileChooser1().f_CANCEL_SELECTION) Then
            Me.setVisible(False)
        End If
        If JR.same(evt.getActionCommand(), Me.getJFileChooser1().f_APPROVE_SELECTION) Then
            If (files IsNot Nothing) AndAlso (files.Length > 0) Then
                Me.f_finishedListenerInterface.onFiles(files)
            End If
        End If
        End Sub
    

        Public Shared Overloads Sub main(ByVal args As String())
        EventQueue.invokeLater(New FileJDialog_jAnon2())
        End Sub
    

        Public Overridable Overloads Function getJFileChooser1() As JFileChooser
        Return Me.f_jFileChooser1
        End Function
    

        Public Overridable Overloads Sub setJFileChooser1(ByVal jFileChooser1 As JFileChooser)
        Me.f_jFileChooser1 = jFileChooser1
        End Sub
    End Class

    Public Class FileJDialog_jAnon1
        Inherits ActionListener
        Public jouter As FileJDialog

        Public Sub New(ByVal jouter As FileJDialog)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Sub actionPerformed(ByVal evt As ActionEvent)
                Me.jouter.jFileChooser1ActionPerformed(evt)
        End Sub
    End Class

    Public Class FileJDialog_jAnon2
        Inherits ARunnable

        Public Sub New()
            MyBase.New()
        End Sub

        Public Overloads Overrides Sub run()
                Call New FileJDialog(New JFrame(), True).setVisible(True)
        End Sub
    End Class

End Namespace

