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

    Public Class AndroidOperatingSystemFactory
        Public f_logUtil As LogUtil
        Public f_tsUtil As TsUtil
        Public Shared f_instance As AndroidOperatingSystemFactory

        Shared Sub New()
            AndroidOperatingSystemFactory.f_instance = New AndroidOperatingSystemFactory()
        End Sub

        Private Sub jfields_AndroidOperatingSystemFactory()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_tsUtil = TsUtil.getInstance()
        End Sub
    

        Public Shared Overloads Function getInstance() As AndroidOperatingSystemFactory
        Return AndroidOperatingSystemFactory.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_AndroidOperatingSystemFactory()
        End Sub
    

        Public Overridable Overloads Function getOperatingSystemInstance() As GenericOperatingSystem
        Try
            Dim GenericOperatingSystem_ As GenericOperatingSystem = Nothing
            Dim systemProperties_ As SystemProperties = SystemProperties.getInstance()
            Dim osName As String = systemProperties_.getName()
            If Me.f_tsUtil.compareTo(osName, OperatingSystems.getInstance().f_ANDROID) = 0 Then
                GenericOperatingSystem_ = New AndroidOS()
            Else
                If OperatingSystems.getInstance().isUnknownSpecificOSAllowed() Then
                    GenericOperatingSystem_ = New AndroidOS()
                Else
                    Throw JR.toThrow(New JException("Specific Android OS Not Supported: " & JR.str(osName)))
                End If
            End If
            Return GenericOperatingSystem_
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
            Me.f_logUtil.put("Failed to get OperatingSystem returning NoOperatingSystem", Me, commonStrings_.f_GET_INSTANCE, e)
            Return NoOperatingSystem.f_NO_OPERATING_SYSTEM
            Else
                Throw
            End If
        End Try
        End Function
    End Class

End Namespace

