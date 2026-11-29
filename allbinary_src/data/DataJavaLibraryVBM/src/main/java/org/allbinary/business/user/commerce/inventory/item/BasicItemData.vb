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

    Public Class BasicItemData
        Public f_ITEM As String
        Public f_TOTAL As String
        Public f_ID As String
        Public f_NUMBER As String
        Public f_INBASKETS As String
        Public f_WEIGHT As String
        Public f_NEWORUSED As String
        Public f_SUMMARY As String
        Public f_DISTRIBUTOR As String
        Public f_IDUSEDBYDISTRIBUTOR As String
        Public f_PRODUCEDBY As String
        Public f_PRODUCTIONDATE As String
        Public f_STARTPRODUCTIONDATE As String
        Public f_DESCRIPTION As String
        Public f_KEYWORDS As String
        Public f_CATEGORY As String
        Public f_TYPE As String
        Public f_IMAGE As String
        Public f_SMALLIMAGE As String
        Public f_MEDIUMIMAGE As String
        Public f_LARGEIMAGE As String
        Public f_PRICE As String
        Public f_COMMENT As String
        Public f_CUSTOMS As String
        Public f_DOWNLOADS As String
        Public f_GROUPS As String
        Public f_OPTIONS As String
        Public f_PERMISSIONS As String
        Public f_SPECIALS As String
        Public Shared f_instance As BasicItemData

        Shared Sub New()
            BasicItemData.f_instance = New BasicItemData()
        End Sub

        Public Sub New()
            Me.jfields_BasicItemData()
        End Sub

        Private Sub jfields_BasicItemData()
            Me.f_ITEM = "BASICITEM"
            Me.f_TOTAL = "BASICITEM_TOTAL"
            Me.f_ID = "BASICITEM_ID"
            Me.f_NUMBER = "BASICITEM_NUMBER"
            Me.f_INBASKETS = "BASICITEM_IN_BASKETS"
            Me.f_WEIGHT = "BASICITEM_WEIGHT"
            Me.f_NEWORUSED = "BASICITEM_NEW_OR_USED"
            Me.f_SUMMARY = "BASICITEM_SUMMARY"
            Me.f_DISTRIBUTOR = "BASICITEM_DISTRIBUTOR"
            Me.f_IDUSEDBYDISTRIBUTOR = "BASICITEM_IDUSEDBYDISTRIBUTOR"
            Me.f_PRODUCEDBY = "BASICITEM_PRODUCEDBY"
            Me.f_PRODUCTIONDATE = "BASICITEM_PRODUCTIONDATE"
            Me.f_STARTPRODUCTIONDATE = "BASICITEM_STARTPRODUCTIONDATE"
            Me.f_DESCRIPTION = "BASICITEM_DESCRIPTION"
            Me.f_KEYWORDS = "BASICITEM_KEYWORDS"
            Me.f_CATEGORY = "BASICITEM_CATEGORY"
            Me.f_TYPE = "BASICITEM_TYPE"
            Me.f_IMAGE = "BASICITEM_IMG"
            Me.f_SMALLIMAGE = "BASICITEM_SMALL_IMG"
            Me.f_MEDIUMIMAGE = "BASICITEM_MEDIUM_IMG"
            Me.f_LARGEIMAGE = "BASICITEM_LARGE_IMG"
            Me.f_PRICE = "BASICITEM_PRICE"
            Me.f_COMMENT = "BASICITEM_COMMENT"
            Me.f_CUSTOMS = "BASICITEM_CUSTOMS"
            Me.f_DOWNLOADS = "BASICITEM_DOWNLOADS"
            Me.f_GROUPS = "BASICITEM_GROUPS"
            Me.f_OPTIONS = "BASICITEM_OPTIONS"
            Me.f_PERMISSIONS = "BASICITEM_PERMISSIONS"
            Me.f_SPECIALS = "BASICITEM_SPECIALS"
        End Sub
    

        Public Shared Overloads Function getInstance() As BasicItemData
        Return BasicItemData.f_instance
        End Function
    End Class

End Namespace

