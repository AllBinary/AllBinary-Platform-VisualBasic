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

    Public Class StoreFrontOrdersStatisticsData
        Public f_NAME As String
        Public Shared f_instance As StoreFrontOrdersStatisticsData

        Shared Sub New()
            StoreFrontOrdersStatisticsData.f_instance = New StoreFrontOrdersStatisticsData()
        End Sub

        Private Sub jfields_StoreFrontOrdersStatisticsData()
            Me.f_NAME = "STOREFRONT_ORDERS_STATISTICS_NAME"
        End Sub
    

        Public Shared Overloads Function getInstance() As StoreFrontOrdersStatisticsData
        Return StoreFrontOrdersStatisticsData.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_StoreFrontOrdersStatisticsData()
        End Sub
    End Class

End Namespace

