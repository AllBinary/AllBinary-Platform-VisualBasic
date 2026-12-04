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

    Public Class FileWrapperUtil

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function wrapFiles(ByVal files As Object()) As AbFile()
        Try
            Dim abFileArray As AbFile() = New AbFile((files.Length) - 1) {}
            If True Then
            Dim index As Integer = files.Length - 1
            Do While index >= 0
                abFileArray(index) = New AbFile(CType(files(index), File))
            jcontinue1:
                index -= 1
            Loop
            End If
            jbreak1:
            Return abFileArray
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            PreLogUtil.putSE("Exception Wrapping Files", "FileWrapperUtil", "wrapFiles", e)
            Return New AbFile((0) - 1) {}
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Shared Overloads Function wrapFile(ByVal file_ As File) As AbFile
        Try
            Return New AbFile(file_)
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            PreLogUtil.putSE("Exception Wrapping File", "FileWrapperUtil", "wrapFile", e)
            Return AbFile.f_NULL_FILE
            Else
                Throw
            End If
        End Try
        End Function
    End Class

End Namespace

