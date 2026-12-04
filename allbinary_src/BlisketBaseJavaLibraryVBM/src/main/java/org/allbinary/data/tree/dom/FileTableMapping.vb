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

    Public Class FileTableMapping
        Implements TableMappingInterface
        Public f_file As AbFile
    

        Public Sub New(ByVal file_ As AbFile)
        Me.f_file = file_
        End Sub
    

        Public Overridable Overloads Function getKey() As Object
        Return CObj(Me.f_file.getPath())
        End Function
    

        Public Overridable Overloads Function toVector() As BasicArrayList
        Dim filePropertyVector As BasicArrayList = New BasicArrayListD()
        filePropertyVector.add(Me.f_file.getAbsolutePath())
        filePropertyVector.add(Me.f_file.getCanonicalPath())
        filePropertyVector.add(Me.f_file.getName())
        filePropertyVector.add(Me.f_file.getParent())
        filePropertyVector.add(Me.f_file.getPath())
        Return filePropertyVector
        End Function
    

        Public Overridable Overloads Function toHashMap() As HashMap
        Dim filePropertyHashMap As HashMap = StdUtil.getInstance().createHashMap()
        Dim pathData As AbPathData = AbPathData.getInstance()
        Dim pathUtil_ As PathUtil = PathUtil.getInstance()
        Dim rootFileName As String = pathData.getNameFromPath(pathUtil_.getWithoutExtension(Me.f_file.getPath()))
        Dim fileData_ As FileData = FileData.getInstance()
        filePropertyHashMap.put(fileData_.f_ROOT_NAME, rootFileName)
        filePropertyHashMap.put(fileData_.f_ISFILE, JString.toString(JBoolean.valueOf(Me.f_file.isFile())))
        filePropertyHashMap.put(fileData_.f_ISDIRECTORY, JString.toString(JBoolean.valueOf(Me.f_file.isDirectory())))
        filePropertyHashMap.put(fileData_.f_ISHIDDEN, JString.toString(JBoolean.valueOf(Me.f_file.isHidden())))
        filePropertyHashMap.put(fileData_.f_ISABSOLUTE, JString.toString(JBoolean.valueOf(Me.f_file.isAbsolute())))
        filePropertyHashMap.put(fileData_.f_ABSOLUTE_PATH, Me.f_file.getAbsolutePath())
        filePropertyHashMap.put(fileData_.f_CANONICAL_PATH, Me.f_file.getCanonicalPath())
        filePropertyHashMap.put(fileData_.f_NAME, Me.f_file.getName())
        filePropertyHashMap.put(fileData_.f_PARENT, Me.f_file.getParent())
        filePropertyHashMap.put(fileData_.f_PATH, Me.f_file.getPath())
        Return filePropertyHashMap
        End Function

        Private Function jimpl_TableMappingInterface_getKey_1() As Object Implements TableMappingInterface.getKey
            Return Me.getKey()
        End Function

        Private Function jimpl_TableMappingInterface_toVector_2() As BasicArrayList Implements TableMappingInterface.toVector
            Return Me.toVector()
        End Function

        Private Function jimpl_TableMappingInterface_toHashMap_3() As HashMap Implements TableMappingInterface.toHashMap
            Return Me.toHashMap()
        End Function
    End Class

End Namespace

