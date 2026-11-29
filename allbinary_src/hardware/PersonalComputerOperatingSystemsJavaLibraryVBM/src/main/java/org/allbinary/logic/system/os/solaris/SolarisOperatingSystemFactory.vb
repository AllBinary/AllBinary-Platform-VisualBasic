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

    Public Class SolarisOperatingSystemFactory
        Public f_logUtil As LogUtil
        Public Shared f_instance As SolarisOperatingSystemFactory

        Shared Sub New()
            SolarisOperatingSystemFactory.f_instance = New SolarisOperatingSystemFactory()
        End Sub

        Private Sub jfields_SolarisOperatingSystemFactory()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Shared Overloads Function getInstance() As SolarisOperatingSystemFactory
        Return SolarisOperatingSystemFactory.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_SolarisOperatingSystemFactory()
        End Sub
    

        Public Overridable Overloads Function getOperatingSystemInstance() As GenericOperatingSystem
        Try
            Dim operatingSystems As OperatingSystems = OperatingSystems.getInstance()
            Dim osName As String = SystemProperties.getInstance().getName()
            Dim operatingSystemInterface As GenericOperatingSystem = Nothing
            If JString.compareTo(osName, operatingSystems.f_SOLARIS) = 0 Then
                operatingSystemInterface = New SolarisOS()
            Else
                If operatingSystems.isUnknownSpecificOSAllowed() Then
                    operatingSystemInterface = New SolarisOS()
                Else
                    Throw JR.toThrow(New JException("Specific Solaris OS Not Supported: " & JR.str(osName)))
                End If
            End If
            Return operatingSystemInterface
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_FACTORYERROR) Then
                Dim commonStrings As CommonStrings = CommonStrings.getInstance()
                Me.f_logUtil.put(commonStrings.f_EXCEPTION, Me, commonStrings.f_GET_INSTANCE, e)
            End If
            Return NoOperatingSystem.f_NO_OPERATING_SYSTEM
            Else
                Throw
            End If
        End Try
        End Function
    End Class

End Namespace

