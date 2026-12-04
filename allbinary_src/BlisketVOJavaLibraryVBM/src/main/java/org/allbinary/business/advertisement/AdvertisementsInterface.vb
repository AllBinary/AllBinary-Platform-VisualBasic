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

    Public Interface AdvertisementsInterface
        Overloads Sub add(ByVal advertisementInterface_ As AdvertisementInterface)
        Overloads Function [get](ByVal index As Integer) As AdvertisementInterface
        Overloads Function getCurrentPageNum() As Integer
        Overloads Function getErrorDescription() As String
        Overloads Function getErrorNum() As String
        Overloads Function getNumberOfPosters() As Integer
        Overloads Function getNumberOfProductsInPage() As Integer
        Overloads Function getStatusCode() As Integer
        Overloads Function getTotalNumberOfProducts() As Integer
        Overloads Function isSearchValid() As Boolean
        Overloads Sub setCurrentPageNum(ByVal currentPageNum As Integer)
        Overloads Sub setErrorDescription(ByVal errorDescription As String)
        Overloads Sub setErrorNum(ByVal errorNum As String)
        Overloads Sub setNumberOfProductsInPage(ByVal numberOfProductsInPage As Integer)
        Overloads Sub setStatusCode(ByVal statusCode As Integer)
        Overloads Sub setTotalNumberOfProducts(ByVal totalNumberOfProducts As Integer)
    End Interface

End Namespace

