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

    Public Class JvmStatisticsData
        Public Const f_JVM_STATISTICS As String = "JVM_STATISTICS_"
        Public Shared f_NAME As String
        Public Shared f_TOTAL_MEMORY_BYTES As String
        Public Shared f_TOTAL_MEMORY_KILOBYTES As String
        Public Shared f_TOTAL_MEMORY_MEGABYTES As String
        Public Shared f_FREE_MEMORY_BYTES As String
        Public Shared f_FREE_MEMORY_KILOBYTES As String
        Public Shared f_FREE_MEMORY_MEGABYTES As String
        Public Shared f_MAX_MEMORY_BYTES As String
        Public Shared f_MAX_MEMORY_KILOBYTES As String
        Public Shared f_MAX_MEMORY_MEGABYTES As String
        Public Shared f_NUMBER_OF_THREADS As String

        Shared Sub New()
            JvmStatisticsData.f_NAME = JR.str(JvmStatisticsData.f_JVM_STATISTICS) & "NAME"
            JvmStatisticsData.f_TOTAL_MEMORY_BYTES = JR.str(JvmStatisticsData.f_JVM_STATISTICS) & "TOTAL_MEMORY_BYTES"
            JvmStatisticsData.f_TOTAL_MEMORY_KILOBYTES = JR.str(JvmStatisticsData.f_JVM_STATISTICS) & "TOTAL_MEMORY_KILOBYTES"
            JvmStatisticsData.f_TOTAL_MEMORY_MEGABYTES = JR.str(JvmStatisticsData.f_JVM_STATISTICS) & "TOTAL_MEMORY_MEGABYTES"
            JvmStatisticsData.f_FREE_MEMORY_BYTES = JR.str(JvmStatisticsData.f_JVM_STATISTICS) & "FREE_MEMORY_BYTES"
            JvmStatisticsData.f_FREE_MEMORY_KILOBYTES = JR.str(JvmStatisticsData.f_JVM_STATISTICS) & "FREE_MEMORY_KILOBYTES"
            JvmStatisticsData.f_FREE_MEMORY_MEGABYTES = JR.str(JvmStatisticsData.f_JVM_STATISTICS) & "FREE_MEMORY_MEGABYTES"
            JvmStatisticsData.f_MAX_MEMORY_BYTES = JR.str(JvmStatisticsData.f_JVM_STATISTICS) & "MAX_MEMORY_BYTES"
            JvmStatisticsData.f_MAX_MEMORY_KILOBYTES = JR.str(JvmStatisticsData.f_JVM_STATISTICS) & "MAX_MEMORY_KILOBYTES"
            JvmStatisticsData.f_MAX_MEMORY_MEGABYTES = JR.str(JvmStatisticsData.f_JVM_STATISTICS) & "MAX_MEMORY_MEGABYTES"
            JvmStatisticsData.f_NUMBER_OF_THREADS = JR.str(JvmStatisticsData.f_JVM_STATISTICS) & "NUMBER_OF_THREADS"
        End Sub
    

        Public Sub New()
            MyBase.New()
        
        End Sub
    End Class

End Namespace

