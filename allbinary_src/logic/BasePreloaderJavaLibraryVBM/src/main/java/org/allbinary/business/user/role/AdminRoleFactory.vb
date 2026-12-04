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

    Public Class AdminRoleFactory
        Public f_adminRoles As BasicArrayList
        Public f_storeAdminRoles As BasicArrayList
        Public f_storeManagementRoles As BasicArrayList
        Public f_productManagementRoles As BasicArrayList
        Public f_reviewManagementRoles As BasicArrayList
        Public f_customerManagementRoles As BasicArrayList
        Public f_workflowManagementRoles As BasicArrayList
        Public f_orderManagementRoles As BasicArrayList
        Public f_adjusterManagementRoles As BasicArrayList
        Public f_shippingManagementRoles As BasicArrayList
        Public f_webManagementRoles As BasicArrayList
        Public Shared f_instance As AdminRoleFactory

        Shared Sub New()
            AdminRoleFactory.f_instance = New AdminRoleFactory()
        End Sub

        Private Sub jfields_AdminRoleFactory()
            Me.f_adminRoles = New BasicArrayListD()
            Me.f_storeAdminRoles = New BasicArrayListD()
            Me.f_storeManagementRoles = New BasicArrayListD()
            Me.f_productManagementRoles = New BasicArrayListD()
            Me.f_reviewManagementRoles = New BasicArrayListD()
            Me.f_customerManagementRoles = New BasicArrayListD()
            Me.f_workflowManagementRoles = New BasicArrayListD()
            Me.f_orderManagementRoles = New BasicArrayListD()
            Me.f_adjusterManagementRoles = New BasicArrayListD()
            Me.f_shippingManagementRoles = New BasicArrayListD()
            Me.f_webManagementRoles = New BasicArrayListD()
        End Sub
    

        Public Shared Overloads Function getInstance() As AdminRoleFactory
        Return AdminRoleFactory.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_AdminRoleFactory()
        Dim basicUserRoleFactory_ As BasicUserRoleFactory = BasicUserRoleFactory.getInstance()
        Me.f_adminRoles.add(basicUserRoleFactory_.f_ADMINISTRATOR)
        Me.f_storeAdminRoles.add(basicUserRoleFactory_.f_ADMINISTRATOR)
        Me.f_storeAdminRoles.add(basicUserRoleFactory_.f_STOREMANAGER)
        Me.f_storeManagementRoles.add(basicUserRoleFactory_.f_ADMINISTRATOR)
        Me.f_storeManagementRoles.add(basicUserRoleFactory_.f_STOREMANAGER)
        Me.f_storeManagementRoles.add(basicUserRoleFactory_.f_CUSTOMERMANAGER)
        Me.f_storeManagementRoles.add(basicUserRoleFactory_.f_ADJUSTER)
        Me.f_storeManagementRoles.add(basicUserRoleFactory_.f_PRODUCTMANAGER)
        Me.f_storeManagementRoles.add(basicUserRoleFactory_.f_REVIEWER)
        Me.f_storeManagementRoles.add(basicUserRoleFactory_.f_SHIPPING)
        Me.f_productManagementRoles.add(basicUserRoleFactory_.f_ADMINISTRATOR)
        Me.f_productManagementRoles.add(basicUserRoleFactory_.f_STOREMANAGER)
        Me.f_productManagementRoles.add(basicUserRoleFactory_.f_PRODUCTMANAGER)
        Me.f_reviewManagementRoles.add(basicUserRoleFactory_.f_ADMINISTRATOR)
        Me.f_reviewManagementRoles.add(basicUserRoleFactory_.f_STOREMANAGER)
        Me.f_reviewManagementRoles.add(basicUserRoleFactory_.f_REVIEWER)
        Me.f_customerManagementRoles.add(basicUserRoleFactory_.f_ADMINISTRATOR)
        Me.f_customerManagementRoles.add(basicUserRoleFactory_.f_STOREMANAGER)
        Me.f_customerManagementRoles.add(basicUserRoleFactory_.f_CUSTOMERMANAGER)
        Me.f_workflowManagementRoles.add(basicUserRoleFactory_.f_ADMINISTRATOR)
        Me.f_workflowManagementRoles.add(basicUserRoleFactory_.f_STOREMANAGER)
        Me.f_workflowManagementRoles.add(basicUserRoleFactory_.f_WORKFLOWEDITOR)
        Me.f_orderManagementRoles.add(basicUserRoleFactory_.f_ADMINISTRATOR)
        Me.f_orderManagementRoles.add(basicUserRoleFactory_.f_STOREMANAGER)
        Me.f_adjusterManagementRoles.add(basicUserRoleFactory_.f_ADMINISTRATOR)
        Me.f_adjusterManagementRoles.add(basicUserRoleFactory_.f_STOREMANAGER)
        Me.f_adjusterManagementRoles.add(basicUserRoleFactory_.f_ADJUSTER)
        Me.f_shippingManagementRoles.add(basicUserRoleFactory_.f_ADMINISTRATOR)
        Me.f_shippingManagementRoles.add(basicUserRoleFactory_.f_STOREMANAGER)
        Me.f_shippingManagementRoles.add(basicUserRoleFactory_.f_SHIPPING)
        Me.f_webManagementRoles.add(basicUserRoleFactory_.f_ADMINISTRATOR)
        Me.f_webManagementRoles.add(basicUserRoleFactory_.f_STOREMANAGER)
        Me.f_webManagementRoles.add(basicUserRoleFactory_.f_WEBMANAGER)
        Me.f_webManagementRoles.add(basicUserRoleFactory_.f_WORKFLOWEDITOR)
        Me.f_webManagementRoles.add(basicUserRoleFactory_.f_VIEWEDITOR)
        End Sub
    

        Public Overridable Overloads Function getProductManagementRoles() As BasicArrayList
        Return Me.f_productManagementRoles
        End Function
    

        Public Overridable Overloads Function getAdminRoles() As BasicArrayList
        Return Me.f_adminRoles
        End Function
    

        Public Overridable Overloads Function getStoreAdminRoles() As BasicArrayList
        Return Me.f_storeAdminRoles
        End Function
    

        Public Overridable Overloads Function getStoreManagementRoles() As BasicArrayList
        Return Me.f_storeManagementRoles
        End Function
    

        Public Overridable Overloads Function getReviewManagementRoles() As BasicArrayList
        Return Me.f_reviewManagementRoles
        End Function
    

        Public Overridable Overloads Function getCustomerManagementRoles() As BasicArrayList
        Return Me.f_customerManagementRoles
        End Function
    

        Public Overridable Overloads Function getWorkflowManagementRoles() As BasicArrayList
        Return Me.f_workflowManagementRoles
        End Function
    

        Public Overridable Overloads Function getWebManagementRoles() As BasicArrayList
        Return Me.f_webManagementRoles
        End Function
    

        Public Overridable Overloads Function getShippingManagementRoles() As BasicArrayList
        Return Me.f_shippingManagementRoles
        End Function
    

        Public Overridable Overloads Function getAdjusterManagementRoles() As BasicArrayList
        Return Me.f_adjusterManagementRoles
        End Function
    

        Public Overridable Overloads Function getOrderManagementRoles() As BasicArrayList
        Return Me.f_orderManagementRoles
        End Function
    End Class

End Namespace

