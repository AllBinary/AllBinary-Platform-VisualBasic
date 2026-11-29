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

    Public Class StoreFrontUsersStatisticsData
        Public f_NAME As String
        Public f_NUMBEROFUSERS As String
        Public Shared f_instance As StoreFrontUsersStatisticsData

        Shared Sub New()
            StoreFrontUsersStatisticsData.f_instance = New StoreFrontUsersStatisticsData()
        End Sub

        Private Sub jfields_StoreFrontUsersStatisticsData()
            Me.f_NAME = "STOREFRONT_USERS_STATISTICS_NAME"
            Me.f_NUMBEROFUSERS = "STOREFRONT_USERS_STATISTICS_NUMBER_OF_USERS"
        End Sub
    

        Public Sub New()
            Me.jfields_StoreFrontUsersStatisticsData()
        End Sub
    

        Public Shared Overloads Function getInstance() As StoreFrontUsersStatisticsData
        Return StoreFrontUsersStatisticsData.f_instance
        End Function
    End Class

End Namespace

