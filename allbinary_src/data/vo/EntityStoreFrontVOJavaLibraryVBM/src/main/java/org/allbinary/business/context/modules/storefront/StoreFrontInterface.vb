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

    Public Interface StoreFrontInterface
        Inherits TableMappingInterface
        Overloads Function isNameValid() As Object
        Overloads Function isValid() As Object
        Overloads Function nameValidationInfo() As String
        Overloads Function validationInfo() As String
        Overloads Function getTestHtmlPath() As String
        Overloads Function getCurrentHostName() As String
        Overloads Function getCurrentHostNamePath() As String
        Overloads Function getCurrentHomeHostName() As String
        Overloads Function getCurrentHomeHostNamePath() As String
        Overloads Function getName() As String
        Overloads Function getBasketName() As String
        Overloads Function getHomeHostName() As String
        Overloads Function getHomeHostNamePath() As String
        Overloads Function getHostName() As String
        Overloads Function getHostNamePath() As String
        Overloads Function getTestHomeHostName() As String
        Overloads Function getTestHomeHostNamePath() As String
        Overloads Function getTestHostName() As String
        Overloads Function getTestHostNamePath() As String
        Overloads Function getStaticPath() As String
        Overloads Function getCategoryPath() As String
        Overloads Function getSubStores() As BasicArrayList
        Overloads Function getTagLocation() As String
        Overloads Function getPackageLocation() As String
        Overloads Function getInventoryControl() As String
        Overloads Function getContextConfigurationInterface() As ContextConfigurationInterface
        Overloads Sub setContextConfigurationInterface(ByVal contextConfigurationInterface_ As ContextConfigurationInterface)
        Overloads Function getFtp() As String
        Overloads Function getFtpPath() As String
        Overloads Function getFtpUserName() As String
        Overloads Function getFtpPassword() As String
        Overloads Function getTestFtp() As String
        Overloads Function getTestFtpPath() As String
        Overloads Function getTestFtpUserName() As String
        Overloads Function getTestFtpPassword() As String
        Overloads Function getTimeCreated() As String
        Overloads Function getLastModified() As String
        Overloads Sub setName(ByVal value As String)
        Overloads Sub setBasketName(ByVal value As String)
        Overloads Sub setHomeHostName(ByVal value As String)
        Overloads Sub setHomeHostNamePath(ByVal value As String)
        Overloads Sub setHostName(ByVal value As String)
        Overloads Sub setHostNamePath(ByVal value As String)
        Overloads Sub setTestHomeHostName(ByVal value As String)
        Overloads Sub setTestHomeHostNamePath(ByVal value As String)
        Overloads Sub setTestHostName(ByVal value As String)
        Overloads Sub setTestHostNamePath(ByVal value As String)
        Overloads Sub setImagePath(ByVal value As String)
        Overloads Sub setStaticPath(ByVal value As String)
        Overloads Sub setCategoryPath(ByVal value As String)
        Overloads Sub setPackageLocation(ByVal value As String)
        Overloads Sub setInventoryControl(ByVal value As String)
        Overloads Sub setFtp(ByVal value As String)
        Overloads Sub setFtpPath(ByVal value As String)
        Overloads Sub setFtpUserName(ByVal value As String)
        Overloads Sub setFtpPassword(ByVal value As String)
        Overloads Sub setTestFtp(ByVal value As String)
        Overloads Sub setTestFtpPath(ByVal value As String)
        Overloads Sub setTestFtpUserName(ByVal value As String)
        Overloads Sub setTestFtpPassword(ByVal value As String)
        Overloads Sub setTimeCreated(ByVal value As String)
        Overloads Sub setLastModified(ByVal value As String)
        Overloads Sub install(ByVal current As Integer, ByVal total As Integer)
    End Interface

End Namespace

