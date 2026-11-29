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

    Public Class StoreFrontInventoryStatisticsData
        Public f_NAME As String
        Public f_NUMBEROFITEMS As String
        Public f_TOTALVALUE As String
        Public Shared f_instance As StoreFrontInventoryStatisticsData

        Shared Sub New()
            StoreFrontInventoryStatisticsData.f_instance = New StoreFrontInventoryStatisticsData()
        End Sub

        Private Sub jfields_StoreFrontInventoryStatisticsData()
            Me.f_NAME = "STOREFRONT_INVENTORY_STATISTICS_NAME"
            Me.f_NUMBEROFITEMS = "STOREFRONT_INVENTORY_STATISTICS_NUMBER_OF_ITEMS"
            Me.f_TOTALVALUE = "STOREFRONT_INVENTORY_STATISTICS_TOTAL_VALUE"
        End Sub
    

        Public Shared Overloads Function getInstance() As StoreFrontInventoryStatisticsData
        Return StoreFrontInventoryStatisticsData.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_StoreFrontInventoryStatisticsData()
        End Sub
    End Class

End Namespace

