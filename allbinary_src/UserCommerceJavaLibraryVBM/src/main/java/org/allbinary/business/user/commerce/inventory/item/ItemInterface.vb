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

    Public Interface ItemInterface
        Inherits TableMappingInterface
        Overloads Sub setId(ByVal itemId As String)
        Overloads Sub setNumber(ByVal number As String)
        Overloads Sub setInBaskets(ByVal value As String)
        Overloads Sub setWeight(ByVal value As String)
        Overloads Sub setEnabled(ByVal value As String)
        Overloads Sub setNewOrUsed(ByVal value As String)
        Overloads Sub setSummary(ByVal value As String)
        Overloads Sub setDistributor(ByVal value As String)
        Overloads Sub setIdUsedByDistributor(ByVal value As String)
        Overloads Sub setProducedBy(ByVal value As String)
        Overloads Sub setProductionDate(ByVal value As String)
        Overloads Sub setStartProductionDate(ByVal value As String)
        Overloads Sub setDescription(ByVal value As String)
        Overloads Sub setKeywords(ByVal value As String)
        Overloads Sub setCategory(ByVal value As String)
        Overloads Sub setType(ByVal value As String)
        Overloads Sub setSmallImage(ByVal value As String)
        Overloads Sub setMediumImage(ByVal value As String)
        Overloads Sub setLargeImage(ByVal value As String)
        Overloads Sub setTimeEntered(ByVal value As String)
        Overloads Sub setLastModified(ByVal value As String)
        Overloads Sub setPrice(ByVal value As Money)
        Overloads Sub setComment(ByVal value As String)
        Overloads Sub setCustoms(ByVal value As String)
        Overloads Sub setDownloads(ByVal value As String)
        Overloads Sub setGroups(ByVal value As String)
        Overloads Sub setOptions(ByVal value As String)
        Overloads Sub setPermissions(ByVal value As String)
        Overloads Sub setSpecials(ByVal value As String)
        Overloads Function getId() As String
        Overloads Function getNumber() As String
        Overloads Function getInBaskets() As String
        Overloads Function getWeight() As String
        Overloads Function getEnabled() As String
        Overloads Function getNewOrUsed() As String
        Overloads Function getSummary() As String
        Overloads Function getDistributor() As String
        Overloads Function getIdUsedByDistributor() As String
        Overloads Function getProducedBy() As String
        Overloads Function getProductionDate() As String
        Overloads Function getStartProductionDate() As String
        Overloads Function getDescription() As String
        Overloads Function getKeywords() As String
        Overloads Function getCategory() As String
        Overloads Function [getType]() As String
        Overloads Function getSmallImage() As String
        Overloads Function getMediumImage() As String
        Overloads Function getLargeImage() As String
        Overloads Function getTimeEntered() As String
        Overloads Function getLastModified() As String
        Overloads Function getPrice() As Money
        Overloads Function getComment() As String
        Overloads Function getCustoms() As String
        Overloads Function getDownloads() As String
        Overloads Function getGroups() As String
        Overloads Function getOptions() As String
        Overloads Function getPermissions() As String
        Overloads Function getSpecials() As String
        Overloads Function getTotal() As Money
    End Interface

End Namespace

