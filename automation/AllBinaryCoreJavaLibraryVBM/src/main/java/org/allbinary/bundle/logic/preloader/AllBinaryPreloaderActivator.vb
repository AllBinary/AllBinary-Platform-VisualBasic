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

    Public Class AllBinaryPreloaderActivator
        Implements BundleActivator
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public Shared f_context As BundleContext
        Public Const f_CRYPT_REGISTRY_NAME As String = "bundle.abcs.logic.system.loader.CryptService"

        Private Sub jfields_AllBinaryPreloaderActivator()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
        End Sub
    

        Public Sub New()
            Me.jfields_AllBinaryPreloaderActivator()
        End Sub
    

        Public Shared Overloads Function getBundleContext() As BundleContext
        Return AllBinaryPreloaderActivator.f_context
        End Function
    

        Public Overridable Overloads Sub start(ByVal context As BundleContext)
        Try
            Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, "start")
            AllBinaryPreloaderActivator.f_context = context
            Me.registerAsService()
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "start", e)
            Throw JR.toThrow(e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Sub registerAsService()
        Dim properties As ABHashtable = StdUtil.getInstance().createHashtable()
        Dim serviceRegistration_ As ServiceRegistration = AllBinaryPreloaderActivator.f_context.registerService(AllBinaryPreloaderActivator.f_CRYPT_REGISTRY_NAME, New CryptServiceFactory(), properties)
        Dim serviceReference_ As ServiceReference = serviceRegistration_.getReference()
        serviceReference_ = AllBinaryPreloaderActivator.f_context.getServiceReference(AllBinaryPreloaderActivator.f_CRYPT_REGISTRY_NAME)
        If serviceReference_ Is Nothing Then
        Throw JR.toThrow(New JException("No Such Service Reference"))
        End If
        End Sub
    

        Public Overridable Overloads Sub [stop](ByVal context As BundleContext)
        Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, "stop")
        End Sub
    End Class

End Namespace

