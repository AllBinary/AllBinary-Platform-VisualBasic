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

    Public Class AbFile
        Implements AbFileInterface
        Public f_file As File
        Public Shared f_NULL_FILE As AbFile

        Shared Sub New()
            AbFile.f_NULL_FILE = AbFile.createAbFileFromRawPath(StringUtil.getInstance().f_EMPTY_STRING)
        End Sub
    

        Public Shared Overloads Function createAbFileWithChild(ByVal file_ As AbFile, ByVal childPathName As String) As AbFile
        Return New AbFile(New File(file_.getFile(), childPathName))
        End Function
    

        Public Shared Overloads Function createAbFile(ByVal filePath As String) As AbFile
        Return New AbFile(New File(New AbPath(filePath, StringUtil.getInstance().f_EMPTY_STRING).toFileSystemString()))
        End Function
    

        Public Shared Overloads Function createAbFilePathAndName(ByVal filePath As String, ByVal fileName As String) As AbFile
        Return New AbFile(New File(New AbPath(filePath, StringUtil.getInstance().f_EMPTY_STRING).toFileSystemString(), fileName))
        End Function
    

        Public Shared Overloads Function createAbFileFromAbPath(ByVal abPath_ As AbPath) As AbFile
        Return New AbFile(New File(abPath_.toFileSystemString()))
        End Function
    

        Public Shared Overloads Function createAbFileFromRawPath(ByVal filePath As String) As AbFile
        Return New AbFile(New File(filePath))
        End Function
    

        Public Sub New(ByVal file_ As File)
        Me.f_file = file_
        End Sub
    

        Public Overridable Overloads Function getFile() As File
        Return Me.f_file
        End Function
    

        Public Overridable Overloads Function getName() As String
        Return Me.f_file.getName()
        End Function
    

        Public Overridable Overloads Function getParent() As String
        Return Me.f_file.getParent()
        End Function
    

        Public Overridable Overloads Function getParentFile() As Object
        Return Me.f_file.getParentFile()
        End Function
    

        Public Overridable Overloads Function getPath() As String
        Return Me.f_file.getPath()
        End Function
    

        Public Overridable Overloads Function isAbsolute() As Boolean
        Return Me.f_file.isAbsolute()
        End Function
    

        Public Overridable Overloads Function getAbsolutePath() As String
        Return Me.f_file.getAbsolutePath()
        End Function
    

        Public Overridable Overloads Function getAbsoluteFile() As Object
        Return Me.f_file.getAbsoluteFile()
        End Function
    

        Public Overridable Overloads Function getCanonicalPath() As String
        Return Me.f_file.getCanonicalPath()
        End Function
    

        Public Overridable Overloads Function getCanonicalFile() As Object
        Return Me.f_file.getCanonicalFile()
        End Function
    

        Public Overridable Overloads Function toURI() As URI
        Return Me.f_file.toURI()
        End Function
    

        Public Overridable Overloads Function canRead() As Boolean
        Return Me.f_file.canRead()
        End Function
    

        Public Overridable Overloads Function canWrite() As Boolean
        Return Me.f_file.canWrite()
        End Function
    

        Public Overridable Overloads Function exists() As Boolean
        Return Me.f_file.exists()
        End Function
    

        Public Overridable Overloads Function isDirectory() As Boolean
        Return Me.f_file.isDirectory()
        End Function
    

        Public Overridable Overloads Function isFile() As Boolean
        Return Me.f_file.isFile()
        End Function
    

        Public Overridable Overloads Function isHidden() As Boolean
        Return Me.f_file.isHidden()
        End Function
    

        Public Overridable Overloads Function lastModified() As Long
        Return Me.f_file.lastModified()
        End Function
    

        Public Overridable Overloads Function length() As Long
        Return Me.f_file.length()
        End Function
    

        Public Overridable Overloads Function createNewFile() As Boolean
        Return Me.f_file.createNewFile()
        End Function
    

        Public Overridable Overloads Function delete() As Boolean
        Return Me.f_file.delete()
        End Function
    

        Public Overridable Overloads Sub deleteOnExit()
        Me.f_file.deleteOnExit()
        End Sub
    

        Public Overridable Overloads Function list() As String()
        Return Me.f_file.list()
        End Function
    

        Public Overridable Overloads Function listWithFilter(ByVal filter As FilenameFilter) As String()
        Return Me.f_file.list(filter)
        End Function
    

        Public Overridable Overloads Function listFiles() As Object()
        Return CType(Me.f_file.listFiles(), Object())
        End Function
    

        Public Overridable Overloads Function listFilesFileNameFilter(ByVal filter As FilenameFilter) As Object()
        Return CType(Me.f_file.listFiles(filter), Object())
        End Function
    

        Public Overridable Overloads Function listFilesFileFilter(ByVal filter As FileFilter) As Object()
        Return CType(Me.f_file.listFiles(filter), Object())
        End Function
    

        Public Overridable Overloads Function mkdir() As Boolean
        Return Me.f_file.mkdir()
        End Function
    

        Public Overridable Overloads Function mkdirs() As Boolean
        Return Me.f_file.mkdirs()
        End Function
    

        Public Overridable Overloads Function renameTo(ByVal dest As AbFile) As Boolean
        Return Me.f_file.renameTo(dest.getFile())
        End Function
    

        Public Overridable Overloads Function setLastModified(ByVal time As Long) As Boolean
        Return Me.f_file.setLastModified(time)
        End Function
    

        Public Overridable Overloads Function setReadOnly() As Boolean
        Return Me.f_file.setReadOnly()
        End Function
    

        Public Overridable Overloads Function setWritable(ByVal writable As Boolean, ByVal ownerOnly As Boolean) As Boolean
        Return Me.f_file.setExecutable(writable, ownerOnly)
        End Function
    

        Public Overridable Overloads Function setWritable(ByVal writable As Boolean) As Boolean
        Return Me.f_file.setWritable(writable)
        End Function
    

        Public Overridable Overloads Function setReadable(ByVal readable As Boolean, ByVal ownerOnly As Boolean) As Boolean
        Return Me.f_file.setReadable(readable, ownerOnly)
        End Function
    

        Public Overridable Overloads Function setReadable(ByVal readable As Boolean) As Boolean
        Return Me.f_file.setReadable(readable)
        End Function
    

        Public Overridable Overloads Function setExecutable(ByVal executable As Boolean, ByVal ownerOnly As Boolean) As Boolean
        Return Me.f_file.setExecutable(executable, ownerOnly)
        End Function
    

        Public Overridable Overloads Function setExecutable(ByVal executable As Boolean) As Boolean
        Return Me.f_file.setExecutable(executable)
        End Function
    

        Public Overridable Overloads Function canExecute() As Boolean
        Return Me.f_file.canExecute()
        End Function
    

        Public Overridable Overloads Function getTotalSpace() As Long
        Return Me.f_file.getTotalSpace()
        End Function
    

        Public Overridable Overloads Function getFreeSpace() As Long
        Return Me.f_file.getFreeSpace()
        End Function
    

        Public Overridable Overloads Function getUsableSpace() As Long
        Return Me.f_file.getUsableSpace()
        End Function
    

        Public Overridable Overloads Function compareTo(ByVal pathname As File) As Integer
        Return Me.f_file.compareTo(pathname)
        End Function
    

        Public Overrides Function Equals(ByVal obj As Object) As Boolean
        Return TsUtil.getInstance().equalsNotstring(Me.f_file, obj)
        End Function
    

        Public Overrides Function GetHashCode() As Integer
        Return JR.hashCode(Me.f_file)
        End Function
    

        Public Overrides Function ToString() As String
        Return JR.toString(Me.f_file)
        End Function

        Private Function jimpl_AbFileInterface_canRead_1() As Boolean Implements AbFileInterface.canRead
            Return Me.canRead()
        End Function

        Private Function jimpl_AbFileInterface_canWrite_2() As Boolean Implements AbFileInterface.canWrite
            Return Me.canWrite()
        End Function

        Private Function jimpl_AbFileInterface_createNewFile_3() As Boolean Implements AbFileInterface.createNewFile
            Return Me.createNewFile()
        End Function

        Private Function jimpl_AbFileInterface_delete_4() As Boolean Implements AbFileInterface.delete
            Return Me.delete()
        End Function

        Private Sub jimpl_AbFileInterface_deleteOnExit_5() Implements AbFileInterface.deleteOnExit
            Me.deleteOnExit()
        End Sub

        Private Function jimpl_AbFileInterface_exists_6() As Boolean Implements AbFileInterface.exists
            Return Me.exists()
        End Function

        Private Function jimpl_AbFileInterface_getAbsolutePath_7() As String Implements AbFileInterface.getAbsolutePath
            Return Me.getAbsolutePath()
        End Function

        Private Function jimpl_AbFileInterface_getCanonicalPath_8() As String Implements AbFileInterface.getCanonicalPath
            Return Me.getCanonicalPath()
        End Function

        Private Function jimpl_AbFileInterface_getParent_9() As String Implements AbFileInterface.getParent
            Return Me.getParent()
        End Function

        Private Function jimpl_AbFileInterface_getPath_10() As String Implements AbFileInterface.getPath
            Return Me.getPath()
        End Function

        Private Function jimpl_AbFileInterface_isAbsolute_11() As Boolean Implements AbFileInterface.isAbsolute
            Return Me.isAbsolute()
        End Function

        Private Function jimpl_AbFileInterface_isDirectory_12() As Boolean Implements AbFileInterface.isDirectory
            Return Me.isDirectory()
        End Function

        Private Function jimpl_AbFileInterface_isFile_13() As Boolean Implements AbFileInterface.isFile
            Return Me.isFile()
        End Function

        Private Function jimpl_AbFileInterface_isHidden_14() As Boolean Implements AbFileInterface.isHidden
            Return Me.isHidden()
        End Function

        Private Function jimpl_AbFileInterface_lastModified_15() As Long Implements AbFileInterface.lastModified
            Return Me.lastModified()
        End Function

        Private Function jimpl_AbFileInterface_length_16() As Long Implements AbFileInterface.length
            Return Me.length()
        End Function

        Private Function jimpl_AbFileInterface_list_17() As String() Implements AbFileInterface.list
            Return Me.list()
        End Function

        Private Function jimpl_AbFileInterface_listWithFilter_18(ByVal jp0 As FilenameFilter) As String() Implements AbFileInterface.listWithFilter
            Return Me.listWithFilter(jp0)
        End Function

        Private Function jimpl_AbFileInterface_mkdir_19() As Boolean Implements AbFileInterface.mkdir
            Return Me.mkdir()
        End Function

        Private Function jimpl_AbFileInterface_mkdirs_20() As Boolean Implements AbFileInterface.mkdirs
            Return Me.mkdirs()
        End Function

        Private Function jimpl_AbFileInterface_setLastModified_21(ByVal jp0 As Long) As Boolean Implements AbFileInterface.setLastModified
            Return Me.setLastModified(jp0)
        End Function

        Private Function jimpl_AbFileInterface_setReadOnly_22() As Boolean Implements AbFileInterface.setReadOnly
            Return Me.setReadOnly()
        End Function

        Private Function jimpl_AbFileInterface_toURI_23() As URI Implements AbFileInterface.toURI
            Return Me.toURI()
        End Function
    End Class

End Namespace

