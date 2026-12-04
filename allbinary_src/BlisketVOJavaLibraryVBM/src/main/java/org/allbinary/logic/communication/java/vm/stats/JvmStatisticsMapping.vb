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

    Public Class JvmStatisticsMapping
        Inherits JvmStatistics
        Implements TableMappingInterface
    

        Public Sub New()
            MyBase.New()
        
        End Sub
    

        Public Overridable Overloads Function toHashMap() As HashMap
        Dim hashMap As HashMap = StdUtil.getInstance().createHashMap()
        hashMap.put(JvmStatisticsData.f_FREE_MEMORY_BYTES, Me.getFreeMemoryBytesString())
        hashMap.put(JvmStatisticsData.f_FREE_MEMORY_KILOBYTES, Me.getFreeMemoryKilobytesString())
        hashMap.put(JvmStatisticsData.f_FREE_MEMORY_MEGABYTES, Me.getFreeMemoryMegabytesString())
        hashMap.put(JvmStatisticsData.f_MAX_MEMORY_BYTES, Me.getMaxMemoryBytesString())
        hashMap.put(JvmStatisticsData.f_MAX_MEMORY_KILOBYTES, Me.getMaxMemoryKilobytesString())
        hashMap.put(JvmStatisticsData.f_MAX_MEMORY_MEGABYTES, Me.getMaxMemoryMegabytesString())
        hashMap.put(JvmStatisticsData.f_NUMBER_OF_THREADS, Me.getNumberOfThreadsString())
        hashMap.put(JvmStatisticsData.f_TOTAL_MEMORY_BYTES, Me.getTotalMemoryBytesString())
        hashMap.put(JvmStatisticsData.f_TOTAL_MEMORY_KILOBYTES, Me.getTotalMemoryKilobytesString())
        hashMap.put(JvmStatisticsData.f_TOTAL_MEMORY_MEGABYTES, Me.getTotalMemoryMegabytesString())
        Return hashMap
        End Function
    

        Public Overridable Overloads Function getKey() As Object
        Return JvmStatisticsData.f_NAME
        End Function
    

        Public Overridable Overloads Function toVector() As BasicArrayList
        Dim vector_ As BasicArrayList = New BasicArrayListD()
        vector_.add(Me.getFreeMemoryBytesString())
        vector_.add(Me.getFreeMemoryKilobytesString())
        vector_.add(Me.getFreeMemoryMegabytesString())
        vector_.add(Me.getMaxMemoryBytesString())
        vector_.add(Me.getMaxMemoryKilobytesString())
        vector_.add(Me.getMaxMemoryMegabytesString())
        vector_.add(Me.getNumberOfThreadsString())
        vector_.add(Me.getTotalMemoryBytesString())
        vector_.add(Me.getTotalMemoryKilobytesString())
        vector_.add(Me.getTotalMemoryMegabytesString())
        Return vector_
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

