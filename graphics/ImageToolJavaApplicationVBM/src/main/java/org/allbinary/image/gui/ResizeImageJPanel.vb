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

    Public Class ResizeImageJPanel
        Inherits JPanel
        Implements ImageProcessorInputCompositeInterface
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_imageProcessorInput As ImageProcessorInput
        Public f_aboveJButton As JButton
        Public f_adjustFor16AboveJButton As JButton
        Public f_adjustFor16BelowJButton As JButton
        Public f_floatPercentJTextField As JTextField
        Public f_jComboBox1 As JComboBox
        Public f_jLabel1 As JLabel
        Public f_jLabel2 As JLabel
        Public f_jLabel3 As JLabel
        Public f_jTextField1 As JTextField
        Public f_jTextField2 As JTextField
        Public f_updateJButton As JButton

        Private Sub jfields_ResizeImageJPanel()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
        End Sub
    

        Public Sub New(ByVal imageProcessorInput_ As ImageProcessorInput)
            MyBase.New()
            Me.jfields_ResizeImageJPanel()
        
        Me.initComponents()
        Me.f_imageProcessorInput = imageProcessorInput_
        Dim numberStringArray As String() = New String((101) - 1) {}
        numberStringArray(0) = JInteger.toString(-1)
        If True Then
        Dim index As Integer = 1
        Do While index < 100
            numberStringArray(index) = JInteger.toString(index)
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        Me.f_jComboBox1.setModel(New DefaultComboBoxModel(numberStringArray))
        Dim araster As Raster = Me.f_imageProcessorInput.getBufferedImageArray()(0).getAlphaRaster()
        If araster Is Nothing Then
            JSystem.f_out.println("there is no Alpha channel!!!!!!!!!")
        Else
            JSystem.f_out.println("Alpha channel found !")
        End If
        End Sub
    

        Public Overridable Overloads Sub process()
        Call New ResizeImageJPanel_jAnon1(Me).start()
        End Sub
    

        Public Overridable Overloads Sub update()
        Call New ResizeImageJPanel_jAnon2(Me).start()
        End Sub
    

        Public Overridable Overloads Sub updateFor16Above()
        Call New ResizeImageJPanel_jAnon3(Me).start()
        End Sub
    

        Public Overridable Overloads Sub updateFor16Below()
        Call New ResizeImageJPanel_jAnon4(Me).start()
        End Sub
    

        Public Overridable Overloads Function getImageProcessorInput() As ImageProcessorInput
        Return Me.f_imageProcessorInput
        End Function
    

        Public Overridable Overloads Sub setImageProcessorInput(ByVal imageProcessorInput_ As ImageProcessorInput)
        Me.f_imageProcessorInput = imageProcessorInput_
        End Sub
    

        Public Overloads Sub initComponents()
        Me.f_jLabel1 = New JLabel()
        Me.f_jComboBox1 = New JComboBox()
        Me.f_aboveJButton = New JButton()
        Me.f_jTextField1 = New JTextField()
        Me.f_jLabel2 = New JLabel()
        Me.f_jLabel3 = New JLabel()
        Me.f_jTextField2 = New JTextField()
        Me.f_updateJButton = New JButton()
        Me.f_floatPercentJTextField = New JTextField()
        Me.f_adjustFor16AboveJButton = New JButton()
        Me.f_adjustFor16BelowJButton = New JButton()
        Me.f_jLabel1.setText("Percent:")
        Me.f_jComboBox1.setModel(New DefaultComboBoxModel(New String() {"Item 1", "Item 2", "Item 3", "Item 4"}))
        Me.f_aboveJButton.setText("Process")
        Me.f_aboveJButton.addActionListener(New ResizeImageJPanel_jAnon5(Me))
        Me.f_jLabel2.setText("Width:")
        Me.f_jLabel3.setText("Height:")
        Me.f_updateJButton.setText("Update")
        Me.f_updateJButton.addActionListener(New ResizeImageJPanel_jAnon6(Me))
        Me.f_floatPercentJTextField.setText("-1.000000")
        Me.f_floatPercentJTextField.setMinimumSize(New Dimension(120, 22))
        Me.f_adjustFor16AboveJButton.setText("Adjust for 16 Above")
        Me.f_adjustFor16AboveJButton.addActionListener(New ResizeImageJPanel_jAnon7(Me))
        Me.f_adjustFor16BelowJButton.setText("Adjust for 16 Below")
        Me.f_adjustFor16BelowJButton.addActionListener(New ResizeImageJPanel_jAnon8(Me))
        Dim layout_ As GroupLayout = New GroupLayout(Me)
        Me.setLayout(layout_)
        layout_.setHorizontalGroup(layout_.createParallelGroup(GroupLayout.f_Alignment.f_LEADING).addGroup(layout_.createSequentialGroup().addContainerGap().addGroup(layout_.createParallelGroup(GroupLayout.f_Alignment.f_LEADING).addComponent(Me.f_jLabel1).addComponent(Me.f_jLabel2).addComponent(Me.f_jLabel3)).addPreferredGap(LayoutStyle.f_ComponentPlacement.f_RELATED).addGroup(layout_.createParallelGroup(GroupLayout.f_Alignment.f_LEADING, False).addComponent(Me.f_jComboBox1, 0, GroupLayout.f_DEFAULT_SIZE, JShort.f_MAX_VALUE).addComponent(Me.f_jTextField1).addComponent(Me.f_jTextField2)).addPreferredGap(LayoutStyle.f_ComponentPlacement.f_UNRELATED).addGroup(layout_.createParallelGroup(GroupLayout.f_Alignment.f_LEADING).addComponent(Me.f_floatPercentJTextField, GroupLayout.f_PREFERRED_SIZE, GroupLayout.f_DEFAULT_SIZE, GroupLayout.f_PREFERRED_SIZE).addComponent(Me.f_adjustFor16AboveJButton).addComponent(Me.f_adjustFor16BelowJButton)).addContainerGap(GroupLayout.f_DEFAULT_SIZE, JShort.f_MAX_VALUE)).addGroup(layout_.createSequentialGroup().addComponent(Me.f_updateJButton).addPreferredGap(LayoutStyle.f_ComponentPlacement.f_RELATED).addComponent(Me.f_aboveJButton).addGap(0, 250, JShort.f_MAX_VALUE)))
        layout_.setVerticalGroup(layout_.createParallelGroup(GroupLayout.f_Alignment.f_LEADING).addGroup(layout_.createSequentialGroup().addContainerGap().addGroup(layout_.createParallelGroup(GroupLayout.f_Alignment.f_BASELINE).addComponent(Me.f_jLabel1).addComponent(Me.f_jComboBox1, GroupLayout.f_PREFERRED_SIZE, GroupLayout.f_DEFAULT_SIZE, GroupLayout.f_PREFERRED_SIZE).addComponent(Me.f_floatPercentJTextField, GroupLayout.f_PREFERRED_SIZE, GroupLayout.f_DEFAULT_SIZE, GroupLayout.f_PREFERRED_SIZE)).addPreferredGap(LayoutStyle.f_ComponentPlacement.f_RELATED).addGroup(layout_.createParallelGroup(GroupLayout.f_Alignment.f_BASELINE).addComponent(Me.f_jTextField1, GroupLayout.f_PREFERRED_SIZE, GroupLayout.f_DEFAULT_SIZE, GroupLayout.f_PREFERRED_SIZE).addComponent(Me.f_jLabel2).addComponent(Me.f_adjustFor16AboveJButton)).addPreferredGap(LayoutStyle.f_ComponentPlacement.f_RELATED).addGroup(layout_.createParallelGroup(GroupLayout.f_Alignment.f_BASELINE).addComponent(Me.f_jLabel3).addComponent(Me.f_jTextField2, GroupLayout.f_PREFERRED_SIZE, GroupLayout.f_DEFAULT_SIZE, GroupLayout.f_PREFERRED_SIZE).addComponent(Me.f_adjustFor16BelowJButton)).addGap(18, 18, 18).addGroup(layout_.createParallelGroup(GroupLayout.f_Alignment.f_BASELINE).addComponent(Me.f_aboveJButton).addComponent(Me.f_updateJButton)).addContainerGap(175, JShort.f_MAX_VALUE)))
        End Sub
    

        Public Overloads Sub aboveJButtonActionPerformed(ByVal evt As ActionEvent)
        Me.process()
        End Sub
    

        Public Overloads Sub updateJButtonActionPerformed(ByVal evt As ActionEvent)
        Me.update()
        End Sub
    

        Public Overloads Sub adjustFor16AboveJButtonActionPerformed(ByVal evt As ActionEvent)
        Me.updateFor16Above()
        End Sub
    

        Public Overloads Sub adjustFor16BelowJButtonActionPerformed(ByVal evt As ActionEvent)
        Me.updateFor16Below()
        End Sub

        Private Function jimpl_ImageProcessorInputCompositeInterface_getImageProcessorInput_1() As ImageProcessorInput Implements ImageProcessorInputCompositeInterface.getImageProcessorInput
            Return Me.getImageProcessorInput()
        End Function

        Private Sub jimpl_ImageProcessorInputCompositeInterface_setImageProcessorInput_2(ByVal jp0 As ImageProcessorInput) Implements ImageProcessorInputCompositeInterface.setImageProcessorInput
            Me.setImageProcessorInput(jp0)
        End Sub
    End Class

    Public Class ResizeImageJPanel_jAnon1
        Inherits Thread
        Public jouter As ResizeImageJPanel

        Public Sub New(ByVal jouter As ResizeImageJPanel)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Overrides Sub run()
                Dim logUtil_ As LogUtil = LogUtil.getInstance()
                Try
                    Dim imageUtil_ As ImageUtil = ImageUtil.getInstance()
                    Dim percent As Object = JInteger.valueOf(CType(Me.jouter.f_jComboBox1.getSelectedItem(), String))
                    Dim percentAsFloat As Object = JFloat.parseFloat(Me.jouter.f_floatPercentJTextField.getText())
                    Dim imageProcessorInput_ As ImageProcessorInput = Me.jouter.getImageProcessorInput()
                    Dim files As File() = imageProcessorInput_.getFiles()
                    Dim generatedBufferedImageArray As BufferedImage() = Nothing
                    If JR.intValue(percentAsFloat) <> (-1) Then
                        generatedBufferedImageArray = imageUtil_.createBufferedImage2(imageProcessorInput_.getBufferedImageArray(), percentAsFloat, True)
                    ElseIf JR.intValue(percent) <> (-1) Then
                        generatedBufferedImageArray = imageUtil_.createBufferedImageForResize(imageProcessorInput_.getBufferedImageArray(), percent, True)
                    Else
                        Dim width As Object = JInteger.valueOf(CType(Me.jouter.f_jTextField1.getText(), String))
                        Dim height As Object = JInteger.valueOf(CType(Me.jouter.f_jTextField2.getText(), String))
                        generatedBufferedImageArray = imageUtil_.createBufferedImage3(imageProcessorInput_.getBufferedImageArray(), width, height, True)
                    End If
                    Dim araster As Raster = generatedBufferedImageArray(0).getAlphaRaster()
                    If araster Is Nothing Then
                        JSystem.f_out.println("No Alpha Channel In Result")
                    Else
                        JSystem.f_out.println("Found Alpha Channel In Result")
                    End If
                    Dim imagePersistanceUtil_ As ImagePersistanceUtil = ImagePersistanceUtil.getInstance()
                    If True Then
                    Dim index As Integer = 0
                    Do While index < generatedBufferedImageArray.Length
                        imagePersistanceUtil_.saveWithBatik(FileWrapperUtil.wrapFile(files(index)), generatedBufferedImageArray(index))
                    jcontinue2:
                        index += 1
                    Loop
                    End If
                    jbreak2:
                    JString.repaint(Me.jouter.getParent())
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

    Public Class ResizeImageJPanel_jAnon2
        Inherits Thread
        Public jouter As ResizeImageJPanel

        Public Sub New(ByVal jouter As ResizeImageJPanel)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Overrides Sub run()
                Dim logUtil_ As LogUtil = LogUtil.getInstance()
                Try
                    Dim imageProcessorInput_ As ImageProcessorInput = Me.jouter.getImageProcessorInput()
                    Dim size As Integer = imageProcessorInput_.getBufferedImageArray().Length
                    Dim bufferedImageArray As BufferedImage() = imageProcessorInput_.getBufferedImageArray()
                    Dim bufferedImage As BufferedImage = Nothing
                    If True Then
                    Dim index As Integer = 0
                    Do While index < size
                        bufferedImage = bufferedImageArray(0)
                        Me.jouter.f_jTextField1.setText(JInteger.toString(bufferedImage.getWidth()))
                        Me.jouter.f_jTextField2.setText(JInteger.toString(bufferedImage.getHeight()))
                    jcontinue3:
                        index += 1
                    Loop
                    End If
                    jbreak3:
                    JString.repaint(Me.jouter.getParent())
                Catch jex2 As System.Exception
                    Dim jt2 As Object = JR.throwable(jex2)
                    If TypeOf jt2 Is JException Then
                        Dim e As JException = jt2
                    logUtil_.put(Me.jouter.f_commonStrings.f_EXCEPTION, Me, Me.jouter.f_commonStrings.f_RUN, e)
                    Else
                        Throw
                    End If
                End Try
        End Sub
    End Class

    Public Class ResizeImageJPanel_jAnon3
        Inherits Thread
        Public jouter As ResizeImageJPanel

        Public Sub New(ByVal jouter As ResizeImageJPanel)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Overrides Sub run()
                Dim logUtil_ As LogUtil = LogUtil.getInstance()
                Try
                    Dim imageProcessorInput_ As ImageProcessorInput = Me.jouter.getImageProcessorInput()
                    Dim size As Integer = imageProcessorInput_.getBufferedImageArray().Length
                    Dim bufferedImageArray As BufferedImage() = imageProcessorInput_.getBufferedImageArray()
                    Dim bufferedImage As BufferedImage = Nothing
                    If True Then
                    Dim index As Integer = 0
                    Do While index < size
                        bufferedImage = bufferedImageArray(0)
                        Me.jouter.f_jTextField1.setText(JInteger.toString((bufferedImage.getWidth() \ 16) * 16))
                        Me.jouter.f_jTextField2.setText(JInteger.toString((bufferedImage.getHeight() \ 16) * 16))
                    jcontinue4:
                        index += 1
                    Loop
                    End If
                    jbreak4:
                    JString.repaint(Me.jouter.getParent())
                Catch jex3 As System.Exception
                    Dim jt3 As Object = JR.throwable(jex3)
                    If TypeOf jt3 Is JException Then
                        Dim e As JException = jt3
                    logUtil_.put(Me.jouter.f_commonStrings.f_EXCEPTION, Me, Me.jouter.f_commonStrings.f_RUN, e)
                    Else
                        Throw
                    End If
                End Try
        End Sub
    End Class

    Public Class ResizeImageJPanel_jAnon4
        Inherits Thread
        Public jouter As ResizeImageJPanel

        Public Sub New(ByVal jouter As ResizeImageJPanel)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Overrides Sub run()
                Dim logUtil_ As LogUtil = LogUtil.getInstance()
                Try
                    Dim imageProcessorInput_ As ImageProcessorInput = Me.jouter.getImageProcessorInput()
                    Dim size As Integer = imageProcessorInput_.getBufferedImageArray().Length
                    Dim bufferedImageArray As BufferedImage() = imageProcessorInput_.getBufferedImageArray()
                    Dim bufferedImage As BufferedImage = Nothing
                    If True Then
                    Dim index As Integer = 0
                    Do While index < size
                        bufferedImage = bufferedImageArray(0)
                        Me.jouter.f_jTextField1.setText(JInteger.toString(((bufferedImage.getWidth() \ 16) + 1) * 16))
                        Me.jouter.f_jTextField2.setText(JInteger.toString(((bufferedImage.getHeight() \ 16) + 1) * 16))
                    jcontinue5:
                        index += 1
                    Loop
                    End If
                    jbreak5:
                    JString.repaint(Me.jouter.getParent())
                Catch jex4 As System.Exception
                    Dim jt4 As Object = JR.throwable(jex4)
                    If TypeOf jt4 Is JException Then
                        Dim e As JException = jt4
                    logUtil_.put(Me.jouter.f_commonStrings.f_EXCEPTION, Me, Me.jouter.f_commonStrings.f_RUN, e)
                    Else
                        Throw
                    End If
                End Try
        End Sub
    End Class

    Public Class ResizeImageJPanel_jAnon5
        Inherits ActionListener
        Public jouter As ResizeImageJPanel

        Public Sub New(ByVal jouter As ResizeImageJPanel)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Sub actionPerformed(ByVal evt As ActionEvent)
                Me.jouter.aboveJButtonActionPerformed(evt)
        End Sub
    End Class

    Public Class ResizeImageJPanel_jAnon6
        Inherits ActionListener
        Public jouter As ResizeImageJPanel

        Public Sub New(ByVal jouter As ResizeImageJPanel)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Sub actionPerformed(ByVal evt As ActionEvent)
                Me.jouter.updateJButtonActionPerformed(evt)
        End Sub
    End Class

    Public Class ResizeImageJPanel_jAnon7
        Inherits ActionListener
        Public jouter As ResizeImageJPanel

        Public Sub New(ByVal jouter As ResizeImageJPanel)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Sub actionPerformed(ByVal evt As ActionEvent)
                Me.jouter.adjustFor16AboveJButtonActionPerformed(evt)
        End Sub
    End Class

    Public Class ResizeImageJPanel_jAnon8
        Inherits ActionListener
        Public jouter As ResizeImageJPanel

        Public Sub New(ByVal jouter As ResizeImageJPanel)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Sub actionPerformed(ByVal evt As ActionEvent)
                Me.jouter.adjustFor16BelowJButtonActionPerformed(evt)
        End Sub
    End Class

End Namespace

