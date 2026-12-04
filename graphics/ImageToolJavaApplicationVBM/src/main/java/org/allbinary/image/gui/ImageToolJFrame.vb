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

    Public Class ImageToolJFrame
        Inherits JFrame
        Implements FileJDialogListenerInterface
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_fileJDialog As FileJDialog
        Public f_imageProcessorInput As ImageProcessorInput
        Public f_analysisActionJDialog As JDialog
        Public f_analyzeJMenuItem As JMenuItem
        Public f_blueJLabel As JLabel
        Public f_colorRangeJLabel As JLabel
        Public f_createStripImageJMenuItem As JMenuItem
        Public f_fileJMenu As JMenu
        Public f_generateSpriteSplitterMenuItem As JMenuItem
        Public f_generateRotationMenuItem As JMenuItem
        Public f_generateMirrorSpriteMenuItem As JMenuItem
        Public f_generateRotationSpriteJMenuItem As JMenuItem
        Public f_greenJLabel As JLabel
        Public f_jPanel1 As JPanel
        Public f_mainJMenuBar As JMenuBar
        Public f_maxBlueJTextField As JTextField
        Public f_maxGreenJTextField As JTextField
        Public f_maxJLabel As JLabel
        Public f_maxRedJTextField As JTextField
        Public f_minBlueJTextField As JTextField
        Public f_minGreenJTextField As JTextField
        Public f_minJLabel As JLabel
        Public f_minRedJTextField As JTextField
        Public f_mirrorJMenuItem As JMenuItem
        Public f_okJButton As JButton
        Public f_openImageJMenuItem As JMenuItem
        Public f_processingJMenu As JMenu
        Public f_redJLabel As JLabel
        Public f_scaleImagesJMenuItem As JMenuItem
        Public f_canvasImagesJMenuItem As JMenuItem
        Public f_createIconImagesJMenuItem As JMenuItem
        Public f_titleJLabel As JLabel
        Public Shared f_imageProcessorInputCompositeInterface As ImageProcessorInputCompositeInterface

        Private Sub jfields_ImageToolJFrame()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
        End Sub
    

        Public Sub New()
            Me.jfields_ImageToolJFrame()
        Me.initComponents()
        Dim commonPhoneStrings_ As CommonPhoneStrings = CommonPhoneStrings.getInstance()
        Me.setSize(640, 480)
        Me.getMaxRedJTextField().setText("255")
        Me.getMaxGreenJTextField().setText("255")
        Me.getMaxBlueJTextField().setText("255")
        Me.getMinRedJTextField().setText(commonPhoneStrings_.f_ZERO)
        Me.getMinGreenJTextField().setText(commonPhoneStrings_.f_ZERO)
        Me.getMinBlueJTextField().setText(commonPhoneStrings_.f_ZERO)
        Me.f_fileJDialog = New FileJDialog()
        Me.f_fileJDialog.addFinishedListener(Me)
        End Sub
    

        Public Overloads Sub initComponents()
        Me.f_analysisActionJDialog = New JDialog()
        Me.f_titleJLabel = New JLabel()
        Me.f_colorRangeJLabel = New JLabel()
        Me.f_redJLabel = New JLabel()
        Me.f_minJLabel = New JLabel()
        Me.f_maxJLabel = New JLabel()
        Me.f_greenJLabel = New JLabel()
        Me.f_blueJLabel = New JLabel()
        Me.f_minRedJTextField = New JTextField()
        Me.f_maxRedJTextField = New JTextField()
        Me.f_maxGreenJTextField = New JTextField()
        Me.f_minBlueJTextField = New JTextField()
        Me.f_maxBlueJTextField = New JTextField()
        Me.f_okJButton = New JButton()
        Me.f_minGreenJTextField = New JTextField()
        Me.f_jPanel1 = New JPanel()
        Me.f_mainJMenuBar = New JMenuBar()
        Me.f_fileJMenu = New JMenu()
        Me.f_openImageJMenuItem = New JMenuItem()
        Me.f_processingJMenu = New JMenu()
        Me.f_analyzeJMenuItem = New JMenuItem()
        Me.f_generateSpriteSplitterMenuItem = New JMenuItem()
        Me.f_generateRotationMenuItem = New JMenuItem()
        Me.f_generateMirrorSpriteMenuItem = New JMenuItem()
        Me.f_generateRotationSpriteJMenuItem = New JMenuItem()
        Me.f_createStripImageJMenuItem = New JMenuItem()
        Me.f_mirrorJMenuItem = New JMenuItem()
        Me.f_scaleImagesJMenuItem = New JMenuItem()
        Me.f_canvasImagesJMenuItem = New JMenuItem()
        Me.f_createIconImagesJMenuItem = New JMenuItem()
        Me.f_analysisActionJDialog.setMinimumSize(New Dimension(350, 250))
        Me.f_titleJLabel.setText("              Color At Action Options            ")
        Me.f_colorRangeJLabel.setText("Color Range")
        Me.f_redJLabel.setText("Red:")
        Me.f_minJLabel.setText("Minimum")
        Me.f_maxJLabel.setText("Maximum")
        Me.f_greenJLabel.setText("Green:")
        Me.f_blueJLabel.setText("Blue:")
        Me.f_okJButton.setText("OK")
        Me.f_okJButton.addActionListener(New ImageToolJFrame_jAnon1(Me))
        Dim analysisActionJDialogLayout As GroupLayout = New GroupLayout(Me.f_analysisActionJDialog.getContentPane())
        Me.f_analysisActionJDialog.getContentPane().setLayout(analysisActionJDialogLayout)
        analysisActionJDialogLayout.setHorizontalGroup(analysisActionJDialogLayout.createParallelGroup(org.f_jdesktop.f_layout.f_GroupLayout.f_LEADING).add(analysisActionJDialogLayout.createSequentialGroup().addContainerGap().add(analysisActionJDialogLayout.createParallelGroup(org.f_jdesktop.f_layout.f_GroupLayout.f_LEADING).add(analysisActionJDialogLayout.createSequentialGroup().add(analysisActionJDialogLayout.createParallelGroup(org.f_jdesktop.f_layout.f_GroupLayout.f_LEADING).add(Me.f_blueJLabel).add(Me.f_greenJLabel).add(Me.f_redJLabel).add(Me.f_colorRangeJLabel)).add(29, 29, 29).add(analysisActionJDialogLayout.createParallelGroup(org.f_jdesktop.f_layout.f_GroupLayout.f_LEADING).add(org.f_jdesktop.f_layout.f_GroupLayout.f_TRAILING, Me.f_minJLabel, org.f_jdesktop.f_layout.f_GroupLayout.f_DEFAULT_SIZE, 58, JShort.f_MAX_VALUE).add(analysisActionJDialogLayout.createParallelGroup(org.f_jdesktop.f_layout.f_GroupLayout.f_TRAILING, False).add(org.f_jdesktop.f_layout.f_GroupLayout.f_LEADING, Me.f_minBlueJTextField).add(org.f_jdesktop.f_layout.f_GroupLayout.f_LEADING, Me.f_minGreenJTextField).add(org.f_jdesktop.f_layout.f_GroupLayout.f_LEADING, Me.f_minRedJTextField, org.f_jdesktop.f_layout.f_GroupLayout.f_DEFAULT_SIZE, 42, JShort.f_MAX_VALUE).add(org.f_jdesktop.f_layout.f_GroupLayout.f_LEADING, Me.f_okJButton))).addPreferredGap(org.f_jdesktop.f_layout.f_LayoutStyle.f_RELATED).add(analysisActionJDialogLayout.createParallelGroup(org.f_jdesktop.f_layout.f_GroupLayout.f_TRAILING).add(org.f_jdesktop.f_layout.f_GroupLayout.f_LEADING, analysisActionJDialogLayout.createSequentialGroup().add(analysisActionJDialogLayout.createParallelGroup(org.f_jdesktop.f_layout.f_GroupLayout.f_TRAILING, False).add(org.f_jdesktop.f_layout.f_GroupLayout.f_LEADING, Me.f_maxRedJTextField).add(org.f_jdesktop.f_layout.f_GroupLayout.f_LEADING, analysisActionJDialogLayout.createSequentialGroup().add(1, 1, 1).add(analysisActionJDialogLayout.createParallelGroup(org.f_jdesktop.f_layout.f_GroupLayout.f_LEADING).add(Me.f_maxBlueJTextField).add(Me.f_maxGreenJTextField, org.f_jdesktop.f_layout.f_GroupLayout.f_PREFERRED_SIZE, 43, org.f_jdesktop.f_layout.f_GroupLayout.f_PREFERRED_SIZE)))).addPreferredGap(org.f_jdesktop.f_layout.f_LayoutStyle.f_RELATED, 17, JShort.f_MAX_VALUE)).add(org.f_jdesktop.f_layout.f_GroupLayout.f_LEADING, Me.f_maxJLabel, org.f_jdesktop.f_layout.f_GroupLayout.f_DEFAULT_SIZE, 61, JShort.f_MAX_VALUE)).addContainerGap()).add(org.f_jdesktop.f_layout.f_GroupLayout.f_TRAILING, analysisActionJDialogLayout.createSequentialGroup().add(Me.f_titleJLabel).add(25, 25, 25)))))
        analysisActionJDialogLayout.setVerticalGroup(analysisActionJDialogLayout.createParallelGroup(org.f_jdesktop.f_layout.f_GroupLayout.f_LEADING).add(analysisActionJDialogLayout.createSequentialGroup().add(Me.f_titleJLabel).addPreferredGap(org.f_jdesktop.f_layout.f_LayoutStyle.f_RELATED).add(analysisActionJDialogLayout.createParallelGroup(org.f_jdesktop.f_layout.f_GroupLayout.f_BASELINE).add(Me.f_minJLabel).add(Me.f_colorRangeJLabel).add(Me.f_maxJLabel)).addPreferredGap(org.f_jdesktop.f_layout.f_LayoutStyle.f_RELATED).add(analysisActionJDialogLayout.createParallelGroup(org.f_jdesktop.f_layout.f_GroupLayout.f_TRAILING).add(Me.f_redJLabel).add(analysisActionJDialogLayout.createParallelGroup(org.f_jdesktop.f_layout.f_GroupLayout.f_BASELINE).add(Me.f_minRedJTextField, org.f_jdesktop.f_layout.f_GroupLayout.f_PREFERRED_SIZE, org.f_jdesktop.f_layout.f_GroupLayout.f_DEFAULT_SIZE, org.f_jdesktop.f_layout.f_GroupLayout.f_PREFERRED_SIZE).add(Me.f_maxRedJTextField, org.f_jdesktop.f_layout.f_GroupLayout.f_PREFERRED_SIZE, org.f_jdesktop.f_layout.f_GroupLayout.f_DEFAULT_SIZE, org.f_jdesktop.f_layout.f_GroupLayout.f_PREFERRED_SIZE))).addPreferredGap(org.f_jdesktop.f_layout.f_LayoutStyle.f_RELATED).add(analysisActionJDialogLayout.createParallelGroup(org.f_jdesktop.f_layout.f_GroupLayout.f_TRAILING).add(Me.f_greenJLabel).add(analysisActionJDialogLayout.createParallelGroup(org.f_jdesktop.f_layout.f_GroupLayout.f_BASELINE).add(Me.f_minGreenJTextField, org.f_jdesktop.f_layout.f_GroupLayout.f_PREFERRED_SIZE, org.f_jdesktop.f_layout.f_GroupLayout.f_DEFAULT_SIZE, org.f_jdesktop.f_layout.f_GroupLayout.f_PREFERRED_SIZE).add(Me.f_maxGreenJTextField, org.f_jdesktop.f_layout.f_GroupLayout.f_PREFERRED_SIZE, org.f_jdesktop.f_layout.f_GroupLayout.f_DEFAULT_SIZE, org.f_jdesktop.f_layout.f_GroupLayout.f_PREFERRED_SIZE))).addPreferredGap(org.f_jdesktop.f_layout.f_LayoutStyle.f_RELATED).add(analysisActionJDialogLayout.createParallelGroup(org.f_jdesktop.f_layout.f_GroupLayout.f_TRAILING).add(Me.f_blueJLabel).add(analysisActionJDialogLayout.createParallelGroup(org.f_jdesktop.f_layout.f_GroupLayout.f_BASELINE).add(Me.f_minBlueJTextField, org.f_jdesktop.f_layout.f_GroupLayout.f_PREFERRED_SIZE, org.f_jdesktop.f_layout.f_GroupLayout.f_DEFAULT_SIZE, org.f_jdesktop.f_layout.f_GroupLayout.f_PREFERRED_SIZE).add(Me.f_maxBlueJTextField, org.f_jdesktop.f_layout.f_GroupLayout.f_PREFERRED_SIZE, org.f_jdesktop.f_layout.f_GroupLayout.f_DEFAULT_SIZE, org.f_jdesktop.f_layout.f_GroupLayout.f_PREFERRED_SIZE))).add(16, 16, 16).add(Me.f_okJButton).addContainerGap(org.f_jdesktop.f_layout.f_GroupLayout.f_DEFAULT_SIZE, JShort.f_MAX_VALUE)))
        Me.setDefaultCloseOperation(WindowConstants.f_EXIT_ON_CLOSE)
        Me.getContentPane().setLayout(New GridLayout(1, 0))
        Me.f_jPanel1.setLayout(New GridLayout(1, 0))
        Me.getContentPane().add(Me.f_jPanel1)
        Me.f_fileJMenu.setText("File")
        Me.f_fileJMenu.addActionListener(New ImageToolJFrame_jAnon2(Me))
        Me.f_openImageJMenuItem.setText("Open")
        Me.f_openImageJMenuItem.addActionListener(New ImageToolJFrame_jAnon3(Me))
        Me.f_fileJMenu.add(Me.f_openImageJMenuItem)
        Me.f_mainJMenuBar.add(Me.f_fileJMenu)
        Me.f_processingJMenu.setText("Processing")
        Me.f_processingJMenu.addActionListener(New ImageToolJFrame_jAnon4(Me))
        Me.f_analyzeJMenuItem.setText("Image Analyze")
        Me.f_analyzeJMenuItem.addActionListener(New ImageToolJFrame_jAnon5(Me))
        Me.f_processingJMenu.add(Me.f_analyzeJMenuItem)
        Me.f_generateMirrorSpriteMenuItem.setText("Mirror Sprite Generator")
        Me.f_generateMirrorSpriteMenuItem.addActionListener(New ImageToolJFrame_jAnon6(Me))
        Me.f_processingJMenu.add(Me.f_generateMirrorSpriteMenuItem)
        Me.f_generateRotationSpriteJMenuItem.setText("Rotation Sprite Generator")
        Me.f_generateRotationSpriteJMenuItem.addActionListener(New ImageToolJFrame_jAnon7(Me))
        Me.f_processingJMenu.add(Me.f_generateRotationSpriteJMenuItem)
        Me.f_generateSpriteSplitterMenuItem.setText("Sprite Splitter Generator")
        Me.f_generateSpriteSplitterMenuItem.addActionListener(New ImageToolJFrame_jAnon8(Me))
        Me.f_processingJMenu.add(Me.f_generateSpriteSplitterMenuItem)
        Me.f_generateRotationMenuItem.setText("Rotate Image Generator")
        Me.f_generateRotationMenuItem.addActionListener(New ImageToolJFrame_jAnon9(Me))
        Me.f_processingJMenu.add(Me.f_generateRotationMenuItem)
        Me.f_createStripImageJMenuItem.setText("Multi Image Unifier")
        Me.f_createStripImageJMenuItem.addActionListener(New ImageToolJFrame_jAnon10(Me))
        Me.f_processingJMenu.add(Me.f_createStripImageJMenuItem)
        Me.f_mirrorJMenuItem.setText("Mirror Image(s)")
        Me.f_mirrorJMenuItem.addActionListener(New ImageToolJFrame_jAnon11(Me))
        Me.f_processingJMenu.add(Me.f_mirrorJMenuItem)
        Me.f_scaleImagesJMenuItem.setText("Scale Image(s)")
        Me.f_scaleImagesJMenuItem.addActionListener(New ImageToolJFrame_jAnon12(Me))
        Me.f_processingJMenu.add(Me.f_scaleImagesJMenuItem)
        Me.f_canvasImagesJMenuItem.setText("Canvas Image(s)")
        Me.f_canvasImagesJMenuItem.addActionListener(New ImageToolJFrame_jAnon13(Me))
        Me.f_processingJMenu.add(Me.f_canvasImagesJMenuItem)
        Me.f_createIconImagesJMenuItem.setText("Create Icon Image(s)")
        Me.f_createIconImagesJMenuItem.addActionListener(New ImageToolJFrame_jAnon14(Me))
        Me.f_processingJMenu.add(Me.f_createIconImagesJMenuItem)
        Me.f_mainJMenuBar.add(Me.f_processingJMenu)
        Me.setJMenuBar(Me.f_mainJMenuBar)
        Me.pack()
        End Sub
    

        Public Overloads Sub createStripImageJMenuItemActionPerformed(ByVal evt As ActionEvent)
        Try
            Dim imageUnifierJPanel_ As ImageUnifierJPanel = New ImageUnifierJPanel(Me.f_imageProcessorInput)
            Me.f_jPanel1.removeAll()
            Me.f_jPanel1.add(imageUnifierJPanel_)
            Me.f_jPanel1.updateUI()
            ImageToolJFrame.f_imageProcessorInputCompositeInterface = imageUnifierJPanel_
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "createStripImageJMenuItemActionPerformed", e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overloads Sub okJButtonActionPerformed(ByVal evt As ActionEvent)
        Try
            Me.f_logUtil.putF("Starting", Me, "okJButtonActionPerformed")
            Dim imageAnalysisResultsArray As ImageAnalysisResults() = ImageAnalysis.getInstance().process(Me.f_imageProcessorInput.getBufferedImageArray(), Me.getColorRangeInterface())
            Me.f_jPanel1.removeAll()
            Me.f_jPanel1.add(New ImageAnalysisResultsJPanel(imageAnalysisResultsArray))
            Me.f_jPanel1.updateUI()
            Me.f_analysisActionJDialog.setVisible(False)
            ImageToolJFrame.f_imageProcessorInputCompositeInterface = Nothing
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "okJButtonActionPerformed", e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overloads Sub processingJMenuActionPerformed(ByVal evt As ActionEvent)
        End Sub
    

        Public Overloads Sub openImageJMenuItemActionPerformed(ByVal evt As ActionEvent)
        Try
            Me.f_logUtil.putF("Starting", Me, "openImageJMenuItemActionPerformed")
            Me.f_fileJDialog.setVisible(True)
        Catch jex3 As System.Exception
            Dim jt3 As Object = JR.throwable(jex3)
            If TypeOf jt3 Is JException Then
                Dim e As JException = jt3
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "openImageJMenuItemActionPerformed", e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Sub onFiles(ByVal files As File())
        Try
            Me.f_logUtil.putF("Reading " & JR.str(files.Length) & " files.", Me, "onFiles")
            Arrays.sort(files, New ImageToolJFrame_jAnon15(Me))
            Dim bufferedImageArray As BufferedImage() = New BufferedImage((files.Length) - 1) {}
            If True Then
            Dim index As Integer = 0
            Do While index < files.Length
                bufferedImageArray(index) = ImageIO.read(files(index))
                If bufferedImageArray(index) Is Nothing Then
                    Throw JR.toThrow(New JException("Unable to read file: " & JR.str(files(index).getPath())))
                End If
            jcontinue1:
                index += 1
            Loop
            End If
            jbreak1:
            Me.f_imageProcessorInput = New ImageProcessorInput(files, bufferedImageArray)
            Me.f_fileJDialog.setVisible(False)
            If ImageToolJFrame.f_imageProcessorInputCompositeInterface IsNot Nothing Then
                ImageToolJFrame.f_imageProcessorInputCompositeInterface.setImageProcessorInput(Me.f_imageProcessorInput)
            End If
        Catch jex4 As System.Exception
            Dim jt4 As Object = JR.throwable(jex4)
            If TypeOf jt4 Is JException Then
                Dim e As JException = jt4
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "onFiles", e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overloads Sub fileJMenuActionPerformed(ByVal evt As ActionEvent)
        End Sub
    

        Public Overloads Sub analyzeJMenuItemActionPerformed(ByVal evt As ActionEvent)
        Try
            Me.f_logUtil.putF("Starting", Me, "analyzeJMenuItemActionPerformed")
            Me.f_analysisActionJDialog.setVisible(True)
        Catch jex6 As System.Exception
            Dim jt6 As Object = JR.throwable(jex6)
            If TypeOf jt6 Is JException Then
                Dim e As JException = jt6
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "analyzeJMenuItemActionPerformed", e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overloads Sub generateRotationSpriteJMenuItemActionPerformed(ByVal evt As ActionEvent)
        Try
            Me.f_logUtil.putF("Starting", Me, "generateRotationSpriteJMenuItemActionPerformed")
            Dim spriteImageJPanel As RotationSpriteImageJPanel = New RotationSpriteImageJPanel(Me.f_imageProcessorInput)
            Me.f_jPanel1.removeAll()
            Me.f_jPanel1.add(spriteImageJPanel)
            Me.f_jPanel1.updateUI()
            ImageToolJFrame.f_imageProcessorInputCompositeInterface = spriteImageJPanel
        Catch jex7 As System.Exception
            Dim jt7 As Object = JR.throwable(jex7)
            If TypeOf jt7 Is JException Then
                Dim e As JException = jt7
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "generateRotationSpriteJMenuItemActionPerformed", e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overloads Sub generateSpriteSplitterMenuItemActionPerformed(ByVal evt As ActionEvent)
        Try
            Me.f_logUtil.putF("Starting", Me, "generateRotationSpriteJMenuItemActionPerformed")
            Dim imageJPanel As SpriteSplitterImageJPanel = New SpriteSplitterImageJPanel(Me.f_imageProcessorInput)
            Me.f_jPanel1.removeAll()
            Me.f_jPanel1.add(imageJPanel)
            Me.f_jPanel1.updateUI()
            ImageToolJFrame.f_imageProcessorInputCompositeInterface = imageJPanel
        Catch jex8 As System.Exception
            Dim jt8 As Object = JR.throwable(jex8)
            If TypeOf jt8 Is JException Then
                Dim e As JException = jt8
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "generateRotationMenuItemActionPerformed", e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overloads Sub generateRotationMenuItemActionPerformed(ByVal evt As ActionEvent)
        Try
            Me.f_logUtil.putF("Starting", Me, "generateRotationSpriteJMenuItemActionPerformed")
            Dim rotationImageJPanel_ As RotationImageJPanel = New RotationImageJPanel(Me.f_imageProcessorInput)
            Me.f_jPanel1.removeAll()
            Me.f_jPanel1.add(rotationImageJPanel_)
            Me.f_jPanel1.updateUI()
            ImageToolJFrame.f_imageProcessorInputCompositeInterface = rotationImageJPanel_
        Catch jex9 As System.Exception
            Dim jt9 As Object = JR.throwable(jex9)
            If TypeOf jt9 Is JException Then
                Dim e As JException = jt9
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "generateRotationMenuItemActionPerformed", e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overloads Sub scaleImagesJMenuItemActionPerformed(ByVal evt As ActionEvent)
        Try
            Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, "scaleImagesJMenuItemActionPerformed")
            Dim resizeImageJPanel_ As ResizeImageJPanel = New ResizeImageJPanel(Me.f_imageProcessorInput)
            Me.f_jPanel1.removeAll()
            Me.f_jPanel1.add(resizeImageJPanel_)
            Me.f_jPanel1.updateUI()
            ImageToolJFrame.f_imageProcessorInputCompositeInterface = resizeImageJPanel_
        Catch jex10 As System.Exception
            Dim jt10 As Object = JR.throwable(jex10)
            If TypeOf jt10 Is JException Then
                Dim e As JException = jt10
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "scaleImagesJMenuItemActionPerformed", e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overloads Sub createIconsJMenuItemActionPerformed(ByVal evt As ActionEvent)
        Try
            Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, "createIconsJMenuItemActionPerformed")
            Dim createIconImagesJPanel_ As CreateIconImagesJPanel = New CreateIconImagesJPanel(Me.f_imageProcessorInput)
            Me.f_jPanel1.removeAll()
            Me.f_jPanel1.add(createIconImagesJPanel_)
            Me.f_jPanel1.updateUI()
            ImageToolJFrame.f_imageProcessorInputCompositeInterface = createIconImagesJPanel_
        Catch jex11 As System.Exception
            Dim jt11 As Object = JR.throwable(jex11)
            If TypeOf jt11 Is JException Then
                Dim e As JException = jt11
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "scaleImagesJMenuItemActionPerformed", e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overloads Sub canvasImagesJMenuItemActionPerformed(ByVal evt As ActionEvent)
        Try
            Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, "canvasImagesJMenuItemActionPerformed")
            Dim resizeImageJPanel_ As CanvasImageJPanel = New CanvasImageJPanel(Me.f_imageProcessorInput)
            Me.f_jPanel1.removeAll()
            Me.f_jPanel1.add(resizeImageJPanel_)
            Me.f_jPanel1.updateUI()
            ImageToolJFrame.f_imageProcessorInputCompositeInterface = resizeImageJPanel_
        Catch jex12 As System.Exception
            Dim jt12 As Object = JR.throwable(jex12)
            If TypeOf jt12 Is JException Then
                Dim e As JException = jt12
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "scaleImagesJMenuItemActionPerformed", e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overloads Sub generateMirrorSpriteMenuItemActionPerformed(ByVal evt As ActionEvent)
        Try
            Me.f_logUtil.putF("Starting", Me, "generateMirrorSpriteJMenuItemActionPerformed")
            Dim spriteImageJPanel As MirrorSpriteImageJPanel = New MirrorSpriteImageJPanel(Me.f_imageProcessorInput)
            Me.f_jPanel1.removeAll()
            Me.f_jPanel1.add(spriteImageJPanel)
            Me.f_jPanel1.updateUI()
            ImageToolJFrame.f_imageProcessorInputCompositeInterface = spriteImageJPanel
        Catch jex13 As System.Exception
            Dim jt13 As Object = JR.throwable(jex13)
            If TypeOf jt13 Is JException Then
                Dim e As JException = jt13
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "generateMirrorSpriteJMenuItemActionPerformed", e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overloads Sub mirrorJMenuItemActionPerformed(ByVal evt As ActionEvent)
        Try
            Me.f_logUtil.putF("Starting", Me, "generateMirrorJMenuItemActionPerformed")
            Dim mirrorImageJPanel_ As MirrorImageJPanel = New MirrorImageJPanel(Me.f_imageProcessorInput)
            Me.f_jPanel1.removeAll()
            Me.f_jPanel1.add(mirrorImageJPanel_)
            Me.f_jPanel1.updateUI()
            ImageToolJFrame.f_imageProcessorInputCompositeInterface = mirrorImageJPanel_
        Catch jex14 As System.Exception
            Dim jt14 As Object = JR.throwable(jex14)
            If TypeOf jt14 Is JException Then
                Dim e As JException = jt14
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "generateMirrorJMenuItemActionPerformed", e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overloads Function getColorRangeInterface() As ColorRangeInterface
        Dim colorRangeInterface_ As ColorRangeInterface = CType(New ColorRange(), ColorRangeInterface)
        colorRangeInterface_.setMinRed(JR.intValue(JR.boxInteger(Me.getMinRedJTextField().getText())))
        colorRangeInterface_.setMaxRed(JR.intValue(JR.boxInteger(Me.getMaxRedJTextField().getText())))
        colorRangeInterface_.setMinGreen(JR.intValue(JR.boxInteger(Me.getMinGreenJTextField().getText())))
        colorRangeInterface_.setMaxGreen(JR.intValue(JR.boxInteger(Me.getMaxGreenJTextField().getText())))
        colorRangeInterface_.setMinBlue(JR.intValue(JR.boxInteger(Me.getMinBlueJTextField().getText())))
        colorRangeInterface_.setMaxBlue(JR.intValue(JR.boxInteger(Me.getMaxBlueJTextField().getText())))
        Return colorRangeInterface_
        End Function
    

        Public Overridable Overloads Function getMaxBlueJTextField() As JTextField
        Return Me.f_maxBlueJTextField
        End Function
    

        Public Overridable Overloads Sub setMaxBlueJTextField(ByVal maxBlueJTextField As JTextField)
        Me.f_maxBlueJTextField = Me.f_maxBlueJTextField
        End Sub
    

        Public Overridable Overloads Function getMaxGreenJTextField() As JTextField
        Return Me.f_maxGreenJTextField
        End Function
    

        Public Overridable Overloads Sub setMaxGreenJTextField(ByVal maxGreenJTextField As JTextField)
        Me.f_maxGreenJTextField = Me.f_maxGreenJTextField
        End Sub
    

        Public Overridable Overloads Function getMaxRedJTextField() As JTextField
        Return Me.f_maxRedJTextField
        End Function
    

        Public Overridable Overloads Sub setMaxRedJTextField(ByVal maxRedJTextField As JTextField)
        Me.f_maxRedJTextField = Me.f_maxRedJTextField
        End Sub
    

        Public Overridable Overloads Function getMinBlueJTextField() As JTextField
        Return Me.f_minBlueJTextField
        End Function
    

        Public Overridable Overloads Sub setMinBlueJTextField(ByVal minBlueJTextField As JTextField)
        Me.f_minBlueJTextField = Me.f_minBlueJTextField
        End Sub
    

        Public Overridable Overloads Function getMinGreenJTextField() As JTextField
        Return Me.f_minGreenJTextField
        End Function
    

        Public Overridable Overloads Sub setMinGreenJTextField(ByVal minGreenJTextField As JTextField)
        Me.f_minGreenJTextField = Me.f_minGreenJTextField
        End Sub
    

        Public Overridable Overloads Function getMinRedJTextField() As JTextField
        Return Me.f_minRedJTextField
        End Function
    

        Public Overridable Overloads Sub setMinRedJTextField(ByVal minRedJTextField As JTextField)
        Me.f_minRedJTextField = Me.f_minRedJTextField
        End Sub

        Private Sub jimpl_FileJDialogListenerInterface_onFiles_1(ByVal jp0 As File()) Implements FileJDialogListenerInterface.onFiles
            Me.onFiles(jp0)
        End Sub
    End Class

    Public Class ImageToolJFrame_jAnon1
        Inherits ActionListener
        Public jouter As ImageToolJFrame

        Public Sub New(ByVal jouter As ImageToolJFrame)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Sub actionPerformed(ByVal evt As ActionEvent)
                Me.jouter.okJButtonActionPerformed(evt)
        End Sub
    End Class

    Public Class ImageToolJFrame_jAnon2
        Inherits ActionListener
        Public jouter As ImageToolJFrame

        Public Sub New(ByVal jouter As ImageToolJFrame)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Sub actionPerformed(ByVal evt As ActionEvent)
                Me.jouter.fileJMenuActionPerformed(evt)
        End Sub
    End Class

    Public Class ImageToolJFrame_jAnon3
        Inherits ActionListener
        Public jouter As ImageToolJFrame

        Public Sub New(ByVal jouter As ImageToolJFrame)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Sub actionPerformed(ByVal evt As ActionEvent)
                Me.jouter.openImageJMenuItemActionPerformed(evt)
        End Sub
    End Class

    Public Class ImageToolJFrame_jAnon4
        Inherits ActionListener
        Public jouter As ImageToolJFrame

        Public Sub New(ByVal jouter As ImageToolJFrame)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Sub actionPerformed(ByVal evt As ActionEvent)
                Me.jouter.processingJMenuActionPerformed(evt)
        End Sub
    End Class

    Public Class ImageToolJFrame_jAnon5
        Inherits ActionListener
        Public jouter As ImageToolJFrame

        Public Sub New(ByVal jouter As ImageToolJFrame)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Sub actionPerformed(ByVal evt As ActionEvent)
                Me.jouter.analyzeJMenuItemActionPerformed(evt)
        End Sub
    End Class

    Public Class ImageToolJFrame_jAnon6
        Inherits ActionListener
        Public jouter As ImageToolJFrame

        Public Sub New(ByVal jouter As ImageToolJFrame)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Sub actionPerformed(ByVal evt As ActionEvent)
                Me.jouter.generateMirrorSpriteMenuItemActionPerformed(evt)
        End Sub
    End Class

    Public Class ImageToolJFrame_jAnon7
        Inherits ActionListener
        Public jouter As ImageToolJFrame

        Public Sub New(ByVal jouter As ImageToolJFrame)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Sub actionPerformed(ByVal evt As ActionEvent)
                Me.jouter.generateRotationSpriteJMenuItemActionPerformed(evt)
        End Sub
    End Class

    Public Class ImageToolJFrame_jAnon8
        Inherits ActionListener
        Public jouter As ImageToolJFrame

        Public Sub New(ByVal jouter As ImageToolJFrame)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Sub actionPerformed(ByVal evt As ActionEvent)
                Me.jouter.generateSpriteSplitterMenuItemActionPerformed(evt)
        End Sub
    End Class

    Public Class ImageToolJFrame_jAnon9
        Inherits ActionListener
        Public jouter As ImageToolJFrame

        Public Sub New(ByVal jouter As ImageToolJFrame)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Sub actionPerformed(ByVal evt As ActionEvent)
                Me.jouter.generateRotationMenuItemActionPerformed(evt)
        End Sub
    End Class

    Public Class ImageToolJFrame_jAnon10
        Inherits ActionListener
        Public jouter As ImageToolJFrame

        Public Sub New(ByVal jouter As ImageToolJFrame)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Sub actionPerformed(ByVal evt As ActionEvent)
                Me.jouter.createStripImageJMenuItemActionPerformed(evt)
        End Sub
    End Class

    Public Class ImageToolJFrame_jAnon11
        Inherits ActionListener
        Public jouter As ImageToolJFrame

        Public Sub New(ByVal jouter As ImageToolJFrame)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Sub actionPerformed(ByVal evt As ActionEvent)
                Me.jouter.mirrorJMenuItemActionPerformed(evt)
        End Sub
    End Class

    Public Class ImageToolJFrame_jAnon12
        Inherits ActionListener
        Public jouter As ImageToolJFrame

        Public Sub New(ByVal jouter As ImageToolJFrame)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Sub actionPerformed(ByVal evt As ActionEvent)
                Me.jouter.scaleImagesJMenuItemActionPerformed(evt)
        End Sub
    End Class

    Public Class ImageToolJFrame_jAnon13
        Inherits ActionListener
        Public jouter As ImageToolJFrame

        Public Sub New(ByVal jouter As ImageToolJFrame)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Sub actionPerformed(ByVal evt As ActionEvent)
                Me.jouter.canvasImagesJMenuItemActionPerformed(evt)
        End Sub
    End Class

    Public Class ImageToolJFrame_jAnon14
        Inherits ActionListener
        Public jouter As ImageToolJFrame

        Public Sub New(ByVal jouter As ImageToolJFrame)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Sub actionPerformed(ByVal evt As ActionEvent)
                Me.jouter.createIconsJMenuItemActionPerformed(evt)
        End Sub
    End Class

    Public Class ImageToolJFrame_jAnon15
        Implements Comparator
        Public jouter As ImageToolJFrame

        Public Sub New(ByVal jouter As ImageToolJFrame)
            Me.jouter = jouter
        End Sub

        Public Overloads Function compare(ByVal file1 As File, ByVal file2 As File) As Integer
                    Dim fileNameIndexValue1 As Integer = Me.extractIndexNumberIfAnyFromFileName(file1.getName())
                    Dim fileNameIndexValue2 As Integer = Me.extractIndexNumberIfAnyFromFileName(file2.getName())
                    Return fileNameIndexValue1 - fileNameIndexValue2
        End Function

        Public Overloads Function extractIndexNumberIfAnyFromFileName(ByVal name As String) As Integer
                    Dim i As Integer = 0
                    Try
                        Dim start As Integer = JString.lastIndexOf(name, AscW("_"c)) + 1
                        Dim [end] As Integer = JString.lastIndexOf(name, AscW("."c))
                        Dim number As String = JString.substring(name, start, [end])
                        i = JInteger.parseInt(number)
                    Catch jex5 As System.Exception
                        Dim jt5 As Object = JR.throwable(jex5)
                        If TypeOf jt5 Is JException Then
                            Dim e As JException = jt5
                        i = 0
                        Else
                            Throw
                        End If
                    End Try
                    Return i
        End Function

        Private Function jimpl_Comparator_compare_1(ByVal jp0 As Object, ByVal jp1 As Object) As Integer Implements Comparator.compare
            Return Me.compare(jp0, jp1)
        End Function
    End Class

End Namespace

