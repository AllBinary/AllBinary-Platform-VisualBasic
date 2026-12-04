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

    Public Class InputAutomationRobotBundleActivator
        Implements BundleActivator
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_inputRobotInterface As InputRobotInterface()
        Public f_serviceFactory As ServiceFactory

        Private Sub jfields_InputAutomationRobotBundleActivator()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
        End Sub
    

        Public Sub New()
            Me.jfields_InputAutomationRobotBundleActivator()
        Me.init()
        End Sub
    

        Public Overridable Overloads Sub init()
        Throw JR.toThrow(New JRuntimeException())
        End Sub
    

        Public Overridable Overloads Sub registerAsService(ByVal bundleContext_ As BundleContext)
        OSGIActivatorUtil.registerAsService(bundleContext_, Me.getServiceFactory(), "InputAutomationRobotServiceInterface")
        End Sub
    

        Public Overloads Function getInputAutomationRobotChangeListener(ByVal context As BundleContext) As InputAutomationRobotChangeListener
        Dim serviceReference_ As ServiceReference = context.getServiceReference("InputAutomationRobotChangeListener")
        If serviceReference_ IsNot Nothing Then
            Dim inputAutomationRobotChangeListener_ As InputAutomationRobotChangeListener = CType(context.getService(serviceReference_), InputAutomationRobotChangeListener)
            If inputAutomationRobotChangeListener_ Is Nothing Then
            Throw JR.toThrow(New JException("No Service For ServiceReference"))
            End If
            Return inputAutomationRobotChangeListener_
        Else
            Me.f_logUtil.putF("No ServiceReference: " & "InputAutomationRobotChangeListener", Me, "getInputAutomationRobotChangeListener")
            Return Nothing
        End If
        End Function
    

        Public Overloads Sub addRobots(ByVal context As BundleContext)
        Try
            Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, "addRobots")
            Dim inputAutomationRobotChangeListener_ As InputAutomationRobotChangeListener = Me.getInputAutomationRobotChangeListener(context)
            If inputAutomationRobotChangeListener_ IsNot Nothing Then
                If True Then
                Dim index As Integer = 0
                Do While index < Me.getInputRobotInterface().Length
                    Dim inputAutomationRobotChangeEvent_ As InputAutomationRobotChangeEvent = InputAutomationRobotUtil.getChangeEvent(Me.getInputRobotInterface()(index))
                    inputAutomationRobotChangeListener_.onAdd(inputAutomationRobotChangeEvent_)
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
    

        Public Overloads Sub removeRobots(ByVal context As BundleContext)
        Try
            Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, "removeRobots")
            Dim inputAutomationRobotChangeListener_ As InputAutomationRobotChangeListener = Me.getInputAutomationRobotChangeListener(context)
            If inputAutomationRobotChangeListener_ IsNot Nothing Then
                If True Then
                Dim index As Integer = 0
                Do While index < Me.getInputRobotInterface().Length
                    Dim inputAutomationRobotChangeEvent_ As InputAutomationRobotChangeEvent = InputAutomationRobotUtil.getChangeEvent(Me.getInputRobotInterface()(index))
                    inputAutomationRobotChangeListener_.onRemove(inputAutomationRobotChangeEvent_)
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
            Me.f_logUtil.putF(Me.f_commonStrings.f_EXCEPTION, Me, "removeRobots")
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Sub start(ByVal context As BundleContext)
        Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, Me.f_commonStrings.f_START)
        Me.addRobots(context)
        Me.registerAsService(context)
        End Sub
    

        Public Overridable Overloads Sub [stop](ByVal context As BundleContext)
        Me.f_logUtil.putF("Stop", Me, Me.f_commonStrings.f_START)
        Me.removeRobots(context)
        End Sub
    

        Public Overridable Overloads Function getServiceFactory() As Object
        Return Me.f_serviceFactory
        End Function
    

        Public Overridable Overloads Sub setServiceFactory(ByVal serviceObject As ServiceFactory)
        Me.f_serviceFactory = serviceObject
        End Sub
    

        Public Overridable Overloads Function getInputRobotInterface() As InputRobotInterface()
        Return Me.f_inputRobotInterface
        End Function
    

        Public Overridable Overloads Sub setInputRobotInterface(ByVal inputRobotInterface_ As InputRobotInterface())
        Me.f_inputRobotInterface = inputRobotInterface_
        End Sub
    End Class

End Namespace

