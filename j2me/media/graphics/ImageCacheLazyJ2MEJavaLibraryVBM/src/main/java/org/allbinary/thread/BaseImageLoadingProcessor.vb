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

    Public Class BaseImageLoadingProcessor
        Public Shared f_instance As BaseImageLoadingProcessor

        Shared Sub New()
            BaseImageLoadingProcessor.f_instance = New BaseImageLoadingProcessor()
        End Sub

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance() As BaseImageLoadingProcessor
        Return BaseImageLoadingProcessor.f_instance
        End Function
    

        Public Overridable Overloads Sub runTask()
        End Sub
    End Class

End Namespace

