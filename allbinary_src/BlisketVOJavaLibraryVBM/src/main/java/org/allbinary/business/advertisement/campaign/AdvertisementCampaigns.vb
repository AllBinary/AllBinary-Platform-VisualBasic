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

    Public Class AdvertisementCampaigns
        Implements AdvertisementCampaignsInterface
        Public f_advertisementsVector As BasicArrayList
    

        Public Sub New(ByVal vector As BasicArrayList)
        Me.f_advertisementsVector = Me.f_advertisementsVector
        End Sub
    

        Public Overridable Overloads Sub add(ByVal advertisementInterface_ As AdvertisementInterface)
        Me.f_advertisementsVector.add(advertisementInterface_)
        End Sub
    

        Public Overridable Overloads Function [get](ByVal index As Integer) As AdvertisementInterface
        Return CType(Me.f_advertisementsVector.[get](index), AdvertisementInterface)
        End Function
    

        Public Overridable Overloads Function size() As Integer
        Return Me.f_advertisementsVector.size()
        End Function
    

        Public Overridable Overloads Function isEnabled() As Boolean
        Return True
        End Function
    

        Public Overridable Overloads Function search(ByVal advertisementSearchInterface_ As AdvertisementSearchInterface) As AdvertisementsInterface
        Return Nothing
        End Function

        Private Sub jimpl_AdvertisementCampaignsInterface_add_1(ByVal jp0 As AdvertisementInterface) Implements AdvertisementCampaignsInterface.add
            Me.add(jp0)
        End Sub

        Private Function jimpl_AdvertisementCampaignsInterface_get_2(ByVal jp0 As Integer) As AdvertisementInterface Implements AdvertisementCampaignsInterface.[get]
            Return Me.[get](jp0)
        End Function

        Private Function jimpl_AdvertisementCampaignsInterface_size_3() As Integer Implements AdvertisementCampaignsInterface.size
            Return Me.size()
        End Function

        Private Function jimpl_AdvertisementCampaignsInterface_isEnabled_4() As Boolean Implements AdvertisementCampaignsInterface.isEnabled
            Return Me.isEnabled()
        End Function
    End Class

End Namespace

