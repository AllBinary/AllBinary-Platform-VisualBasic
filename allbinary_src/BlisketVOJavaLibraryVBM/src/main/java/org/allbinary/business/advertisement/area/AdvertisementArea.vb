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

    Public Class AdvertisementArea
        Implements AdvertisementAreaInterface
        Public f_name As String
        Public f_storeName As String
        Public f_description As String
        Public f_advertisementAreaConstraintsInterface As AdvertisementAreaConstraintsInterface
        Public f_campaign As String
    

        Public Sub New(ByVal hashMap As HashMap)
        Me.f_name = CType(hashMap.[get](AdvertisementAreaData.getInstance().f_NAME), String)
        Me.f_storeName = CType(hashMap.[get](StoreFrontData.getInstance().f_NAME), String)
        Me.f_description = CType(hashMap.[get](AdvertisementAreaData.getInstance().f_DESCRIPTION), String)
        Dim constraintsDomString As String = CType(hashMap.[get](AdvertisementAreaData.getInstance().f_CONSTRAINTS), String)
        Dim document_ As Document = DomDocumentHelper.create(constraintsDomString)
        Me.f_advertisementAreaConstraintsInterface = New AdvertisementAreaConstraints(document_)
        Me.f_campaign = CType(hashMap.[get](AdvertisementCampaignData.getInstance().f_NAME), String)
        End Sub
    

        Public Overridable Overloads Function getName() As String
        Return Me.f_name
        End Function
    

        Public Overridable Overloads Function getStoreName() As String
        Return Me.f_storeName
        End Function
    

        Public Overridable Overloads Function getDescription() As String
        Return Me.f_description
        End Function
    

        Public Overridable Overloads Function getConstraints() As AdvertisementAreaConstraintsInterface
        Return Me.f_advertisementAreaConstraintsInterface
        End Function
    

        Public Overridable Overloads Function getCampaign() As String
        Return Me.f_campaign
        End Function
    

        Public Overridable Overloads Sub setName(ByVal name As String)
        Me.f_name = name
        End Sub
    

        Public Overridable Overloads Sub setStoreName(ByVal storeName As String)
        Me.f_storeName = storeName
        End Sub
    

        Public Overridable Overloads Sub setDescription(ByVal description As String)
        Me.f_description = description
        End Sub
    

        Public Overridable Overloads Sub setConstraints(ByVal advertisementConstraintsInterface As AdvertisementAreaConstraintsInterface)
        Me.f_advertisementAreaConstraintsInterface = Me.f_advertisementAreaConstraintsInterface
        End Sub
    

        Public Overridable Overloads Sub setCampaign(ByVal campaign As String)
        Me.f_campaign = campaign
        End Sub

        Private Function jimpl_AdvertisementAreaInterface_getName_1() As String Implements AdvertisementAreaInterface.getName
            Return Me.getName()
        End Function

        Private Function jimpl_AdvertisementAreaInterface_getStoreName_2() As String Implements AdvertisementAreaInterface.getStoreName
            Return Me.getStoreName()
        End Function

        Private Function jimpl_AdvertisementAreaInterface_getDescription_3() As String Implements AdvertisementAreaInterface.getDescription
            Return Me.getDescription()
        End Function

        Private Function jimpl_AdvertisementAreaInterface_getConstraints_4() As AdvertisementAreaConstraintsInterface Implements AdvertisementAreaInterface.getConstraints
            Return Me.getConstraints()
        End Function

        Private Function jimpl_AdvertisementAreaInterface_getCampaign_5() As String Implements AdvertisementAreaInterface.getCampaign
            Return Me.getCampaign()
        End Function

        Private Sub jimpl_AdvertisementAreaInterface_setName_6(ByVal jp0 As String) Implements AdvertisementAreaInterface.setName
            Me.setName(jp0)
        End Sub

        Private Sub jimpl_AdvertisementAreaInterface_setStoreName_7(ByVal jp0 As String) Implements AdvertisementAreaInterface.setStoreName
            Me.setStoreName(jp0)
        End Sub

        Private Sub jimpl_AdvertisementAreaInterface_setDescription_8(ByVal jp0 As String) Implements AdvertisementAreaInterface.setDescription
            Me.setDescription(jp0)
        End Sub

        Private Sub jimpl_AdvertisementAreaInterface_setConstraints_9(ByVal jp0 As AdvertisementAreaConstraintsInterface) Implements AdvertisementAreaInterface.setConstraints
            Me.setConstraints(jp0)
        End Sub

        Private Sub jimpl_AdvertisementAreaInterface_setCampaign_10(ByVal jp0 As String) Implements AdvertisementAreaInterface.setCampaign
            Me.setCampaign(jp0)
        End Sub
    End Class

End Namespace

