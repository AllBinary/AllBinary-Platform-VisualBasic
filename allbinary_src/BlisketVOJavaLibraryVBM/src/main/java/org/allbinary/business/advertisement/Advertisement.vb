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

    Public Class Advertisement
        Implements AdvertisementInterface
        Public f_artist As String
        Public f_artistLink As String
        Public f_title As String
        Public f_dateAdded As String
        Public f_directory As String
        Public f_framedLink As String
        Public f_rank As Integer
        Public f_listPrice As Money
        Public f_ourPrice As Money
        Public f_image As AdvertisementImageInterface
        Public f_product As AdvertisementProductInterface
        Public f_thumbnail As AdvertisementThumbnailInterface
        Public f_displayInBrowserContraintsInterface As DisplayInBrowserContraintsInterface
    

        Public Sub New()
        Me.f_displayInBrowserContraintsInterface = Nothing
        End Sub
    

        Public Overridable Overloads Function getArtist() As String
        Return Me.f_artist
        End Function
    

        Public Overridable Overloads Sub setArtist(ByVal artist As String)
        Me.f_artist = artist
        End Sub
    

        Public Overridable Overloads Function getArtistLink() As String
        Return Me.f_artistLink
        End Function
    

        Public Overridable Overloads Sub setArtistLink(ByVal artistLink As String)
        Me.f_artistLink = artistLink
        End Sub
    

        Public Overridable Overloads Function getTitle() As String
        Return Me.f_title
        End Function
    

        Public Overridable Overloads Sub setTitle(ByVal title As String)
        Me.f_title = title
        End Sub
    

        Public Overridable Overloads Function getDateAdded() As String
        Return Me.f_dateAdded
        End Function
    

        Public Overridable Overloads Sub setDateAdded(ByVal dateAdded As String)
        Me.f_dateAdded = dateAdded
        End Sub
    

        Public Overridable Overloads Function getDirectory() As String
        Return Me.f_directory
        End Function
    

        Public Overridable Overloads Sub setDirectory(ByVal directory As String)
        Me.f_directory = directory
        End Sub
    

        Public Overridable Overloads Function getFramedLink() As String
        Return Me.f_framedLink
        End Function
    

        Public Overridable Overloads Sub setFramedLink(ByVal framedLink As String)
        Me.f_framedLink = framedLink
        End Sub
    

        Public Overridable Overloads Function getListPrice() As Money
        Return Me.f_listPrice
        End Function
    

        Public Overridable Overloads Sub setListPrice(ByVal listPrice As Money)
        Me.f_listPrice = listPrice
        End Sub
    

        Public Overridable Overloads Function getOurPrice() As Money
        Return Me.f_ourPrice
        End Function
    

        Public Overridable Overloads Sub setOurPrice(ByVal ourPrice As Money)
        Me.f_ourPrice = ourPrice
        End Sub
    

        Public Overridable Overloads Function getRank() As Integer
        Return Me.f_rank
        End Function
    

        Public Overridable Overloads Sub setRank(ByVal rank As Integer)
        Me.f_rank = rank
        End Sub
    

        Public Overridable Overloads Function getImage() As AdvertisementImageInterface
        Return Me.f_image
        End Function
    

        Public Overridable Overloads Sub setImage(ByVal image As AdvertisementImageInterface)
        Me.f_image = image
        End Sub
    

        Public Overridable Overloads Function getProduct() As AdvertisementProductInterface
        Return Me.f_product
        End Function
    

        Public Overridable Overloads Sub setProduct(ByVal product As AdvertisementProductInterface)
        Me.f_product = product
        End Sub
    

        Public Overridable Overloads Function getThumbnail() As AdvertisementThumbnailInterface
        Return Me.f_thumbnail
        End Function
    

        Public Overridable Overloads Sub setThumbnail(ByVal thumbnail As AdvertisementThumbnailInterface)
        Me.f_thumbnail = thumbnail
        End Sub
    

        Public Overridable Overloads Function getDisplayInBrowserContraintsInterface() As DisplayInBrowserContraintsInterface
        Return Me.f_displayInBrowserContraintsInterface
        End Function

        Private Function jimpl_AdvertisementInterface_getArtist_1() As String Implements AdvertisementInterface.getArtist
            Return Me.getArtist()
        End Function

        Private Function jimpl_AdvertisementInterface_getArtistLink_2() As String Implements AdvertisementInterface.getArtistLink
            Return Me.getArtistLink()
        End Function

        Private Function jimpl_AdvertisementInterface_getTitle_3() As String Implements AdvertisementInterface.getTitle
            Return Me.getTitle()
        End Function

        Private Function jimpl_AdvertisementInterface_getDateAdded_4() As String Implements AdvertisementInterface.getDateAdded
            Return Me.getDateAdded()
        End Function

        Private Function jimpl_AdvertisementInterface_getDirectory_5() As String Implements AdvertisementInterface.getDirectory
            Return Me.getDirectory()
        End Function

        Private Function jimpl_AdvertisementInterface_getFramedLink_6() As String Implements AdvertisementInterface.getFramedLink
            Return Me.getFramedLink()
        End Function

        Private Function jimpl_AdvertisementInterface_getListPrice_7() As Money Implements AdvertisementInterface.getListPrice
            Return Me.getListPrice()
        End Function

        Private Function jimpl_AdvertisementInterface_getOurPrice_8() As Money Implements AdvertisementInterface.getOurPrice
            Return Me.getOurPrice()
        End Function

        Private Function jimpl_AdvertisementInterface_getRank_9() As Integer Implements AdvertisementInterface.getRank
            Return Me.getRank()
        End Function

        Private Function jimpl_AdvertisementInterface_getImage_10() As AdvertisementImageInterface Implements AdvertisementInterface.getImage
            Return Me.getImage()
        End Function

        Private Function jimpl_AdvertisementInterface_getProduct_11() As AdvertisementProductInterface Implements AdvertisementInterface.getProduct
            Return Me.getProduct()
        End Function

        Private Function jimpl_AdvertisementInterface_getThumbnail_12() As AdvertisementThumbnailInterface Implements AdvertisementInterface.getThumbnail
            Return Me.getThumbnail()
        End Function

        Private Function jimpl_AdvertisementInterface_getDisplayInBrowserContraintsInterface_13() As DisplayInBrowserContraintsInterface Implements AdvertisementInterface.getDisplayInBrowserContraintsInterface
            Return Me.getDisplayInBrowserContraintsInterface()
        End Function

        Private Sub jimpl_AdvertisementInterface_setArtist_14(ByVal jp0 As String) Implements AdvertisementInterface.setArtist
            Me.setArtist(jp0)
        End Sub

        Private Sub jimpl_AdvertisementInterface_setArtistLink_15(ByVal jp0 As String) Implements AdvertisementInterface.setArtistLink
            Me.setArtistLink(jp0)
        End Sub

        Private Sub jimpl_AdvertisementInterface_setTitle_16(ByVal jp0 As String) Implements AdvertisementInterface.setTitle
            Me.setTitle(jp0)
        End Sub

        Private Sub jimpl_AdvertisementInterface_setDateAdded_17(ByVal jp0 As String) Implements AdvertisementInterface.setDateAdded
            Me.setDateAdded(jp0)
        End Sub

        Private Sub jimpl_AdvertisementInterface_setDirectory_18(ByVal jp0 As String) Implements AdvertisementInterface.setDirectory
            Me.setDirectory(jp0)
        End Sub

        Private Sub jimpl_AdvertisementInterface_setFramedLink_19(ByVal jp0 As String) Implements AdvertisementInterface.setFramedLink
            Me.setFramedLink(jp0)
        End Sub

        Private Sub jimpl_AdvertisementInterface_setRank_20(ByVal jp0 As Integer) Implements AdvertisementInterface.setRank
            Me.setRank(jp0)
        End Sub

        Private Sub jimpl_AdvertisementInterface_setImage_21(ByVal jp0 As AdvertisementImageInterface) Implements AdvertisementInterface.setImage
            Me.setImage(jp0)
        End Sub

        Private Sub jimpl_AdvertisementInterface_setProduct_22(ByVal jp0 As AdvertisementProductInterface) Implements AdvertisementInterface.setProduct
            Me.setProduct(jp0)
        End Sub

        Private Sub jimpl_AdvertisementInterface_setThumbnail_23(ByVal jp0 As AdvertisementThumbnailInterface) Implements AdvertisementInterface.setThumbnail
            Me.setThumbnail(jp0)
        End Sub
    End Class

End Namespace

