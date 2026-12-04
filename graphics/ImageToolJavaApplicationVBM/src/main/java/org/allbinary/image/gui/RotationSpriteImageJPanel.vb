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

    Public Class RotationSpriteImageJPanel
        Inherits JPanel
        Implements ImageProcessorInputCompositeInterface
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_imageStrings As ImageStrings
        Public f_imageProcessorInput As ImageProcessorInput
        Public f_result As BufferedImage
        Public f_generateJButton As JButton
        Public f_jLabel1 As JLabel
        Public f_jLabel2 As JLabel
        Public f_jLabel3 As JLabel
        Public f_jPanel1 As JPanel
        Public f_jPanel2 As JPanel
        Public f_jPanel3 As JPanel
        Public f_totalAngleJComboBox As JComboBox
        Public f_totalFramesJComboBox As JComboBox
        Public f_writeOverOriginalJCheckBox As JCheckBox

        Private Sub jfields_RotationSpriteImageJPanel()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
            Me.f_imageStrings = ImageStrings.getInstance()
        End Sub
    

        Public Sub New(ByVal imageProcessorInput_ As ImageProcessorInput)
            MyBase.New()
            Me.jfields_RotationSpriteImageJPanel()
        
        Me.initComponents()
        Me.f_imageProcessorInput = imageProcessorInput_
        End Sub
    

        Public Overridable Overloads Sub process()
        Call New RotationSpriteImageJPanel_jAnon1(Me).start()
        End Sub
    

        Public Overloads Sub initComponents()
        Me.f_jPanel1 = New RotationSpriteImageJPanel_jAnon2(Me)
        Me.f_jPanel2 = New JPanel()
        Me.f_totalFramesJComboBox = New JComboBox()
        Me.f_jLabel1 = New JLabel()
        Me.f_generateJButton = New JButton()
        Me.f_totalAngleJComboBox = New JComboBox()
        Me.f_jLabel3 = New JLabel()
        Me.f_writeOverOriginalJCheckBox = New JCheckBox()
        Me.f_jPanel3 = New JPanel()
        Me.f_jLabel2 = New JLabel()
        Dim jPanel1Layout As GroupLayout = New GroupLayout(Me.f_jPanel1)
        Me.f_jPanel1.setLayout(jPanel1Layout)
        jPanel1Layout.setHorizontalGroup(jPanel1Layout.createParallelGroup(org.f_jdesktop.f_layout.f_GroupLayout.f_LEADING).add(0, 436, JShort.f_MAX_VALUE))
        jPanel1Layout.setVerticalGroup(jPanel1Layout.createParallelGroup(org.f_jdesktop.f_layout.f_GroupLayout.f_LEADING).add(0, 227, JShort.f_MAX_VALUE))
        Me.f_totalFramesJComboBox.setModel(New DefaultComboBoxModel(New String() {CommonPhoneStrings.getInstance().f_FOUR, CommonPhoneStrings.getInstance().f_NINE, "18", "20", "36"}))
        Me.f_jLabel1.setText("Total Frames:")
        Me.f_generateJButton.setText("Generate")
        Me.f_generateJButton.addActionListener(New RotationSpriteImageJPanel_jAnon3(Me))
        Me.f_totalAngleJComboBox.setModel(New DefaultComboBoxModel(New String() {"360", "90"}))
        Me.f_totalAngleJComboBox.addActionListener(New RotationSpriteImageJPanel_jAnon4(Me))
        Me.f_jLabel3.setText("Total Angle:")
        Me.f_writeOverOriginalJCheckBox.setText("Write Over Original")
        Dim jPanel2Layout As GroupLayout = New GroupLayout(Me.f_jPanel2)
        Me.f_jPanel2.setLayout(jPanel2Layout)
        jPanel2Layout.setHorizontalGroup(jPanel2Layout.createParallelGroup(org.f_jdesktop.f_layout.f_GroupLayout.f_LEADING).add(jPanel2Layout.createSequentialGroup().add(8, 8, 8).add(Me.f_jLabel1).addPreferredGap(org.f_jdesktop.f_layout.f_LayoutStyle.f_RELATED).add(Me.f_totalFramesJComboBox, org.f_jdesktop.f_layout.f_GroupLayout.f_PREFERRED_SIZE, org.f_jdesktop.f_layout.f_GroupLayout.f_DEFAULT_SIZE, org.f_jdesktop.f_layout.f_GroupLayout.f_PREFERRED_SIZE).addPreferredGap(org.f_jdesktop.f_layout.f_LayoutStyle.f_RELATED).add(Me.f_jLabel3).addPreferredGap(org.f_jdesktop.f_layout.f_LayoutStyle.f_RELATED).add(Me.f_totalAngleJComboBox, org.f_jdesktop.f_layout.f_GroupLayout.f_PREFERRED_SIZE, org.f_jdesktop.f_layout.f_GroupLayout.f_DEFAULT_SIZE, org.f_jdesktop.f_layout.f_GroupLayout.f_PREFERRED_SIZE).addPreferredGap(org.f_jdesktop.f_layout.f_LayoutStyle.f_RELATED).add(Me.f_writeOverOriginalJCheckBox).addPreferredGap(org.f_jdesktop.f_layout.f_LayoutStyle.f_RELATED).add(Me.f_generateJButton).addContainerGap(org.f_jdesktop.f_layout.f_GroupLayout.f_DEFAULT_SIZE, JShort.f_MAX_VALUE)))
        jPanel2Layout.setVerticalGroup(jPanel2Layout.createParallelGroup(org.f_jdesktop.f_layout.f_GroupLayout.f_LEADING).add(jPanel2Layout.createParallelGroup(org.f_jdesktop.f_layout.f_GroupLayout.f_BASELINE).add(Me.f_jLabel1).add(Me.f_totalFramesJComboBox, org.f_jdesktop.f_layout.f_GroupLayout.f_PREFERRED_SIZE, org.f_jdesktop.f_layout.f_GroupLayout.f_DEFAULT_SIZE, org.f_jdesktop.f_layout.f_GroupLayout.f_PREFERRED_SIZE).add(Me.f_generateJButton).add(Me.f_totalAngleJComboBox, org.f_jdesktop.f_layout.f_GroupLayout.f_PREFERRED_SIZE, org.f_jdesktop.f_layout.f_GroupLayout.f_DEFAULT_SIZE, org.f_jdesktop.f_layout.f_GroupLayout.f_PREFERRED_SIZE).add(Me.f_jLabel3).add(Me.f_writeOverOriginalJCheckBox)))
        Me.f_jLabel2.setText("Results:")
        Dim jPanel3Layout As GroupLayout = New GroupLayout(Me.f_jPanel3)
        Me.f_jPanel3.setLayout(jPanel3Layout)
        jPanel3Layout.setHorizontalGroup(jPanel3Layout.createParallelGroup(org.f_jdesktop.f_layout.f_GroupLayout.f_LEADING).add(jPanel3Layout.createSequentialGroup().add(Me.f_jLabel2).addContainerGap(377, JShort.f_MAX_VALUE)))
        jPanel3Layout.setVerticalGroup(jPanel3Layout.createParallelGroup(org.f_jdesktop.f_layout.f_GroupLayout.f_LEADING).add(Me.f_jLabel2))
        Dim layout_ As GroupLayout = New GroupLayout(Me)
        Me.setLayout(layout_)
        layout_.setHorizontalGroup(layout_.createParallelGroup(org.f_jdesktop.f_layout.f_GroupLayout.f_LEADING).add(org.f_jdesktop.f_layout.f_GroupLayout.f_TRAILING, Me.f_jPanel2, org.f_jdesktop.f_layout.f_GroupLayout.f_DEFAULT_SIZE, org.f_jdesktop.f_layout.f_GroupLayout.f_DEFAULT_SIZE, JShort.f_MAX_VALUE).add(layout_.createSequentialGroup().addContainerGap().add(Me.f_jPanel3, org.f_jdesktop.f_layout.f_GroupLayout.f_DEFAULT_SIZE, org.f_jdesktop.f_layout.f_GroupLayout.f_DEFAULT_SIZE, JShort.f_MAX_VALUE).addContainerGap()).add(Me.f_jPanel1, org.f_jdesktop.f_layout.f_GroupLayout.f_DEFAULT_SIZE, org.f_jdesktop.f_layout.f_GroupLayout.f_DEFAULT_SIZE, JShort.f_MAX_VALUE))
        layout_.setVerticalGroup(layout_.createParallelGroup(org.f_jdesktop.f_layout.f_GroupLayout.f_LEADING).add(layout_.createSequentialGroup().add(Me.f_jPanel2, org.f_jdesktop.f_layout.f_GroupLayout.f_PREFERRED_SIZE, org.f_jdesktop.f_layout.f_GroupLayout.f_DEFAULT_SIZE, org.f_jdesktop.f_layout.f_GroupLayout.f_PREFERRED_SIZE).addPreferredGap(org.f_jdesktop.f_layout.f_LayoutStyle.f_UNRELATED).add(Me.f_jPanel3, org.f_jdesktop.f_layout.f_GroupLayout.f_PREFERRED_SIZE, org.f_jdesktop.f_layout.f_GroupLayout.f_DEFAULT_SIZE, org.f_jdesktop.f_layout.f_GroupLayout.f_PREFERRED_SIZE).addPreferredGap(org.f_jdesktop.f_layout.f_LayoutStyle.f_RELATED).add(Me.f_jPanel1, org.f_jdesktop.f_layout.f_GroupLayout.f_DEFAULT_SIZE, org.f_jdesktop.f_layout.f_GroupLayout.f_DEFAULT_SIZE, JShort.f_MAX_VALUE)))
        End Sub
    

        Public Overloads Sub generateJButtonActionPerformed(ByVal evt As ActionEvent)
        Me.process()
        End Sub
    

        Public Overloads Sub totalAngleJComboBoxActionPerformed(ByVal evt As ActionEvent)
        End Sub
    

        Public Overridable Overloads Function getImageProcessorInput() As ImageProcessorInput
        Return Me.f_imageProcessorInput
        End Function
    

        Public Overridable Overloads Sub setImageProcessorInput(ByVal imageProcessorInput_ As ImageProcessorInput)
        Me.f_imageProcessorInput = imageProcessorInput_
        End Sub

        Private Function jimpl_ImageProcessorInputCompositeInterface_getImageProcessorInput_1() As ImageProcessorInput Implements ImageProcessorInputCompositeInterface.getImageProcessorInput
            Return Me.getImageProcessorInput()
        End Function

        Private Sub jimpl_ImageProcessorInputCompositeInterface_setImageProcessorInput_2(ByVal jp0 As ImageProcessorInput) Implements ImageProcessorInputCompositeInterface.setImageProcessorInput
            Me.setImageProcessorInput(jp0)
        End Sub
    End Class

    Public Class RotationSpriteImageJPanel_jAnon1
        Inherits Thread
        Public jouter As RotationSpriteImageJPanel

        Public Sub New(ByVal jouter As RotationSpriteImageJPanel)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Overrides Sub run()
                Dim logUtil_ As LogUtil = LogUtil.getInstance()
                Try
                    Dim generatedBufferedImageArray As BufferedImage() = Nothing
                    Dim imageProcessorInput_ As ImageProcessorInput = Me.jouter.getImageProcessorInput()
                    Dim bufferedImageArray As BufferedImage() = imageProcessorInput_.getBufferedImageArray()
                    If True Then
                    Dim index As Integer = 0
                    Do While index < bufferedImageArray.Length
                        Dim totalFrames As Object = JInteger.valueOf(CType(Me.jouter.f_totalFramesJComboBox.getSelectedItem(), String))
                        Dim totalAngle As Object = JInteger.valueOf(CType(Me.jouter.f_totalAngleJComboBox.getSelectedItem(), String))
                        generatedBufferedImageArray = ImageJ2SERotationUtil.getInstance().getRotatedImages(bufferedImageArray(index), totalFrames, totalAngle)
                        Me.jouter.f_result = ImageJ2SERotationUtil.getInstance().createSpriteImage(generatedBufferedImageArray)
                        Me.jouter.getParent().repaint()
                        Dim file_ As File = imageProcessorInput_.getFiles()(index)
                        If Not (Me.jouter.f_writeOverOriginalJCheckBox.isSelected()) Then
                            Dim filePath As String = file_.getAbsolutePath()
                            Dim extensionIndex As Integer = JString.indexOf(filePath, Me.jouter.f_imageStrings.f_PNG_EXTENSION)
                            filePath = JR.toString(New StringMaker().append(JString.substring(filePath, 0, extensionIndex)).append(CommonSeps.getInstance().f_UNDERSCORE).append("sprite").append(Me.jouter.f_imageStrings.f_PNG_EXTENSION))
                            logUtil_.putF("New File Path: " & JR.str(filePath), Me, Me.jouter.f_commonStrings.f_RUN)
                            file_ = New File(filePath)
                        End If
                        Dim isWritten As Boolean = ImageIO.write(CType(Me.jouter.f_result, RenderedImage), Me.jouter.f_imageStrings.f_PNG, file_)
                        logUtil_.putF("File: " & JR.str(file_) & " Wrote: " & JR.str(isWritten), Me, Me.jouter.f_commonStrings.f_RUN)
                    jcontinue1:
                        index += 1
                    Loop
                    End If
                    jbreak1:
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

    Public Class RotationSpriteImageJPanel_jAnon2
        Inherits JPanel
        Public jouter As RotationSpriteImageJPanel

        Public Sub New(ByVal jouter As RotationSpriteImageJPanel)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Sub paint(ByVal graphics_ As Graphics)
                If Me.jouter.f_result IsNot Nothing Then
                    graphics_.drawImage(Me.jouter.f_result, 0, 0, Me.jouter.f_result.getWidth(Nothing), Me.jouter.f_result.getHeight(Nothing), Nothing)
                End If
        End Sub
    End Class

    Public Class RotationSpriteImageJPanel_jAnon3
        Inherits ActionListener
        Public jouter As RotationSpriteImageJPanel

        Public Sub New(ByVal jouter As RotationSpriteImageJPanel)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Sub actionPerformed(ByVal evt As ActionEvent)
                Me.jouter.generateJButtonActionPerformed(evt)
        End Sub
    End Class

    Public Class RotationSpriteImageJPanel_jAnon4
        Inherits ActionListener
        Public jouter As RotationSpriteImageJPanel

        Public Sub New(ByVal jouter As RotationSpriteImageJPanel)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Sub actionPerformed(ByVal evt As ActionEvent)
                Me.jouter.totalAngleJComboBoxActionPerformed(evt)
        End Sub
    End Class

End Namespace

