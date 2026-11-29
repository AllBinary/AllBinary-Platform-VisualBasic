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

    Public Class FileData
        Public f_NAME As String
        Public f_ISFILE As String
        Public f_ISDIRECTORY As String
        Public f_ISHIDDEN As String
        Public f_ISABSOLUTE As String
        Public f_ROOT_NAME As String
        Public f_PATH As String
        Public f_ABSOLUTE_PATH As String
        Public f_CANONICAL_PATH As String
        Public f_PARENT As String
        Public f_MINLEN As Integer
        Public f_MAXLEN As Integer
        Public f_MAXIMAGEFILESIZE As Integer
        Public f_MINIMAGEFILESIZE As Integer
        Public f_MAXDOWNLOADABLEFILESIZE As Integer
        Public f_MINDOWNLOADABLEFILESIZE As Integer
        Public Shared f_instance As FileData

        Shared Sub New()
            FileData.f_instance = New FileData()
        End Sub

        Private Sub jfields_FileData()
            Me.f_NAME = "FILE_NAME"
            Me.f_ISFILE = "FILE_ISFILE"
            Me.f_ISDIRECTORY = "FILE_ISDIRECTORY"
            Me.f_ISHIDDEN = "FILE_ISHIDDEN"
            Me.f_ISABSOLUTE = "FILE_ISABSOLUTE"
            Me.f_ROOT_NAME = "FILE_ROOT_NAME"
            Me.f_PATH = "FILE_PATH"
            Me.f_ABSOLUTE_PATH = "FILE_ABSOLUTE_PATH"
            Me.f_CANONICAL_PATH = "FILE_CANONICAL_PATH"
            Me.f_PARENT = "FILE_PARENT"
            Me.f_MINLEN = 1
            Me.f_MAXLEN = 120
            Me.f_MAXIMAGEFILESIZE = 1048576
            Me.f_MINIMAGEFILESIZE = 32
            Me.f_MAXDOWNLOADABLEFILESIZE = 1048576 * 20
            Me.f_MINDOWNLOADABLEFILESIZE = 1
        End Sub
    

        Public Shared Overloads Function getInstance() As FileData
        Return FileData.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_FileData()
        End Sub
    End Class

End Namespace

