' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2022 AllBinary 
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

    Public Class CanvasImageJPanel
        Inherits JPanel
        Implements ImageProcessedVisitor
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_commonSeps As CommonSeps
        Public f_imageStrings As ImageStrings
        Public f_imageProcessorInput As ImageProcessorInput
        Public f_result As BufferedImage
        Public f_generateJButton As JButton
        Public f_heightReductionTextField As JTextField
        Public f_heightReductionTextField1 As JTextField
        Public f_jLabel4 As JLabel
        Public f_jLabel5 As JLabel
        Public f_jLabel6 As JLabel
        Public f_jLabel7 As JLabel
        Public f_jLabel8 As JLabel
        Public f_jPanel1 As JPanel
        Public f_jPanel2 As JPanel
        Public f_widthReductionTextField As JTextField
        Public f_widthReductionTextField1 As JTextField
        Public f_writeOverOriginalJCheckBox As JCheckBox

        Private Sub jfields_CanvasImageJPanel()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
            Me.f_commonSeps = CommonSeps.getInstance()
            Me.f_imageStrings = ImageStrings.getInstance()
        End Sub
    

        Public Sub New(ByVal imageProcessorInput_ As ImageProcessorInput)
            MyBase.New()
            Me.jfields_CanvasImageJPanel()
        
        Me.initComponents()
        Me.f_imageProcessorInput = imageProcessorInput_
        End Sub
    

        Public Overridable Overloads Sub process()
        Call New CanvasImageJPanel_jAnon1(Me).start()
        End Sub
    

        Public Overloads Sub initComponents()
        Me.f_writeOverOriginalJCheckBox = New JCheckBox()
        Me.f_jPanel1 = New CanvasImageJPanel_jAnon2(Me)
        Me.f_generateJButton = New JButton()
        Me.f_jLabel4 = New JLabel()
        Me.f_jPanel2 = New JPanel()
        Me.f_jLabel5 = New JLabel()
        Me.f_widthReductionTextField = New JTextField()
        Me.f_jLabel6 = New JLabel()
        Me.f_heightReductionTextField = New JTextField()
        Me.f_widthReductionTextField1 = New JTextField()
        Me.f_jLabel7 = New JLabel()
        Me.f_jLabel8 = New JLabel()
        Me.f_heightReductionTextField1 = New JTextField()
        Me.f_writeOverOriginalJCheckBox.setSelected(True)
        Me.f_writeOverOriginalJCheckBox.setText("Write Over Original")
        Me.f_writeOverOriginalJCheckBox.addActionListener(New CanvasImageJPanel_jAnon3(Me))
        Dim jPanel1Layout As GroupLayout = New GroupLayout(Me.f_jPanel1)
        Me.f_jPanel1.setLayout(jPanel1Layout)
        jPanel1Layout.setHorizontalGroup(jPanel1Layout.createParallelGroup(GroupLayout.f_Alignment.f_LEADING).addGap(0, 0, JShort.f_MAX_VALUE))
        jPanel1Layout.setVerticalGroup(jPanel1Layout.createParallelGroup(GroupLayout.f_Alignment.f_LEADING).addGap(0, 196, JShort.f_MAX_VALUE))
        Me.f_generateJButton.setText("Generate")
        Me.f_generateJButton.addActionListener(New CanvasImageJPanel_jAnon4(Me))
        Me.f_jLabel4.setText("Results:")
        Me.f_jLabel5.setText("Right:")
        Me.f_widthReductionTextField.setText(CommonPhoneStrings.getInstance().f_ZERO)
        Me.f_widthReductionTextField.addActionListener(New CanvasImageJPanel_jAnon5(Me))
        Me.f_jLabel6.setText("Bottom")
        Me.f_heightReductionTextField.setText(CommonPhoneStrings.getInstance().f_ZERO)
        Me.f_widthReductionTextField1.setText(CommonPhoneStrings.getInstance().f_ZERO)
        Me.f_widthReductionTextField1.addActionListener(New CanvasImageJPanel_jAnon6(Me))
        Me.f_jLabel7.setText("Top")
        Me.f_jLabel8.setText("Left:")
        Me.f_heightReductionTextField1.setText(CommonPhoneStrings.getInstance().f_ZERO)
        Dim jPanel2Layout As GroupLayout = New GroupLayout(Me.f_jPanel2)
        Me.f_jPanel2.setLayout(jPanel2Layout)
        jPanel2Layout.setHorizontalGroup(jPanel2Layout.createParallelGroup(GroupLayout.f_Alignment.f_LEADING).addGroup(jPanel2Layout.createSequentialGroup().addContainerGap().addComponent(Me.f_jLabel8).addPreferredGap(LayoutStyle.f_ComponentPlacement.f_RELATED).addComponent(Me.f_widthReductionTextField1, GroupLayout.f_PREFERRED_SIZE, 41, GroupLayout.f_PREFERRED_SIZE).addPreferredGap(LayoutStyle.f_ComponentPlacement.f_RELATED).addComponent(Me.f_jLabel5).addPreferredGap(LayoutStyle.f_ComponentPlacement.f_RELATED).addComponent(Me.f_widthReductionTextField, GroupLayout.f_PREFERRED_SIZE, 41, GroupLayout.f_PREFERRED_SIZE).addPreferredGap(LayoutStyle.f_ComponentPlacement.f_RELATED).addComponent(Me.f_jLabel7).addPreferredGap(LayoutStyle.f_ComponentPlacement.f_RELATED).addComponent(Me.f_heightReductionTextField1, GroupLayout.f_PREFERRED_SIZE, 46, GroupLayout.f_PREFERRED_SIZE).addPreferredGap(LayoutStyle.f_ComponentPlacement.f_RELATED).addComponent(Me.f_jLabel6).addPreferredGap(LayoutStyle.f_ComponentPlacement.f_RELATED).addComponent(Me.f_heightReductionTextField, GroupLayout.f_PREFERRED_SIZE, 46, GroupLayout.f_PREFERRED_SIZE).addContainerGap(140, JShort.f_MAX_VALUE)))
        jPanel2Layout.setVerticalGroup(jPanel2Layout.createParallelGroup(GroupLayout.f_Alignment.f_LEADING).addGroup(GroupLayout.f_Alignment.f_TRAILING, jPanel2Layout.createSequentialGroup().addGap(0, 16, JShort.f_MAX_VALUE).addGroup(jPanel2Layout.createParallelGroup(GroupLayout.f_Alignment.f_LEADING).addGroup(jPanel2Layout.createParallelGroup(GroupLayout.f_Alignment.f_BASELINE).addComponent(Me.f_jLabel6).addComponent(Me.f_heightReductionTextField, GroupLayout.f_PREFERRED_SIZE, GroupLayout.f_DEFAULT_SIZE, GroupLayout.f_PREFERRED_SIZE)).addGroup(jPanel2Layout.createParallelGroup(GroupLayout.f_Alignment.f_BASELINE).addComponent(Me.f_jLabel8).addComponent(Me.f_widthReductionTextField1, GroupLayout.f_PREFERRED_SIZE, 22, GroupLayout.f_PREFERRED_SIZE).addComponent(Me.f_jLabel7).addComponent(Me.f_heightReductionTextField1, GroupLayout.f_PREFERRED_SIZE, GroupLayout.f_DEFAULT_SIZE, GroupLayout.f_PREFERRED_SIZE)).addGroup(jPanel2Layout.createParallelGroup(GroupLayout.f_Alignment.f_BASELINE).addComponent(Me.f_jLabel5).addComponent(Me.f_widthReductionTextField, GroupLayout.f_PREFERRED_SIZE, 22, GroupLayout.f_PREFERRED_SIZE)))))
        Dim layout_ As GroupLayout = New GroupLayout(Me)
        Me.setLayout(layout_)
        layout_.setHorizontalGroup(layout_.createParallelGroup(GroupLayout.f_Alignment.f_LEADING).addGroup(layout_.createSequentialGroup().addComponent(Me.f_jPanel2, GroupLayout.f_DEFAULT_SIZE, GroupLayout.f_DEFAULT_SIZE, JShort.f_MAX_VALUE).addGap(78, 78, 78)).addGroup(layout_.createSequentialGroup().addGroup(layout_.createParallelGroup(GroupLayout.f_Alignment.f_LEADING).addGroup(layout_.createSequentialGroup().addContainerGap().addComponent(Me.f_jPanel1, GroupLayout.f_DEFAULT_SIZE, GroupLayout.f_DEFAULT_SIZE, JShort.f_MAX_VALUE)).addGroup(layout_.createSequentialGroup().addGroup(layout_.createParallelGroup(GroupLayout.f_Alignment.f_LEADING).addComponent(Me.f_jLabel4).addGroup(layout_.createSequentialGroup().addComponent(Me.f_writeOverOriginalJCheckBox).addPreferredGap(LayoutStyle.f_ComponentPlacement.f_RELATED).addComponent(Me.f_generateJButton))).addGap(0, 0, JShort.f_MAX_VALUE))).addContainerGap()))
        layout_.setVerticalGroup(layout_.createParallelGroup(GroupLayout.f_Alignment.f_LEADING).addGroup(layout_.createSequentialGroup().addComponent(Me.f_jPanel2, GroupLayout.f_PREFERRED_SIZE, GroupLayout.f_DEFAULT_SIZE, GroupLayout.f_PREFERRED_SIZE).addPreferredGap(LayoutStyle.f_ComponentPlacement.f_RELATED).addGroup(layout_.createParallelGroup(GroupLayout.f_Alignment.f_LEADING).addComponent(Me.f_generateJButton).addComponent(Me.f_writeOverOriginalJCheckBox)).addPreferredGap(LayoutStyle.f_ComponentPlacement.f_RELATED).addComponent(Me.f_jLabel4).addPreferredGap(LayoutStyle.f_ComponentPlacement.f_RELATED).addComponent(Me.f_jPanel1, GroupLayout.f_DEFAULT_SIZE, GroupLayout.f_DEFAULT_SIZE, JShort.f_MAX_VALUE)))
        End Sub
    

        Public Overloads Sub writeOverOriginalJCheckBoxActionPerformed(ByVal evt As ActionEvent)
        End Sub
    

        Public Overloads Sub generateJButtonActionPerformed(ByVal evt As ActionEvent)
        Me.process()
        End Sub
    

        Public Overloads Sub widthReductionTextFieldActionPerformed(ByVal evt As ActionEvent)
        End Sub
    

        Public Overloads Sub widthReductionTextField1ActionPerformed(ByVal evt As ActionEvent)
        End Sub
    

        Public Overridable Overloads Function getImageProcessorInput() As ImageProcessorInput
        Return Me.f_imageProcessorInput
        End Function
    

        Public Overridable Overloads Sub setImageProcessorInput(ByVal imageProcessorInput_ As ImageProcessorInput)
        Me.f_imageProcessorInput = imageProcessorInput_
        End Sub
    

        Public Overridable Overloads Sub visit(ByVal generatedBufferedImage As BufferedImage, ByVal name As String, ByVal index As Integer)
        Me.f_logUtil.putF(Me.f_commonStrings.f_VISIT, Me, Me.f_commonStrings.f_VISIT)
        Me.f_result = generatedBufferedImage
        Me.getParent().repaint()
        Dim file_ As File = Me.f_imageProcessorInput.getFiles()(index)
        If Not (Me.f_writeOverOriginalJCheckBox.isSelected()) Then
            Dim filePath As String = file_.getAbsolutePath()
            Dim extensionIndex As Integer = JString.indexOf(filePath, Me.f_imageStrings.f_PNG_EXTENSION)
            filePath = JR.toString(New StringMaker().append(JString.substring(filePath, 0, extensionIndex)).append(Me.f_commonSeps.f_UNDERSCORE).append(name).append(Me.f_imageStrings.f_PNG_EXTENSION))
            file_ = New File(filePath)
        End If
        Dim isWritten As Boolean = ImageIO.write(CType(Me.f_result, RenderedImage), Me.f_imageStrings.f_PNG, file_)
        Me.f_logUtil.putF(JR.toString(New StringMaker().append("File: ").append(StringUtil.getInstance().toString(file_)).append(" Wrote: ").appendboolean(isWritten)), Me, Me.f_commonStrings.f_RUN)
        End Sub

        Private Sub jimpl_ImageProcessedVisitor_visit_1(ByVal jp0 As BufferedImage, ByVal jp1 As String, ByVal jp2 As Integer) Implements ImageProcessedVisitor.visit
            Me.visit(jp0, jp1, jp2)
        End Sub

        Private Function jimpl_ImageProcessorInputCompositeInterface_getImageProcessorInput_1() As ImageProcessorInput Implements ImageProcessorInputCompositeInterface.getImageProcessorInput
            Return Me.getImageProcessorInput()
        End Function

        Private Sub jimpl_ImageProcessorInputCompositeInterface_setImageProcessorInput_2(ByVal jp0 As ImageProcessorInput) Implements ImageProcessorInputCompositeInterface.setImageProcessorInput
            Me.setImageProcessorInput(jp0)
        End Sub
    End Class

    Public Class CanvasImageJPanel_jAnon1
        Inherits Thread
        Public jouter As CanvasImageJPanel

        Public Sub New(ByVal jouter As CanvasImageJPanel)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Overrides Sub run()
                Dim logUtil_ As LogUtil = LogUtil.getInstance()
                Try
                    Dim canvasTrimUtil_ As CanvasTrimUtil = CanvasTrimUtil.getInstance()
                    Dim canvasExpandUtil_ As CanvasExpandUtil = CanvasExpandUtil.getInstance()
                    Dim leftReduction As Integer = JInteger.valueOf(Me.jouter.f_widthReductionTextField1.getText())
                    Dim topReduction As Integer = JInteger.valueOf(Me.jouter.f_heightReductionTextField1.getText())
                    Dim widthReduction As Integer = JInteger.valueOf(Me.jouter.f_widthReductionTextField.getText())
                    Dim heightReduction As Integer = JInteger.valueOf(Me.jouter.f_heightReductionTextField.getText())
                    If (((leftReduction <= 0) OrElse (topReduction <= 0)) OrElse (widthReduction <= 0)) OrElse (heightReduction <= 0) Then
                        canvasTrimUtil_.process(Me.jouter.getImageProcessorInput(), -(leftReduction), -(topReduction), -(widthReduction), -(heightReduction), Me.jouter)
                    Else
                        canvasExpandUtil_.process(Me.jouter.getImageProcessorInput(), leftReduction, topReduction, Me.jouter)
                    End If
                Catch jex1 As System.Exception
                    Dim jt1 As Object = JR.throwable(jex1)
                    If TypeOf jt1 Is JException Then
                        Dim e As JException = jt1
                    logUtil_.put(Me.jouter.f_commonStrings.f_EXCEPTION, Me, Me.jouter.f_commonStrings.f_RUN, e)
                    Else
                        Throw
                    End If
                End Try
        End Sub
    End Class

    Public Class CanvasImageJPanel_jAnon2
        Inherits JPanel
        Public jouter As CanvasImageJPanel

        Public Sub New(ByVal jouter As CanvasImageJPanel)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Sub paint(ByVal graphics_ As Graphics)
                If Me.jouter.f_result IsNot Nothing Then
                    graphics_.drawImage(Me.jouter.f_result, 0, 0, Me.jouter.f_result.getWidth(Nothing), Me.jouter.f_result.getHeight(Nothing), Nothing)
                End If
        End Sub
    End Class

    Public Class CanvasImageJPanel_jAnon3
        Inherits ActionListener
        Public jouter As CanvasImageJPanel

        Public Sub New(ByVal jouter As CanvasImageJPanel)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Sub actionPerformed(ByVal evt As ActionEvent)
                Me.jouter.writeOverOriginalJCheckBoxActionPerformed(evt)
        End Sub
    End Class

    Public Class CanvasImageJPanel_jAnon4
        Inherits ActionListener
        Public jouter As CanvasImageJPanel

        Public Sub New(ByVal jouter As CanvasImageJPanel)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Sub actionPerformed(ByVal evt As ActionEvent)
                Me.jouter.generateJButtonActionPerformed(evt)
        End Sub
    End Class

    Public Class CanvasImageJPanel_jAnon5
        Inherits ActionListener
        Public jouter As CanvasImageJPanel

        Public Sub New(ByVal jouter As CanvasImageJPanel)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Sub actionPerformed(ByVal evt As ActionEvent)
                Me.jouter.widthReductionTextFieldActionPerformed(evt)
        End Sub
    End Class

    Public Class CanvasImageJPanel_jAnon6
        Inherits ActionListener
        Public jouter As CanvasImageJPanel

        Public Sub New(ByVal jouter As CanvasImageJPanel)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Sub actionPerformed(ByVal evt As ActionEvent)
                Me.jouter.widthReductionTextField1ActionPerformed(evt)
        End Sub
    End Class

End Namespace

