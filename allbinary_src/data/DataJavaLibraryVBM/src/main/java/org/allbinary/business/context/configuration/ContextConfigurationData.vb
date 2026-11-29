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

    Public Class ContextConfigurationData
        Public f_NAME As String
        Public f_UNCRYPTED_EXTENSION As String
        Public f_ENCRYPTED_EXTENSION As String
        Public Shared f_instance As ContextConfigurationData

        Shared Sub New()
            ContextConfigurationData.f_instance = New ContextConfigurationData()
        End Sub

        Private Sub jfields_ContextConfigurationData()
            Me.f_NAME = "CONTEXT_CONFIGURATION_NAME"
            Me.f_UNCRYPTED_EXTENSION = CommonDataFileStrings.getInstance().f_UNCRYPTED_EXTENSION
            Me.f_ENCRYPTED_EXTENSION = CommonDataFileStrings.getInstance().f_ENCRYPTED_EXTENSION
        End Sub
    

        Public Shared Overloads Function getInstance() As ContextConfigurationData
        Return ContextConfigurationData.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_ContextConfigurationData()
        End Sub
    End Class

End Namespace

