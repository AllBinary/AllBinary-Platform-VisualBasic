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

    Public Class Memory

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInfo() As String
        Dim stringBuffer As StringMaker = New StringMaker()
        Dim maxUtilizedMemoryAvailable As Long = Runtime.getRuntime().maxMemory()
        Dim memoryUsed As Long = Runtime.getRuntime().totalMemory()
        stringBuffer.append("APK Memory: Available: ")
        stringBuffer.appendlong(maxUtilizedMemoryAvailable)
        stringBuffer.append("/")
        stringBuffer.appendlong(Runtime.getRuntime().maxMemory())
        stringBuffer.append(" Used: ")
        stringBuffer.appendlong(memoryUsed)
        stringBuffer.append(" Free: ")
        stringBuffer.appendlong(maxUtilizedMemoryAvailable - memoryUsed)
        stringBuffer.append("/")
        stringBuffer.appendlong(Runtime.getRuntime().maxMemory() - memoryUsed)
        Return JR.toString(stringBuffer)
        End Function
    End Class

End Namespace

