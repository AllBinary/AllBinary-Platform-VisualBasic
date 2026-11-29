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

    Public Class FileUploadData
        Public f_FILE As String
        Public f_UPLOAD_TO_FILE_PATH As String
        Public f_FILE_DATA As String
        Public Shared f_instance As FileUploadData

        Shared Sub New()
            FileUploadData.f_instance = New FileUploadData()
        End Sub

        Public Sub New()
            Me.jfields_FileUploadData()
        End Sub

        Private Sub jfields_FileUploadData()
            Me.f_FILE = "download_file_permissions.xml"
            Me.f_UPLOAD_TO_FILE_PATH = "FILE_UPLOAD_UPLOAD_TO_FILE_PATH"
            Me.f_FILE_DATA = "FILE_UPLOAD_FILE_DATA"
        End Sub
    

        Public Shared Overloads Function getInstance() As FileUploadData
        Return FileUploadData.f_instance
        End Function
    End Class

End Namespace

