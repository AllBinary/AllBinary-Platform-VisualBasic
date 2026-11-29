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

    Public Class LicenseStrings
        Public f_LOCKED As String
        Public Shared f_instance As LicenseStrings

        Shared Sub New()
            LicenseStrings.f_instance = New LicenseStrings()
        End Sub

        Public Sub New()
            Me.jfields_LicenseStrings()
        End Sub

        Private Sub jfields_LicenseStrings()
            Me.f_LOCKED = "Demo Locked Feature"
        End Sub
    

        Public Shared Overloads Function getInstance() As LicenseStrings
        Return LicenseStrings.f_instance
        End Function
    End Class

End Namespace

