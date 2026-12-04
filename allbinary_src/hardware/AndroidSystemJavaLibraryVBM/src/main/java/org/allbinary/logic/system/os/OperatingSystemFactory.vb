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
        Public f_genericOperatingSystem As GenericOperatingSystem
        Public f_hasDetected As Boolean
        Public Shared f_instance As OperatingSystemFactory

        Shared Sub New()
            OperatingSystemFactory.f_instance = New OperatingSystemFactory()
        End Sub

        Private Sub jfields_OperatingSystemFactory()
            Me.f_logUtil = LogUtil.getInstance()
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
        Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
        Try
            Dim systemProperties_ As SystemProperties = SystemProperties.getInstance()
            Dim osName As String = systemProperties_.getName()
            If Not (Me.f_hasDetected) Then
                Me.f_hasDetected = True
                If JString.indexOf(osName, OperatingSystems.getInstance().f_ANDROID) >= 0 Then
                    Me.f_logUtil.putF("Found a Android OS", Me, commonStrings_.f_GET_INSTANCE)
                    Me.f_genericOperatingSystem = AndroidOperatingSystemFactory.getInstance().getOperatingSystemInstance()
                    Me.f_logUtil.putF(JR.toString(New StringMaker().append("Operating System Info: ").append(JR.toString(Me.f_genericOperatingSystem))), Me, commonStrings_.f_GET_INSTANCE)
                ElseIf JString.indexOf(osName, OperatingSystems.getInstance().f_HARMONY) >= 0 Then
                    Me.f_logUtil.putF("Found a Harmony OS", Me, commonStrings_.f_GET_INSTANCE)
                    Me.f_genericOperatingSystem = AndroidOperatingSystemFactory.getInstance().getOperatingSystemInstance()
                    Me.f_logUtil.putF(JR.toString(New StringMaker().append("Operating System Info: ").append(JR.toString(Me.f_genericOperatingSystem))), Me, commonStrings_.f_GET_INSTANCE)
                Else
                    Throw JR.toThrow(New JException(JR.toString(New StringMaker().append("OS Not Supported: ").append(osName))))
                End If
            End If
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Me.f_genericOperatingSystem = NoOperatingSystem.f_NO_OPERATING_SYSTEM
            Me.f_logUtil.put(commonStrings_.f_EXCEPTION, Me, commonStrings_.f_GET_INSTANCE, e)
            Else
                Throw
            End If
        End Try
        Return Me.f_genericOperatingSystem
        End Function
    End Class

End Namespace

