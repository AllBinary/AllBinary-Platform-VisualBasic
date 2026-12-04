' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2022 AllBinary 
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

    Public Class PlatformAssetManager
        Public Shared f_instance As PlatformAssetManager

        Shared Sub New()
            PlatformAssetManager.f_instance = New PlatformAssetManager()
        End Sub

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance() As PlatformAssetManager
        Return PlatformAssetManager.f_instance
        End Function
    

        Public Overridable Overloads Function getResourceAsStream(ByVal resource As String) As InputStream
        Dim resourceUtil_ As ResourceUtil = ResourceUtil.getInstance()
        Dim inputStream_ As InputStream = resourceUtil_.getResourceAsStream(resource)
        Return inputStream_
        End Function
    End Class

End Namespace

