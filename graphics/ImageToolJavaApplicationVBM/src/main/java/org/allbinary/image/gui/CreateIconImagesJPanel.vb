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

    Public Class CreateIconImagesJPanel
        Inherits JPanel
        Implements ImageProcessorInputCompositeInterface
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_imageProcessorInput As ImageProcessorInput
        Public f_aboveJButton As JButton

        Private Sub jfields_CreateIconImagesJPanel()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
        End Sub
    

        Public Sub New(ByVal imageProcessorInput_ As ImageProcessorInput)
            MyBase.New()
            Me.jfields_CreateIconImagesJPanel()
        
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
        Dim araster As Raster = Me.f_imageProcessorInput.getBufferedImageArray()(0).getAlphaRaster()
        If araster Is Nothing Then
            JSystem.f_out.println("there is no Alpha channel!!!!!!!!!")
        Else
            JSystem.f_out.println("Alpha channel found !")
        End If
        End Sub
    

        Public Overridable Overloads Sub process()
        Call New CreateIconImagesJPanel_jAnon1(Me).start()
        End Sub
    

        Public Overridable Overloads Function getImageProcessorInput() As ImageProcessorInput
        Return Me.f_imageProcessorInput
        End Function
    

        Public Overridable Overloads Sub setImageProcessorInput(ByVal imageProcessorInput_ As ImageProcessorInput)
        Me.f_imageProcessorInput = imageProcessorInput_
        End Sub
    

        Public Overloads Sub initComponents()
        Me.f_aboveJButton = New JButton()
        Me.f_aboveJButton.setText("Process")
        Me.f_aboveJButton.addActionListener(New CreateIconImagesJPanel_jAnon2(Me))
        Dim layout_ As GroupLayout = New GroupLayout(Me)
        Me.setLayout(layout_)
        layout_.setHorizontalGroup(layout_.createParallelGroup(GroupLayout.f_Alignment.f_LEADING).addGroup(layout_.createSequentialGroup().addComponent(Me.f_aboveJButton).addGap(0, 335, JShort.f_MAX_VALUE)))
        layout_.setVerticalGroup(layout_.createParallelGroup(GroupLayout.f_Alignment.f_LEADING).addGroup(layout_.createSequentialGroup().addContainerGap().addComponent(Me.f_aboveJButton).addContainerGap(286, JShort.f_MAX_VALUE)))
        End Sub
    

        Public Overloads Sub aboveJButtonActionPerformed(ByVal evt As ActionEvent)
        Me.process()
        End Sub

        Private Function jimpl_ImageProcessorInputCompositeInterface_getImageProcessorInput_1() As ImageProcessorInput Implements ImageProcessorInputCompositeInterface.getImageProcessorInput
            Return Me.getImageProcessorInput()
        End Function

        Private Sub jimpl_ImageProcessorInputCompositeInterface_setImageProcessorInput_2(ByVal jp0 As ImageProcessorInput) Implements ImageProcessorInputCompositeInterface.setImageProcessorInput
            Me.setImageProcessorInput(jp0)
        End Sub
    End Class

    Public Class CreateIconImagesJPanel_jAnon1
        Inherits Thread
        Public jouter As CreateIconImagesJPanel

        Public Sub New(ByVal jouter As CreateIconImagesJPanel)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Overrides Sub run()
                Dim logUtil_ As LogUtil = LogUtil.getInstance()
                Try
                    Dim imageUtil_ As ImageUtil = ImageUtil.getInstance()
                    Dim stringMaker_ As StringMaker = New StringMaker()
                    Dim imageProcessorInput_ As ImageProcessorInput = Me.jouter.getImageProcessorInput()
                    Dim files As File() = imageProcessorInput_.getFiles()
                    Dim iconWidthList As BasicArrayList = New BasicArrayListD()
                    Dim iconHeightList As BasicArrayList = New BasicArrayListD()
                    iconWidthList.add(864)
                    iconHeightList.add(864)
                    Dim ANDROID As String = "android-icon-"
                    Dim IOS As String = "ios-icon-"
                    Dim size As Integer = iconWidthList.size()
                    Dim width As Integer = 0
                    Dim height As Integer = 0
                    If True Then
                    Dim index2 As Integer = 0
                    Do While index2 < size
                        width = JR.intValue((CObj(iconWidthList.[get](index2))))
                        height = JR.intValue((CObj(iconHeightList.[get](index2))))
                        Dim generatedBufferedImageArray As BufferedImage() = imageUtil_.createBufferedImage3(imageProcessorInput_.getBufferedImageArray(), width, height, True)
                        Dim imagePersistanceUtil_ As ImagePersistanceUtil = ImagePersistanceUtil.getInstance()
                        If True Then
                        Dim index As Integer = 0
                        Do While index < generatedBufferedImageArray.Length
                            Dim filePath As String = files(index).getAbsolutePath()
                            Dim endIndex As Integer = JString.lastIndexOf(filePath, AscW("\"c))
                            Dim path As String = JString.substring(filePath, 0, endIndex + 1)
                            stringMaker_.delete(0, stringMaker_.length())
                            stringMaker_.append(path).append(ANDROID).appendint(width).append(CanvasStrings.getInstance().f__PNG)
                            Dim newFilePath As String = JR.toString(stringMaker_)
                            imagePersistanceUtil_.saveWithBatik(AbFile.createAbFile(newFilePath), generatedBufferedImageArray(index))
                            stringMaker_.delete(0, stringMaker_.length())
                            stringMaker_.append(path).append(IOS).appendint(width).append(CanvasStrings.getInstance().f__PNG)
                            newFilePath = JR.toString(stringMaker_)
                            imagePersistanceUtil_.saveWithBatik(AbFile.createAbFile(newFilePath), generatedBufferedImageArray(index))
                        jcontinue3:
                            index += 1
                        Loop
                        End If
                        jbreak3:
                    jcontinue2:
                        index2 += 1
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

    Public Class CreateIconImagesJPanel_jAnon2
        Inherits ActionListener
        Public jouter As CreateIconImagesJPanel

        Public Sub New(ByVal jouter As CreateIconImagesJPanel)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Sub actionPerformed(ByVal evt As ActionEvent)
                Me.jouter.aboveJButtonActionPerformed(evt)
        End Sub
    End Class

End Namespace

