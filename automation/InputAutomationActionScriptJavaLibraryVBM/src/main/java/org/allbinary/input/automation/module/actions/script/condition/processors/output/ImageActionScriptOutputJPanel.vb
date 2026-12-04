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

    Public Class ImageActionScriptOutputJPanel
        Inherits JPanel
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_capturedImageActionScriptOutputInterface As ImageActionScriptOutputInterface
        Public f_capturedImageActionJButton As JButton
        Public f_capturedImageActionJDialog As JDialog
        Public f_displayJCheckBox As JCheckBox
        Public f_itemTypesJList As JList
        Public f_jLabel1 As JLabel
        Public f_jScrollPane1 As JScrollPane
        Public f_okJButton As JButton
        Public f_saveJCheckBox As JCheckBox
        Public f_titleJLabel As JLabel

        Private Sub jfields_ImageActionScriptOutputJPanel()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
        End Sub
    

        Public Sub New(ByVal capturedImageActionScriptOutputInterface As ImageActionScriptOutputInterface)
            Me.jfields_ImageActionScriptOutputJPanel()
        Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, Me.f_commonStrings.f_CONSTRUCTOR)
        Me.initComponents()
        Me.f_capturedImageActionScriptOutputInterface = capturedImageActionScriptOutputInterface
        Me.[set]()
        End Sub
    

        Public Overloads Sub [set]()
        Me.setImageTypeJlistModel()
        Dim imageTypes_ As ImageTypes = Me.f_capturedImageActionScriptOutputInterface.getImageTypes()
        Dim vector As BasicArrayList = imageTypes_.getVector()
        Dim selectedArray As Integer() = New Integer((vector.size()) - 1) {}
        Dim size As Integer = vector.size()
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Dim imageType As InputImageType = CType(vector.[get](index), InputImageType)
            selectedArray(JR.postInc(index)) = imageType.getIndex()
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        Me.f_itemTypesJList.setSelectedIndices(selectedArray)
        If Me.f_capturedImageActionScriptOutputInterface.isSaved() Then
            Me.f_saveJCheckBox.setSelected(True)
        End If
        If Me.f_capturedImageActionScriptOutputInterface.isSaved() Then
            Me.f_displayJCheckBox.setSelected(True)
        End If
        Me.f_capturedImageActionScriptOutputInterface.log()
        End Sub
    

        Public Overloads Sub update()
        Dim anyType As Object() = Me.f_itemTypesJList.getSelectedValues()
        Dim imageTypes_ As ImageTypes = ImageTypes.valueOf(anyType)
        Me.f_capturedImageActionScriptOutputInterface.setImageTypes(imageTypes_)
        If Me.f_saveJCheckBox.isSelected() Then
            Me.f_capturedImageActionScriptOutputInterface.setSaved(True)
        Else
            Me.f_capturedImageActionScriptOutputInterface.setSaved(False)
        End If
        If Me.f_displayJCheckBox.isSelected() Then
            Me.f_capturedImageActionScriptOutputInterface.setDisplay(True)
        Else
            Me.f_capturedImageActionScriptOutputInterface.setDisplay(False)
        End If
        Me.f_capturedImageActionScriptOutputInterface.log()
        End Sub
    

        Public Overloads Sub setImageTypeJlistModel()
        Dim defaultListModel As DefaultListModel = New DefaultListModel()
        Dim vector As BasicArrayList = InputImageType.getAllAsVector()
        Dim size As Integer = vector.size()
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Dim imageType As InputImageType = CType(vector.[get](index), InputImageType)
            defaultListModel.addElement(imageType.getName())
        jcontinue2:
            index += 1
        Loop
        End If
        jbreak2:
        Me.f_itemTypesJList.setModel(defaultListModel)
        End Sub
    

        Public Overridable Overloads Function getCapturedImageActionJDialog() As JDialog
        Return Me.f_capturedImageActionJDialog
        End Function
    

        Public Overridable Overloads Sub setCapturedImageActionJDialog(ByVal capturedImageActionJDialog As JDialog)
        Me.f_capturedImageActionJDialog = capturedImageActionJDialog
        End Sub
    

        Public Overloads Sub initComponents()
        Me.f_capturedImageActionJDialog = New JDialog()
        Me.f_titleJLabel = New JLabel()
        Me.f_okJButton = New JButton()
        Me.f_saveJCheckBox = New JCheckBox()
        Me.f_displayJCheckBox = New JCheckBox()
        Me.f_jScrollPane1 = New JScrollPane()
        Me.f_itemTypesJList = New JList()
        Me.f_capturedImageActionJButton = New JButton()
        Me.f_jLabel1 = New JLabel()
        Me.f_capturedImageActionJDialog.setMinimumSize(New Dimension(250, 250))
        Me.f_titleJLabel.setText("Image Output Options")
        Me.f_okJButton.setText("OK")
        Me.f_okJButton.addActionListener(New ImageActionScriptOutputJPanel_jAnon1(Me))
        Me.f_saveJCheckBox.setText("Save To File")
        Me.f_saveJCheckBox.setBorder(BorderFactory.createEmptyBorder(0, 0, 0, 0))
        Me.f_saveJCheckBox.setMargin(New Insets(0, 0, 0, 0))
        Me.f_displayJCheckBox.setText("Display")
        Me.f_displayJCheckBox.setBorder(BorderFactory.createEmptyBorder(0, 0, 0, 0))
        Me.f_displayJCheckBox.setMargin(New Insets(0, 0, 0, 0))
        Me.f_displayJCheckBox.addActionListener(New ImageActionScriptOutputJPanel_jAnon2(Me))
        Me.f_itemTypesJList.setModel(New ImageActionScriptOutputJPanel_jAnon3(Me))
        Me.f_jScrollPane1.setViewportView(Me.f_itemTypesJList)
        Dim capturedImageActionJDialogLayout As GroupLayout = New GroupLayout(Me.f_capturedImageActionJDialog.getContentPane())
        Me.f_capturedImageActionJDialog.getContentPane().setLayout(capturedImageActionJDialogLayout)
        capturedImageActionJDialogLayout.setHorizontalGroup(capturedImageActionJDialogLayout.createParallelGroup(GroupLayout.f_Alignment.f_LEADING).addGroup(capturedImageActionJDialogLayout.createSequentialGroup().addGroup(capturedImageActionJDialogLayout.createParallelGroup(GroupLayout.f_Alignment.f_LEADING).addGroup(capturedImageActionJDialogLayout.createSequentialGroup().addGap(61, 61, 61).addComponent(Me.f_titleJLabel)).addGroup(capturedImageActionJDialogLayout.createSequentialGroup().addContainerGap().addGroup(capturedImageActionJDialogLayout.createParallelGroup(GroupLayout.f_Alignment.f_LEADING).addGroup(capturedImageActionJDialogLayout.createParallelGroup(GroupLayout.f_Alignment.f_LEADING).addComponent(Me.f_displayJCheckBox).addComponent(Me.f_saveJCheckBox, GroupLayout.f_Alignment.f_TRAILING)).addGroup(capturedImageActionJDialogLayout.createSequentialGroup().addGap(84, 84, 84).addComponent(Me.f_okJButton)))).addGroup(capturedImageActionJDialogLayout.createSequentialGroup().addContainerGap().addComponent(Me.f_jScrollPane1, GroupLayout.f_DEFAULT_SIZE, 216, JShort.f_MAX_VALUE))).addContainerGap()))
        capturedImageActionJDialogLayout.setVerticalGroup(capturedImageActionJDialogLayout.createParallelGroup(GroupLayout.f_Alignment.f_LEADING).addGroup(capturedImageActionJDialogLayout.createSequentialGroup().addComponent(Me.f_titleJLabel).addGap(5, 5, 5).addComponent(Me.f_jScrollPane1, GroupLayout.f_DEFAULT_SIZE, 105, JShort.f_MAX_VALUE).addPreferredGap(LayoutStyle.f_ComponentPlacement.f_RELATED).addComponent(Me.f_saveJCheckBox).addPreferredGap(LayoutStyle.f_ComponentPlacement.f_RELATED).addComponent(Me.f_displayJCheckBox).addGap(9, 9, 9).addComponent(Me.f_okJButton).addContainerGap()))
        Me.setMinimumSize(New Dimension(100, 0))
        Me.f_capturedImageActionJButton.setText("Edit")
        Me.f_capturedImageActionJButton.addActionListener(New ImageActionScriptOutputJPanel_jAnon4(Me))
        Me.f_jLabel1.setText("Capture Image:")
        Dim layout_ As GroupLayout = New GroupLayout(Me)
        Me.setLayout(layout_)
        layout_.setHorizontalGroup(layout_.createParallelGroup(GroupLayout.f_Alignment.f_LEADING).addGroup(layout_.createSequentialGroup().addComponent(Me.f_jLabel1).addPreferredGap(LayoutStyle.f_ComponentPlacement.f_RELATED, GroupLayout.f_DEFAULT_SIZE, JShort.f_MAX_VALUE).addComponent(Me.f_capturedImageActionJButton)))
        layout_.setVerticalGroup(layout_.createParallelGroup(GroupLayout.f_Alignment.f_LEADING).addGroup(layout_.createParallelGroup(GroupLayout.f_Alignment.f_BASELINE).addComponent(Me.f_jLabel1).addComponent(Me.f_capturedImageActionJButton)))
        End Sub
    

        Public Overloads Sub displayJCheckBoxActionPerformed(ByVal evt As ActionEvent)
        End Sub
    

        Public Overloads Sub okJButtonActionPerformed(ByVal evt As ActionEvent)
        Me.update()
        Me.getCapturedImageActionJDialog().setVisible(False)
        End Sub
    

        Public Overloads Sub capturedImageActionJButtonActionPerformed(ByVal evt As ActionEvent)
        Me.getCapturedImageActionJDialog().setVisible(True)
        End Sub
    End Class

    Public Class ImageActionScriptOutputJPanel_jAnon1
        Inherits ActionListener
        Public jouter As ImageActionScriptOutputJPanel

        Public Sub New(ByVal jouter As ImageActionScriptOutputJPanel)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Sub actionPerformed(ByVal evt As ActionEvent)
                Me.jouter.okJButtonActionPerformed(evt)
        End Sub
    End Class

    Public Class ImageActionScriptOutputJPanel_jAnon2
        Inherits ActionListener
        Public jouter As ImageActionScriptOutputJPanel

        Public Sub New(ByVal jouter As ImageActionScriptOutputJPanel)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Sub actionPerformed(ByVal evt As ActionEvent)
                Me.jouter.displayJCheckBoxActionPerformed(evt)
        End Sub
    End Class

    Public Class ImageActionScriptOutputJPanel_jAnon3
        Inherits AbstractListModel
        Public jouter As ImageActionScriptOutputJPanel
        Public f_strings As String()

        Public Sub New(ByVal jouter As ImageActionScriptOutputJPanel)
            MyBase.New()
            Me.jouter = jouter
            Me.f_strings = New String() {"Item 1", "Item 2", "Item 3", "Item 4", "Item 5"}
        End Sub

        Public Overloads Function getSize() As Integer
                Return Me.f_strings.Length
        End Function

        Public Overloads Function getElementAt(ByVal i As Integer) As Object
                Return Me.f_strings(i)
        End Function
    End Class

    Public Class ImageActionScriptOutputJPanel_jAnon4
        Inherits ActionListener
        Public jouter As ImageActionScriptOutputJPanel

        Public Sub New(ByVal jouter As ImageActionScriptOutputJPanel)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Sub actionPerformed(ByVal evt As ActionEvent)
                Me.jouter.capturedImageActionJButtonActionPerformed(evt)
        End Sub
    End Class

End Namespace

