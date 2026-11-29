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

    Public Class AdvertisementData
        Public f_NAME As String
        Public f_DESCRIPTION As String
        Public Shared f_instance As AdvertisementData

        Shared Sub New()
            AdvertisementData.f_instance = New AdvertisementData()
        End Sub

        Private Sub jfields_AdvertisementData()
            Me.f_NAME = "ADVERTISEMENT_NAME"
            Me.f_DESCRIPTION = "ADVERTISEMENT_DESCRIPTION"
        End Sub
    

        Public Shared Overloads Function getInstance() As AdvertisementData
        Return AdvertisementData.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_AdvertisementData()
        End Sub
    End Class

End Namespace

