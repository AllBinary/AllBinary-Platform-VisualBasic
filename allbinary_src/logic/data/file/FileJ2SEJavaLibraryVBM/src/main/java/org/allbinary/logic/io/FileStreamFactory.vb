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

    Public Class FileStreamFactory
        Public Shared f_SINGLETON As Object

        Shared Sub New()
            FileStreamFactory.f_SINGLETON = NullUtil.getInstance().f_NULL_OBJECT
        End Sub
    

        Public Shared Overloads Function getInstance() As FileStreamFactory
        If JR.same(FileStreamFactory.f_SINGLETON, NullUtil.getInstance().f_NULL_OBJECT) Then
            FileStreamFactory.f_SINGLETON = New FileStreamFactory()
        End If
        Return CType(FileStreamFactory.f_SINGLETON, FileStreamFactory)
        End Function
    

        Public Sub New()
        End Sub
    

        Public Overridable Overloads Function getFileInputStreamInstance(ByVal path As String, ByVal fileName As String) As AbFileInputStream
        Dim FILEABPATH As AbPath = New AbPath(path, fileName)
        Dim file_ As AbFile = AbFile.createAbFileFromAbPath(FILEABPATH)
        Return AbFileInputStream.createFromAbFile(file_)
        End Function
    

        Public Overridable Overloads Function getFileOutputStreamInstance(ByVal path As String, ByVal fileName As String) As AbFileOutputStream
        Dim FILEABPATH As AbPath = New AbPath(path, fileName)
        Dim file_ As AbFile = AbFile.createAbFileFromAbPath(FILEABPATH)
        If file_.exists() Then
            file_.delete()
            file_.createNewFile()
        End If
        Return AbFileOutputStream.createFromAbFile(file_)
        End Function
    

        Public Overridable Overloads Sub delete(ByVal path As String, ByVal fileName As String)
        Dim FILEABPATH As AbPath = New AbPath(path, fileName)
        Dim file_ As AbFile = AbFile.createAbFileFromAbPath(FILEABPATH)
        file_.delete()
        End Sub
    End Class

End Namespace

