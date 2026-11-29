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

    Public Class AdvertisementCampaignData
        Public f_NAME As String
        Public f_DESCRIPTION As String
        Public f_CONFIG As String
        Public Shared f_instance As AdvertisementCampaignData

        Shared Sub New()
            AdvertisementCampaignData.f_instance = New AdvertisementCampaignData()
        End Sub

        Private Sub jfields_AdvertisementCampaignData()
            Me.f_NAME = "ADVERTISEMENTCAMPAIGN_NAME"
            Me.f_DESCRIPTION = "ADVERTISEMENTCAMPAIGN_DESCRIPTION"
            Me.f_CONFIG = "ADVERTISEMENTCAMPAIGN_CONFIG"
        End Sub
    

        Public Shared Overloads Function getInstance() As AdvertisementCampaignData
        Return AdvertisementCampaignData.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_AdvertisementCampaignData()
        End Sub
    End Class

End Namespace

