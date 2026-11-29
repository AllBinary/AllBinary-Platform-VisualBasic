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

    Public Class StoreFrontStatisticsData
        Public f_NAME As String
        Public Shared f_instance As StoreFrontStatisticsData

        Shared Sub New()
            StoreFrontStatisticsData.f_instance = New StoreFrontStatisticsData()
        End Sub

        Private Sub jfields_StoreFrontStatisticsData()
            Me.f_NAME = "STOREFRONT_STATISTICS_NAME"
        End Sub
    

        Public Shared Overloads Function getInstance() As StoreFrontStatisticsData
        Return StoreFrontStatisticsData.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_StoreFrontStatisticsData()
        End Sub
    End Class

End Namespace

