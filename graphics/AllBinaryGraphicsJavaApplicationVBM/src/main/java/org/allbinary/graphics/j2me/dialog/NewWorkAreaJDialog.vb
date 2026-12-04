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

    Public Class NewWorkAreaJDialog
        Inherits JDialog
        Public f_parent As MyFrame
        Public f_dimension As Dimension
        Public f_xSizeJTextField As JTextField
        Public f_ySizeJTextField As JTextField
        Public f_nameJTextField As JTextField
    

        Public Sub New(ByVal parent As MyFrame, ByVal modal As Boolean, ByVal dimension As Dimension, ByVal newName As String)
            MyBase.New(CType(parent, Frame), modal)
        
        Try
            Me.initComponents()
            Me.f_parent = parent
            Me.f_xSizeJTextField = New JTextField("12")
            Me.f_ySizeJTextField = New JTextField("12")
            Me.f_nameJTextField = New JTextField(newName)
            Me.f_dimension = dimension
            Dim submitButton As JButton = New JButton("Ok")
            submitButton.addActionListener(New NewWorkAreaJDialog_jAnon1(Me))
            Me.setSize(150, 100)
            Me.getContentPane().setLayout(New GridLayout(5, 2))
            Me.getContentPane().add(New JLabel("Please enter"))
            Me.getContentPane().add(New JLabel(" the size."))
            Me.getContentPane().add(New JLabel("Name:"))
            Me.getContentPane().add(Me.f_nameJTextField)
            Me.getContentPane().add(New JLabel("X: "))
            Me.getContentPane().add(Me.f_xSizeJTextField)
            Me.getContentPane().add(New JLabel("Y: "))
            Me.getContentPane().add(Me.f_ySizeJTextField)
            Me.getContentPane().add(submitButton)
            Me.show()
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Throw JR.toThrow(e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overloads Sub disposeNewDialog()
        Try
            Dim canvasWidth As Object = JR.boxInteger(Me.f_xSizeJTextField.getText())
            Dim canvasHeight As Object = JR.boxInteger(Me.f_ySizeJTextField.getText())
            Dim newName As String = Me.f_nameJTextField.getText()
            If newName Is Nothing Then
            Throw JR.toThrow(New GraphicsException("No Name", Me, "disposeNewDialog"))
            End If
            Dim workAreaJPanel_ As WorkAreaJPanel = New WorkAreaJPanel(newName, Me.f_dimension, JR.intValue(canvasWidth), JR.intValue(canvasHeight))
            workAreaJPanel_.setLayout(New GridLayout(1, 1))
            Me.f_parent.add(CType(workAreaJPanel_, WorkAreaJPanelInterface))
            Me.dispose()
        Catch jex3 As System.Exception
            Dim jt3 As Object = JR.throwable(jex3)
            If TypeOf jt3 Is JException Then
                Dim e As JException = jt3
            Throw JR.toThrow(e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overloads Sub initComponents()
        Me.addWindowListener(New NewWorkAreaJDialog_jAnon2(Me))
        Me.pack()
        End Sub
    

        Public Overloads Sub closeDialog(ByVal evt As WindowEvent)
        Me.setVisible(False)
        Me.dispose()
        End Sub
    

        Public Shared Overloads Sub main(ByVal args As String())
        Try
            Call New NewWorkAreaJDialog(New MyFrame(), True, New Dimension(100, 100), "testing").show()
        Catch jex4 As System.Exception
            Dim jt4 As Object = JR.throwable(jex4)
            If TypeOf jt4 Is JException Then
                Dim e As JException = jt4
            Else
                Throw
            End If
        End Try
        End Sub
    End Class

    Public Class NewWorkAreaJDialog_jAnon1
        Inherits ActionListener
        Public jouter As NewWorkAreaJDialog

        Public Sub New(ByVal jouter As NewWorkAreaJDialog)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Sub actionPerformed(ByVal evt As ActionEvent)
                    Try
                        Me.jouter.disposeNewDialog()
                    Catch jex2 As System.Exception
                        Dim jt2 As Object = JR.throwable(jex2)
                        If TypeOf jt2 Is JException Then
                            Dim e As JException = jt2
                        Else
                            Throw
                        End If
                    End Try
        End Sub
    End Class

    Public Class NewWorkAreaJDialog_jAnon2
        Inherits WindowAdapter
        Public jouter As NewWorkAreaJDialog

        Public Sub New(ByVal jouter As NewWorkAreaJDialog)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Sub windowClosing(ByVal evt As WindowEvent)
                Me.jouter.closeDialog(evt)
        End Sub
    End Class

End Namespace

