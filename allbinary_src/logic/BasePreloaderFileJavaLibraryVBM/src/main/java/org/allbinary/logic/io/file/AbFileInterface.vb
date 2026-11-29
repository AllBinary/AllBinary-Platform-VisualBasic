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

    Public Interface AbFileInterface
        Overloads Function canRead() As Boolean
        Overloads Function canWrite() As Boolean
        Overloads Function createNewFile() As Boolean
        Overloads Function delete() As Boolean
        Overloads Sub deleteOnExit()
        Overloads Function exists() As Boolean
        Overloads Function getAbsolutePath() As String
        Overloads Function getCanonicalPath() As String
        Overloads Function getParent() As String
        Overloads Function getPath() As String
        Overloads Function isAbsolute() As Boolean
        Overloads Function isDirectory() As Boolean
        Overloads Function isFile() As Boolean
        Overloads Function isHidden() As Boolean
        Overloads Function lastModified() As Long
        Overloads Function length() As Long
        Overloads Function list() As String()
        Overloads Function listWithFilter(ByVal filter As FilenameFilter) As String()
        Overloads Function mkdir() As Boolean
        Overloads Function mkdirs() As Boolean
        Overloads Function setLastModified(ByVal time As Long) As Boolean
        Overloads Function setReadOnly() As Boolean
        Overloads Function toURI() As URI
    End Interface

End Namespace

