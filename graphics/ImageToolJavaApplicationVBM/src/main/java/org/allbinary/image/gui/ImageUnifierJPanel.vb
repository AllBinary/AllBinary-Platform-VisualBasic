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

    Public Class ImageUnifierJPanel
        Inherits JPanel
        Implements ImageProcessorInputCompositeInterface
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_imageStrings As ImageStrings
        Public f_imagesRatioUtil As ImagesRatioUtil
        Public f_imageProcessorInput As ImageProcessorInput
        Public f_icon As ImageIconUnique()
        Public f_imageUnifierProperties As ImageUnifierProperties
        Public f_result As BufferedImage
        Public f_isImageFillIn As Boolean
        Public f_avgRatioJTextField As JTextField
        Public f_cellHeightJTextField As JTextField
        Public f_cellRatioJTextField As JTextField
        Public f_cellWidthJTextField As JTextField
        Public f_columnsJTextField As JTextField
        Public f_downJButton As JButton
        Public f_fudgeItJButton As JButton
        Public f_imageJList As JList
        Public f_jButton1 As JButton
        Public f_jButton2 As JButton
        Public f_jButtonOrder As JButton
        Public f_jLabel1 As JLabel
        Public f_jLabel2 As JLabel
        Public f_jLabel3 As JLabel
        Public f_jLabel4 As JLabel
        Public f_jLabel5 As JLabel
        Public f_jLabel6 As JLabel
        Public f_jPanel1 As JPanel
        Public f_jScrollPane1 As JScrollPane
        Public f_jScrollPane2 As JScrollPane
        Public f_rowsJTextField As JTextField
        Public f_upJButton As JButton

        Private Sub jfields_ImageUnifierJPanel()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
            Me.f_imageStrings = ImageStrings.getInstance()
            Me.f_imagesRatioUtil = ImagesRatioUtil.getInstance()
            Me.f_isImageFillIn = True
        End Sub
    

        Public Sub New(ByVal imageProcessorInput_ As ImageProcessorInput)
            Me.jfields_ImageUnifierJPanel()
        Me.initComponents()
        Me.setImageProcessorInput(imageProcessorInput_)
        End Sub
    

        Public Overridable Overloads Sub init()
        Try
            Dim imageProcessorInput_ As ImageProcessorInput = Me.getImageProcessorInput()
            Dim bufferedImageArray As BufferedImage() = imageProcessorInput_.getBufferedImageArray()
            Me.f_icon = New ImageIconUnique((bufferedImageArray.Length) - 1) {}
            Dim defaultListModel As DefaultListModel = New DefaultListModel()
            If True Then
            Dim index As Integer = 0
            Do While index < bufferedImageArray.Length
                Dim width As Double = bufferedImageArray(index).getWidth()
                Dim height As Double = bufferedImageArray(index).getHeight()
                Dim newWidth As Integer = 52
                Dim oldRatio As Double = width / height
                Dim newHeight As Integer = JR.d2i((newWidth / oldRatio))
                Dim iconBufferedImage As BufferedImage = ImageUtil.getInstance().createBufferedImage(bufferedImageArray(index), newWidth, newHeight, True)
                Me.f_icon(index) = New ImageIconUnique(iconBufferedImage, index)
                defaultListModel.addElement(Me.f_icon(index))
            jcontinue1:
                index += 1
            Loop
            End If
            jbreak1:
            Me.f_imageJList.setModel(defaultListModel)
            Me.updateOnPropertiesChange()
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, Me.f_commonStrings.f_INIT, e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overloads Sub updateImage()
        Try
            Dim bufferedImageArray As BufferedImage() = Me.getImageProcessorInput().getBufferedImageArray()
            Dim tempBufferedImageArray As BufferedImage() = New BufferedImage((bufferedImageArray.Length) - 1) {}
            If True Then
            Dim index As Integer = 0
            Do While index < bufferedImageArray.Length
                Dim indexedImageIcon As ImageIconUnique = CType(Me.f_imageJList.getModel().getElementAt(index), ImageIconUnique)
                Dim bufferedImage As BufferedImage = ImageUtil.getInstance().createBufferedImage(bufferedImageArray(indexedImageIcon.getId()), Me.f_imageUnifierProperties.getImageUnifierCell().getWidth(), Me.f_imageUnifierProperties.getImageUnifierCell().getHeight(), False)
                tempBufferedImageArray(index) = bufferedImage
            jcontinue2:
                index += 1
            Loop
            End If
            jbreak2:
            Dim totalImages As Integer = Me.f_imageUnifierProperties.getRows() * Me.f_imageUnifierProperties.getColumns()
            Dim averageRatio As Double = Me.f_imagesRatioUtil.getAverage(tempBufferedImageArray, totalImages)
            Dim averageRatioString As String = JR.toString(JR.boxDouble(averageRatio))
            If JString.length(averageRatioString) > 4 Then
                averageRatioString = JString.substring(averageRatioString, 0, 4)
            End If
            Me.f_avgRatioJTextField.setText(averageRatioString)
            Me.f_fudgeItJButton.setEnabled(False)
            If Not (Me.f_imagesRatioUtil.isEqual(tempBufferedImageArray, totalImages)) Then
                If Me.f_isImageFillIn Then
                    Me.f_fudgeItJButton.setEnabled(True)
                End If
            End If
            Me.updateImage(tempBufferedImageArray)
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "updateImage", e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overloads Sub updateImageWithFudgedImages()
        Try
            Dim bufferedImageArray As BufferedImage() = Me.getImageProcessorInput().getBufferedImageArray()
            Dim tempBufferedImageArray As BufferedImage() = New BufferedImage((bufferedImageArray.Length) - 1) {}
            If True Then
            Dim index As Integer = 0
            Do While index < bufferedImageArray.Length
                Dim indexedImageIcon As ImageIconUnique = CType(Me.f_imageJList.getModel().getElementAt(index), ImageIconUnique)
                Dim bufferedImage As BufferedImage = ImageUtil.getInstance().createBufferedImage(bufferedImageArray(indexedImageIcon.getId()), Me.f_imageUnifierProperties.getImageUnifierCell().getWidth(), Me.f_imageUnifierProperties.getImageUnifierCell().getHeight(), False)
                tempBufferedImageArray(index) = bufferedImage
            jcontinue3:
                index += 1
            Loop
            End If
            jbreak3:
            Dim totalImages As Integer = Me.f_imageUnifierProperties.getRows() * Me.f_imageUnifierProperties.getColumns()
            Dim averageRatio As Double = Me.f_imagesRatioUtil.getAverage(tempBufferedImageArray, totalImages)
            Dim fudgedBufferedImageArray As BufferedImage() = Me.f_imagesRatioUtil.fudge(tempBufferedImageArray, totalImages, averageRatio)
            Me.updateImage(fudgedBufferedImageArray)
        Catch jex3 As System.Exception
            Dim jt3 As Object = JR.throwable(jex3)
            If TypeOf jt3 Is JException Then
                Dim e As JException = jt3
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "updateImageWithFudgedImages", e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overloads Sub updateImage(ByVal tempBufferedImageArray As BufferedImage())
        Me.f_result = ImageUnifierUtil.getInstance().getImage(tempBufferedImageArray, Me.f_imageUnifierProperties)
        Dim image_ As Icon = New ImageIcon(Me.f_result)
        Dim label As JLabel = New JLabel(image_)
        Me.f_jScrollPane2.getViewport().add(label)
        Me.updateUI()
        End Sub
    

        Public Overloads Sub updateOnPropertiesChange()
        If (((Me.f_rowsJTextField.getText().length() > 0) AndAlso (Me.f_columnsJTextField.getText().length() > 0)) AndAlso (Me.f_cellWidthJTextField.getText().length() > 0)) AndAlso (Me.f_cellHeightJTextField.getText().length() > 0) Then
            Me.f_imageUnifierProperties = New ImageUnifierProperties()
            Me.f_imageUnifierProperties.setRows(JR.boxInteger(Me.f_rowsJTextField.getText()))
            Me.f_imageUnifierProperties.setColumns(JR.boxInteger(Me.f_columnsJTextField.getText()))
            Dim imageUnifierCell_ As ImageUnifierCell = New ImageUnifierCell(JR.boxInteger(Me.f_cellWidthJTextField.getText()), JR.boxInteger(Me.f_cellHeightJTextField.getText()))
            Me.f_imageUnifierProperties.setImageUnifierCell(imageUnifierCell_)
            Dim cellRatio As Double = ((CDbl(imageUnifierCell_.getWidth())) / imageUnifierCell_.getHeight())
            Dim cellRatioString As String = JR.toString(JR.boxDouble(cellRatio))
            If JString.length(cellRatioString) > 4 Then
                cellRatioString = JString.substring(cellRatioString, 0, 4)
            End If
            Me.f_cellRatioJTextField.setText(cellRatioString)
            Me.updateImage()
        End If
        End Sub
    

        Public Overloads Sub initComponents()
        Dim commonPhoneStrings_ As CommonPhoneStrings = CommonPhoneStrings.getInstance()
        Me.f_jScrollPane1 = New JScrollPane()
        Me.f_imageJList = New JList()
        Me.f_jScrollPane2 = New JScrollPane()
        Me.f_jPanel1 = New JPanel()
        Me.f_jButton1 = New JButton()
        Me.f_upJButton = New JButton()
        Me.f_downJButton = New JButton()
        Me.f_fudgeItJButton = New JButton()
        Me.f_jLabel2 = New JLabel()
        Me.f_columnsJTextField = New JTextField()
        Me.f_jLabel1 = New JLabel()
        Me.f_rowsJTextField = New JTextField()
        Me.f_jLabel3 = New JLabel()
        Me.f_cellWidthJTextField = New JTextField()
        Me.f_jLabel4 = New JLabel()
        Me.f_cellHeightJTextField = New JTextField()
        Me.f_jLabel5 = New JLabel()
        Me.f_cellRatioJTextField = New JTextField()
        Me.f_jLabel6 = New JLabel()
        Me.f_avgRatioJTextField = New JTextField()
        Me.f_jButton2 = New JButton()
        Me.f_jButtonOrder = New JButton()
        Me.setMinimumSize(New Dimension(500, 375))
        Me.setPreferredSize(New Dimension(0, 0))
        Me.f_imageJList.setMinimumSize(New Dimension(50, 0))
        Me.f_jScrollPane1.setViewportView(Me.f_imageJList)
        Me.f_jButton1.setText("Save")
        Me.f_jButton1.addActionListener(New ImageUnifierJPanel_jAnon1(Me))
        Me.f_upJButton.setText("Up")
        Me.f_upJButton.addActionListener(New ImageUnifierJPanel_jAnon2(Me))
        Me.f_downJButton.setText("Down")
        Me.f_downJButton.addActionListener(New ImageUnifierJPanel_jAnon3(Me))
        Me.f_fudgeItJButton.setText("Fudge It!")
        Me.f_fudgeItJButton.addActionListener(New ImageUnifierJPanel_jAnon4(Me))
        Me.f_jLabel2.setText("Columns:")
        Me.f_columnsJTextField.setText(commonPhoneStrings_.f_TWO)
        Me.f_columnsJTextField.addActionListener(New ImageUnifierJPanel_jAnon5(Me))
        Me.f_columnsJTextField.addPropertyChangeListener(New ImageUnifierJPanel_jAnon6(Me))
        Me.f_columnsJTextField.addKeyListener(New ImageUnifierJPanel_jAnon7(Me))
        Me.f_jLabel1.setText("Rows:")
        Me.f_rowsJTextField.setText(commonPhoneStrings_.f_TWO)
        Me.f_rowsJTextField.addActionListener(New ImageUnifierJPanel_jAnon8(Me))
        Me.f_jLabel3.setText("Cell Width:")
        Me.f_cellWidthJTextField.setText("200")
        Me.f_cellWidthJTextField.addActionListener(New ImageUnifierJPanel_jAnon9(Me))
        Me.f_jLabel4.setText("Cell Height:")
        Me.f_cellHeightJTextField.setText("150")
        Me.f_cellHeightJTextField.addActionListener(New ImageUnifierJPanel_jAnon10(Me))
        Me.f_jLabel5.setText("Cell Ratio:")
        Me.f_cellRatioJTextField.setEditable(False)
        Me.f_jLabel6.setText("Avg Image Ratio:")
        Me.f_avgRatioJTextField.setEditable(False)
        Me.f_jButton2.setText(Me.f_commonStrings.f_UPDATE)
        Me.f_jButton2.addActionListener(New ImageUnifierJPanel_jAnon11(Me))
        Me.f_jButtonOrder.setText("Order")
        Me.f_jButtonOrder.addActionListener(New ImageUnifierJPanel_jAnon12(Me))
        Dim jPanel1Layout As GroupLayout = New GroupLayout(Me.f_jPanel1)
        Me.f_jPanel1.setLayout(jPanel1Layout)
        jPanel1Layout.setHorizontalGroup(jPanel1Layout.createParallelGroup(GroupLayout.f_Alignment.f_LEADING).addGroup(GroupLayout.f_Alignment.f_TRAILING, jPanel1Layout.createSequentialGroup().addContainerGap().addGroup(jPanel1Layout.createParallelGroup(GroupLayout.f_Alignment.f_TRAILING).addComponent(Me.f_jButton1, GroupLayout.f_DEFAULT_SIZE, 151, JShort.f_MAX_VALUE).addGroup(jPanel1Layout.createSequentialGroup().addComponent(Me.f_upJButton, GroupLayout.f_PREFERRED_SIZE, 71, GroupLayout.f_PREFERRED_SIZE).addPreferredGap(LayoutStyle.f_ComponentPlacement.f_RELATED, 10, JShort.f_MAX_VALUE).addComponent(Me.f_downJButton, GroupLayout.f_PREFERRED_SIZE, 70, GroupLayout.f_PREFERRED_SIZE)).addComponent(Me.f_fudgeItJButton, GroupLayout.f_Alignment.f_LEADING, GroupLayout.f_DEFAULT_SIZE, 151, JShort.f_MAX_VALUE).addGroup(GroupLayout.f_Alignment.f_LEADING, jPanel1Layout.createSequentialGroup().addComponent(Me.f_jLabel3).addPreferredGap(LayoutStyle.f_ComponentPlacement.f_RELATED, 99, GroupLayout.f_PREFERRED_SIZE)).addGroup(GroupLayout.f_Alignment.f_LEADING, jPanel1Layout.createSequentialGroup().addComponent(Me.f_jLabel4).addPreferredGap(LayoutStyle.f_ComponentPlacement.f_RELATED, 96, GroupLayout.f_PREFERRED_SIZE)).addComponent(Me.f_avgRatioJTextField, GroupLayout.f_Alignment.f_LEADING, GroupLayout.f_DEFAULT_SIZE, 151, JShort.f_MAX_VALUE).addComponent(Me.f_jLabel6, GroupLayout.f_Alignment.f_LEADING, GroupLayout.f_DEFAULT_SIZE, 151, JShort.f_MAX_VALUE).addComponent(Me.f_cellRatioJTextField, GroupLayout.f_Alignment.f_LEADING, GroupLayout.f_DEFAULT_SIZE, 151, JShort.f_MAX_VALUE).addComponent(Me.f_jLabel5, GroupLayout.f_Alignment.f_LEADING, GroupLayout.f_DEFAULT_SIZE, 151, JShort.f_MAX_VALUE).addComponent(Me.f_cellHeightJTextField, GroupLayout.f_Alignment.f_LEADING, GroupLayout.f_DEFAULT_SIZE, 151, JShort.f_MAX_VALUE).addComponent(Me.f_cellWidthJTextField, GroupLayout.f_Alignment.f_LEADING, GroupLayout.f_DEFAULT_SIZE, 151, JShort.f_MAX_VALUE).addComponent(Me.f_jButton2, GroupLayout.f_Alignment.f_LEADING, GroupLayout.f_DEFAULT_SIZE, 151, JShort.f_MAX_VALUE).addGroup(GroupLayout.f_Alignment.f_LEADING, jPanel1Layout.createSequentialGroup().addGroup(jPanel1Layout.createParallelGroup(GroupLayout.f_Alignment.f_LEADING).addComponent(Me.f_jLabel2).addComponent(Me.f_jLabel1)).addPreferredGap(LayoutStyle.f_ComponentPlacement.f_RELATED).addGroup(jPanel1Layout.createParallelGroup(GroupLayout.f_Alignment.f_LEADING).addComponent(Me.f_rowsJTextField, GroupLayout.f_DEFAULT_SIZE, 103, JShort.f_MAX_VALUE).addGroup(jPanel1Layout.createSequentialGroup().addComponent(Me.f_columnsJTextField, GroupLayout.f_DEFAULT_SIZE, 102, JShort.f_MAX_VALUE).addGap(1, 1, 1)))).addComponent(Me.f_jButtonOrder, GroupLayout.f_DEFAULT_SIZE, 151, JShort.f_MAX_VALUE)).addContainerGap()))
        jPanel1Layout.setVerticalGroup(jPanel1Layout.createParallelGroup(GroupLayout.f_Alignment.f_LEADING).addGroup(jPanel1Layout.createSequentialGroup().addContainerGap().addComponent(Me.f_jButton1).addPreferredGap(LayoutStyle.f_ComponentPlacement.f_RELATED).addGroup(jPanel1Layout.createParallelGroup(GroupLayout.f_Alignment.f_BASELINE).addComponent(Me.f_upJButton).addComponent(Me.f_downJButton)).addPreferredGap(LayoutStyle.f_ComponentPlacement.f_RELATED).addComponent(Me.f_jButtonOrder).addPreferredGap(LayoutStyle.f_ComponentPlacement.f_RELATED).addComponent(Me.f_fudgeItJButton).addPreferredGap(LayoutStyle.f_ComponentPlacement.f_RELATED).addGroup(jPanel1Layout.createParallelGroup(GroupLayout.f_Alignment.f_BASELINE).addComponent(Me.f_jLabel2).addComponent(Me.f_columnsJTextField, GroupLayout.f_PREFERRED_SIZE, GroupLayout.f_DEFAULT_SIZE, GroupLayout.f_PREFERRED_SIZE)).addPreferredGap(LayoutStyle.f_ComponentPlacement.f_RELATED).addGroup(jPanel1Layout.createParallelGroup(GroupLayout.f_Alignment.f_BASELINE).addComponent(Me.f_jLabel1).addComponent(Me.f_rowsJTextField, GroupLayout.f_PREFERRED_SIZE, GroupLayout.f_DEFAULT_SIZE, GroupLayout.f_PREFERRED_SIZE)).addPreferredGap(LayoutStyle.f_ComponentPlacement.f_RELATED).addComponent(Me.f_jLabel3).addPreferredGap(LayoutStyle.f_ComponentPlacement.f_RELATED).addComponent(Me.f_cellWidthJTextField, GroupLayout.f_PREFERRED_SIZE, GroupLayout.f_DEFAULT_SIZE, GroupLayout.f_PREFERRED_SIZE).addPreferredGap(LayoutStyle.f_ComponentPlacement.f_RELATED).addComponent(Me.f_jLabel4).addPreferredGap(LayoutStyle.f_ComponentPlacement.f_RELATED).addComponent(Me.f_cellHeightJTextField, GroupLayout.f_PREFERRED_SIZE, GroupLayout.f_DEFAULT_SIZE, GroupLayout.f_PREFERRED_SIZE).addPreferredGap(LayoutStyle.f_ComponentPlacement.f_RELATED).addComponent(Me.f_jButton2).addPreferredGap(LayoutStyle.f_ComponentPlacement.f_RELATED).addComponent(Me.f_jLabel5).addPreferredGap(LayoutStyle.f_ComponentPlacement.f_RELATED, GroupLayout.f_DEFAULT_SIZE, JShort.f_MAX_VALUE).addComponent(Me.f_cellRatioJTextField, GroupLayout.f_PREFERRED_SIZE, GroupLayout.f_DEFAULT_SIZE, GroupLayout.f_PREFERRED_SIZE).addGap(7, 7, 7).addComponent(Me.f_jLabel6).addPreferredGap(LayoutStyle.f_ComponentPlacement.f_RELATED).addComponent(Me.f_avgRatioJTextField, GroupLayout.f_PREFERRED_SIZE, GroupLayout.f_DEFAULT_SIZE, GroupLayout.f_PREFERRED_SIZE).addGap(66, 66, 66)))
        Dim layout_ As GroupLayout = New GroupLayout(Me)
        Me.setLayout(layout_)
        layout_.setHorizontalGroup(layout_.createParallelGroup(GroupLayout.f_Alignment.f_LEADING).addGroup(layout_.createSequentialGroup().addComponent(Me.f_jScrollPane1, GroupLayout.f_PREFERRED_SIZE, 84, GroupLayout.f_PREFERRED_SIZE).addPreferredGap(LayoutStyle.f_ComponentPlacement.f_RELATED).addComponent(Me.f_jPanel1, GroupLayout.f_PREFERRED_SIZE, GroupLayout.f_DEFAULT_SIZE, GroupLayout.f_PREFERRED_SIZE).addPreferredGap(LayoutStyle.f_ComponentPlacement.f_RELATED).addComponent(Me.f_jScrollPane2, GroupLayout.f_DEFAULT_SIZE, 527, JShort.f_MAX_VALUE)))
        layout_.setVerticalGroup(layout_.createParallelGroup(GroupLayout.f_Alignment.f_LEADING).addGroup(GroupLayout.f_Alignment.f_TRAILING, layout_.createSequentialGroup().addGroup(layout_.createParallelGroup(GroupLayout.f_Alignment.f_TRAILING).addComponent(Me.f_jPanel1, GroupLayout.f_Alignment.f_LEADING, 0, 445, JShort.f_MAX_VALUE).addComponent(Me.f_jScrollPane2, GroupLayout.f_Alignment.f_LEADING, GroupLayout.f_DEFAULT_SIZE, 445, JShort.f_MAX_VALUE).addComponent(Me.f_jScrollPane1, GroupLayout.f_Alignment.f_LEADING, GroupLayout.f_DEFAULT_SIZE, 445, JShort.f_MAX_VALUE)).addContainerGap()))
        End Sub
    

        Public Overloads Sub jButton2ActionPerformed(ByVal evt As ActionEvent)
        Me.updateOnPropertiesChange()
        End Sub
    

        Public Overloads Sub columnsJTextFieldKeyPressed(ByVal evt As KeyEvent)
        End Sub
    

        Public Overloads Sub columnsJTextFieldKeyTyped(ByVal evt As KeyEvent)
        End Sub
    

        Public Overloads Sub columnsJTextFieldPropertyChange(ByVal evt As PropertyChangeEvent)
        End Sub
    

        Public Overloads Sub fudgeItJButtonActionPerformed(ByVal evt As ActionEvent)
        Me.updateImageWithFudgedImages()
        End Sub
    

        Public Overloads Sub cellHeightJTextFieldActionPerformed(ByVal evt As ActionEvent)
        Me.updateOnPropertiesChange()
        End Sub
    

        Public Overloads Sub cellWidthJTextFieldActionPerformed(ByVal evt As ActionEvent)
        Me.updateOnPropertiesChange()
        End Sub
    

        Public Overloads Sub columnsJTextFieldActionPerformed(ByVal evt As ActionEvent)
        Me.updateOnPropertiesChange()
        End Sub
    

        Public Overloads Sub rowsJTextFieldActionPerformed(ByVal evt As ActionEvent)
        Me.updateOnPropertiesChange()
        End Sub
    

        Public Overloads Sub jButton1ActionPerformed(ByVal evt As ActionEvent)
        Try
            Dim fileArray As File() = Me.f_imageProcessorInput.getFiles()
            Dim file_ As File = fileArray(0)
            Dim filePath As String = file_.getAbsolutePath()
            Dim extensionIndex As Integer = JString.indexOf(filePath, Me.f_imageStrings.f_PNG_EXTENSION)
            filePath = JR.toString(New StringMaker().append(JString.substring(filePath, 0, extensionIndex)).append(CommonSeps.getInstance().f_UNDERSCORE).appendint(CInt(Me.f_imageUnifierProperties.getColumns())).append("_By_").appendint(CInt(Me.f_imageUnifierProperties.getRows())).append("_Unified").append(Me.f_imageStrings.f_PNG_EXTENSION))
            Me.f_logUtil.putF("New File Path: " & JR.str(filePath), Me, StringUtil.getInstance().f_EMPTY_STRING)
            Dim outputFile As File = New File(filePath)
            ImagePersistanceUtil.getInstance().saveWithBatik(FileWrapperUtil.wrapFile(outputFile), Me.f_result)
        Catch jex4 As System.Exception
            Dim jt4 As Object = JR.throwable(jex4)
            If TypeOf jt4 Is JException Then
                Dim e As JException = jt4
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "jButton1ActionPerformed", e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overloads Sub downJButtonActionPerformed(ByVal evt As ActionEvent)
        Dim index As Integer = Me.f_imageJList.getSelectedIndex()
        Dim defaultListModel As DefaultListModel = CType(Me.f_imageJList.getModel(), DefaultListModel)
        If (index >= 0) AndAlso ((index + 1) < defaultListModel.size()) Then
            Dim indexedImageIcon As ImageIconUnique = CType(defaultListModel.remove(index), ImageIconUnique)
            defaultListModel.insertElementAt(indexedImageIcon, index + 1)
            Me.f_imageJList.setSelectedIndex(index + 1)
            Me.updateImage()
        End If
        End Sub
    

        Public Overloads Sub upJButtonActionPerformed(ByVal evt As ActionEvent)
        Dim index As Integer = Me.f_imageJList.getSelectedIndex()
        If index > 0 Then
            Dim defaultListModel As DefaultListModel = CType(Me.f_imageJList.getModel(), DefaultListModel)
            Dim indexedImageIcon As ImageIconUnique = CType(defaultListModel.remove(index), ImageIconUnique)
            defaultListModel.insertElementAt(indexedImageIcon, index - 1)
            Me.f_imageJList.setSelectedIndex(index - 1)
            Me.updateImage()
        End If
        End Sub
    

        Public Overloads Sub jButtonOrderActionPerformed(ByVal evt As ActionEvent)
        Dim defaultListModel As DefaultListModel = CType(Me.f_imageJList.getModel(), DefaultListModel)
        Dim size As Integer = defaultListModel.size()
        Dim last As Integer = size - 1
        If True Then
        Dim index As Integer = last
        Do While index >= 0
            Dim indexedImageIcon As ImageIconUnique = CType(defaultListModel.remove(last), ImageIconUnique)
            defaultListModel.insertElementAt(indexedImageIcon, last - index)
        jcontinue4:
            index -= 1
        Loop
        End If
        jbreak4:
        If size > 0 Then
            Me.f_imageJList.setSelectedIndex(0)
            Me.updateImage()
        End If
        End Sub
    

        Public Overridable Overloads Function getImageProcessorInput() As ImageProcessorInput
        Return Me.f_imageProcessorInput
        End Function
    

        Public Overridable Overloads Sub setImageProcessorInput(ByVal imageProcessorInput_ As ImageProcessorInput)
        Me.f_imageProcessorInput = imageProcessorInput_
        Me.init()
        End Sub

        Private Function jimpl_ImageProcessorInputCompositeInterface_getImageProcessorInput_1() As ImageProcessorInput Implements ImageProcessorInputCompositeInterface.getImageProcessorInput
            Return Me.getImageProcessorInput()
        End Function

        Private Sub jimpl_ImageProcessorInputCompositeInterface_setImageProcessorInput_2(ByVal jp0 As ImageProcessorInput) Implements ImageProcessorInputCompositeInterface.setImageProcessorInput
            Me.setImageProcessorInput(jp0)
        End Sub
    End Class

    Public Class ImageUnifierJPanel_jAnon1
        Inherits ActionListener
        Public jouter As ImageUnifierJPanel

        Public Sub New(ByVal jouter As ImageUnifierJPanel)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Sub actionPerformed(ByVal evt As ActionEvent)
                Me.jouter.jButton1ActionPerformed(evt)
        End Sub
    End Class

    Public Class ImageUnifierJPanel_jAnon2
        Inherits ActionListener
        Public jouter As ImageUnifierJPanel

        Public Sub New(ByVal jouter As ImageUnifierJPanel)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Sub actionPerformed(ByVal evt As ActionEvent)
                Me.jouter.upJButtonActionPerformed(evt)
        End Sub
    End Class

    Public Class ImageUnifierJPanel_jAnon3
        Inherits ActionListener
        Public jouter As ImageUnifierJPanel

        Public Sub New(ByVal jouter As ImageUnifierJPanel)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Sub actionPerformed(ByVal evt As ActionEvent)
                Me.jouter.downJButtonActionPerformed(evt)
        End Sub
    End Class

    Public Class ImageUnifierJPanel_jAnon4
        Inherits ActionListener
        Public jouter As ImageUnifierJPanel

        Public Sub New(ByVal jouter As ImageUnifierJPanel)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Sub actionPerformed(ByVal evt As ActionEvent)
                Me.jouter.fudgeItJButtonActionPerformed(evt)
        End Sub
    End Class

    Public Class ImageUnifierJPanel_jAnon5
        Inherits ActionListener
        Public jouter As ImageUnifierJPanel

        Public Sub New(ByVal jouter As ImageUnifierJPanel)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Sub actionPerformed(ByVal evt As ActionEvent)
                Me.jouter.columnsJTextFieldActionPerformed(evt)
        End Sub
    End Class

    Public Class ImageUnifierJPanel_jAnon6
        Inherits PropertyChangeListener
        Public jouter As ImageUnifierJPanel

        Public Sub New(ByVal jouter As ImageUnifierJPanel)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Sub propertyChange(ByVal evt As PropertyChangeEvent)
                Me.jouter.columnsJTextFieldPropertyChange(evt)
        End Sub
    End Class

    Public Class ImageUnifierJPanel_jAnon7
        Inherits KeyAdapter
        Public jouter As ImageUnifierJPanel

        Public Sub New(ByVal jouter As ImageUnifierJPanel)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Overrides Sub keyPressed(ByVal evt As KeyEvent)
                Me.jouter.columnsJTextFieldKeyPressed(evt)
        End Sub

        Public Overloads Sub keyTyped(ByVal evt As KeyEvent)
                Me.jouter.columnsJTextFieldKeyTyped(evt)
        End Sub
    End Class

    Public Class ImageUnifierJPanel_jAnon8
        Inherits ActionListener
        Public jouter As ImageUnifierJPanel

        Public Sub New(ByVal jouter As ImageUnifierJPanel)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Sub actionPerformed(ByVal evt As ActionEvent)
                Me.jouter.rowsJTextFieldActionPerformed(evt)
        End Sub
    End Class

    Public Class ImageUnifierJPanel_jAnon9
        Inherits ActionListener
        Public jouter As ImageUnifierJPanel

        Public Sub New(ByVal jouter As ImageUnifierJPanel)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Sub actionPerformed(ByVal evt As ActionEvent)
                Me.jouter.cellWidthJTextFieldActionPerformed(evt)
        End Sub
    End Class

    Public Class ImageUnifierJPanel_jAnon10
        Inherits ActionListener
        Public jouter As ImageUnifierJPanel

        Public Sub New(ByVal jouter As ImageUnifierJPanel)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Sub actionPerformed(ByVal evt As ActionEvent)
                Me.jouter.cellHeightJTextFieldActionPerformed(evt)
        End Sub
    End Class

    Public Class ImageUnifierJPanel_jAnon11
        Inherits ActionListener
        Public jouter As ImageUnifierJPanel

        Public Sub New(ByVal jouter As ImageUnifierJPanel)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Sub actionPerformed(ByVal evt As ActionEvent)
                Me.jouter.jButton2ActionPerformed(evt)
        End Sub
    End Class

    Public Class ImageUnifierJPanel_jAnon12
        Inherits ActionListener
        Public jouter As ImageUnifierJPanel

        Public Sub New(ByVal jouter As ImageUnifierJPanel)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Sub actionPerformed(ByVal evt As ActionEvent)
                Me.jouter.jButtonOrderActionPerformed(evt)
        End Sub
    End Class

End Namespace

