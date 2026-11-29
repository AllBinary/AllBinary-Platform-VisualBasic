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

    Public Class JvmStatistics
        Public f_runtime As Runtime
    

        Public Sub New()
        Me.f_runtime = Runtime.getRuntime()
        End Sub
    

        Public Overridable Overloads Function getFreeMemoryBytes() As Long
        Return Me.f_runtime.freeMemory()
        End Function
    

        Public Overridable Overloads Function getFreeMemoryKilobytes() As Long
        Return Me.getFreeMemoryBytes() \ 1024
        End Function
    

        Public Overridable Overloads Function getFreeMemoryMegabytes() As Long
        Return Me.getFreeMemoryKilobytes() \ 1024
        End Function
    

        Public Overridable Overloads Function getMaxMemoryBytes() As Long
        Return Me.f_runtime.maxMemory()
        End Function
    

        Public Overridable Overloads Function getMaxMemoryKilobytes() As Long
        Return Me.getMaxMemoryBytes() \ 1024
        End Function
    

        Public Overridable Overloads Function getMaxMemoryMegabytes() As Long
        Return Me.getMaxMemoryKilobytes() \ 1024
        End Function
    

        Public Overridable Overloads Function getTotalMemoryBytes() As Long
        Return Me.f_runtime.totalMemory()
        End Function
    

        Public Overridable Overloads Function getTotalMemoryKilobytes() As Long
        Return Me.getTotalMemoryBytes() \ 1024
        End Function
    

        Public Overridable Overloads Function getTotalMemoryMegabytes() As Long
        Return Me.getTotalMemoryKilobytes() \ 1024
        End Function
    

        Public Overridable Overloads Function getFreeMemoryBytesLong() As Object
        Return JR.boxLong(Me.getFreeMemoryBytes())
        End Function
    

        Public Overridable Overloads Function getFreeMemoryKilobytesLong() As Object
        Return JR.boxLong(Me.getFreeMemoryKilobytes())
        End Function
    

        Public Overridable Overloads Function getFreeMemoryMegabytesLong() As Object
        Return JR.boxLong(Me.getFreeMemoryMegabytes())
        End Function
    

        Public Overridable Overloads Function getMaxMemoryBytesLong() As Object
        Return JR.boxLong(Me.getMaxMemoryBytes())
        End Function
    

        Public Overridable Overloads Function getMaxMemoryKilobytesLong() As Object
        Return JR.boxLong(Me.getMaxMemoryKilobytes())
        End Function
    

        Public Overridable Overloads Function getMaxMemoryMegabytesLong() As Object
        Return JR.boxLong(Me.getMaxMemoryMegabytes())
        End Function
    

        Public Overridable Overloads Function getTotalMemoryBytesLong() As Object
        Return JR.boxLong(Me.getTotalMemoryBytes())
        End Function
    

        Public Overridable Overloads Function getTotalMemoryKilobytesLong() As Object
        Return JR.boxLong(Me.getTotalMemoryKilobytes())
        End Function
    

        Public Overridable Overloads Function getTotalMemoryMegabytesLong() As Object
        Return JR.boxLong(Me.getTotalMemoryMegabytes())
        End Function
    

        Public Overridable Overloads Function getFreeMemoryBytesString() As String
        Return JR.toString(Me.getFreeMemoryBytesLong())
        End Function
    

        Public Overridable Overloads Function getFreeMemoryKilobytesString() As String
        Return JR.toString(Me.getFreeMemoryKilobytesLong())
        End Function
    

        Public Overridable Overloads Function getFreeMemoryMegabytesString() As String
        Return JR.toString(Me.getFreeMemoryMegabytesLong())
        End Function
    

        Public Overridable Overloads Function getMaxMemoryBytesString() As String
        Return JR.toString(Me.getMaxMemoryBytesLong())
        End Function
    

        Public Overridable Overloads Function getMaxMemoryKilobytesString() As String
        Return JR.toString(Me.getMaxMemoryKilobytesLong())
        End Function
    

        Public Overridable Overloads Function getMaxMemoryMegabytesString() As String
        Return JR.toString(Me.getMaxMemoryMegabytesLong())
        End Function
    

        Public Overridable Overloads Function getTotalMemoryBytesString() As String
        Return JR.toString(Me.getTotalMemoryBytesLong())
        End Function
    

        Public Overridable Overloads Function getTotalMemoryKilobytesString() As String
        Return JR.toString(Me.getTotalMemoryKilobytesLong())
        End Function
    

        Public Overridable Overloads Function getTotalMemoryMegabytesString() As String
        Return JR.toString(Me.getTotalMemoryMegabytesLong())
        End Function
    

        Public Overridable Overloads Function getNumberOfThreads() As Long
        Return Thread.activeCount()
        End Function
    

        Public Overridable Overloads Function getNumberOfThreadsLong() As Object
        Return JR.boxLong(Me.getNumberOfThreads())
        End Function
    

        Public Overridable Overloads Function getNumberOfThreadsString() As String
        Return JR.toString(Me.getNumberOfThreadsLong())
        End Function
    

        Public Overridable Overloads Sub collectGarbage()
        Me.f_runtime.gc()
        End Sub
    End Class

End Namespace

