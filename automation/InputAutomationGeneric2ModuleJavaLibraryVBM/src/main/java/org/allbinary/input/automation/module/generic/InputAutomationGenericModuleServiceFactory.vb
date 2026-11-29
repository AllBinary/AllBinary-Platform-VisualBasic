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

    Public Class InputAutomationGenericModuleServiceFactory
        Inherits InputAutomationModuleServiceFactory
        Public f_logUtil As LogUtil
        Public Shared f_inputAutomationGenericModuleServiceFactory As InputAutomationGenericModuleServiceFactory

        Shared Sub New()
            InputAutomationGenericModuleServiceFactory.f_inputAutomationGenericModuleServiceFactory = New InputAutomationGenericModuleServiceFactory()
        End Sub

        Private Sub jfields_InputAutomationGenericModuleServiceFactory()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New()
            Me.jfields_InputAutomationGenericModuleServiceFactory()
        Try
            Dim inputAutomationModuleInterfaceArray As InputAutomationModuleFactoryInterface() = New InputAutomationModuleFactoryInterface((1) - 1) {}
            inputAutomationModuleInterfaceArray(0) = New GenericModuleFactory()
            Me.setInputAutomationModuleInterfaceArray(inputAutomationModuleInterfaceArray)
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, Me.f_commonStrings.f_CONSTRUCTOR, e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Shared Overloads Function getInstance() As InputAutomationGenericModuleServiceFactory
        Return InputAutomationGenericModuleServiceFactory.f_inputAutomationGenericModuleServiceFactory
        End Function
    End Class

End Namespace

