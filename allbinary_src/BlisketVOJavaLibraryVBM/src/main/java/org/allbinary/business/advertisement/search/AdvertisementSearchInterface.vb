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

    Public Interface AdvertisementSearchInterface
        Overloads Function getWebSite() As AdvertisementWebsiteInterface
        Overloads Function getCategory() As AdvertisementCategoryInterface
        Overloads Function getSizeConstraints() As TwoDimensionalConstraintInterface
        Overloads Function getPricingConstraints() As PriceConstraintInterface
        Overloads Function getPageNumber() As Integer
        Overloads Function getProductsPerPage() As Integer
        Overloads Function getSearchParams() As HashMap
        Overloads Sub setCategory(ByVal advertisementCategoryInterface_ As AdvertisementCategoryInterface)
        Overloads Sub setSizeConstraints(ByVal twoDimensionConstraintsInterface As TwoDimensionalConstraintInterface)
        Overloads Sub setPricingConstraints(ByVal priceConstraintInterface_ As PriceConstraintInterface)
        Overloads Sub setPageNumber(ByVal pageNumber As Integer)
        Overloads Sub setProductsPerPage(ByVal productsPerPage As Integer)
        Overloads Sub setSearchParams(ByVal columnAndKeywordHashMap As HashMap)
    End Interface

End Namespace

