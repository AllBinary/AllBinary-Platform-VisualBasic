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

    Public Class AbeLicenseInterfaceFactory
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_time As Long
        Public f_check As Boolean
        Public f_checkPeriod As Integer
        Public f_abeLicenseInterface As AbeLicenseInterface
        Public Shared f_SINGLETON As AbeLicenseInterfaceFactory

        Shared Sub New()
            AbeLicenseInterfaceFactory.f_SINGLETON = New AbeLicenseInterfaceFactory()
        End Sub

        Private Sub jfields_AbeLicenseInterfaceFactory()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
            Me.f_time = 0
            Me.f_check = False
            Me.f_checkPeriod = 36000000
            Me.f_abeLicenseInterface = Nothing
        End Sub
    

        Public Shared Overloads Function getInstance() As AbeLicenseInterfaceFactory
        Return AbeLicenseInterfaceFactory.f_SINGLETON
        End Function
    

        Public Sub New()
            Me.jfields_AbeLicenseInterfaceFactory()
        End Sub
    

        Public Overridable Overloads Function getLicenseInstance(ByVal abeClientInformation As AbeClientInformationInterface) As AbeLicenseInterface
        If Me.isTimeToGetKey() Then
            Return Me.[get](abeClientInformation)
        Else
            Return Me.f_abeLicenseInterface
        End If
        End Function
    

        Public Overloads Function [get](ByVal abeClientInformation As AbeClientInformationInterface) As AbeLicenseInterface
        Try
            Me.f_logUtil.putF("Getting Keys", Me, Me.f_commonStrings.f_GET)
            Me.f_abeLicenseInterface = AbeNoLicense.getInstance()
            Dim licenseClient As AbeLicenseClient = New AbeLicenseClient()
            Me.f_abeLicenseInterface = licenseClient.[get](abeClientInformation)
            If Me.f_abeLicenseInterface IsNot Nothing Then
                Me.f_logUtil.putF("Default Key: " & JR.str(Me.f_abeLicenseInterface.getKey(AbeClientInformationData.getInstance().f_KEY)), Me, Me.f_commonStrings.f_GET)
            End If
            Return Me.f_abeLicenseInterface
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JIOException Then
                Dim e As JIOException = jt1
            Me.f_logUtil.put("Licensing IO Error", Me, Me.f_commonStrings.f_GET, e)
            Throw JR.toThrow(New LicensingException("License Server Connection Error"))
            ElseIf TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Me.f_logUtil.put("Licensing Failure", Me, Me.f_commonStrings.f_GET, e)
            Throw JR.toThrow(New LicensingException("Unknown License Failure: " & JR.str(JR.getClass(Me))))
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overloads Function isTimeToGetKey() As Boolean
        Dim calendar_ As Calendar = Calendar.getInstance()
        Dim currentTime As Long = calendar_.getTimeInMillis()
        If ((((Me.f_abeLicenseInterface Is Nothing) OrElse (JR.same(Me.f_abeLicenseInterface, AbeNoLicense.getInstance()))) OrElse (Not (Me.f_abeLicenseInterface.hasKey()))) OrElse Me.isCheck()) OrElse ((currentTime - Me.f_checkPeriod) > Me.f_time) Then
            Me.f_abeLicenseInterface = Nothing
            Me.f_time = currentTime
            Return True
        Else
        Return False
        End If
        End Function
    

        Public Overridable Overloads Sub setCheck(ByVal check As Boolean)
        Me.f_check = check
        End Sub
    

        Public Overloads Function isCheck() As Boolean
        Return Me.f_check
        End Function
    End Class

End Namespace

