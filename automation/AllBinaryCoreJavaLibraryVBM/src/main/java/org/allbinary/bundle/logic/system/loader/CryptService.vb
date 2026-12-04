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

    Public Class CryptService
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_abCryptUtil As AbCryptUtil

        Private Sub jfields_CryptService()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
            Me.f_abCryptUtil = AbCryptUtil.getInstance()
        End Sub
    

        Public Sub New()
            Me.jfields_CryptService()
        Globals.getInstance().init(ClassLoader.getSystemClassLoader(), "./")
        Me.f_logUtil.putF("Set Globals: " & JR.str(URLGLOBALS.getWebappPath()), Me, Me.f_commonStrings.f_CONSTRUCTOR)
        End Sub
    

        Public Overridable Overloads Function getDecryptedInputStream(ByVal abeClientInformation As AbeClientInformationInterface, ByVal name As String, ByVal inputStream_ As InputStream) As InputStream
        Try
            Dim key As String = AbKeys.getInstance().getKey(abeClientInformation, name)
            Dim decrypted As SByte() = Me.f_abCryptUtil.decrypt(inputStream_, key)
            Return New ByteArrayInputStream(decrypted)
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is LicensingException Then
                Dim e As LicensingException = jt1
            Me.showLicenseDialog(abeClientInformation, e)
            ElseIf TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Me.showLicenseDialog(abeClientInformation, e)
            Else
                Throw
            End If
        End Try
        Return Nothing
        End Function
    

        Public Overloads Sub showLicenseDialog(ByVal abeClientInformation As AbeClientInformationInterface, ByVal e As JException)
        Try
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, Me.f_commonStrings.f_INIT, e)
            Dim basicTextJDialog_ As BasicTextJDialog = New BasicTextJDialog(e.getMessage())
            Try
                Dim abeLicenseInterface_ As AbeLicenseInterface = AbeLicenseInterfaceFactory.getInstance().getLicenseInstance(abeClientInformation)
                If Not JR.same(abeLicenseInterface_, AbeNoLicense.getInstance()) Then
                    If abeLicenseInterface_.isValid() Then
                        basicTextJDialog_.setText("Subscription Invalid")
                    End If
                End If
            Catch jex3 As System.Exception
                Dim jt3 As Object = JR.throwable(jex3)
                If TypeOf jt3 Is LicensingException Then
                    Dim e2 As LicensingException = jt3
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, Me.f_commonStrings.f_INIT, e2)
                Else
                    Throw
                End If
            End Try
            basicTextJDialog_.addCloseListener(New ExitCloseListener())
            basicTextJDialog_.setVisible(True)
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e3 As JException = jt2
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, Me.f_commonStrings.f_INIT, e3)
            Else
                Throw
            End If
        End Try
        End Sub
    End Class

End Namespace

