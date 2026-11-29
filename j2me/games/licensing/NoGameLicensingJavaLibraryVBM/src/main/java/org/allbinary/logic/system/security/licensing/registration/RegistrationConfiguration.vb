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

    Public Class RegistrationConfiguration
        Public f_registrationCode As String
        Public f_NAME As String
        Public Shared f_SINGLETON As RegistrationConfiguration

        Shared Sub New()
            RegistrationConfiguration.f_SINGLETON = New RegistrationConfiguration()
        End Sub

        Private Sub jfields_RegistrationConfiguration()
            Me.f_registrationCode = "No Registration Code"
            Me.f_NAME = "registrationid"
        End Sub
    

        Public Sub New()
            Me.jfields_RegistrationConfiguration()
        End Sub
    

        Public Shared Overloads Function getInstance() As RegistrationConfiguration
        Return RegistrationConfiguration.f_SINGLETON
        End Function
    

        Public Overloads Sub read()
        End Sub
    

        Public Overridable Overloads Sub write()
        End Sub
    

        Public Overrides Function ToString() As String
        Return JR.toString(New StringMaker().append("Registration Code: ").append(Me.getRegistrationCode()))
        End Function
    

        Public Overridable Overloads Sub setRegistrationCode(ByVal registrationCode As String)
        Me.f_registrationCode = registrationCode
        End Sub
    

        Public Overridable Overloads Function getRegistrationCode() As String
        Return Me.f_registrationCode
        End Function
    End Class

End Namespace

