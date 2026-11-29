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

    Public Class TransformInfoObjectConfigData
        Public f_NAME As String
        Public f_VARKEY As String
        Public f_UNCRYPTED_EXTENSION As String
        Public f_ENCRYPTED_EXTENSION As String
        Public Shared f_instance As TransformInfoObjectConfigData

        Shared Sub New()
            TransformInfoObjectConfigData.f_instance = New TransformInfoObjectConfigData()
        End Sub

        Private Sub jfields_TransformInfoObjectConfigData()
            Me.f_NAME = "OBJECTCONFIG_NAME"
            Me.f_VARKEY = "$"
            Me.f_UNCRYPTED_EXTENSION = CommonDataFileStrings.getInstance().f_UNCRYPTED_EXTENSION
            Me.f_ENCRYPTED_EXTENSION = CommonDataFileStrings.getInstance().f_ENCRYPTED_EXTENSION
        End Sub
    

        Public Shared Overloads Function getInstance() As TransformInfoObjectConfigData
        Return TransformInfoObjectConfigData.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_TransformInfoObjectConfigData()
        End Sub
    End Class

End Namespace

