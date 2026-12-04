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

    Public Class AdvertisementCampaign
        Implements AdvertisementCampaignInterface
        Public f_hashMap As HashMap
    

        Public Sub New(ByVal hashMap As HashMap)
        Me.f_hashMap = hashMap
        End Sub
    

        Public Overridable Overloads Function getComponent() As Object
        Return Nothing
        End Function
    

        Public Overridable Overloads Function getName() As String
        Return CType(Me.f_hashMap.[get](AdvertisementCampaignData.getInstance().f_NAME), String)
        End Function
    

        Public Overridable Overloads Sub setComponentName(ByVal name As String)
        Me.f_hashMap.put(DynamicObjectData.f_NAME, name)
        End Sub
    

        Public Overridable Overloads Sub setName(ByVal name As String)
        Me.f_hashMap.put(AdvertisementCampaignData.getInstance().f_NAME, name)
        End Sub
    

        Public Overridable Overloads Function search(ByVal advertisementSearchInterface_ As AdvertisementSearchInterface) As AdvertisementsInterface
        Return Nothing
        End Function

        Private Function jimpl_AdvertisementCampaignInterface_getName_1() As String Implements AdvertisementCampaignInterface.getName
            Return Me.getName()
        End Function

        Private Function jimpl_AdvertisementCampaignInterface_getComponent_2() As Object Implements AdvertisementCampaignInterface.getComponent
            Return Me.getComponent()
        End Function

        Private Sub jimpl_AdvertisementCampaignInterface_setName_3(ByVal jp0 As String) Implements AdvertisementCampaignInterface.setName
            Me.setName(jp0)
        End Sub

        Private Sub jimpl_AdvertisementCampaignInterface_setComponentName_4(ByVal jp0 As String) Implements AdvertisementCampaignInterface.setComponentName
            Me.setComponentName(jp0)
        End Sub

        Private Function jimpl_AdvertisementCampaignInterface_search_5(ByVal jp0 As AdvertisementSearchInterface) As AdvertisementsInterface Implements AdvertisementCampaignInterface.search
            Return Me.search(jp0)
        End Function
    End Class

End Namespace

