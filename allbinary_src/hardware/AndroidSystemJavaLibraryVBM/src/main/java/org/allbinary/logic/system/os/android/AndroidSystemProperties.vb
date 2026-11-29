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

    Public Class AndroidSystemProperties
        Public f_commonStrings As CommonStrings
        Public Shared f_SINGLETON As AndroidSystemProperties

        Shared Sub New()
            AndroidSystemProperties.f_SINGLETON = New AndroidSystemProperties(ResourceUtil.getInstance().getContext())
        End Sub

        Private Sub jfields_AndroidSystemProperties()
            Me.f_commonStrings = CommonStrings.getInstance()
        End Sub
    

        Public Shared Overloads Function getInstance() As AndroidSystemProperties
        Return AndroidSystemProperties.f_SINGLETON
        End Function
    

        Public Sub New(ByVal context As Context)
            Me.jfields_AndroidSystemProperties()
        End Sub
    

        Public Overridable Overloads Function getDeviceId() As String
        Return StringUtil.getInstance().f_EMPTY_STRING
        End Function
    

        Public Overridable Overloads Function getDeviceSoftwareVersion() As String
        Return Me.f_commonStrings.f_DISABLE
        End Function
    

        Public Overridable Overloads Function getLine1Number() As String
        Return Me.f_commonStrings.f_DISABLE
        End Function
    

        Public Overridable Overloads Function getNetworkCountryIso() As String
        Return Me.f_commonStrings.f_DISABLE
        End Function
    

        Public Overridable Overloads Function getNetworkOperator() As String
        Return Me.f_commonStrings.f_DISABLE
        End Function
    

        Public Overridable Overloads Function getNetworkOperatorName() As String
        Return Me.f_commonStrings.f_DISABLE
        End Function
    

        Public Overridable Overloads Function getSimCountryIso() As String
        Return Me.f_commonStrings.f_DISABLE
        End Function
    

        Public Overridable Overloads Function getSimOperator() As String
        Return Me.f_commonStrings.f_DISABLE
        End Function
    

        Public Overridable Overloads Function getSimOperatorName() As String
        Return Me.f_commonStrings.f_DISABLE
        End Function
    

        Public Overridable Overloads Function getSimSerialNumber() As String
        Return Me.f_commonStrings.f_DISABLE
        End Function
    

        Public Overridable Overloads Function getSubscriberId() As String
        Return Me.f_commonStrings.f_DISABLE
        End Function
    

        Public Overridable Overloads Function getVoiceMailAlphaTag() As String
        Return Me.f_commonStrings.f_DISABLE
        End Function
    

        Public Overridable Overloads Function getVoiceMailNumber() As String
        Return Me.f_commonStrings.f_DISABLE
        End Function
    

        Public Overridable Overloads Function getNetworkType() As Integer
        Return -1
        End Function
    

        Public Overridable Overloads Function getPhoneType() As Integer
        Return -1
        End Function
    

        Public Overridable Overloads Function getBoard() As String
        Return Build.f_BOARD
        End Function
    

        Public Overridable Overloads Function getBrand() As String
        Return Build.f_BRAND
        End Function
    

        Public Overridable Overloads Function getDevice() As String
        Return Build.f_DEVICE
        End Function
    

        Public Overridable Overloads Function getFingerprint() As String
        Return Build.f_FINGERPRINT
        End Function
    

        Public Overridable Overloads Function getHost() As String
        Return Build.f_HOST
        End Function
    

        Public Overridable Overloads Function getId() As String
        Return Build.f_ID
        End Function
    

        Public Overridable Overloads Function getModel() As String
        Return Build.f_MODEL
        End Function
    

        Public Overridable Overloads Function getProduct() As String
        Return Build.f_PRODUCT
        End Function
    

        Public Overridable Overloads Function getTags() As String
        Return Build.f_TAGS
        End Function
    

        Public Overridable Overloads Function getTime() As Long
        Return Build.f_TIME
        End Function
    

        Public Overridable Overloads Function [getType]() As String
        Return Build.f_TYPE
        End Function
    

        Public Overridable Overloads Function getUser() As String
        Return Build.f_USER
        End Function
    End Class

End Namespace

