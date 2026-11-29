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

    Public Class AbKeys
        Public f_logUtil As LogUtil
        Public Shared f_instance As AbKeys

        Shared Sub New()
            AbKeys.f_instance = New AbKeys()
        End Sub

        Private Sub jfields_AbKeys()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Shared Overloads Function getInstance() As AbKeys
        Return AbKeys.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_AbKeys()
        End Sub
    

        Public Overridable Overloads Function getKey(ByVal abeClientInformation As AbeClientInformationInterface, ByVal keyName As String) As String
        Try
            Me.f_logUtil.putF("Getting Key: " & JR.str(keyName), Me, "getKey")
            If (((JString.compareTo(keyName, "DirectX 8") = 0) OrElse (JString.compareTo(keyName, "DirectX") = 0)) OrElse (JString.compareTo(keyName, "Low Level") = 0)) OrElse (JString.compareTo(keyName, "System Drivers") = 0) Then
                Return "Temp For Input Library"
            End If
            Return AbeLicenseInterfaceFactory.getInstance().getLicenseInstance(abeClientInformation).getKey(keyName)
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is LicensingException Then
                Dim e As LicensingException = jt1
            Throw JR.toThrow(e)
            ElseIf TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Me.f_logUtil.put("Licensing Failure", Me, "getKey()", e)
            Throw JR.toThrow(New LicensingException("Unknown License Failure"))
            Else
                Throw
            End If
        End Try
        End Function
    End Class

End Namespace

