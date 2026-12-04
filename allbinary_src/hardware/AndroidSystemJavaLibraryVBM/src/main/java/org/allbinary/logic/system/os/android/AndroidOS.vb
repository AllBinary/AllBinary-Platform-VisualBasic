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

    Public Class AndroidOS
        Inherits GenericOperatingSystem
        Public f_stringBuffer As StringMaker
        Public f_DEVICE_ID As String
        Public f_DEVICE_SOFTWARE_VERSION As String
        Public f_LINE_1_NUMBER As String
        Public f_OUYA As String

        Private Sub jfields_AndroidOS()
            Me.f_stringBuffer = New StringMaker()
            Me.f_DEVICE_ID = "DeviceId"
            Me.f_DEVICE_SOFTWARE_VERSION = "DeviceSoftwareVersion"
            Me.f_LINE_1_NUMBER = "Line1Number"
            Me.f_OUYA = "ouya"
        End Sub
    

        Public Sub New()
            Me.jfields_AndroidOS()
        Dim SDK_VERSION As Integer = AndroidInfoFactory.getInstance().getVersion()
        If SDK_VERSION > 10 Then
            Me.f_scalable = True
        End If
        Dim properties As AndroidSystemProperties = AndroidSystemProperties.getInstance()
        Dim commonStrings_ As CommonSeps = CommonSeps.getInstance()
        Me.f_stringBuffer.append(Me.f_DEVICE_ID)
        Me.f_stringBuffer.append(commonStrings_.f_EQUALS)
        Me.f_stringBuffer.append(properties.getDeviceId())
        Me.f_stringBuffer.append(commonStrings_.f_SPACE)
        Me.f_stringBuffer.append(Me.f_DEVICE_SOFTWARE_VERSION)
        Me.f_stringBuffer.append(commonStrings_.f_EQUALS)
        Me.f_stringBuffer.append(properties.getDeviceSoftwareVersion())
        Me.f_stringBuffer.append(commonStrings_.f_SPACE)
        Me.f_stringBuffer.append(Me.f_LINE_1_NUMBER)
        Me.f_stringBuffer.append(commonStrings_.f_EQUALS)
        Me.f_stringBuffer.append(properties.getLine1Number())
        Me.f_stringBuffer.append(commonStrings_.f_SPACE)
        Me.f_stringBuffer.append("NetworkCountryIso")
        Me.f_stringBuffer.append(commonStrings_.f_EQUALS)
        Me.f_stringBuffer.append(properties.getNetworkCountryIso())
        Me.f_stringBuffer.append(commonStrings_.f_SPACE)
        Me.f_stringBuffer.append("NetworkOperator")
        Me.f_stringBuffer.append(commonStrings_.f_EQUALS)
        Me.f_stringBuffer.append(properties.getNetworkOperator())
        Me.f_stringBuffer.append(commonStrings_.f_SPACE)
        Me.f_stringBuffer.append("NetworkOperatorName")
        Me.f_stringBuffer.append(commonStrings_.f_EQUALS)
        Me.f_stringBuffer.append(properties.getNetworkOperatorName())
        Me.f_stringBuffer.append(commonStrings_.f_SPACE)
        Me.f_stringBuffer.append("NetworkType")
        Me.f_stringBuffer.append(commonStrings_.f_EQUALS)
        Me.f_stringBuffer.appendint(properties.getNetworkType())
        Me.f_stringBuffer.append(commonStrings_.f_SPACE)
        Me.f_stringBuffer.append("PhoneType")
        Me.f_stringBuffer.append(commonStrings_.f_EQUALS)
        Me.f_stringBuffer.appendint(properties.getPhoneType())
        Me.f_stringBuffer.append(commonStrings_.f_SPACE)
        Me.f_stringBuffer.append("SimCountryIso")
        Me.f_stringBuffer.append(commonStrings_.f_EQUALS)
        Me.f_stringBuffer.append(properties.getSimCountryIso())
        Me.f_stringBuffer.append(commonStrings_.f_SPACE)
        Me.f_stringBuffer.append("SimOperator")
        Me.f_stringBuffer.append(commonStrings_.f_EQUALS)
        Me.f_stringBuffer.append(properties.getSimOperator())
        Me.f_stringBuffer.append(commonStrings_.f_SPACE)
        Me.f_stringBuffer.append("SimOperatorName")
        Me.f_stringBuffer.append(commonStrings_.f_EQUALS)
        Me.f_stringBuffer.append(properties.getSimOperatorName())
        Me.f_stringBuffer.append(commonStrings_.f_SPACE)
        Me.f_stringBuffer.append("SimSerialNumber")
        Me.f_stringBuffer.append(commonStrings_.f_EQUALS)
        Me.f_stringBuffer.append(properties.getSimSerialNumber())
        Me.f_stringBuffer.append(commonStrings_.f_SPACE)
        Me.f_stringBuffer.append("SubscriberId")
        Me.f_stringBuffer.append(commonStrings_.f_EQUALS)
        Me.f_stringBuffer.append(properties.getSubscriberId())
        Me.f_stringBuffer.append(commonStrings_.f_SPACE)
        Me.f_stringBuffer.append("VoiceMailAlphaTag")
        Me.f_stringBuffer.append(commonStrings_.f_EQUALS)
        Me.f_stringBuffer.append(properties.getVoiceMailAlphaTag())
        Me.f_stringBuffer.append(commonStrings_.f_SPACE)
        Me.f_stringBuffer.append("VoiceMailNumber")
        Me.f_stringBuffer.append(commonStrings_.f_EQUALS)
        Me.f_stringBuffer.append(properties.getVoiceMailNumber())
        Me.f_stringBuffer.append(commonStrings_.f_SPACE)
        End Sub
    

        Public Overloads Overrides Function isOverScan() As Boolean
        Dim properties As AndroidSystemProperties = AndroidSystemProperties.getInstance()
        If JString.indexOf(JString.toLowerCase(properties.getDevice()), Me.f_OUYA) >= 0 Then
            Return True
        End If
        Return False
        End Function
    

        Public Overloads Overrides Function getOverScanXPercent() As Integer
        Return 90
        End Function
    

        Public Overloads Overrides Function getOverScanYPercent() As Integer
        Return 90
        End Function
    

        Public Overrides Function ToString() As String
        Dim osBuffer As StringMaker = New StringMaker()
        osBuffer.append(MyBase.ToString())
        osBuffer.append(CommonSeps.getInstance().f_SPACE)
        osBuffer.append(("Other System Info: " & ChrW(10) & ""))
        osBuffer.append(JR.toString(Me.f_stringBuffer))
        Return JR.toString(osBuffer)
        End Function
    End Class

End Namespace

