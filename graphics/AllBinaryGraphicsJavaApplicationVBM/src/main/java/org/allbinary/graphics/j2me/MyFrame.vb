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

    Public Class MyFrame
        Inherits JFrame
        Implements FileJDialogListenerInterface, HashMapJDialogListenerInterface, KeyListener
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_guiLog As GuiLog
        Public f_xslHelper As XslHelper
        Public f_JAVA_TEMPLATE As String
        Public f_SAVEEXTENSION As String
        Public f_JAVAEXTENSION As String
        Public f_fileJDialog As FileJDialog
        Public f_rotateJDialog As RotateJDialog
        Public f_animateJButton As JButton
        Public f_autoDamageJMenuItem As JMenuItem
        Public f_autoExplodeJMenuItem As JMenuItem
        Public f_autoGrowJMenuItem As JMenuItem
        Public f_autoRotateGenerationJMenuItem As JMenuItem
        Public f_autoSheildMenuItem As JMenuItem
        Public f_autoShrinkJMenuItem As JMenuItem
        Public f_centerJMenuItem As JMenuItem
        Public f_copyJMenuItem1 As JMenuItem
        Public f_exitJMenuItem As JMenuItem
        Public f_explodeAllJMenuItem As JMenuItem
        Public f_exportJMenuItem1 As JMenuItem
        Public f_fileJMenu As JMenu
        Public f_frameJMenu As JMenu
        Public f_generateJMenu As JMenu
        Public f_insertAfterJMenuItem As JMenuItem
        Public f_insertBeforeJMenuItem As JMenuItem
        Public f_jButton1 As JButton
        Public f_jButton2 As JButton
        Public f_jButton3 As JButton
        Public f_jButton4 As JButton
        Public f_jButton41 As JButton
        Public f_jButton5 As JButton
        Public f_jMenu1 As JMenu
        Public f_jMenuItem1 As JMenuItem
        Public f_jPanel1 As JPanel
        Public f_jTabbedPane As JTabbedPane
        Public f_jToolBar1 As JToolBar
        Public f_mainJPanel As JPanel
        Public f_menuJMenuBar As JMenuBar
        Public f_newJMenuItem As JMenuItem
        Public f_nextFrameJMenuItem As JMenuItem
        Public f_objectJMenu As JMenu
        Public f_openJButton As JButton
        Public f_openJMenuItem As JMenuItem
        Public f_playJButton As JButton
        Public f_previousFrameJMenuItem As JMenuItem
        Public f_removeJMenuItem As JMenuItem
        Public f_saveAsJMenuItem As JMenuItem
        Public f_saveJButton As JButton
        Public f_saveJMenuItem As JMenuItem
        Public f_statusJPanel As JPanel
        Public f_stopJjButton As JButton
        Public f_viewJMenu As JMenu
        Public f_zoomInJMenuItem As JMenuItem
        Public f_zoomOutJMenuItem As JMenuItem
        Public Const f_MAXWORKAREAS As Integer = 10
        Public Shared f_numberOfWorkAreas As Integer
        Public Const f_PATH As String = "G:/mnt/bc/mydev/work/graphics/AllBinaryGraphicsJavaApplication"
        Public Shared f_SAVE_PATH As String
        Public Shared f_TEMPLATE_EXPORT_PATH As String
        Public Shared f_statusJLabel As JLabel

        Shared Sub New()
            MyFrame.f_numberOfWorkAreas = 0
            MyFrame.f_SAVE_PATH = JR.str(MyFrame.f_PATH) & "/save"
            MyFrame.f_TEMPLATE_EXPORT_PATH = JR.str(MyFrame.f_PATH) & "/templates/export"
        End Sub

        Private Sub jfields_MyFrame()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
            Me.f_guiLog = GuiLog.getInstance()
            Me.f_xslHelper = XslHelper.getInstance()
            Me.f_JAVA_TEMPLATE = "svgExport.xsl"
            Me.f_SAVEEXTENSION = ".gxml"
            Me.f_JAVAEXTENSION = ".javax"
        End Sub
    

        Public Sub New()
            Me.jfields_MyFrame()
        Me.initComponents()
        Me.setSize(New Dimension(550, 400))
        Me.f_mainJPanel.setSize(New Dimension(550, 400))
        Me.f_jTabbedPane.setSize(New Dimension(550, 400))
        Me.f_fileJDialog = New FileJDialog()
        Me.f_fileJDialog.addFinishedListener(Me)
        Me.f_rotateJDialog = New RotateJDialog(Me, False)
        End Sub
    

        Public Overloads Sub initComponents()
        Me.f_jToolBar1 = New JToolBar()
        Me.f_jButton2 = New JButton()
        Me.f_saveJButton = New JButton()
        Me.f_jButton1 = New JButton()
        Me.f_openJButton = New JButton()
        Me.f_jButton3 = New JButton()
        Me.f_jButton4 = New JButton()
        Me.f_jButton41 = New JButton()
        Me.f_jButton5 = New JButton()
        Me.f_animateJButton = New JButton()
        Me.f_playJButton = New JButton()
        Me.f_stopJjButton = New JButton()
        Me.f_jPanel1 = New JPanel()
        Me.f_mainJPanel = New JPanel()
        Me.f_jTabbedPane = New JTabbedPane()
        Me.f_statusJPanel = New JPanel()
        MyFrame.f_statusJLabel = New JLabel()
        Me.f_menuJMenuBar = New JMenuBar()
        Me.f_fileJMenu = New JMenu()
        Me.f_newJMenuItem = New JMenuItem()
        Me.f_openJMenuItem = New JMenuItem()
        Me.f_saveJMenuItem = New JMenuItem()
        Me.f_saveAsJMenuItem = New JMenuItem()
        Me.f_exportJMenuItem1 = New JMenuItem()
        Me.f_exitJMenuItem = New JMenuItem()
        Me.f_viewJMenu = New JMenu()
        Me.f_zoomInJMenuItem = New JMenuItem()
        Me.f_zoomOutJMenuItem = New JMenuItem()
        Me.f_objectJMenu = New JMenu()
        Me.f_explodeAllJMenuItem = New JMenuItem()
        Me.f_frameJMenu = New JMenu()
        Me.f_previousFrameJMenuItem = New JMenuItem()
        Me.f_nextFrameJMenuItem = New JMenuItem()
        Me.f_removeJMenuItem = New JMenuItem()
        Me.f_copyJMenuItem1 = New JMenuItem()
        Me.f_insertAfterJMenuItem = New JMenuItem()
        Me.f_insertBeforeJMenuItem = New JMenuItem()
        Me.f_generateJMenu = New JMenu()
        Me.f_centerJMenuItem = New JMenuItem()
        Me.f_autoDamageJMenuItem = New JMenuItem()
        Me.f_autoExplodeJMenuItem = New JMenuItem()
        Me.f_autoGrowJMenuItem = New JMenuItem()
        Me.f_jMenuItem1 = New JMenuItem()
        Me.f_autoRotateGenerationJMenuItem = New JMenuItem()
        Me.f_autoSheildMenuItem = New JMenuItem()
        Me.f_autoShrinkJMenuItem = New JMenuItem()
        Me.f_jMenu1 = New JMenu()
        Me.addWindowListener(New MyFrame_jAnon1(Me))
        Me.f_jButton2.setText("New")
        Me.f_jButton2.addActionListener(New MyFrame_jAnon2(Me))
        Me.f_jToolBar1.add(Me.f_jButton2)
        Me.f_saveJButton.setText("Save")
        Me.f_saveJButton.addActionListener(New MyFrame_jAnon3(Me))
        Me.f_jToolBar1.add(Me.f_saveJButton)
        Me.f_jButton1.setText("Export")
        Me.f_jButton1.addActionListener(New MyFrame_jAnon4(Me))
        Me.f_jToolBar1.add(Me.f_jButton1)
        Me.f_openJButton.setText("Open")
        Me.f_openJButton.addActionListener(New MyFrame_jAnon5(Me))
        Me.f_jToolBar1.add(Me.f_openJButton)
        Me.f_jButton3.setText("Copy")
        Me.f_jToolBar1.add(Me.f_jButton3)
        Me.f_jButton4.setText("Insert Before")
        Me.f_jToolBar1.add(Me.f_jButton4)
        Me.f_jButton41.setText("Insert After")
        Me.f_jToolBar1.add(Me.f_jButton41)
        Me.f_jButton5.setText("Delete")
        Me.f_jToolBar1.add(Me.f_jButton5)
        Me.f_animateJButton.setText("AnimateEdit")
        Me.f_jToolBar1.add(Me.f_animateJButton)
        Me.f_playJButton.setText("Play")
        Me.f_playJButton.addMouseListener(New MyFrame_jAnon6(Me))
        Me.f_jToolBar1.add(Me.f_playJButton)
        Me.f_stopJjButton.setText("Stop")
        Me.f_stopJjButton.addMouseListener(New MyFrame_jAnon7(Me))
        Me.f_jToolBar1.add(Me.f_stopJjButton)
        Me.getContentPane().add(Me.f_jToolBar1, BorderLayout.f_NORTH)
        Me.f_jPanel1.setLayout(New GridLayout(1, 0))
        Me.f_mainJPanel.setLayout(New GridLayout(1, 0))
        Me.f_jTabbedPane.setMinimumSize(New Dimension(550, 400))
        Me.f_jTabbedPane.addChangeListener(New MyFrame_jAnon8(Me))
        Me.f_mainJPanel.add(Me.f_jTabbedPane)
        Me.f_jPanel1.add(Me.f_mainJPanel)
        Me.getContentPane().add(Me.f_jPanel1, BorderLayout.f_CENTER)
        Me.f_statusJPanel.setLayout(New GridLayout(1, 0))
        MyFrame.f_statusJLabel.setText("Status Bar")
        Me.f_statusJPanel.add(MyFrame.f_statusJLabel)
        Me.getContentPane().add(Me.f_statusJPanel, BorderLayout.f_SOUTH)
        Me.f_fileJMenu.setText("File")
        Me.f_fileJMenu.addActionListener(New MyFrame_jAnon9(Me))
        Me.f_newJMenuItem.setText("New")
        Me.f_newJMenuItem.addActionListener(New MyFrame_jAnon10(Me))
        Me.f_fileJMenu.add(Me.f_newJMenuItem)
        Me.f_openJMenuItem.setText("Open")
        Me.f_openJMenuItem.addActionListener(New MyFrame_jAnon11(Me))
        Me.f_fileJMenu.add(Me.f_openJMenuItem)
        Me.f_saveJMenuItem.setText("Save")
        Me.f_saveJMenuItem.addMouseListener(New MyFrame_jAnon12(Me))
        Me.f_fileJMenu.add(Me.f_saveJMenuItem)
        Me.f_saveAsJMenuItem.setText("SaveAs")
        Me.f_fileJMenu.add(Me.f_saveAsJMenuItem)
        Me.f_exportJMenuItem1.setText("Export")
        Me.f_exportJMenuItem1.addActionListener(New MyFrame_jAnon13(Me))
        Me.f_fileJMenu.add(Me.f_exportJMenuItem1)
        Me.f_exitJMenuItem.setText("Exit")
        Me.f_exitJMenuItem.addActionListener(New MyFrame_jAnon14(Me))
        Me.f_fileJMenu.add(Me.f_exitJMenuItem)
        Me.f_menuJMenuBar.add(Me.f_fileJMenu)
        Me.f_viewJMenu.setText("View")
        Me.f_zoomInJMenuItem.setText("Zoom In")
        Me.f_zoomInJMenuItem.addMouseListener(New MyFrame_jAnon15(Me))
        Me.f_viewJMenu.add(Me.f_zoomInJMenuItem)
        Me.f_zoomOutJMenuItem.setText("Zoom Out")
        Me.f_zoomOutJMenuItem.addMouseListener(New MyFrame_jAnon16(Me))
        Me.f_viewJMenu.add(Me.f_zoomOutJMenuItem)
        Me.f_menuJMenuBar.add(Me.f_viewJMenu)
        Me.f_objectJMenu.setText("Objects")
        Me.f_explodeAllJMenuItem.setText("Explode All")
        Me.f_explodeAllJMenuItem.addMouseListener(New MyFrame_jAnon17(Me))
        Me.f_objectJMenu.add(Me.f_explodeAllJMenuItem)
        Me.f_menuJMenuBar.add(Me.f_objectJMenu)
        Me.f_frameJMenu.setText("Frame")
        Me.f_frameJMenu.addActionListener(New MyFrame_jAnon18(Me))
        Me.f_previousFrameJMenuItem.setText("Previous")
        Me.f_frameJMenu.add(Me.f_previousFrameJMenuItem)
        Me.f_nextFrameJMenuItem.setText(CommonLabels.getInstance().f_NEXT)
        Me.f_frameJMenu.add(Me.f_nextFrameJMenuItem)
        Me.f_removeJMenuItem.setText("Remove")
        Me.f_frameJMenu.add(Me.f_removeJMenuItem)
        Me.f_copyJMenuItem1.setText("Copy")
        Me.f_frameJMenu.add(Me.f_copyJMenuItem1)
        Me.f_insertAfterJMenuItem.setText("Ins After")
        Me.f_frameJMenu.add(Me.f_insertAfterJMenuItem)
        Me.f_insertBeforeJMenuItem.setText("Ins Before")
        Me.f_frameJMenu.add(Me.f_insertBeforeJMenuItem)
        Me.f_menuJMenuBar.add(Me.f_frameJMenu)
        Me.f_generateJMenu.setText("Generate")
        Me.f_centerJMenuItem.setText("Center")
        Me.f_centerJMenuItem.addActionListener(New MyFrame_jAnon19(Me))
        Me.f_generateJMenu.add(Me.f_centerJMenuItem)
        Me.f_autoDamageJMenuItem.setText("Damage")
        Me.f_generateJMenu.add(Me.f_autoDamageJMenuItem)
        Me.f_autoExplodeJMenuItem.setText("Explode")
        Me.f_autoExplodeJMenuItem.addMouseListener(New MyFrame_jAnon20(Me))
        Me.f_generateJMenu.add(Me.f_autoExplodeJMenuItem)
        Me.f_autoGrowJMenuItem.setText("Grow")
        Me.f_generateJMenu.add(Me.f_autoGrowJMenuItem)
        Me.f_jMenuItem1.setText("Mirror")
        Me.f_jMenuItem1.addActionListener(New MyFrame_jAnon21(Me))
        Me.f_generateJMenu.add(Me.f_jMenuItem1)
        Me.f_autoRotateGenerationJMenuItem.setText("Rotate")
        Me.f_autoRotateGenerationJMenuItem.addMouseListener(New MyFrame_jAnon22(Me))
        Me.f_generateJMenu.add(Me.f_autoRotateGenerationJMenuItem)
        Me.f_autoSheildMenuItem.setText("Shield")
        Me.f_generateJMenu.add(Me.f_autoSheildMenuItem)
        Me.f_autoShrinkJMenuItem.setText("Shrink")
        Me.f_generateJMenu.add(Me.f_autoShrinkJMenuItem)
        Me.f_menuJMenuBar.add(Me.f_generateJMenu)
        Me.f_jMenu1.setText("Help")
        Me.f_menuJMenuBar.add(Me.f_jMenu1)
        Me.setJMenuBar(Me.f_menuJMenuBar)
        Me.pack()
        End Sub
    

        Public Overloads Sub explodeAllJMenuItemMousePressed(ByVal evt As MouseEvent)
        Try
            MyCanvasEventService.fire(New MyCanvasEvent(CObj(New MyCanvasEventSource(MyCanvasEventService.f_EXPLODE, Nothing))))
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "explodeAllJMenuItemMousePressed", e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overloads Sub autoExplodeJMenuItemMousePressed(ByVal evt As MouseEvent)
        Try
            MyCanvasEventService.fire(New MyCanvasEvent(CObj(New MyCanvasEventSource(MyCanvasEventService.f_AUTOEXPLODE, Nothing))))
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "autoExplodeJMenuItemMousePressed", e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overloads Sub stopJjButtonMousePressed(ByVal evt As MouseEvent)
        Me.getSelectedWorkArea().[stop]()
        End Sub
    

        Public Overloads Sub playJButtonMousePressed(ByVal evt As MouseEvent)
        Me.getSelectedWorkArea().play()
        End Sub
    

        Public Overloads Sub autoRotateGenerationJMenuItemMousePressed(ByVal evt As MouseEvent)
        Me.f_rotateJDialog.setVisible(True)
        End Sub
    

        Public Overloads Sub zoomOutJMenuItemMousePressed(ByVal evt As MouseEvent)
        Me.getSelectedWorkArea().changeZoom(-1)
        End Sub
    

        Public Overloads Sub zoomInJMenuItemMousePressed(ByVal evt As MouseEvent)
        Me.getSelectedWorkArea().changeZoom(1)
        End Sub
    

        Public Overloads Sub openJMenuItemActionPerformed(ByVal evt As ActionEvent)
        Me.openGraphics()
        End Sub
    

        Public Overloads Sub exportJMenuItem1ActionPerformed(ByVal evt As ActionEvent)
        Me.export()
        End Sub
    

        Public Overloads Sub saveJMenuItemMousePressed(ByVal evt As MouseEvent)
        Me.save()
        End Sub
    

        Public Overloads Sub jTabbedPaneStateChanged(ByVal evt As ChangeEvent)
        Me.updateSelectedWorkArea()
        End Sub
    

        Public Overloads Sub frameJMenuActionPerformed(ByVal evt As ActionEvent)
        End Sub
    

        Public Overloads Sub exitJMenuItemActionPerformed(ByVal evt As ActionEvent)
        JSystem.[exit](0)
        End Sub
    

        Public Overloads Sub newJMenuItemActionPerformed(ByVal evt As ActionEvent)
        Me.newGraphics()
        End Sub
    

        Public Overloads Sub fileJMenuActionPerformed(ByVal evt As ActionEvent)
        End Sub
    

        Public Overloads Sub exitForm(ByVal evt As WindowEvent)
        JSystem.[exit](0)
        End Sub
    

        Public Overloads Sub openJButtonActionPerformed(ByVal evt As ActionEvent)
        Me.openGraphics()
        End Sub
    

        Public Overloads Sub jButton2ActionPerformed(ByVal evt As ActionEvent)
        Me.newGraphics()
        End Sub
    

        Public Overloads Sub centerJMenuItemActionPerformed(ByVal evt As ActionEvent)
        Try
            MyCanvasEventService.fire(New MyCanvasEvent(CObj(New MyCanvasEventSource(MyCanvasEventService.f_CENTER, Nothing))))
        Catch jex3 As System.Exception
            Dim jt3 As Object = JR.throwable(jex3)
            If TypeOf jt3 Is JException Then
                Dim e As JException = jt3
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "centerJMenuItemActionPerformed", e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overloads Sub saveJButtonActionPerformed(ByVal evt As ActionEvent)
        Me.save()
        End Sub
    

        Public Overloads Sub jButton1ActionPerformed(ByVal evt As ActionEvent)
        Me.export()
        End Sub
    

        Public Overloads Sub jMenuItem1ActionPerformed(ByVal evt As ActionEvent)
        Try
            Me.getSelectedWorkArea().autoMirror()
        Catch jex4 As System.Exception
            Dim jt4 As Object = JR.throwable(jex4)
            If TypeOf jt4 Is JException Then
                Dim e As JException = jt4
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "centerJMenuItemActionPerformed", e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Sub onFiles(ByVal files As File())
        Try
            Me.f_logUtil.putF("Reading: " & JR.str(files), Me, "onFiles")
            If True Then
            Dim index As Integer = 0
            Do While index < files.Length
                Dim document_ As Document = DomHelper.getInstance().createDocument(files(index))
                Dim workAreaJPanel_ As WorkAreaJPanel = New WorkAreaJPanel(New WorkAreaDom(document_), Me.getSize())
                workAreaJPanel_.setLayout(New GridLayout(1, 1))
                Me.add(CType(workAreaJPanel_, WorkAreaJPanelInterface))
            jcontinue1:
                index += 1
            Loop
            End If
            jbreak1:
            Me.f_fileJDialog.setVisible(False)
        Catch jex5 As System.Exception
            Dim jt5 As Object = JR.throwable(jex5)
            If TypeOf jt5 Is JException Then
                Dim e As JException = jt5
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "onFiles", e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overloads Sub newGraphics()
        Try
            Dim newName As String = "graphic" & JR.str(MyFrame.f_numberOfWorkAreas)
            Dim [dim] As Dimension = Me.getSize()
            Dim newDialog As NewWorkAreaJDialog = New NewWorkAreaJDialog(Me, False, [dim], newName)
        Catch jex6 As System.Exception
            Dim jt6 As Object = JR.throwable(jex6)
            If TypeOf jt6 Is JException Then
                Dim e As JException = jt6
            If LOGGING.contains(LOGGING.f_MENUEVENT) Then
                Me.f_guiLog.put(Me.f_commonStrings.f_EXCEPTION, Me, "newJMenuItemActionPerformed", e)
            End If
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overloads Sub openGraphics()
        Try
            Me.f_logUtil.putF("Starting", Me, "openImageJMenuItemActionPerformed")
            Me.f_fileJDialog.setVisible(True)
        Catch jex7 As System.Exception
            Dim jt7 As Object = JR.throwable(jex7)
            If TypeOf jt7 Is JException Then
                Dim e As JException = jt7
            If LOGGING.contains(LOGGING.f_MENUEVENT) Then
                Me.f_guiLog.put(Me.f_commonStrings.f_EXCEPTION, Me, "open", e)
            End If
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overloads Sub export()
        Try
            Dim workAreaJPanel_ As WorkAreaJPanelInterface = CType(Me.f_jTabbedPane.getSelectedComponent(), WorkAreaJPanelInterface)
            Dim file_ As File = New File(JR.str(MyFrame.f_SAVE_PATH) & "/" & JR.str(workAreaJPanel_.getName()) & JR.str(Me.f_JAVAEXTENSION))
            Dim document_ As Document = workAreaJPanel_.toDocument()
            Me.f_logUtil.putF("Export: " & JR.str(DomHelper.getInstance().toString(document_)), Me, "exportJMenuItem1ActionPerformed")
            Me.f_xslHelper.export(file_, JR.str(MyFrame.f_TEMPLATE_EXPORT_PATH) & "/" & JR.str(Me.f_JAVA_TEMPLATE), document_)
        Catch jex8 As System.Exception
            Dim jt8 As Object = JR.throwable(jex8)
            If TypeOf jt8 Is JException Then
                Dim e As JException = jt8
            If LOGGING.contains(LOGGING.f_MENUEVENT) Then
                Me.f_guiLog.put(Me.f_commonStrings.f_EXCEPTION, Me, "export", e)
            End If
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overloads Sub save()
        Try
            Dim workAreaJPanel_ As WorkAreaJPanelInterface = CType(Me.f_jTabbedPane.getSelectedComponent(), WorkAreaJPanelInterface)
            DomHelper.getInstance().save(New File(JR.str(MyFrame.f_SAVE_PATH) & "/" & JR.str(workAreaJPanel_.getName()) & JR.str(Me.f_SAVEEXTENSION)), workAreaJPanel_.toDocument())
        Catch jex9 As System.Exception
            Dim jt9 As Object = JR.throwable(jex9)
            If TypeOf jt9 Is JException Then
                Dim e As JException = jt9
            If LOGGING.contains(LOGGING.f_MENUEVENT) Then
                Me.f_guiLog.put(Me.f_commonStrings.f_EXCEPTION, Me, Me.f_commonStrings.f_SAVE, e)
            End If
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Sub onHashMap(ByVal hashMap As HashMap)
        Dim angleIncrementInteger As Object = CObj(hashMap.[get](JInteger.valueOf(0)))
        Dim totalRotationInteger As Object = CObj(hashMap.[get](JInteger.valueOf(1)))
        Me.getSelectedWorkArea().autoRotate(JR.intValue(angleIncrementInteger), JR.intValue(totalRotationInteger))
        End Sub
    

        Public Overloads Function getSelectedWorkArea() As WorkAreaJPanelInterface
        Return CType(Me.f_jTabbedPane.getSelectedComponent(), WorkAreaJPanelInterface)
        End Function
    

        Public Overridable Overloads Sub updateSelectedWorkArea()
        Dim numberOfTabs As Integer = Me.f_jTabbedPane.getTabCount()
        If True Then
        Dim index As Integer = 0
        Do While index < numberOfTabs
            Dim workAreaJPanel_ As WorkAreaJPanelInterface = CType(Me.f_jTabbedPane.getComponentAt(index), WorkAreaJPanelInterface)
            workAreaJPanel_.deselect()
        jcontinue2:
            index += 1
        Loop
        End If
        jbreak2:
        Dim workAreaJPanel_ As WorkAreaJPanelInterface = CType(Me.f_jTabbedPane.getSelectedComponent(), WorkAreaJPanelInterface)
        If workAreaJPanel_ IsNot Nothing Then
            workAreaJPanel_.[select]()
        End If
        End Sub
    

        Public Overridable Overloads Sub add(ByVal newCanvasInterface As WorkAreaJPanelInterface)
        Try
            MyFrame.f_numberOfWorkAreas += 1
            If MyFrame.f_numberOfWorkAreas = MyFrame.f_MAXWORKAREAS Then
                Throw JR.toThrow(New JException())
            End If
            Me.f_jTabbedPane.addTab(newCanvasInterface.getName(), CType(newCanvasInterface, JPanel))
            Me.f_jTabbedPane.setSelectedComponent(CType(newCanvasInterface, JPanel))
            Dim animationThread As Thread = New Thread(CType(newCanvasInterface, Runnable))
            animationThread.start()
            Me.updateSelectedWorkArea()
        Catch jex10 As System.Exception
            Dim jt10 As Object = JR.throwable(jex10)
            If TypeOf jt10 Is JException Then
                Dim e As JException = jt10
            If LOGGING.contains(LOGGING.f_GRAPHICSCREATION) Then
                Me.f_guiLog.put(Me.f_commonStrings.f_EXCEPTION, Me, "addNewCanvas", e)
            End If
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Sub keyPressed(ByVal keyEvent_ As KeyEvent)
        Me.getSelectedWorkArea().keyPressed(keyEvent_)
        End Sub
    

        Public Overridable Overloads Sub keyReleased(ByVal keyEvent_ As KeyEvent)
        End Sub
    

        Public Overridable Overloads Sub keyTyped(ByVal keyEvent_ As KeyEvent)
        End Sub
    

        Public Shared Overloads Sub main(ByVal args As String())
        Try
            AngleFactory.getInstance()
            SmallIntegerSingletonFactory.getInstance().init()
            Call New MyFrame().show()
        Catch jex11 As System.Exception
            Dim jt11 As Object = JR.throwable(jex11)
            If TypeOf jt11 Is JException Then
                Dim e As JException = jt11
            Dim logUtil_ As LogUtil = LogUtil.getInstance()
            logUtil_.put(CommonStrings.getInstance().f_EXCEPTION, Nothing, "main", e)
            Else
                Throw
            End If
        End Try
        End Sub

        Private Sub jimpl_FileJDialogListenerInterface_onFiles_1(ByVal jp0 As File()) Implements FileJDialogListenerInterface.onFiles
            Me.onFiles(jp0)
        End Sub

        Private Sub jimpl_HashMapJDialogListenerInterface_onHashMap_1(ByVal jp0 As HashMap) Implements HashMapJDialogListenerInterface.onHashMap
            Me.onHashMap(jp0)
        End Sub

        Private Sub jimpl_KeyListener_keyPressed_1(ByVal jp0 As KeyEvent) Implements KeyListener.keyPressed
            Me.keyPressed(jp0)
        End Sub

        Private Sub jimpl_KeyListener_keyReleased_2(ByVal jp0 As KeyEvent) Implements KeyListener.keyReleased
            Me.keyReleased(jp0)
        End Sub
    End Class

    Public Class MyFrame_jAnon1
        Inherits WindowAdapter
        Public jouter As MyFrame

        Public Sub New(ByVal jouter As MyFrame)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Sub windowClosing(ByVal evt As WindowEvent)
                Me.jouter.exitForm(evt)
        End Sub
    End Class

    Public Class MyFrame_jAnon2
        Inherits ActionListener
        Public jouter As MyFrame

        Public Sub New(ByVal jouter As MyFrame)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Sub actionPerformed(ByVal evt As ActionEvent)
                Me.jouter.jButton2ActionPerformed(evt)
        End Sub
    End Class

    Public Class MyFrame_jAnon3
        Inherits ActionListener
        Public jouter As MyFrame

        Public Sub New(ByVal jouter As MyFrame)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Sub actionPerformed(ByVal evt As ActionEvent)
                Me.jouter.saveJButtonActionPerformed(evt)
        End Sub
    End Class

    Public Class MyFrame_jAnon4
        Inherits ActionListener
        Public jouter As MyFrame

        Public Sub New(ByVal jouter As MyFrame)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Sub actionPerformed(ByVal evt As ActionEvent)
                Me.jouter.jButton1ActionPerformed(evt)
        End Sub
    End Class

    Public Class MyFrame_jAnon5
        Inherits ActionListener
        Public jouter As MyFrame

        Public Sub New(ByVal jouter As MyFrame)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Sub actionPerformed(ByVal evt As ActionEvent)
                Me.jouter.openJButtonActionPerformed(evt)
        End Sub
    End Class

    Public Class MyFrame_jAnon6
        Inherits MouseAdapter
        Public jouter As MyFrame

        Public Sub New(ByVal jouter As MyFrame)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Sub mousePressed(ByVal evt As MouseEvent)
                Me.jouter.playJButtonMousePressed(evt)
        End Sub
    End Class

    Public Class MyFrame_jAnon7
        Inherits MouseAdapter
        Public jouter As MyFrame

        Public Sub New(ByVal jouter As MyFrame)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Sub mousePressed(ByVal evt As MouseEvent)
                Me.jouter.stopJjButtonMousePressed(evt)
        End Sub
    End Class

    Public Class MyFrame_jAnon8
        Inherits ChangeListener
        Public jouter As MyFrame

        Public Sub New(ByVal jouter As MyFrame)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Sub stateChanged(ByVal evt As ChangeEvent)
                Me.jouter.jTabbedPaneStateChanged(evt)
        End Sub
    End Class

    Public Class MyFrame_jAnon9
        Inherits ActionListener
        Public jouter As MyFrame

        Public Sub New(ByVal jouter As MyFrame)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Sub actionPerformed(ByVal evt As ActionEvent)
                Me.jouter.fileJMenuActionPerformed(evt)
        End Sub
    End Class

    Public Class MyFrame_jAnon10
        Inherits ActionListener
        Public jouter As MyFrame

        Public Sub New(ByVal jouter As MyFrame)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Sub actionPerformed(ByVal evt As ActionEvent)
                Me.jouter.newJMenuItemActionPerformed(evt)
        End Sub
    End Class

    Public Class MyFrame_jAnon11
        Inherits ActionListener
        Public jouter As MyFrame

        Public Sub New(ByVal jouter As MyFrame)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Sub actionPerformed(ByVal evt As ActionEvent)
                Me.jouter.openJMenuItemActionPerformed(evt)
        End Sub
    End Class

    Public Class MyFrame_jAnon12
        Inherits MouseAdapter
        Public jouter As MyFrame

        Public Sub New(ByVal jouter As MyFrame)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Sub mousePressed(ByVal evt As MouseEvent)
                Me.jouter.saveJMenuItemMousePressed(evt)
        End Sub
    End Class

    Public Class MyFrame_jAnon13
        Inherits ActionListener
        Public jouter As MyFrame

        Public Sub New(ByVal jouter As MyFrame)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Sub actionPerformed(ByVal evt As ActionEvent)
                Me.jouter.exportJMenuItem1ActionPerformed(evt)
        End Sub
    End Class

    Public Class MyFrame_jAnon14
        Inherits ActionListener
        Public jouter As MyFrame

        Public Sub New(ByVal jouter As MyFrame)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Sub actionPerformed(ByVal evt As ActionEvent)
                Me.jouter.exitJMenuItemActionPerformed(evt)
        End Sub
    End Class

    Public Class MyFrame_jAnon15
        Inherits MouseAdapter
        Public jouter As MyFrame

        Public Sub New(ByVal jouter As MyFrame)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Sub mousePressed(ByVal evt As MouseEvent)
                Me.jouter.zoomInJMenuItemMousePressed(evt)
        End Sub
    End Class

    Public Class MyFrame_jAnon16
        Inherits MouseAdapter
        Public jouter As MyFrame

        Public Sub New(ByVal jouter As MyFrame)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Sub mousePressed(ByVal evt As MouseEvent)
                Me.jouter.zoomOutJMenuItemMousePressed(evt)
        End Sub
    End Class

    Public Class MyFrame_jAnon17
        Inherits MouseAdapter
        Public jouter As MyFrame

        Public Sub New(ByVal jouter As MyFrame)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Sub mousePressed(ByVal evt As MouseEvent)
                Me.jouter.explodeAllJMenuItemMousePressed(evt)
        End Sub
    End Class

    Public Class MyFrame_jAnon18
        Inherits ActionListener
        Public jouter As MyFrame

        Public Sub New(ByVal jouter As MyFrame)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Sub actionPerformed(ByVal evt As ActionEvent)
                Me.jouter.frameJMenuActionPerformed(evt)
        End Sub
    End Class

    Public Class MyFrame_jAnon19
        Inherits ActionListener
        Public jouter As MyFrame

        Public Sub New(ByVal jouter As MyFrame)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Sub actionPerformed(ByVal evt As ActionEvent)
                Me.jouter.centerJMenuItemActionPerformed(evt)
        End Sub
    End Class

    Public Class MyFrame_jAnon20
        Inherits MouseAdapter
        Public jouter As MyFrame

        Public Sub New(ByVal jouter As MyFrame)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Sub mousePressed(ByVal evt As MouseEvent)
                Me.jouter.autoExplodeJMenuItemMousePressed(evt)
        End Sub
    End Class

    Public Class MyFrame_jAnon21
        Inherits ActionListener
        Public jouter As MyFrame

        Public Sub New(ByVal jouter As MyFrame)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Sub actionPerformed(ByVal evt As ActionEvent)
                Me.jouter.jMenuItem1ActionPerformed(evt)
        End Sub
    End Class

    Public Class MyFrame_jAnon22
        Inherits MouseAdapter
        Public jouter As MyFrame

        Public Sub New(ByVal jouter As MyFrame)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Sub mousePressed(ByVal evt As MouseEvent)
                Me.jouter.autoRotateGenerationJMenuItemMousePressed(evt)
        End Sub
    End Class

End Namespace

