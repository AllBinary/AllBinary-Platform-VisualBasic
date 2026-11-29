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

    Public Class FileExtensionData
        Public f_DOT_JAVA_SOURCE As String
        Public f_JAVA_SOURCE As String
        Public Shared f_instance As FileExtensionData

        Shared Sub New()
            FileExtensionData.f_instance = New FileExtensionData()
        End Sub

        Private Sub jfields_FileExtensionData()
            Me.f_DOT_JAVA_SOURCE = ".java"
            Me.f_JAVA_SOURCE = "java"
        End Sub
    

        Public Shared Overloads Function getInstance() As FileExtensionData
        Return FileExtensionData.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_FileExtensionData()
        End Sub
    End Class

End Namespace

