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

    Public Class LicenseRegistrationUtil
    

        Public Sub New()
        End Sub
    

        Public Shared Overloads Sub process(ByVal abeClientInformation As AbeClientInformationInterface, ByVal registrationId As String)
        Try
            Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
            PreLogUtil.put(JR.str(CommonLabels.getInstance().f_START_LABEL) & "License Registration", "LicenseRegistrationUtil", commonStrings_.f_PROCESS)
            Dim registrationConfiguration_ As RegistrationConfiguration = RegistrationConfiguration.getInstance()
            registrationConfiguration_.setRegistrationCode(registrationId)
            registrationConfiguration_.write()
            Dim hashtable_ As ABHashtable = abeClientInformation.toHashtable()
            hashtable_.put(RegistrationConfiguration.getInstance().f_NAME, registrationId)
            hashtable_.put("message", SpecialMessageUtil.getInstance().[get]())
            Call New XmlRpcRemoteLicenseRegistrationClient(abeClientInformation).[get](hashtable_)
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            PreLogUtil.putOE("License Registration Exception", "LicenseRegistrationUtil", "License Registration", e)
            Else
                Throw
            End If
        End Try
        End Sub
    End Class

End Namespace

