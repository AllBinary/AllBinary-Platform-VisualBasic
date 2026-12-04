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

    Public Interface UserEntityInterface
        Inherits BasicDataTableInterface
        Overloads Function getAdministrators() As BasicArrayList
        Overloads Function getStoreManagers(ByVal storeFrontInterface_ As StoreFrontInterface) As BasicArrayList
        Overloads Function getCustomers() As BasicArrayList
        Overloads Function getUsersWithRole(ByVal userRole_ As UserRole) As BasicArrayList
        Overloads Function getUsers(ByVal storeFrontInterface_ As StoreFrontInterface) As BasicArrayList
        Overloads Function getUser(ByVal userName As String) As UserInterface
        Overloads Function login(ByVal userName As String, ByVal password As String) As String
        Overloads Sub deleteWhere(ByVal key As String, ByVal value As String)
        Overloads Sub insert(ByVal values As BasicArrayList)
        Overloads Sub update(ByVal userName As String, ByVal updatedValues As HashMap)
    End Interface

End Namespace

