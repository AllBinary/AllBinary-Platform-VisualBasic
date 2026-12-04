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

    Public Class StoreRoleFactory
        Public f_roles As BasicArrayList
        Public f_subscriberRoles As BasicArrayList
        Public f_wholesaleRoles As BasicArrayList
        Public Shared f_instance As StoreRoleFactory

        Shared Sub New()
            StoreRoleFactory.f_instance = New StoreRoleFactory()
        End Sub

        Private Sub jfields_StoreRoleFactory()
            Me.f_roles = New BasicArrayListD()
            Me.f_subscriberRoles = New BasicArrayListD()
            Me.f_wholesaleRoles = New BasicArrayListD()
        End Sub
    

        Public Shared Overloads Function getInstance() As StoreRoleFactory
        Return StoreRoleFactory.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_StoreRoleFactory()
        Dim basicUserRoleFactory_ As BasicUserRoleFactory = BasicUserRoleFactory.getInstance()
        Me.f_roles.add(basicUserRoleFactory_.f_CUSTOMER)
        Me.f_roles.add(basicUserRoleFactory_.f_SUBSCRIBERCUSTOMER)
        Me.f_roles.add(basicUserRoleFactory_.f_WHOLESALECUSTOMER)
        Me.f_subscriberRoles.add(basicUserRoleFactory_.f_SUBSCRIBERCUSTOMER)
        Me.f_wholesaleRoles.add(basicUserRoleFactory_.f_WHOLESALECUSTOMER)
        End Sub
    

        Public Overridable Overloads Function getRoles() As BasicArrayList
        Return Me.f_roles
        End Function
    

        Public Overridable Overloads Function getSubscriberRoles() As BasicArrayList
        Return Me.f_subscriberRoles
        End Function
    

        Public Overridable Overloads Function getWholesaleRoles() As BasicArrayList
        Return Me.f_wholesaleRoles
        End Function
    End Class

End Namespace

