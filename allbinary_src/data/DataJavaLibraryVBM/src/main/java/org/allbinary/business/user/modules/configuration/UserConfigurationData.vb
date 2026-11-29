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

    Public Class UserConfigurationData
        Public Const f_NAME As String = "USER_CONFIGURATION_NAME"
        Public Shared f_UNCRYPTED_EXTENSION As String
        Public Shared f_ENCRYPTED_EXTENSION As String

        Shared Sub New()
            UserConfigurationData.f_UNCRYPTED_EXTENSION = CommonDataFileStrings.getInstance().f_UNCRYPTED_EXTENSION
            UserConfigurationData.f_ENCRYPTED_EXTENSION = CommonDataFileStrings.getInstance().f_ENCRYPTED_EXTENSION
        End Sub
    

        Public Sub New()
        End Sub
    End Class

End Namespace

