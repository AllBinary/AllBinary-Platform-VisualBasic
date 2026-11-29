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

    Public Class StoreFrontAdvertisementsStatisticsData
        Public f_NAME As String
        Public Shared f_instance As StoreFrontAdvertisementsStatisticsData

        Shared Sub New()
            StoreFrontAdvertisementsStatisticsData.f_instance = New StoreFrontAdvertisementsStatisticsData()
        End Sub

        Private Sub jfields_StoreFrontAdvertisementsStatisticsData()
            Me.f_NAME = "STOREFRONT_ADVERTISEMENTS_STATISTICS_NAME"
        End Sub
    

        Public Shared Overloads Function getInstance() As StoreFrontAdvertisementsStatisticsData
        Return StoreFrontAdvertisementsStatisticsData.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_StoreFrontAdvertisementsStatisticsData()
        End Sub
    End Class

End Namespace

