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

    Public Class MirrorSpriteImageJPanel
        Inherits JPanel
        Implements ImageProcessorInputCompositeInterface
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_imageStrings As ImageStrings
        Public f_imageProcessorInput As ImageProcessorInput
        Public f_result As BufferedImage
        Public f_generateJButton As JButton
        Public f_horizontalJCheckBox As JCheckBox
        Public f_imageHeightIsFrameSizeJCheckBox As JCheckBox
        Public f_jLabel2 As JLabel
        Public f_jLayeredPane1 As JLayeredPane
        Public f_jPanel1 As JPanel
        Public f_jPanel2 As JPanel
        Public f_jPanel3 As JPanel
        Public f_verticleJCheckBox As JCheckBox
        Public f_writeOverOriginalJCheckBox As JCheckBox

        Private Sub jfields_MirrorSpriteImageJPanel()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
            Me.f_imageStrings = ImageStrings.getInstance()
        End Sub
    

        Public Sub New(ByVal imageProcessorInput_ As ImageProcessorInput)
            MyBase.New()
            Me.jfields_MirrorSpriteImageJPanel()
        
        Me.f_logUtil.putF("Starting", Me, Me.f_commonStrings.f_CONSTRUCTOR)
        Me.initComponents()
        Me.f_imageProcessorInput = imageProcessorInput_
        End Sub
    

        Public Overridable Overloads Sub process()
        Call New MirrorSpriteImageJPanel_jAnon1(Me).start()
        End Sub
    

        Public Overloads Sub initComponents()
        Me.f_jLayeredPane1 = New JLayeredPane()
        Me.f_jPanel1 = New MirrorSpriteImageJPanel_jAnon2(Me)
        Me.f_jPanel2 = New JPanel()
        Me.f_imageHeightIsFrameSizeJCheckBox = New JCheckBox()
        Me.f_horizontalJCheckBox = New JCheckBox()
        Me.f_verticleJCheckBox = New JCheckBox()
        Me.f_writeOverOriginalJCheckBox = New JCheckBox()
        Me.f_generateJButton = New JButton()
        Me.f_jPanel3 = New JPanel()
        Me.f_jLabel2 = New JLabel()
        Dim jPanel1Layout As GroupLayout = New GroupLayout(Me.f_jPanel1)
        Me.f_jPanel1.setLayout(jPanel1Layout)
        jPanel1Layout.setHorizontalGroup(jPanel1Layout.createParallelGroup(org.f_jdesktop.f_layout.f_GroupLayout.f_LEADING).add(0, 507, JShort.f_MAX_VALUE))
        jPanel1Layout.setVerticalGroup(jPanel1Layout.createParallelGroup(org.f_jdesktop.f_layout.f_GroupLayout.f_LEADING).add(0, 230, JShort.f_MAX_VALUE))
        Me.f_imageHeightIsFrameSizeJCheckBox.setSelected(True)
        Me.f_imageHeightIsFrameSizeJCheckBox.setText("Image Height Is Frame Size")
        Me.f_imageHeightIsFrameSizeJCheckBox.setEnabled(False)
        Me.f_imageHeightIsFrameSizeJCheckBox.addActionListener(New MirrorSpriteImageJPanel_jAnon3(Me))
        Me.f_horizontalJCheckBox.setSelected(True)
        Me.f_horizontalJCheckBox.setText("Horizontal")
        Me.f_horizontalJCheckBox.setEnabled(False)
        Me.f_verticleJCheckBox.setText("Verticle")
        Me.f_verticleJCheckBox.setEnabled(False)
        Me.f_writeOverOriginalJCheckBox.setText("Write Over Original")
        Me.f_generateJButton.setText("Generate")
        Me.f_generateJButton.addActionListener(New MirrorSpriteImageJPanel_jAnon4(Me))
        Dim jPanel2Layout As GroupLayout = New GroupLayout(Me.f_jPanel2)
        Me.f_jPanel2.setLayout(jPanel2Layout)
        jPanel2Layout.setHorizontalGroup(jPanel2Layout.createParallelGroup(org.f_jdesktop.f_layout.f_GroupLayout.f_LEADING).add(jPanel2Layout.createSequentialGroup().addContainerGap(org.f_jdesktop.f_layout.f_GroupLayout.f_DEFAULT_SIZE, JShort.f_MAX_VALUE).add(Me.f_verticleJCheckBox).addPreferredGap(org.f_jdesktop.f_layout.f_LayoutStyle.f_UNRELATED).add(Me.f_horizontalJCheckBox).addPreferredGap(org.f_jdesktop.f_layout.f_LayoutStyle.f_RELATED).add(Me.f_imageHeightIsFrameSizeJCheckBox).addPreferredGap(org.f_jdesktop.f_layout.f_LayoutStyle.f_RELATED).add(Me.f_writeOverOriginalJCheckBox).addPreferredGap(org.f_jdesktop.f_layout.f_LayoutStyle.f_RELATED).add(Me.f_generateJButton)))
        jPanel2Layout.setVerticalGroup(jPanel2Layout.createParallelGroup(org.f_jdesktop.f_layout.f_GroupLayout.f_LEADING).add(jPanel2Layout.createSequentialGroup().add(jPanel2Layout.createParallelGroup(org.f_jdesktop.f_layout.f_GroupLayout.f_BASELINE).add(Me.f_imageHeightIsFrameSizeJCheckBox, org.f_jdesktop.f_layout.f_GroupLayout.f_DEFAULT_SIZE, org.f_jdesktop.f_layout.f_GroupLayout.f_DEFAULT_SIZE, JShort.f_MAX_VALUE).add(Me.f_horizontalJCheckBox).add(Me.f_verticleJCheckBox).add(Me.f_writeOverOriginalJCheckBox).add(Me.f_generateJButton, org.f_jdesktop.f_layout.f_GroupLayout.f_PREFERRED_SIZE, 25, org.f_jdesktop.f_layout.f_GroupLayout.f_PREFERRED_SIZE)).addContainerGap()))
        Me.f_jLabel2.setText("Results:")
        Dim jPanel3Layout As GroupLayout = New GroupLayout(Me.f_jPanel3)
        Me.f_jPanel3.setLayout(jPanel3Layout)
        jPanel3Layout.setHorizontalGroup(jPanel3Layout.createParallelGroup(org.f_jdesktop.f_layout.f_GroupLayout.f_LEADING).add(jPanel3Layout.createSequentialGroup().add(Me.f_jLabel2).addContainerGap(448, JShort.f_MAX_VALUE)))
        jPanel3Layout.setVerticalGroup(jPanel3Layout.createParallelGroup(org.f_jdesktop.f_layout.f_GroupLayout.f_LEADING).add(Me.f_jLabel2))
        Dim layout_ As GroupLayout = New GroupLayout(Me)
        Me.setLayout(layout_)
        layout_.setHorizontalGroup(layout_.createParallelGroup(org.f_jdesktop.f_layout.f_GroupLayout.f_LEADING).add(org.f_jdesktop.f_layout.f_GroupLayout.f_TRAILING, layout_.createSequentialGroup().addContainerGap().add(Me.f_jPanel3, org.f_jdesktop.f_layout.f_GroupLayout.f_DEFAULT_SIZE, org.f_jdesktop.f_layout.f_GroupLayout.f_DEFAULT_SIZE, JShort.f_MAX_VALUE).addContainerGap()).add(Me.f_jPanel1, org.f_jdesktop.f_layout.f_GroupLayout.f_DEFAULT_SIZE, org.f_jdesktop.f_layout.f_GroupLayout.f_DEFAULT_SIZE, JShort.f_MAX_VALUE).add(layout_.createSequentialGroup().add(Me.f_jPanel2, org.f_jdesktop.f_layout.f_GroupLayout.f_PREFERRED_SIZE, org.f_jdesktop.f_layout.f_GroupLayout.f_DEFAULT_SIZE, org.f_jdesktop.f_layout.f_GroupLayout.f_PREFERRED_SIZE).addContainerGap(org.f_jdesktop.f_layout.f_GroupLayout.f_DEFAULT_SIZE, JShort.f_MAX_VALUE)))
        layout_.setVerticalGroup(layout_.createParallelGroup(org.f_jdesktop.f_layout.f_GroupLayout.f_LEADING).add(layout_.createSequentialGroup().add(Me.f_jPanel2, org.f_jdesktop.f_layout.f_GroupLayout.f_PREFERRED_SIZE, 25, org.f_jdesktop.f_layout.f_GroupLayout.f_PREFERRED_SIZE).addPreferredGap(org.f_jdesktop.f_layout.f_LayoutStyle.f_RELATED).add(Me.f_jPanel3, org.f_jdesktop.f_layout.f_GroupLayout.f_PREFERRED_SIZE, org.f_jdesktop.f_layout.f_GroupLayout.f_DEFAULT_SIZE, org.f_jdesktop.f_layout.f_GroupLayout.f_PREFERRED_SIZE).addPreferredGap(org.f_jdesktop.f_layout.f_LayoutStyle.f_RELATED).add(Me.f_jPanel1, org.f_jdesktop.f_layout.f_GroupLayout.f_DEFAULT_SIZE, org.f_jdesktop.f_layout.f_GroupLayout.f_DEFAULT_SIZE, JShort.f_MAX_VALUE)))
        End Sub
    

        Public Overloads Sub generateJButtonActionPerformed(ByVal evt As ActionEvent)
        Me.process()
        End Sub
    

        Public Overloads Sub imageHeightIsFrameSizeJCheckBoxActionPerformed(ByVal evt As ActionEvent)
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

    Public Class MirrorSpriteImageJPanel_jAnon1
        Inherits Thread
        Public jouter As MirrorSpriteImageJPanel

        Public Sub New(ByVal jouter As MirrorSpriteImageJPanel)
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
                        generatedBufferedImageArray = MirrorImageUtil.getInstance().getImages(bufferedImageArray(index), Me.jouter.f_verticleJCheckBox.isSelected(), Me.jouter.f_horizontalJCheckBox.isSelected())
                        Me.jouter.f_result = BufferedImageUtil2.getInstance().createSpriteImage(generatedBufferedImageArray)
                        Me.jouter.getParent().repaint()
                        Dim file_ As File = imageProcessorInput_.getFiles()(index)
                        If Not (Me.jouter.f_writeOverOriginalJCheckBox.isSelected()) Then
                            Dim filePath As String = file_.getAbsolutePath()
                            Dim extensionIndex As Integer = JString.indexOf(filePath, Me.jouter.f_imageStrings.f_PNG_EXTENSION)
                            filePath = JR.str(JString.substring(filePath, 0, extensionIndex)) & "_mirror" & JR.str(Me.jouter.f_imageStrings.f_PNG_EXTENSION)
                            logUtil_.putF("Renamed File: " & JR.str(filePath), Me, Me.jouter.f_commonStrings.f_RUN)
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

    Public Class MirrorSpriteImageJPanel_jAnon2
        Inherits JPanel
        Public jouter As MirrorSpriteImageJPanel

        Public Sub New(ByVal jouter As MirrorSpriteImageJPanel)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Sub paint(ByVal graphics_ As Graphics)
                If Me.jouter.f_result IsNot Nothing Then
                    graphics_.drawImage(Me.jouter.f_result, 0, 0, Me.jouter.f_result.getWidth(Nothing), Me.jouter.f_result.getHeight(Nothing), Nothing)
                End If
        End Sub
    End Class

    Public Class MirrorSpriteImageJPanel_jAnon3
        Inherits ActionListener
        Public jouter As MirrorSpriteImageJPanel

        Public Sub New(ByVal jouter As MirrorSpriteImageJPanel)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Sub actionPerformed(ByVal evt As ActionEvent)
                Me.jouter.imageHeightIsFrameSizeJCheckBoxActionPerformed(evt)
        End Sub
    End Class

    Public Class MirrorSpriteImageJPanel_jAnon4
        Inherits ActionListener
        Public jouter As MirrorSpriteImageJPanel

        Public Sub New(ByVal jouter As MirrorSpriteImageJPanel)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Sub actionPerformed(ByVal evt As ActionEvent)
                Me.jouter.generateJButtonActionPerformed(evt)
        End Sub
    End Class

End Namespace

