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

    Public Interface CpuInterface
        Overloads Function getProcessor() As String
        Overloads Function getVendorId() As String
        Overloads Function getCpuFamily() As String
        Overloads Function getModel() As String
        Overloads Function getModelName() As String
        Overloads Function getStepping() As String
        Overloads Function getCpuSpeed() As String
        Overloads Function getCacheSize() As String
        Overloads Function compareTo(ByVal cpuInterface_ As CpuInterface) As Boolean
    End Interface

End Namespace

