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

    Public Class FileFactory
        Public Shared f_instance As FileFactory

        Shared Sub New()
            FileFactory.f_instance = New FileFactory()
        End Sub

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance() As FileFactory
        Return FileFactory.f_instance
        End Function
    

        Public Overridable Overloads Function getInstance(ByVal filePath As String) As AbFile
        Return AbFile.createAbFileFromRawPath(filePath)
        End Function
    

        Public Overridable Overloads Function getInstance(ByVal file As AbFile, ByVal childFilePath As String) As AbFile
        Return AbFile.createAbFileWithChild(file, childFilePath)
        End Function
    

        Public Overridable Overloads Function isFile(ByVal path As String) As Boolean
        Dim file As AbFile = AbFile.createAbFile(path)
        If file.exists() Then
            Return True
        Else
            Return False
        End If
        End Function
    End Class

End Namespace

