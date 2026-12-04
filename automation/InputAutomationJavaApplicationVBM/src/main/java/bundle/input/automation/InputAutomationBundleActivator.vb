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

    Public Class InputAutomationBundleActivator
        Implements BundleActivator, InputAutomationBundleActivatorListenerInterface
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public Shared f_moduleManagementThread As Thread
        Public Shared f_bundleContext As BundleContext

        Public Sub New()
            Me.jfields_InputAutomationBundleActivator()
        End Sub

        Private Sub jfields_InputAutomationBundleActivator()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
        End Sub
    

        Public Shared Overloads Function getBundleContext() As BundleContext
        Return InputAutomationBundleActivator.f_bundleContext
        End Function
    

        Public Overridable Overloads Sub start(ByVal bundleContext_ As BundleContext)
        Try
            Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, Me.f_commonStrings.f_START)
            InputAutomationBundleActivator.f_bundleContext = bundleContext_
            InputAutomationBundleActivator.f_moduleManagementThread = New Thread(New InputAutomationNewBundleRunnable(Me))
            InputAutomationBundleActivator.f_moduleManagementThread.start()
            InputAutomationJFrame.create(Me)
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, Me.f_commonStrings.f_START, e)
            Throw JR.toThrow(e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Sub registerAsService()
        OSGIActivatorUtil.registerAsService(Me.getBundleContext(), InputAutomationServiceFactory.getInstance(), "InputAutomationConfigurationModuleChangeListener")
        OSGIActivatorUtil.registerAsService(Me.getBundleContext(), InputAutomationServiceFactory.getInstance(), "InputAutomationRobotChangeListener")
        End Sub
    

        Public Overridable Overloads Sub useServices()
        Call New InputAutomationRobotServiceConsumer(Me.getBundleContext()).process()
        Call New InputAutomationModuleServiceConsumer(Me.getBundleContext()).process()
        End Sub
    

        Public Overridable Overloads Sub [stop](ByVal context As BundleContext)
        Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, "stop")
        If InputAutomationJFrame.getInstance() IsNot Nothing Then
            InputAutomationJFrame.destroy()
        Else
            Me.f_logUtil.putF("Nothing to stop", Me, "stop")
        End If
        End Sub

        Private Sub jimpl_InputAutomationBundleActivatorListenerInterface_registerAsService_1() Implements InputAutomationBundleActivatorListenerInterface.registerAsService
            Me.registerAsService()
        End Sub

        Private Sub jimpl_InputAutomationBundleActivatorListenerInterface_useServices_2() Implements InputAutomationBundleActivatorListenerInterface.useServices
            Me.useServices()
        End Sub
    End Class

End Namespace

