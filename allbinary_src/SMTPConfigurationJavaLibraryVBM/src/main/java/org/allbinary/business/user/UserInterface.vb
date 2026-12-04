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

    Public Interface UserInterface
        Inherits TableMappingInterface, ValidationInterface
        Overloads Sub setUserName(ByVal value As String)
        Overloads Sub setPrefixName(ByVal value As String)
        Overloads Sub setFirstName(ByVal value As String)
        Overloads Sub setLastName(ByVal value As String)
        Overloads Sub setMiddleName(ByVal value As String)
        Overloads Sub setSuffixName(ByVal value As String)
        Overloads Sub setCompany(ByVal value As String)
        Overloads Sub setPositionAtCompany(ByVal value As String)
        Overloads Sub setMainEmail(ByVal value As String)
        Overloads Sub setSecondaryEmail(ByVal value As String)
        Overloads Sub setHomePhone(ByVal value As String)
        Overloads Sub setCellPhone(ByVal value As String)
        Overloads Sub setWorkPhone(ByVal value As String)
        Overloads Sub setOtherContact(ByVal value As String)
        Overloads Sub setElectronicContact(ByVal value As String)
        Overloads Sub setFax(ByVal value As String)
        Overloads Sub setRole(ByVal aRole As UserRole)
        Overloads Sub setEncryption(ByVal value As String)
        Overloads Sub setSecret(ByVal value As String)
        Overloads Sub setPassword(ByVal value As String)
        Overloads Sub setPermissions(ByVal value As String)
        Overloads Sub enable()
        Overloads Sub setEnable(ByVal enable As String)
        Overloads Function getUserName() As String
        Overloads Function getPrefixName() As String
        Overloads Function getFirstName() As String
        Overloads Function getLastName() As String
        Overloads Function getMiddleName() As String
        Overloads Function getSuffixName() As String
        Overloads Function getCompany() As String
        Overloads Function getPositionAtCompany() As String
        Overloads Function getMainEmail() As String
        Overloads Function getSecondaryEmail() As String
        Overloads Function getHomePhone() As String
        Overloads Function getCellPhone() As String
        Overloads Function getWorkPhone() As String
        Overloads Function getOtherContact() As String
        Overloads Function getElectronicContact() As String
        Overloads Function getFax() As String
        Overloads Function getRole() As UserRole
        Overloads Function getEncryption() As String
        Overloads Function getSecret() As String
        Overloads Function getPassword() As String
        Overloads Function getPermissions() As String
        Overloads Function getUserConfigurationInterface() As UserConfigurationInterface
        Overloads Sub setUserConfigurationInterface(ByVal userConfigurationInterface_ As UserConfigurationInterface)
        Overloads Function toPasswordHashMap() As HashMap
        Overloads Sub validateSession(ByVal weblisketSession As WeblisketSessionInterface)
        Overloads Sub updateSession(ByVal weblisketSession As WeblisketSessionInterface)
        Overloads Function isSessionValid() As Object
    End Interface

End Namespace

