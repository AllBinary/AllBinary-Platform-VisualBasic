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

    Public Class Directory
        Public Shared f_instance As Directory

        Shared Sub New()
            Directory.f_instance = New Directory()
        End Sub
    

        Public Shared Overloads Function getInstance() As Directory
        Return Directory.f_instance
        End Function
    

        Public Sub New()
        End Sub
    

        Public Overridable Overloads Function create(ByVal directoryAbPath As AbPath) As Boolean
        Return Me.create(directoryAbPath.toFileSystemString())
        End Function
    

        Public Overridable Overloads Sub remove(ByVal existingDirectoryAbPath As AbPath)
        Me.remove(existingDirectoryAbPath.toFileSystemString())
        End Sub
    

        Public Overloads Function create(ByVal directory_ As String) As Boolean
        Try
            Dim directoryFile As AbFile = FileFactory.getInstance().getInstance(directory_)
            If Not (directoryFile.isDirectory()) Then
                PreLogUtil.put("Creating Directories: " & JR.str(directory_), Me, "create")
                If Not (directoryFile.mkdirs()) Then
                    Return False
                End If
            End If
            Return True
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            PreLogUtil.putOE("Error Creating Directories: " & JR.str(directory_), Me, "create", e)
            Return False
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overloads Sub remove(ByVal existingDirectory As String)
        Dim existingDirectoryFile As AbFile = FileFactory.getInstance().getInstance(existingDirectory)
        If existingDirectoryFile.isDirectory() Then
            If existingDirectoryFile.list().Length > 0 Then
                Throw JR.toThrow(New JException("Did not remove category: " & JR.str(existingDirectory) & " because files exist"))
            ElseIf existingDirectoryFile.delete() Then
                PreLogUtil.put("Successfully Removed: " & JR.str(existingDirectory), "Directory", "remove")
            End If
        Else
            Throw JR.toThrow(New JException("Category Directory Is Missing:" & JR.str(existingDirectory)))
        End If
        End Sub
    

        Public Overridable Overloads Function search(ByVal fileFilter As FileFilter, ByVal file_ As AbFile) As BasicArrayList
        Return Me.search(fileFilter, file_, False)
        End Function
    

        Public Overridable Overloads Function search(ByVal fileFilter As FileFilter, ByVal file_ As AbFile, ByVal isRecursiveSearch As Boolean) As BasicArrayList
        Dim fileList As BasicArrayList = New BasicArrayListD()
        Dim recursiveFileList As BasicArrayList = Nothing
        If file_.isDirectory() Then
            Dim fileArray As Object() = file_.listFilesFileFilter(fileFilter)
            If fileArray Is Nothing Then
                Return fileList
            End If
            Dim files As AbFile() = FileWrapperUtil.wrapFiles(fileArray)
            If files Is Nothing Then
                Return fileList
            End If
            Dim size As Integer = files.Length
            If True Then
            Dim index As Integer = 0
            Do While index < size
                fileList.add(files(index))
                If isRecursiveSearch Then
                    recursiveFileList = Me.search(fileFilter, files(index), isRecursiveSearch)
                    fileList.addAllList(recursiveFileList)
                End If
            jcontinue1:
                index += 1
            Loop
            End If
            jbreak1:
        End If
        Return fileList
        End Function
    

        Public Overridable Overloads Function search(ByVal file_ As AbFile) As BasicArrayList
        Return Me.search(file_, False)
        End Function
    

        Public Overridable Overloads Function search(ByVal file_ As AbFile, ByVal isRecursiveSearch As Boolean) As BasicArrayList
        Dim fileList As BasicArrayList = New BasicArrayListD()
        Dim recursiveFileList As BasicArrayList = Nothing
        If file_.isDirectory() Then
            Dim fileArray As Object() = file_.listFiles()
            If fileArray Is Nothing Then
                Return fileList
            End If
            Dim files As AbFile() = FileWrapperUtil.wrapFiles(fileArray)
            If files Is Nothing Then
                Return fileList
            End If
            If True Then
            Dim index As Integer = 0
            Do While index < files.Length
                fileList.add(files(index))
                If isRecursiveSearch Then
                    recursiveFileList = Me.search(files(index), isRecursiveSearch)
                    fileList.addAllList(recursiveFileList)
                End If
            jcontinue2:
                index += 1
            Loop
            End If
            jbreak2:
        End If
        Return fileList
        End Function
    

        Public Overridable Overloads Function search(ByVal searchValue As String, ByVal file_ As AbFile) As BasicArrayList
        Return Me.search(searchValue, file_, False)
        End Function
    

        Public Overridable Overloads Function search(ByVal searchValue As String, ByVal file_ As AbFile, ByVal isRecursiveSearch As Boolean) As BasicArrayList
        Dim fileList As BasicArrayList = New BasicArrayListD()
        Dim recursiveFileList As BasicArrayList = Nothing
        If file_.isDirectory() Then
            Dim fileArray As Object() = file_.listFiles()
            If fileArray Is Nothing Then
                Return fileList
            End If
            Dim files As AbFile() = FileWrapperUtil.wrapFiles(fileArray)
            If files Is Nothing Then
                Return fileList
            End If
            If True Then
            Dim index As Integer = 0
            Do While index < files.Length
                If JString.indexOf(files(index).getPath(), searchValue) >= 0 Then
                    fileList.add(files(index))
                End If
                If isRecursiveSearch Then
                    recursiveFileList = Me.search(searchValue, files(index), isRecursiveSearch)
                    fileList.addAllList(recursiveFileList)
                End If
            jcontinue3:
                index += 1
            Loop
            End If
            jbreak3:
        End If
        Return fileList
        End Function
    

        Public Overridable Overloads Function search(ByVal level As Integer, ByVal file_ As AbFile) As BasicArrayList
        Return Me.search(level, file_, False)
        End Function
    

        Public Overridable Overloads Function search(ByVal level As Integer, ByVal file_ As AbFile, ByVal isRecursiveSearch As Boolean) As BasicArrayList
        Dim fileList As BasicArrayList = New BasicArrayListD()
        Dim recursiveFileList As BasicArrayList = Nothing
        If file_.isDirectory() Then
            Dim fileArray As Object() = file_.listFiles()
            If fileArray Is Nothing Then
                Return fileList
            End If
            Dim files As AbFile() = FileWrapperUtil.wrapFiles(fileArray)
            If files Is Nothing Then
                Return fileList
            End If
            If True Then
            Dim index As Integer = 0
            Do While index < files.Length
                fileList.add(files(index))
                If level <= 0 Then
                    Return fileList
                End If
                recursiveFileList = Me.search(level - 1, files(index), isRecursiveSearch)
                fileList.addAllList(recursiveFileList)
            jcontinue4:
                index += 1
            Loop
            End If
            jbreak4:
        End If
        Return fileList
        End Function
    End Class

End Namespace

