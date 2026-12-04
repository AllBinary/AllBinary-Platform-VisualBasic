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

    Public Interface AdvertisementCampaignInterface
        Overloads Function getName() As String
        Overloads Function getComponent() As Object
        Overloads Sub setName(ByVal name As String)
        Overloads Sub setComponentName(ByVal name As String)
        Overloads Function search(ByVal advertisementSearchInterface_ As AdvertisementSearchInterface) As AdvertisementsInterface
    End Interface

End Namespace

