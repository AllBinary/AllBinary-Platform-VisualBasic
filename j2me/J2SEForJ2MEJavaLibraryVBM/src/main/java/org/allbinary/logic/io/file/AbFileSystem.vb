' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2026 AllBinary 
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

    Public Class AbFileSystem
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public Shared f_instance As AbFileSystem

        Shared Sub New()
            AbFileSystem.f_instance = New AbFileSystem()
        End Sub

        Public Sub New()
            Me.jfields_AbFileSystem()
        End Sub

        Private Sub jfields_AbFileSystem()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
        End Sub
    

        Public Shared Overloads Function getInstance() As AbFileSystem
        Return AbFileSystem.f_instance
        End Function
    

        Public Overridable Overloads Function isDirectoryOrFile(ByVal path As String) As Boolean
        Dim file_ As File = New File(path)
        Return file_.isDirectory() OrElse file_.isFile()
        End Function
    

        Public Overridable Overloads Function isDirectory(ByVal path As String) As Boolean
        Return New File(path).isDirectory()
        End Function
    

        Public Overridable Overloads Function getFilesAsStringArrayForPath(ByVal currentDirPath As String) As String()
        Dim file_ As File = New File(currentDirPath)
        If file_.exists() Then
            Return file_.list()
        Else
            Return StringUtil.getInstance().getArrayInstance()
        End If
        End Function
    

        Public Overridable Overloads Function readAsString(ByVal fileName As String) As String
        Dim bytes As SByte() = New SByte((1000000) - 1) {}
        Return Me.readAsString(fileName, bytes)
        End Function
    

        Public Overridable Overloads Function readAsString(ByVal fileName As String, ByVal bytes As SByte()) As String
        Dim closeable_ As Object = NullUtil.getInstance().f_NULL_OBJECT
        Try
            Dim idFile As InputStream = New FileInputStream(fileName)
            closeable_ = idFile
            Dim size As Integer = idFile.read(bytes)
            If size > 0 Then
                Return JString.newString(bytes, 0, size)
            End If
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "readAsString", e)
            Else
                Throw
            End If
        Finally
            Me.close(closeable_)
        End Try
        Return StringUtil.getInstance().f_EMPTY_STRING
        End Function
    

        Public Overridable Overloads Function close(ByVal closeable_ As Object) As Boolean
        Try
            If closeable_ IsNot Nothing Then
                Dim inputStream_ As InputStream = (CType(closeable_, InputStream))
                inputStream_.close()
            End If
            Return True
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, Me.f_commonStrings.f_CLOSE, e)
            Return False
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Shared Overloads Sub main(ByVal args As String())
        Dim isDirectory As Boolean = AbFileSystem.getInstance().isDirectory("c:")
        JSystem.f_out.println("isDirectory: " & JR.str(isDirectory))
        End Sub
    End Class

End Namespace

