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

    Public Class LicenseTypeFactory
        Public f_UNKNOWN As LicenseType
        Public f_DEMO As LicenseType
        Public f_NORMAL As LicenseType
        Public Shared f_instance As LicenseTypeFactory

        Shared Sub New()
            LicenseTypeFactory.f_instance = New LicenseTypeFactory()
        End Sub

        Public Sub New()
            Me.jfields_LicenseTypeFactory()
        End Sub

        Private Sub jfields_LicenseTypeFactory()
            Me.f_UNKNOWN = New LicenseType(CommonStrings.getInstance().f_UNKNOWN)
            Me.f_DEMO = New LicenseType("Demo")
            Me.f_NORMAL = New LicenseType("Normal")
        End Sub
    

        Public Shared Overloads Function getInstance() As LicenseTypeFactory
        Return LicenseTypeFactory.f_instance
        End Function
    

        Public Overridable Overloads Function getInstance(ByVal name As String) As LicenseType
        If JString.compareTo(Me.f_DEMO.getName(), name) = 0 Then
            Return Me.f_DEMO
        ElseIf JString.compareTo(Me.f_NORMAL.getName(), name) = 0 Then
            Return Me.f_NORMAL
        End If
        Return Me.f_UNKNOWN
        End Function
    End Class

End Namespace

