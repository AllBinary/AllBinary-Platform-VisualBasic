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

    Public Class InputAutomationJFrame
        Inherits JFrame
        Implements InputAutomationConfigurationModuleChangeListener, InputAutomationRobotChangeListener, HelpSetListener
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_inputAutomationModuleConfigurations As InputAutomationModuleConfigurations
        Public f_inputAutomationModuleFactory As InputAutomationModuleFactoryFactory
        Public f_inputAutomationModuleInterface As InputAutomationModuleFactoryInterface
        Public f_runnableInterface As RunnableInterface
        Public f_thread As Thread
        Public f_helpSet As HelpSet
        Public f_uri As URI
        Public f_aboutJMenuItem As JMenuItem
        Public f_automationModuleConfigurationJPanel As JPanel
        Public f_gameRobotJTabbedPane As JTabbedPane
        Public f_helpJMenuItem As JMenuItem
        Public f_inputAutomationModuleJList As JList
        Public f_inputAutomationModuleJPanel As JPanel
        Public f_jScrollPane1 As JScrollPane
        Public f_mainJMenuBar As JMenuBar
        Public f_modulesJMenuItem As JMenuItem
        Public f_noModuleSelectedJDialog As JDialog
        Public f_noModuleSelectedJLabel As JLabel
        Public f_optionsJMenu As JMenu
        Public f_processingJMenu As JMenu
        Public f_startJMenuItem As JMenuItem
        Public f_stopJMenuItem As JMenuItem
        Public f_stopOnFocusJCheckBoxMenuItem As JCheckBoxMenuItem
        Public f_subscriptionJMenuItem As JMenuItem
        Public f_toolsJMenu As JMenu
        Public f_updatesJMenuItem As JMenuItem
        Public Shared f_INPUTAUTOMATION_JFRAME As InputAutomationJFrame

        Private Sub jfields_InputAutomationJFrame()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
            Me.f_inputAutomationModuleConfigurations = New InputAutomationModuleConfigurations()
            Me.f_uri = New URI("http://geocities.com/allbinary/")
        End Sub
    

        Public Sub New()
            Me.jfields_InputAutomationJFrame()
        Me.initComponents()
        Dim url_ As URL = JR.getClass(Me).getResource("/help/Help.hs")
        Me.f_logUtil.putF("URL: " & JR.str(url_), Me, Me.f_commonStrings.f_CONSTRUCTOR)
        Me.f_helpSet = JavaHelpUtil.getInstance().getHelpSet(url_)
        url_ = JR.getClass(Me).getResource("/resources/allbinaryicon8bit.jpg")
        Dim imageIcon As ImageIcon = New ImageIcon(url_)
        Me.setIconImage(imageIcon.getImage())
        Me.init()
        End Sub
    

        Public Overridable Overloads Sub helpSetAdded(ByVal helpSetEvent As HelpSetEvent)
        Me.f_helpSet.add(helpSetEvent.getHelpSet())
        End Sub
    

        Public Overridable Overloads Sub helpSetRemoved(ByVal helpSetEvent As HelpSetEvent)
        Me.f_helpSet.remove(helpSetEvent.getHelpSet())
        End Sub
    

        Public Overloads Sub init()
        Dim inputAutomationConfigurationFactory_ As InputAutomationConfigurationFactory = InputAutomationConfigurationFactory.getInstance()
        inputAutomationConfigurationFactory_.init(InputAutomationClientInformationFactory.getInstance())
        Dim inputAutomationModuleConfigurationList As List = inputAutomationConfigurationFactory_.f_inputAutomationConfiguration.getInputAutomationModuleConfigurationList()
        If inputAutomationModuleConfigurationList Is Nothing Then
        Else
            Me.f_inputAutomationModuleConfigurations = New InputAutomationModuleConfigurations(inputAutomationModuleConfigurationList)
        End If
        Me.f_inputAutomationModuleFactory = New InputAutomationModuleFactoryFactory(Me.f_inputAutomationModuleConfigurations, Me)
        Call (New JListSwingWorker(Me.f_inputAutomationModuleJList, Me.f_inputAutomationModuleFactory.getListModel())).execute()
        Me.f_gameRobotJTabbedPane.setEnabledAt(1, False)
        Me.f_gameRobotJTabbedPane.setSelectedIndex(0)
        End Sub
    

        Public Overloads Sub initComponents()
        Me.f_noModuleSelectedJDialog = New JDialog()
        Me.f_noModuleSelectedJLabel = New JLabel()
        Me.f_gameRobotJTabbedPane = New JTabbedPane()
        Me.f_inputAutomationModuleJPanel = New JPanel()
        Me.f_jScrollPane1 = New JScrollPane()
        Me.f_inputAutomationModuleJList = New JList()
        Me.f_automationModuleConfigurationJPanel = New JPanel()
        Me.f_mainJMenuBar = New JMenuBar()
        Me.f_processingJMenu = New JMenu()
        Me.f_startJMenuItem = New JMenuItem()
        Me.f_stopJMenuItem = New JMenuItem()
        Me.f_optionsJMenu = New JMenu()
        Me.f_stopOnFocusJCheckBoxMenuItem = New JCheckBoxMenuItem()
        Me.f_toolsJMenu = New JMenu()
        Me.f_helpJMenuItem = New JMenuItem()
        Me.f_updatesJMenuItem = New JMenuItem()
        Me.f_subscriptionJMenuItem = New JMenuItem()
        Me.f_modulesJMenuItem = New JMenuItem()
        Me.f_aboutJMenuItem = New JMenuItem()
        Me.f_noModuleSelectedJDialog.setMinimumSize(New Dimension(200, 100))
        Me.f_noModuleSelectedJLabel.setText("Please Select A Module")
        Dim noModuleSelectedJDialogLayout As GroupLayout = New GroupLayout(Me.f_noModuleSelectedJDialog.getContentPane())
        Me.f_noModuleSelectedJDialog.getContentPane().setLayout(noModuleSelectedJDialogLayout)
        noModuleSelectedJDialogLayout.setHorizontalGroup(noModuleSelectedJDialogLayout.createParallelGroup(GroupLayout.f_Alignment.f_LEADING).addGroup(noModuleSelectedJDialogLayout.createSequentialGroup().addContainerGap().addComponent(Me.f_noModuleSelectedJLabel).addContainerGap(GroupLayout.f_DEFAULT_SIZE, JShort.f_MAX_VALUE)))
        noModuleSelectedJDialogLayout.setVerticalGroup(noModuleSelectedJDialogLayout.createParallelGroup(GroupLayout.f_Alignment.f_LEADING).addComponent(Me.f_noModuleSelectedJLabel, GroupLayout.f_Alignment.f_TRAILING, GroupLayout.f_DEFAULT_SIZE, 48, JShort.f_MAX_VALUE))
        Me.setDefaultCloseOperation(WindowConstants.f_EXIT_ON_CLOSE)
        Me.setMinimumSize(New Dimension(325, 215))
        Me.setResizable(False)
        Me.addWindowFocusListener(New InputAutomationJFrame_jAnon1(Me))
        Me.addFocusListener(New InputAutomationJFrame_jAnon2(Me))
        Me.f_gameRobotJTabbedPane.setMinimumSize(New Dimension(320, 200))
        Me.f_inputAutomationModuleJList.setMinimumSize(New Dimension(200, 0))
        Me.f_inputAutomationModuleJList.addListSelectionListener(New InputAutomationJFrame_jAnon3(Me))
        Me.f_jScrollPane1.setViewportView(Me.f_inputAutomationModuleJList)
        Dim inputAutomationModuleJPanelLayout As GroupLayout = New GroupLayout(Me.f_inputAutomationModuleJPanel)
        Me.f_inputAutomationModuleJPanel.setLayout(inputAutomationModuleJPanelLayout)
        inputAutomationModuleJPanelLayout.setHorizontalGroup(inputAutomationModuleJPanelLayout.createParallelGroup(GroupLayout.f_Alignment.f_LEADING).addGroup(inputAutomationModuleJPanelLayout.createSequentialGroup().addComponent(Me.f_jScrollPane1, GroupLayout.f_PREFERRED_SIZE, 199, GroupLayout.f_PREFERRED_SIZE).addContainerGap(367, JShort.f_MAX_VALUE)))
        inputAutomationModuleJPanelLayout.setVerticalGroup(inputAutomationModuleJPanelLayout.createParallelGroup(GroupLayout.f_Alignment.f_LEADING).addGroup(inputAutomationModuleJPanelLayout.createSequentialGroup().addComponent(Me.f_jScrollPane1, GroupLayout.f_PREFERRED_SIZE, 330, GroupLayout.f_PREFERRED_SIZE).addContainerGap(GroupLayout.f_DEFAULT_SIZE, JShort.f_MAX_VALUE)))
        Me.f_gameRobotJTabbedPane.addTab("Modules", Me.f_inputAutomationModuleJPanel)
        Dim automationModuleConfigurationJPanelLayout As GroupLayout = New GroupLayout(Me.f_automationModuleConfigurationJPanel)
        Me.f_automationModuleConfigurationJPanel.setLayout(automationModuleConfigurationJPanelLayout)
        automationModuleConfigurationJPanelLayout.setHorizontalGroup(automationModuleConfigurationJPanelLayout.createParallelGroup(GroupLayout.f_Alignment.f_LEADING).addGap(0, 566, JShort.f_MAX_VALUE))
        automationModuleConfigurationJPanelLayout.setVerticalGroup(automationModuleConfigurationJPanelLayout.createParallelGroup(GroupLayout.f_Alignment.f_LEADING).addGap(0, 334, JShort.f_MAX_VALUE))
        Me.f_gameRobotJTabbedPane.addTab("Configuration", Me.f_automationModuleConfigurationJPanel)
        Me.f_processingJMenu.setText("Processing")
        Me.f_processingJMenu.setToolTipText("Set module processing state")
        Me.f_startJMenuItem.setText(Me.f_commonStrings.f_START)
        Me.f_startJMenuItem.addActionListener(New InputAutomationJFrame_jAnon4(Me))
        Me.f_processingJMenu.add(Me.f_startJMenuItem)
        Me.f_stopJMenuItem.setText("Stop")
        Me.f_stopJMenuItem.addActionListener(New InputAutomationJFrame_jAnon5(Me))
        Me.f_processingJMenu.add(Me.f_stopJMenuItem)
        Me.f_mainJMenuBar.add(Me.f_processingJMenu)
        Me.f_optionsJMenu.setText("Options")
        Me.f_optionsJMenu.addActionListener(New InputAutomationJFrame_jAnon6(Me))
        Me.f_stopOnFocusJCheckBoxMenuItem.setSelected(True)
        Me.f_stopOnFocusJCheckBoxMenuItem.setEnabled(False)
        Me.f_stopOnFocusJCheckBoxMenuItem.setLabel("Stop Module On Focus")
        Me.f_stopOnFocusJCheckBoxMenuItem.addActionListener(New InputAutomationJFrame_jAnon7(Me))
        Me.f_optionsJMenu.add(Me.f_stopOnFocusJCheckBoxMenuItem)
        Me.f_mainJMenuBar.add(Me.f_optionsJMenu)
        Me.f_toolsJMenu.setText("Help")
        Me.f_helpJMenuItem.setText("Help")
        Me.f_helpJMenuItem.addActionListener(New InputAutomationJFrame_jAnon8(Me))
        Me.f_toolsJMenu.add(Me.f_helpJMenuItem)
        Me.f_updatesJMenuItem.setText("Updates")
        Me.f_updatesJMenuItem.addActionListener(New InputAutomationJFrame_jAnon9(Me))
        Me.f_toolsJMenu.add(Me.f_updatesJMenuItem)
        Me.f_subscriptionJMenuItem.setText("Subscription")
        Me.f_subscriptionJMenuItem.addActionListener(New InputAutomationJFrame_jAnon10(Me))
        Me.f_toolsJMenu.add(Me.f_subscriptionJMenuItem)
        Me.f_modulesJMenuItem.setText("Module Manager")
        Me.f_modulesJMenuItem.addActionListener(New InputAutomationJFrame_jAnon11(Me))
        Me.f_toolsJMenu.add(Me.f_modulesJMenuItem)
        Me.f_aboutJMenuItem.setText("About")
        Me.f_aboutJMenuItem.addActionListener(New InputAutomationJFrame_jAnon12(Me))
        Me.f_toolsJMenu.add(Me.f_aboutJMenuItem)
        Me.f_mainJMenuBar.add(Me.f_toolsJMenu)
        Me.setJMenuBar(Me.f_mainJMenuBar)
        Dim layout_ As GroupLayout = New GroupLayout(Me.getContentPane())
        Me.getContentPane().setLayout(layout_)
        layout_.setHorizontalGroup(layout_.createParallelGroup(GroupLayout.f_Alignment.f_LEADING).addComponent(Me.f_gameRobotJTabbedPane, GroupLayout.f_Alignment.f_TRAILING, GroupLayout.f_DEFAULT_SIZE, 571, JShort.f_MAX_VALUE))
        layout_.setVerticalGroup(layout_.createParallelGroup(GroupLayout.f_Alignment.f_LEADING).addComponent(Me.f_gameRobotJTabbedPane, GroupLayout.f_Alignment.f_TRAILING, GroupLayout.f_DEFAULT_SIZE, 359, JShort.f_MAX_VALUE))
        Me.pack()
        End Sub
    

        Public Overloads Sub subscriptionJMenuItemActionPerformed(ByVal evt As ActionEvent)
        Try
            Desktop.getDesktop().browse(Me.f_uri)
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "subscriptionJMenuItemActionPerformed", e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overloads Sub updatesJMenuItemActionPerformed(ByVal evt As ActionEvent)
        Try
            Desktop.getDesktop().browse(Me.f_uri)
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "updatesJMenuItemActionPerformed", e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overloads Sub aboutJMenuItemActionPerformed(ByVal evt As ActionEvent)
        Dim textJDialog As JDialog = New BasicTextJDialog("Copyright (c) 2002-2007 AllBinary")
        textJDialog.setVisible(True)
        textJDialog.setLocationRelativeTo(Me)
        End Sub
    

        Public Overloads Sub modulesJMenuItemActionPerformed(ByVal evt As ActionEvent)
        Try
            Call New DesktopBundle().start()
        Catch jex3 As System.Exception
            Dim jt3 As Object = JR.throwable(jex3)
            If TypeOf jt3 Is JException Then
                Dim e As JException = jt3
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "modulesJMenuItemActionPerformed", e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overloads Sub helpJMenuItemActionPerformed(ByVal evt As ActionEvent)
        JavaHelpUtil.getInstance().show(Me.f_helpSet)
        End Sub
    

        Public Overloads Sub stopOnFocusJCheckBoxMenuItemActionPerformed(ByVal evt As ActionEvent)
        End Sub
    

        Public Overloads Sub optionsJMenuActionPerformed(ByVal evt As ActionEvent)
        End Sub
    

        Public Overloads Sub formWindowLostFocus(ByVal evt As WindowEvent)
        Me.f_logUtil.putF("Nothing", Me, "focusLost")
        End Sub
    

        Public Overloads Sub formWindowGainedFocus(ByVal evt As WindowEvent)
        If Me.f_stopOnFocusJCheckBoxMenuItem.isSelected() Then
            Me.f_logUtil.putF("Stopping", Me, "focusGained")
            If Me.f_runnableInterface IsNot Nothing Then
                Me.f_runnableInterface.setRunning(False)
            End If
        End If
        End Sub
    

        Public Overloads Sub formFocusLost(ByVal evt As FocusEvent)
        End Sub
    

        Public Overloads Sub formFocusGained(ByVal evt As FocusEvent)
        End Sub
    

        Public Overloads Sub inputAutomationModuleJListValueChanged(ByVal evt As ListSelectionEvent)
        Try
            Dim gameAutomationRobotModuleNameString As String = CType(Me.f_inputAutomationModuleJList.getSelectedValue(), String)
            If gameAutomationRobotModuleNameString IsNot Nothing Then
                Me.f_inputAutomationModuleInterface = Me.f_inputAutomationModuleFactory.getInstance(gameAutomationRobotModuleNameString)
                Me.getAutomationModuleConfigurationJPanel().removeAll()
                Dim layout_ As GroupLayout = CType(Me.getAutomationModuleConfigurationJPanel().getLayout(), GroupLayout)
                layout_.setHorizontalGroup(layout_.createParallelGroup(GroupLayout.f_Alignment.f_LEADING).addGap(0, 395, JShort.f_MAX_VALUE).addComponent(Me.f_inputAutomationModuleInterface.getConfigurationJPanel(), GroupLayout.f_PREFERRED_SIZE, GroupLayout.f_DEFAULT_SIZE, GroupLayout.f_PREFERRED_SIZE))
                layout_.setVerticalGroup(layout_.createParallelGroup(GroupLayout.f_Alignment.f_LEADING).addGap(0, 256, JShort.f_MAX_VALUE).addComponent(Me.f_inputAutomationModuleInterface.getConfigurationJPanel(), GroupLayout.f_PREFERRED_SIZE, GroupLayout.f_DEFAULT_SIZE, GroupLayout.f_PREFERRED_SIZE))
                Me.f_gameRobotJTabbedPane.setEnabledAt(1, True)
                Me.f_logUtil.putF("Setting Module: " & JR.str(gameAutomationRobotModuleNameString) & " and Configuration JPanel", Me, "gameAutomationRobotModuleJListValueChanged")
            Else
                Me.f_logUtil.putF("Module name was null", Me, "gameAutomationRobotModuleJListValueChanged")
                Me.f_gameRobotJTabbedPane.setEnabledAt(1, False)
            End If
        Catch jex4 As System.Exception
            Dim jt4 As Object = JR.throwable(jex4)
            If TypeOf jt4 Is JException Then
                Dim e As JException = jt4
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "gameAutomationRobotModuleJListValueChanged", e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overloads Sub stopJMenuItemActionPerformed(ByVal evt As ActionEvent)
        If Me.f_runnableInterface IsNot Nothing Then
            Me.f_runnableInterface.setRunning(False)
        Else
            Me.f_noModuleSelectedJDialog.setVisible(True)
            Me.f_noModuleSelectedJDialog.setLocationRelativeTo(Me)
        End If
        End Sub
    

        Public Overloads Sub startJMenuItemActionPerformed(ByVal evt As ActionEvent)
        Try
            Me.f_logUtil.putF("Starting", Me, "startJMenuItemActionPerformed")
            If Me.f_inputAutomationModuleInterface IsNot Nothing Then
                Me.f_runnableInterface = Me.f_inputAutomationModuleInterface.getInstance()
                If Me.f_runnableInterface IsNot Nothing Then
                    Me.f_thread = New Thread(Me.f_runnableInterface)
                    Me.f_thread.setPriority(Thread.f_MIN_PRIORITY + 1)
                    Me.f_thread.start()
                Else
                    Me.f_logUtil.putF("Runnnable was null", Me, "startJMenuItemActionPerformed")
                    Me.f_noModuleSelectedJDialog.setVisible(True)
                    Me.f_noModuleSelectedJDialog.setLocationRelativeTo(Me)
                End If
            Else
                Me.f_logUtil.putF("InputAutomationModuleInterface was null", Me, "startJMenuItemActionPerformed")
                Me.f_noModuleSelectedJDialog.setVisible(True)
                Me.f_noModuleSelectedJDialog.setLocationRelativeTo(Me)
            End If
        Catch jex5 As System.Exception
            Dim jt5 As Object = JR.throwable(jex5)
            If TypeOf jt5 Is JException Then
                Dim e As JException = jt5
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "startJMenuItemActionPerformed", e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Shared Overloads Function getInstance() As InputAutomationJFrame
        Return InputAutomationJFrame.f_INPUTAUTOMATION_JFRAME
        End Function
    

        Public Shared Overloads Sub destroy()
        InputAutomationJFrame.f_INPUTAUTOMATION_JFRAME.setVisible(False)
        End Sub
    

        Public Shared Overloads Sub create(ByVal inputAutomationBundleActivatorListenerInterface_ As InputAutomationBundleActivatorListenerInterface)
        LogConfigTypeFactory.getInstance()
        Dim appUrlGlobals_ As AppUrlGlobals = New AppUrlGlobals()
        appUrlGlobals_.setWebappPath("G:/mnt/bc/mydev/work_automation/automation/run/")
        URLGLOBALS.init(appUrlGlobals_)
        WebappClassLoaderInfo.setLoader(ClassLoader.getSystemClassLoader())
        EventQueue.invokeLater(New InputAutomationJFrame_jAnon13(inputAutomationBundleActivatorListenerInterface_))
        End Sub
    

        Public Shared Overloads Sub main(ByVal args As String())
        InputAutomationJFrame.create(Nothing)
        End Sub
    

        Public Overridable Overloads Function getAutomationModuleConfigurationJPanel() As JPanel
        Return Me.f_automationModuleConfigurationJPanel
        End Function
    

        Public Overridable Overloads Sub setAutomationModuleConfigurationJPanel(ByVal automationModuleConfigurationJPanel As JPanel)
        Me.f_automationModuleConfigurationJPanel = automationModuleConfigurationJPanel
        End Sub
    

        Public Overridable Overloads Sub onAdd(ByVal inputAutomationRobotChangeEvent_ As InputAutomationRobotChangeEvent)
        Try
            Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, "onAdd")
            InputRobotFactory.getInstance().add(inputAutomationRobotChangeEvent_.getInputAutomationRobotInterfaceWrapper().getInputRobotInterface())
        Catch jex7 As System.Exception
            Dim jt7 As Object = JR.throwable(jex7)
            If TypeOf jt7 Is JException Then
                Dim e As JException = jt7
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "onAdd", e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Sub onRemove(ByVal inputAutomationRobotChangeEvent_ As InputAutomationRobotChangeEvent)
        Try
            Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, "onRemove")
            InputRobotFactory.getInstance().add(inputAutomationRobotChangeEvent_.getInputAutomationRobotInterfaceWrapper().getInputRobotInterface())
        Catch jex8 As System.Exception
            Dim jt8 As Object = JR.throwable(jex8)
            If TypeOf jt8 Is JException Then
                Dim e As JException = jt8
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "onRemove", e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Sub onAdd(ByVal inputAutomationConfigurationChangeEvent As InputAutomationConfigurationModuleChangeEvent)
        Try
            Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, "onAdd")
            Me.f_inputAutomationModuleConfigurations.add(inputAutomationConfigurationChangeEvent.getInputAutomationModuleConfiguration())
            Me.init()
        Catch jex9 As System.Exception
            Dim jt9 As Object = JR.throwable(jex9)
            If TypeOf jt9 Is JException Then
                Dim e As JException = jt9
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "onAdd", e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Sub onRemove(ByVal inputAutomationConfigurationChangeEvent As InputAutomationConfigurationModuleChangeEvent)
        Try
            Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, "onRemove")
            Dim inputAutomationConfiguration_ As InputAutomationConfiguration = InputAutomationConfigurationFactory.getInstance().f_inputAutomationConfiguration
            Dim inputAutomationModuleConfigurationList As List = inputAutomationConfiguration_.getInputAutomationModuleConfigurationList()
            If inputAutomationModuleConfigurationList Is Nothing Then
                Dim logUtil_ As LogUtil = LogUtil.getInstance()
                Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
                logUtil_.putF("inputAutomationModuleConfigurationList: " & JR.str(inputAutomationModuleConfigurationList), Me, commonStrings_.f_INIT)
                Throw JR.toThrow(New JException())
            End If
            Dim inputAutomationModuleConfigurations_ As InputAutomationModuleConfigurations = New InputAutomationModuleConfigurations(inputAutomationConfiguration_.getInputAutomationModuleConfigurationList())
            inputAutomationModuleConfigurations_.remove(inputAutomationConfigurationChangeEvent.getInputAutomationModuleConfiguration())
            Me.init()
        Catch jex10 As System.Exception
            Dim jt10 As Object = JR.throwable(jex10)
            If TypeOf jt10 Is JException Then
                Dim e As JException = jt10
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "onRemove", e)
            Else
                Throw
            End If
        End Try
        End Sub

        Private Sub jimpl_InputAutomationConfigurationModuleChangeListener_onAdd_1(ByVal jp0 As InputAutomationConfigurationModuleChangeEvent) Implements InputAutomationConfigurationModuleChangeListener.onAdd
            Me.onAdd(jp0)
        End Sub

        Private Sub jimpl_InputAutomationConfigurationModuleChangeListener_onRemove_2(ByVal jp0 As InputAutomationConfigurationModuleChangeEvent) Implements InputAutomationConfigurationModuleChangeListener.onRemove
            Me.onRemove(jp0)
        End Sub

        Private Sub jimpl_InputAutomationRobotChangeListener_onAdd_1(ByVal jp0 As InputAutomationRobotChangeEvent) Implements InputAutomationRobotChangeListener.onAdd
            Me.onAdd(jp0)
        End Sub

        Private Sub jimpl_InputAutomationRobotChangeListener_onRemove_2(ByVal jp0 As InputAutomationRobotChangeEvent) Implements InputAutomationRobotChangeListener.onRemove
            Me.onRemove(jp0)
        End Sub
    End Class

    Public Class InputAutomationJFrame_jAnon1
        Inherits WindowFocusListener
        Public jouter As InputAutomationJFrame

        Public Sub New(ByVal jouter As InputAutomationJFrame)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Sub windowGainedFocus(ByVal evt As WindowEvent)
                Me.jouter.formWindowGainedFocus(evt)
        End Sub

        Public Overloads Sub windowLostFocus(ByVal evt As WindowEvent)
                Me.jouter.formWindowLostFocus(evt)
        End Sub
    End Class

    Public Class InputAutomationJFrame_jAnon2
        Inherits FocusAdapter
        Public jouter As InputAutomationJFrame

        Public Sub New(ByVal jouter As InputAutomationJFrame)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Overrides Sub focusGained(ByVal evt As FocusEvent)
                Me.jouter.formFocusGained(evt)
        End Sub

        Public Overloads Overrides Sub focusLost(ByVal evt As FocusEvent)
                Me.jouter.formFocusLost(evt)
        End Sub
    End Class

    Public Class InputAutomationJFrame_jAnon3
        Inherits ListSelectionListener
        Public jouter As InputAutomationJFrame

        Public Sub New(ByVal jouter As InputAutomationJFrame)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Sub valueChanged(ByVal evt As ListSelectionEvent)
                Me.jouter.inputAutomationModuleJListValueChanged(evt)
        End Sub
    End Class

    Public Class InputAutomationJFrame_jAnon4
        Inherits ActionListener
        Public jouter As InputAutomationJFrame

        Public Sub New(ByVal jouter As InputAutomationJFrame)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Sub actionPerformed(ByVal evt As ActionEvent)
                Me.jouter.startJMenuItemActionPerformed(evt)
        End Sub
    End Class

    Public Class InputAutomationJFrame_jAnon5
        Inherits ActionListener
        Public jouter As InputAutomationJFrame

        Public Sub New(ByVal jouter As InputAutomationJFrame)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Sub actionPerformed(ByVal evt As ActionEvent)
                Me.jouter.stopJMenuItemActionPerformed(evt)
        End Sub
    End Class

    Public Class InputAutomationJFrame_jAnon6
        Inherits ActionListener
        Public jouter As InputAutomationJFrame

        Public Sub New(ByVal jouter As InputAutomationJFrame)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Sub actionPerformed(ByVal evt As ActionEvent)
                Me.jouter.optionsJMenuActionPerformed(evt)
        End Sub
    End Class

    Public Class InputAutomationJFrame_jAnon7
        Inherits ActionListener
        Public jouter As InputAutomationJFrame

        Public Sub New(ByVal jouter As InputAutomationJFrame)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Sub actionPerformed(ByVal evt As ActionEvent)
                Me.jouter.stopOnFocusJCheckBoxMenuItemActionPerformed(evt)
        End Sub
    End Class

    Public Class InputAutomationJFrame_jAnon8
        Inherits ActionListener
        Public jouter As InputAutomationJFrame

        Public Sub New(ByVal jouter As InputAutomationJFrame)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Sub actionPerformed(ByVal evt As ActionEvent)
                Me.jouter.helpJMenuItemActionPerformed(evt)
        End Sub
    End Class

    Public Class InputAutomationJFrame_jAnon9
        Inherits ActionListener
        Public jouter As InputAutomationJFrame

        Public Sub New(ByVal jouter As InputAutomationJFrame)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Sub actionPerformed(ByVal evt As ActionEvent)
                Me.jouter.updatesJMenuItemActionPerformed(evt)
        End Sub
    End Class

    Public Class InputAutomationJFrame_jAnon10
        Inherits ActionListener
        Public jouter As InputAutomationJFrame

        Public Sub New(ByVal jouter As InputAutomationJFrame)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Sub actionPerformed(ByVal evt As ActionEvent)
                Me.jouter.subscriptionJMenuItemActionPerformed(evt)
        End Sub
    End Class

    Public Class InputAutomationJFrame_jAnon11
        Inherits ActionListener
        Public jouter As InputAutomationJFrame

        Public Sub New(ByVal jouter As InputAutomationJFrame)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Sub actionPerformed(ByVal evt As ActionEvent)
                Me.jouter.modulesJMenuItemActionPerformed(evt)
        End Sub
    End Class

    Public Class InputAutomationJFrame_jAnon12
        Inherits ActionListener
        Public jouter As InputAutomationJFrame

        Public Sub New(ByVal jouter As InputAutomationJFrame)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Sub actionPerformed(ByVal evt As ActionEvent)
                Me.jouter.aboutJMenuItemActionPerformed(evt)
        End Sub
    End Class

    Public Class InputAutomationJFrame_jAnon13
        Inherits ARunnable
        Public jc_inputAutomationBundleActivatorListenerInterface As InputAutomationBundleActivatorListenerInterface

        Public Sub New(ByVal jc_inputAutomationBundleActivatorListenerInterface As InputAutomationBundleActivatorListenerInterface)
            MyBase.New()
            Me.jc_inputAutomationBundleActivatorListenerInterface = jc_inputAutomationBundleActivatorListenerInterface
        End Sub

        Public Overloads Overrides Sub run()
                Dim logUtil_ As LogUtil = LogUtil.getInstance()
                Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
                Try
                    logUtil_.putF("Running", Me, commonStrings_.f_RUN)
                    InputAutomationJFrame.f_INPUTAUTOMATION_JFRAME = New InputAutomationJFrame()
                    InputRobotFactory.getInstance().addListener(InputAutomationJFrame.getInstance())
                    If Me.jc_inputAutomationBundleActivatorListenerInterface IsNot Nothing Then
                        Me.jc_inputAutomationBundleActivatorListenerInterface.registerAsService()
                        Me.jc_inputAutomationBundleActivatorListenerInterface.useServices()
                    End If
                    InputAutomationJFrame.f_INPUTAUTOMATION_JFRAME.setVisible(True)
                Catch jex6 As System.Exception
                    Dim jt6 As Object = JR.throwable(jex6)
                    If TypeOf jt6 Is JException Then
                        Dim e As JException = jt6
                    logUtil_.put(commonStrings_.f_EXCEPTION, Me, commonStrings_.f_RUN, e)
                    Else
                        Throw
                    End If
                End Try
        End Sub
    End Class

End Namespace

