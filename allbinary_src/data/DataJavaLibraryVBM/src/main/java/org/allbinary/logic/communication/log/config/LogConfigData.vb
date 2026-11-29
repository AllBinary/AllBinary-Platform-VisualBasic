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

    Public Class LogConfigData
        Public f_NAME As String
        Public f_DESCRIPTION As String
        Public f_FILE As String
        Public Shared f_instance As LogConfigData

        Shared Sub New()
            LogConfigData.f_instance = New LogConfigData()
        End Sub

        Private Sub jfields_LogConfigData()
            Me.f_NAME = "LOG_CONFIG_NAME"
            Me.f_DESCRIPTION = "LOG_CONFIG_DESCRIPTION"
            Me.f_FILE = "LOG_CONFIG_FILE"
        End Sub
    

        Public Shared Overloads Function getInstance() As LogConfigData
        Return LogConfigData.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_LogConfigData()
        End Sub
    End Class

End Namespace

