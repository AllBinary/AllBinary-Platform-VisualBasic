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

    Public Class LogConfigTypesData
        Public f_NAME As String
        Public f_DESCRIPTION As String
        Public Shared f_instance As LogConfigTypesData

        Shared Sub New()
            LogConfigTypesData.f_instance = New LogConfigTypesData()
        End Sub

        Public Sub New()
            Me.jfields_LogConfigTypesData()
        End Sub

        Private Sub jfields_LogConfigTypesData()
            Me.f_NAME = "LOG_CONFIG_TYPES_NAME"
            Me.f_DESCRIPTION = "LOG_CONFIG_TYPES_DESCRIPTION"
        End Sub
    

        Public Shared Overloads Function getInstance() As LogConfigTypesData
        Return LogConfigTypesData.f_instance
        End Function
    End Class

End Namespace

