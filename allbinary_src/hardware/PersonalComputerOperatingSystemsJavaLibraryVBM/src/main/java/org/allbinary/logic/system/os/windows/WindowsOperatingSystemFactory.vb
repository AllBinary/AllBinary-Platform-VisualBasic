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

    Public Class WindowsOperatingSystemFactory
        Public f_logUtil As LogUtil
        Public Shared f_instance As WindowsOperatingSystemFactory

        Shared Sub New()
            WindowsOperatingSystemFactory.f_instance = New WindowsOperatingSystemFactory()
        End Sub

        Private Sub jfields_WindowsOperatingSystemFactory()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Shared Overloads Function getInstance() As WindowsOperatingSystemFactory
        Return WindowsOperatingSystemFactory.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_WindowsOperatingSystemFactory()
        End Sub
    

        Public Overridable Overloads Function getOperatingSystemInstance() As GenericOperatingSystem
        Try
            Dim operatingSystems As OperatingSystems = OperatingSystems.getInstance()
            Dim osName As String = SystemProperties.getInstance().getName()
            Dim operatingSystemInterface As GenericOperatingSystem = Nothing
            If JString.compareTo(osName, operatingSystems.f_WINDOWS_NT) = 0 Then
                operatingSystemInterface = New WindowsOS()
            ElseIf JString.compareTo(osName, operatingSystems.f_WINDOWS_10) = 0 Then
                operatingSystemInterface = New WindowsOS()
            ElseIf JString.compareTo(osName, operatingSystems.f_WINDOWS_11) = 0 Then
                operatingSystemInterface = New WindowsOS()
            ElseIf JString.compareTo(osName, operatingSystems.f_WINDOWS2000) = 0 Then
                operatingSystemInterface = New WindowsOS()
            ElseIf JString.compareTo(osName, operatingSystems.f_WINDOWS_XP) = 0 Then
                operatingSystemInterface = New WindowsOS()
            ElseIf JString.compareTo(osName, operatingSystems.f_WINDOWS_VISTA) = 0 Then
                operatingSystemInterface = New WindowsOS()
            Else
                If operatingSystems.isUnknownSpecificOSAllowed() Then
                    operatingSystemInterface = New WindowsOS()
                Else
                    Throw JR.toThrow(New JException("Specific Windows OS Not Supported: " & JR.str(osName)))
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

