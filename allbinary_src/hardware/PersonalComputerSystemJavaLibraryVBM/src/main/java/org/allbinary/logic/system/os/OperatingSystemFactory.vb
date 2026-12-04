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

    Public Class OperatingSystemFactory
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_genericOperatingSystem As GenericOperatingSystem
        Public f_hasDetected As Boolean
        Public Shared f_instance As OperatingSystemFactory

        Shared Sub New()
            OperatingSystemFactory.f_instance = New OperatingSystemFactory()
        End Sub

        Private Sub jfields_OperatingSystemFactory()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
            Me.f_genericOperatingSystem = NoOperatingSystem.f_NO_OPERATING_SYSTEM
            Me.f_hasDetected = False
        End Sub
    

        Public Shared Overloads Function getInstance() As OperatingSystemFactory
        Return OperatingSystemFactory.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_OperatingSystemFactory()
        End Sub
    

        Public Overridable Overloads Function getOperatingSystemInstance() As GenericOperatingSystem
        Try
            Dim operatingSystems_ As OperatingSystems = OperatingSystems.getInstance()
            Dim systemProperties_ As SystemProperties = SystemProperties.getInstance()
            Dim osName As String = systemProperties_.getName()
            Dim osArch As String = systemProperties_.getArch()
            Dim osVersion As String = systemProperties_.getVersion()
            If Not (Me.f_hasDetected) Then
                Me.f_logUtil.putF("osName: " & JR.str(osName), Me, Me.f_commonStrings.f_GET_INSTANCE)
                Me.f_hasDetected = True
                If JString.indexOf(osName, operatingSystems_.f_LINUX) >= 0 Then
                    If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_FACTORYERROR) Then
                        Me.f_logUtil.putF("Found a Linux OS", Me, Me.f_commonStrings.f_GET_INSTANCE)
                    End If
                    Me.f_genericOperatingSystem = LinuxOperatingSystemFactory.getInstance().getOperatingSystemInstance()
                ElseIf JString.indexOf(osName, operatingSystems_.f_WINDOWS) >= 0 Then
                    If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_FACTORYERROR) Then
                        Me.f_logUtil.putF("Found a Windows OS", Me, Me.f_commonStrings.f_GET_INSTANCE)
                    End If
                    Me.f_genericOperatingSystem = WindowsOperatingSystemFactory.getInstance().getOperatingSystemInstance()
                ElseIf JString.indexOf(osName, operatingSystems_.f_SOLARIS) >= 0 Then
                    If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_FACTORYERROR) Then
                        Me.f_logUtil.putF("Found a Solaris OS", Me, Me.f_commonStrings.f_GET_INSTANCE)
                    End If
                    Me.f_genericOperatingSystem = SolarisOperatingSystemFactory.getInstance().getOperatingSystemInstance()
                Else
                    Throw JR.toThrow(New JException(JR.toString(New StringMaker().append("OS Not Supported: ").append(osName))))
                End If
                Dim log_ As Log = LogFactory.getInstanceF(JR.toString(New StringMaker().append("OperatingSystem Info: ").append(StringUtil.getInstance().toString(Me.f_genericOperatingSystem))), Me, Me.f_commonStrings.f_GET_INSTANCE)
                JSystem.f_out.println(JR.toString(log_))
                Me.f_logUtil.putL(log_)
            End If
            Return Me.f_genericOperatingSystem
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_FACTORYERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, Me.f_commonStrings.f_GET_INSTANCE, e)
            End If
            Return NoOperatingSystem.f_NO_OPERATING_SYSTEM
            Else
                Throw
            End If
        End Try
        End Function
    End Class

End Namespace

