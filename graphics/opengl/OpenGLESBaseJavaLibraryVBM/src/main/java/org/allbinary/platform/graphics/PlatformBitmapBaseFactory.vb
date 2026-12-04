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

    Public Class PlatformBitmapBaseFactory
        Public Shared f_NULL_PLATFORM_BITMAP_BASE_FACTORY As PlatformBitmapBaseFactory

        Shared Sub New()
            PlatformBitmapBaseFactory.f_NULL_PLATFORM_BITMAP_BASE_FACTORY = New PlatformBitmapBaseFactory()
        End Sub

        Public Sub New()
        End Sub
    

        Public Overridable Overloads Function createBitmap(ByVal image_ As Image) As PlatformBitmapBase
        Return PlatformBitmapBase.f_NULL_PLATFORM_BITMAP_BASE
        End Function
    End Class

End Namespace

