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

    Public Class BasicAdvertisementWebsite
        Implements AdvertisementWebsiteInterface
        Public f_websiteId As String
    

        Public Sub New(ByVal websiteId As String)
        Me.f_websiteId = websiteId
        End Sub
    

        Public Overrides Function ToString() As String
        Return Me.f_websiteId
        End Function
    End Class

End Namespace

