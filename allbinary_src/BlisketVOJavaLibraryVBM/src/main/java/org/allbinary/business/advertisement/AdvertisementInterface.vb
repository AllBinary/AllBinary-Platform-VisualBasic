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

    Public Interface AdvertisementInterface
        Overloads Function getArtist() As String
        Overloads Function getArtistLink() As String
        Overloads Function getTitle() As String
        Overloads Function getDateAdded() As String
        Overloads Function getDirectory() As String
        Overloads Function getFramedLink() As String
        Overloads Function getListPrice() As Money
        Overloads Function getOurPrice() As Money
        Overloads Function getRank() As Integer
        Overloads Function getImage() As AdvertisementImageInterface
        Overloads Function getProduct() As AdvertisementProductInterface
        Overloads Function getThumbnail() As AdvertisementThumbnailInterface
        Overloads Function getDisplayInBrowserContraintsInterface() As DisplayInBrowserContraintsInterface
        Overloads Sub setArtist(ByVal artist As String)
        Overloads Sub setArtistLink(ByVal artistLink As String)
        Overloads Sub setTitle(ByVal title As String)
        Overloads Sub setDateAdded(ByVal dateAdded As String)
        Overloads Sub setDirectory(ByVal directory As String)
        Overloads Sub setFramedLink(ByVal framedLink As String)
        Overloads Sub setRank(ByVal rank As Integer)
        Overloads Sub setImage(ByVal AdvertisementImageInterface_ As AdvertisementImageInterface)
        Overloads Sub setProduct(ByVal AdvertisementProductInterface_ As AdvertisementProductInterface)
        Overloads Sub setThumbnail(ByVal AdvertisementThumbnailInterface_ As AdvertisementThumbnailInterface)
    End Interface

End Namespace

