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

    Public Class CpuInfo
        Public f_name As String
        Public Shared f_PROCESSOR As CpuInfo
        Public Shared f_VENDORID As CpuInfo
        Public Shared f_CPUFAMILY As CpuInfo
        Public Shared f_MODEL As CpuInfo
        Public Shared f_MODELNAME As CpuInfo
        Public Shared f_STEPPING As CpuInfo
        Public Shared f_CPUMHZ As CpuInfo
        Public Shared f_CACHESIZE As CpuInfo
        Public Shared f_FDIVBUG As CpuInfo
        Public Shared f_HLTBUG As CpuInfo
        Public Shared f_F00FBUG As CpuInfo
        Public Shared f_COMABUG As CpuInfo
        Public Shared f_FPU As CpuInfo
        Public Shared f_FPUEXCEPTION As CpuInfo
        Public Shared f_CPUIDLEVEL As CpuInfo
        Public Shared f_WP As CpuInfo
        Public Shared f_FLAGS As CpuInfo
        Public Shared f_BOGOMIPS As CpuInfo

        Shared Sub New()
            CpuInfo.f_PROCESSOR = New CpuInfo("processor")
            CpuInfo.f_VENDORID = New CpuInfo("vendor_id")
            CpuInfo.f_CPUFAMILY = New CpuInfo("cpu family")
            CpuInfo.f_MODEL = New CpuInfo("model")
            CpuInfo.f_MODELNAME = New CpuInfo("model name")
            CpuInfo.f_STEPPING = New CpuInfo("stepping")
            CpuInfo.f_CPUMHZ = New CpuInfo("cpu MHz")
            CpuInfo.f_CACHESIZE = New CpuInfo("cache size")
            CpuInfo.f_FDIVBUG = New CpuInfo("fdiv_bug")
            CpuInfo.f_HLTBUG = New CpuInfo("hlt_bug")
            CpuInfo.f_F00FBUG = New CpuInfo("f00f_bug")
            CpuInfo.f_COMABUG = New CpuInfo("coma_bug")
            CpuInfo.f_FPU = New CpuInfo("fpu")
            CpuInfo.f_FPUEXCEPTION = New CpuInfo("fpu_exception")
            CpuInfo.f_CPUIDLEVEL = New CpuInfo("cache size")
            CpuInfo.f_WP = New CpuInfo("yes")
            CpuInfo.f_FLAGS = New CpuInfo("flags")
            CpuInfo.f_BOGOMIPS = New CpuInfo("bogomips")
        End Sub
    

        Public Sub New(ByVal name As String)
        Me.f_name = name
        End Sub
    

        Public Overrides Function ToString() As String
        Return Me.f_name
        End Function
    End Class

End Namespace

