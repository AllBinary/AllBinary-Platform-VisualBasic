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

    Public Class BasicUserRoleFactory
        Public f_INACTIVITYTIMEOUT As Long
        Public f_CUSTOMERTIMEOUT As Long
        Public f_CUSTOMERMAXSESSIONTIME As Long
        Public f_MAXSESSIONTIME As Long
        Public f_INSTALLER As BasicUserRole
        Public f_ADMINISTRATOR As BasicUserRole
        Public f_CUSTOMER As BasicUserRole
        Public f_SUBSCRIBERCUSTOMER As BasicUserRole
        Public f_WHOLESALECUSTOMER As BasicUserRole
        Public f_STOREMANAGER As BasicUserRole
        Public f_PRODUCTMANAGER As BasicUserRole
        Public f_CUSTOMERMANAGER As BasicUserRole
        Public f_PAYMENTMANAGER As BasicUserRole
        Public f_ORDERMANAGER As BasicUserRole
        Public f_WEBMANAGER As BasicUserRole
        Public f_REVIEWER As BasicUserRole
        Public f_SHIPPING As BasicUserRole
        Public f_ADJUSTER As BasicUserRole
        Public f_WORKFLOWEDITOR As BasicUserRole
        Public f_WIZARD As BasicUserRole
        Public f_VIEWEDITOR As BasicUserRole
        Public Shared f_instance As BasicUserRoleFactory

        Shared Sub New()
            BasicUserRoleFactory.f_instance = New BasicUserRoleFactory()
        End Sub

        Public Sub New()
            Me.jfields_BasicUserRoleFactory()
        End Sub

        Private Sub jfields_BasicUserRoleFactory()
            Me.f_INACTIVITYTIMEOUT = 360000000
            Me.f_CUSTOMERTIMEOUT = 360000000
            Me.f_CUSTOMERMAXSESSIONTIME = 360000000
            Me.f_MAXSESSIONTIME = 360000000
            Me.f_INSTALLER = New BasicUserRole("Installer", 16, Me.f_MAXSESSIONTIME, Me.f_INACTIVITYTIMEOUT)
            Me.f_ADMINISTRATOR = New BasicUserRole("Administrator", 0, Me.f_MAXSESSIONTIME, Me.f_INACTIVITYTIMEOUT)
            Me.f_CUSTOMER = New BasicUserRole("CustomerUser", "Customer User", 1, Me.f_CUSTOMERTIMEOUT, Me.f_CUSTOMERMAXSESSIONTIME)
            Me.f_SUBSCRIBERCUSTOMER = New BasicUserRole("SubscriberUser", "Subscriber User", 2, Me.f_CUSTOMERTIMEOUT, Me.f_CUSTOMERMAXSESSIONTIME)
            Me.f_WHOLESALECUSTOMER = New BasicUserRole("WholesaleUser", "Wholesale User", 3, Me.f_CUSTOMERTIMEOUT, Me.f_CUSTOMERMAXSESSIONTIME)
            Me.f_STOREMANAGER = New BasicUserRole("StoreManager", "Store Manager", 4, Me.f_MAXSESSIONTIME, Me.f_INACTIVITYTIMEOUT)
            Me.f_PRODUCTMANAGER = New BasicUserRole("ProductManager", "Product Manager", 5, Me.f_MAXSESSIONTIME, Me.f_INACTIVITYTIMEOUT)
            Me.f_CUSTOMERMANAGER = New BasicUserRole("UserManager", "User Manager", 6, Me.f_MAXSESSIONTIME, Me.f_INACTIVITYTIMEOUT)
            Me.f_PAYMENTMANAGER = New BasicUserRole("PaymentManager", "Payment Manager", 7, Me.f_MAXSESSIONTIME, Me.f_INACTIVITYTIMEOUT)
            Me.f_ORDERMANAGER = New BasicUserRole("OrderManager", "Order Manager", 8, Me.f_MAXSESSIONTIME, Me.f_INACTIVITYTIMEOUT)
            Me.f_WEBMANAGER = New BasicUserRole("WebManager", "Web Manager", 9, Me.f_MAXSESSIONTIME, Me.f_INACTIVITYTIMEOUT)
            Me.f_REVIEWER = New BasicUserRole("Reviewer", 10, Me.f_MAXSESSIONTIME, Me.f_INACTIVITYTIMEOUT)
            Me.f_SHIPPING = New BasicUserRole("Shipping", 11, Me.f_MAXSESSIONTIME, Me.f_INACTIVITYTIMEOUT)
            Me.f_ADJUSTER = New BasicUserRole("Adjuster", 12, Me.f_MAXSESSIONTIME, Me.f_INACTIVITYTIMEOUT)
            Me.f_WORKFLOWEDITOR = New BasicUserRole("WorkFlowEditor", "WorkFlow Editor", 13, Me.f_MAXSESSIONTIME, Me.f_INACTIVITYTIMEOUT)
            Me.f_WIZARD = New BasicUserRole("WizardUser", "Wizard User", 14, Me.f_MAXSESSIONTIME, Me.f_INACTIVITYTIMEOUT)
            Me.f_VIEWEDITOR = New BasicUserRole("ViewEditor", "View Editor", 15, Me.f_MAXSESSIONTIME, Me.f_INACTIVITYTIMEOUT)
        End Sub
    

        Public Shared Overloads Function getInstance() As BasicUserRoleFactory
        Return BasicUserRoleFactory.f_instance
        End Function
    End Class

End Namespace

