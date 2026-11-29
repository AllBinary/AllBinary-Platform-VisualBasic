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

    Public Class UserRoleFactory
        Public f_basicUserRoleFactory As BasicUserRoleFactory
        Public f_INSTALLER As UserRole
        Public f_ADMINISTRATOR As UserRole
        Public f_CUSTOMER As UserRole
        Public f_SUBSCRIBERCUSTOMER As UserRole
        Public f_WHOLESALECUSTOMER As UserRole
        Public f_STOREMANAGER As UserRole
        Public f_PRODUCTMANAGER As UserRole
        Public f_CUSTOMERMANAGER As UserRole
        Public f_PAYMENTMANAGER As UserRole
        Public f_ORDERMANAGER As UserRole
        Public f_WEBMANAGER As UserRole
        Public f_REVIEWER As UserRole
        Public f_SHIPPING As UserRole
        Public f_ADJUSTER As UserRole
        Public f_WORKFLOWEDITOR As UserRole
        Public f_WIZARD As UserRole
        Public f_VIEWEDITOR As UserRole
        Public Shared f_instance As UserRoleFactory

        Shared Sub New()
            UserRoleFactory.f_instance = New UserRoleFactory()
        End Sub

        Public Sub New()
            Me.jfields_UserRoleFactory()
        End Sub

        Private Sub jfields_UserRoleFactory()
            Me.f_basicUserRoleFactory = BasicUserRoleFactory.getInstance()
            Me.f_INSTALLER = New UserRoleB(Me.f_basicUserRoleFactory.f_INSTALLER, Nothing)
            Me.f_ADMINISTRATOR = New UserRoleB(Me.f_basicUserRoleFactory.f_ADMINISTRATOR, New AdminUserFactory())
            Me.f_CUSTOMER = New UserRoleB(Me.f_basicUserRoleFactory.f_CUSTOMER, New UserFactory())
            Me.f_SUBSCRIBERCUSTOMER = New UserRoleB(Me.f_basicUserRoleFactory.f_SUBSCRIBERCUSTOMER, New SubscriberUserFactory())
            Me.f_WHOLESALECUSTOMER = New UserRoleB(Me.f_basicUserRoleFactory.f_WHOLESALECUSTOMER, New WholesaleUserFactory())
            Me.f_STOREMANAGER = New UserRoleB(Me.f_basicUserRoleFactory.f_STOREMANAGER, New StoreAdminUserFactory())
            Me.f_PRODUCTMANAGER = New UserRoleB(Me.f_basicUserRoleFactory.f_PRODUCTMANAGER, New ProductStoreAdminUserFactory())
            Me.f_CUSTOMERMANAGER = New UserRoleB(Me.f_basicUserRoleFactory.f_CUSTOMERMANAGER, New CustomerStoreAdminUserFactory())
            Me.f_PAYMENTMANAGER = New UserRoleB(Me.f_basicUserRoleFactory.f_PAYMENTMANAGER, New PaymentStoreAdminUserFactory())
            Me.f_ORDERMANAGER = New UserRoleB(Me.f_basicUserRoleFactory.f_ORDERMANAGER, New OrderStoreAdminUserFactory())
            Me.f_WEBMANAGER = New UserRoleB(Me.f_basicUserRoleFactory.f_WEBMANAGER, New WebStoreAdminUserFactory())
            Me.f_REVIEWER = New UserRoleB(Me.f_basicUserRoleFactory.f_REVIEWER, New ReviewOrderStoreAdminUserFactory())
            Me.f_SHIPPING = New UserRoleB(Me.f_basicUserRoleFactory.f_SHIPPING, New ShipOrderStoreAdminUserFactory())
            Me.f_ADJUSTER = New UserRoleB(Me.f_basicUserRoleFactory.f_ADJUSTER, New AdjustOrderStoreAdminUserFactory())
            Me.f_WORKFLOWEDITOR = New UserRoleB(Me.f_basicUserRoleFactory.f_WORKFLOWEDITOR, New WorkflowEditorWebStoreAdminUserFactory())
            Me.f_WIZARD = New UserRoleB(Me.f_basicUserRoleFactory.f_WIZARD, New WizardWebStoreAdminUserFactory())
            Me.f_VIEWEDITOR = New UserRoleB(Me.f_basicUserRoleFactory.f_VIEWEDITOR, New ViewEditorWebStoreAdminUserFactory())
        End Sub
    

        Public Shared Overloads Function getInstance() As UserRoleFactory
        Return UserRoleFactory.f_instance
        End Function
    End Class

End Namespace

