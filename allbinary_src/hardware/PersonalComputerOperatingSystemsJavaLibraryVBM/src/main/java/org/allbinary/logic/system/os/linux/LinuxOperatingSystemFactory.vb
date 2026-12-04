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

    Public Class LinuxOperatingSystemFactory
        Public f_logUtil As LogUtil
        Public Shared f_instance As LinuxOperatingSystemFactory

        Shared Sub New()
            LinuxOperatingSystemFactory.f_instance = New LinuxOperatingSystemFactory()
        End Sub

        Private Sub jfields_LinuxOperatingSystemFactory()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Shared Overloads Function getInstance() As LinuxOperatingSystemFactory
        Return LinuxOperatingSystemFactory.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_LinuxOperatingSystemFactory()
        End Sub
    

        Public Overridable Overloads Function getOperatingSystemInstance() As GenericOperatingSystem
        Try
            Dim operatingSystems_ As OperatingSystems = OperatingSystems.getInstance()
            Dim osName As String = SystemProperties.getInstance().getName()
            Dim operatingSystemInterface_ As GenericOperatingSystem = Nothing
            If JString.compareTo(osName, operatingSystems_.f_LINUX) = 0 Then
                operatingSystemInterface_ = New LinuxOS()
            Else
                If operatingSystems_.isUnknownSpecificOSAllowed() Then
                    operatingSystemInterface_ = New LinuxOS()
                Else
                    Throw JR.toThrow(New JException("Specific Linux OS Not Supported: " & JR.str(osName)))
                End If
            End If
            Return operatingSystemInterface_
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_FACTORYERROR) Then
                Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
                Me.f_logUtil.put(commonStrings_.f_EXCEPTION, Me, commonStrings_.f_GET_INSTANCE, e)
            End If
            Return NoOperatingSystem.f_NO_OPERATING_SYSTEM
            Else
                Throw
            End If
        End Try
        End Function
    End Class

End Namespace

