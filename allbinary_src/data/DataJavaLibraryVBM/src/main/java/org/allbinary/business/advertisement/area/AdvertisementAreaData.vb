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

    Public Class AdvertisementAreaData
        Public f_NAME As String
        Public f_DESCRIPTION As String
        Public f_CONSTRAINTS As String
        Public Shared f_instance As AdvertisementAreaData

        Shared Sub New()
            AdvertisementAreaData.f_instance = New AdvertisementAreaData()
        End Sub

        Private Sub jfields_AdvertisementAreaData()
            Me.f_NAME = "ADVERTISEMENT_NAME"
            Me.f_DESCRIPTION = "ADVERTISEMENT_DESCRIPTION"
            Me.f_CONSTRAINTS = "ADVERTISEMENT_CONSTRAINTS"
        End Sub
    

        Public Shared Overloads Function getInstance() As AdvertisementAreaData
        Return AdvertisementAreaData.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_AdvertisementAreaData()
        End Sub
    End Class

End Namespace

