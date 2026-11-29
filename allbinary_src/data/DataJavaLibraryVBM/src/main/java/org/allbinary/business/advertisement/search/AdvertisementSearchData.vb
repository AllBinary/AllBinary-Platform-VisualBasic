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

    Public Class AdvertisementSearchData
        Public f_TITLE As String
        Public f_PRICE As String
        Public f_RELEVANCY As String
        Public f_POPULARITY As String
        Public Shared f_instance As AdvertisementSearchData

        Shared Sub New()
            AdvertisementSearchData.f_instance = New AdvertisementSearchData()
        End Sub

        Private Sub jfields_AdvertisementSearchData()
            Me.f_TITLE = "AFFILIATE_TITLE"
            Me.f_PRICE = "AFFILIATE_PRICE"
            Me.f_RELEVANCY = "AFFILIATE_RELEVANCY"
            Me.f_POPULARITY = "AFFILIATE_POPULARITY"
        End Sub
    

        Public Shared Overloads Function getInstance() As AdvertisementSearchData
        Return AdvertisementSearchData.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_AdvertisementSearchData()
        End Sub
    End Class

End Namespace

