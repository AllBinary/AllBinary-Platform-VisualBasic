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

    Public Class FtpConfigurationMapping
        Implements TableMappingInterface
        Public f_ftpConfigurationInterface As FtpConfigurationInterface
    

        Public Sub New(ByVal ftpConfigurationInterface As FtpConfigurationInterface)
        Me.f_ftpConfigurationInterface = ftpConfigurationInterface
        End Sub
    

        Public Overridable Overloads Function toHashMap() As HashMap
        Dim hashMap As HashMap = StdUtil.getInstance().createHashMap()
        hashMap.put(FtpConfigurationData.f_SERVER, Me.f_ftpConfigurationInterface.getServer())
        hashMap.put(FtpConfigurationData.f_USERNAME, Me.f_ftpConfigurationInterface.getUserName())
        hashMap.put(FtpConfigurationData.f_PASSWORD, Me.f_ftpConfigurationInterface.getPassword())
        hashMap.put(FtpConfigurationData.f_PATH, Me.f_ftpConfigurationInterface.getPath())
        Return hashMap
        End Function
    

        Public Overridable Overloads Function getKey() As Object
        Return FtpConfigurationData.f_NAME
        End Function
    

        Public Overridable Overloads Function toVector() As BasicArrayList
        Dim vector As BasicArrayList = New BasicArrayListD()
        vector.add(Me.f_ftpConfigurationInterface.getServer())
        vector.add(Me.f_ftpConfigurationInterface.getUserName())
        vector.add(Me.f_ftpConfigurationInterface.getPassword())
        vector.add(Me.f_ftpConfigurationInterface.getPath())
        Return vector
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

