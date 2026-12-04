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

    Public Class PlatformTextureBaseFactory
        Public f_commonStrings As CommonStrings
        Public Shared f_NULL_PLATFORM_TEXTURE_BASE_FACTORY As PlatformTextureBaseFactory

        Shared Sub New()
            PlatformTextureBaseFactory.f_NULL_PLATFORM_TEXTURE_BASE_FACTORY = New PlatformTextureBaseFactory()
        End Sub

        Public Sub New()
            Me.jfields_PlatformTextureBaseFactory()
        End Sub

        Private Sub jfields_PlatformTextureBaseFactory()
            Me.f_commonStrings = CommonStrings.getInstance()
        End Sub
    

        Public Overridable Overloads Sub load(ByVal gl_ As GL10, ByVal target As Integer, ByVal level As Integer, ByVal image_ As Image, ByVal border As Integer, ByVal flip As Boolean)
        End Sub
    End Class

End Namespace

