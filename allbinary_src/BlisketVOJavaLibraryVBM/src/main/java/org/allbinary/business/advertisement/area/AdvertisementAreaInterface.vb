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

    Public Interface AdvertisementAreaInterface
        Overloads Function getName() As String
        Overloads Function getStoreName() As String
        Overloads Function getDescription() As String
        Overloads Function getConstraints() As AdvertisementAreaConstraintsInterface
        Overloads Function getCampaign() As String
        Overloads Sub setName(ByVal name As String)
        Overloads Sub setStoreName(ByVal storeName As String)
        Overloads Sub setDescription(ByVal description As String)
        Overloads Sub setConstraints(ByVal advertisementConstraintsInterface As AdvertisementAreaConstraintsInterface)
        Overloads Sub setCampaign(ByVal campaign As String)
    End Interface

End Namespace

