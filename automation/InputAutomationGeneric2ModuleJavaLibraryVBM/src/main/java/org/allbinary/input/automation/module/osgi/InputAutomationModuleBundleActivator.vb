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

    Public Class InputAutomationModuleBundleActivator
        Implements BundleActivator
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_inputAutomationModuleInterface As InputAutomationModuleFactoryInterface()
        Public f_serviceFactory As ServiceFactory

        Private Sub jfields_InputAutomationModuleBundleActivator()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
        End Sub
    

        Public Sub New()
            Me.jfields_InputAutomationModuleBundleActivator()
        Me.init()
        End Sub
    

        Public Overridable Overloads Sub init()
        Throw JR.toThrow(New JRuntimeException())
        End Sub
    

        Public Overloads Function getInputAutomationConfigurationModuleChangeListener(ByVal context As BundleContext) As InputAutomationConfigurationModuleChangeListener
        Dim serviceReference As ServiceReference = context.getServiceReference("InputAutomationConfigurationModuleChangeListener")
        If serviceReference IsNot Nothing Then
            Dim inputAutomationConfigurationModuleChangeListener As InputAutomationConfigurationModuleChangeListener = CType(context.getService(serviceReference), InputAutomationConfigurationModuleChangeListener)
            If inputAutomationConfigurationModuleChangeListener Is Nothing Then
            Throw JR.toThrow(New JException("No Service For ServiceReference"))
            End If
            Return inputAutomationConfigurationModuleChangeListener
        Else
            Me.f_logUtil.putF("No ServiceReference: " & "InputAutomationConfigurationModuleChangeListener", Me, "addModules")
            Return Nothing
        End If
        End Function
    

        Public Overloads Sub addModules(ByVal context As BundleContext)
        Try
            Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, "addModules")
            Dim inputAutomationConfigurationModuleChangeListener As InputAutomationConfigurationModuleChangeListener = Me.getInputAutomationConfigurationModuleChangeListener(context)
            If inputAutomationConfigurationModuleChangeListener IsNot Nothing Then
                If True Then
                Dim index As Integer = 0
                Do While index < Me.getInputAutomationModuleInterface().Length
                    Dim inputAutomationConfigurationModuleChangeEvent As InputAutomationConfigurationModuleChangeEvent = InputAutomationConfigurationUtil.getChangeEvent(Me.getInputAutomationModuleInterface()(index))
                    inputAutomationConfigurationModuleChangeListener.onAdd(inputAutomationConfigurationModuleChangeEvent)
                jcontinue1:
                    index += 1
                Loop
                End If
                jbreak1:
            End If
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Me.f_logUtil.putF(Me.f_commonStrings.f_EXCEPTION, Me, "addModules")
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Sub registerAsService(ByVal bundleContext As BundleContext)
        OSGIActivatorUtil.registerAsService(bundleContext, Me.getServiceFactory(), "InputAutomationModuleServiceInterface")
        End Sub
    

        Public Overloads Sub removeModules(ByVal context As BundleContext)
        Try
            Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, "removeModules")
            Dim inputAutomationConfigurationModuleChangeListener As InputAutomationConfigurationModuleChangeListener = Me.getInputAutomationConfigurationModuleChangeListener(context)
            If inputAutomationConfigurationModuleChangeListener IsNot Nothing Then
                If True Then
                Dim index As Integer = 0
                Do While index < Me.getInputAutomationModuleInterface().Length
                    Dim inputAutomationConfigurationModuleChangeEvent As InputAutomationConfigurationModuleChangeEvent = InputAutomationConfigurationUtil.getChangeEvent(Me.getInputAutomationModuleInterface()(index))
                    inputAutomationConfigurationModuleChangeListener.onRemove(inputAutomationConfigurationModuleChangeEvent)
                jcontinue2:
                    index += 1
                Loop
                End If
                jbreak2:
            End If
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            Me.f_logUtil.putF(Me.f_commonStrings.f_EXCEPTION, Me, "removeModules")
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Sub start(ByVal context As BundleContext)
        Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, Me.f_commonStrings.f_START)
        Me.addModules(context)
        Me.registerAsService(context)
        End Sub
    

        Public Overridable Overloads Sub [stop](ByVal context As BundleContext)
        Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, "stop")
        Me.removeModules(context)
        End Sub
    

        Public Overridable Overloads Function getInputAutomationModuleInterface() As InputAutomationModuleFactoryInterface()
        Return Me.f_inputAutomationModuleInterface
        End Function
    

        Public Overridable Overloads Sub setInputAutomationModuleInterface(ByVal inputAutomationModuleInterface As InputAutomationModuleFactoryInterface())
        Me.f_inputAutomationModuleInterface = inputAutomationModuleInterface
        End Sub
    

        Public Overridable Overloads Function getServiceFactory() As Object
        Return Me.f_serviceFactory
        End Function
    

        Public Overridable Overloads Sub setServiceFactory(ByVal serviceObject As ServiceFactory)
        Me.f_serviceFactory = serviceObject
        End Sub
    End Class

End Namespace

