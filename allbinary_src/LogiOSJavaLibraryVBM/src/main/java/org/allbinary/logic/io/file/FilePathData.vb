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

    Public Class FilePathData
        Public f_SEPARATORCHAR As Char
        Public f_PATH_START As String
        Public Shared f_instance As FilePathData

        Shared Sub New()
            FilePathData.f_instance = New FilePathData()
        End Sub

        Private Sub jfields_FilePathData()
            Me.f_SEPARATORCHAR = File.f_separatorChar
            Me.f_PATH_START = File.f_separator
        End Sub
    

        Public Shared Overloads Function getInstance() As FilePathData
        Return FilePathData.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_FilePathData()
        If File.f_separatorChar = "\"c Then
            Me.f_PATH_START = JR.str(File.f_separator) & JR.str(File.f_separator)
        End If
        End Sub
    End Class

End Namespace

