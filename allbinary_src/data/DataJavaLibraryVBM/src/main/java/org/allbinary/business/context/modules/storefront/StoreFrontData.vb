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

    Public Class StoreFrontData
        Public f_CANCEL As String
        Public f_SELECT As String
        Public f_INSTALL As String
        Public f_INSTALL_COMPLETE As String
        Public f_NAME As String
        Public f_CURRENTHOSTNAME As String
        Public f_CURRENTHOSTNAMEPATH As String
        Public f_CURRENTHOMEHOSTNAME As String
        Public f_CURRENTHOMEHOSTNAMEPATH As String
        Public f_HOMEHOSTNAME As String
        Public f_HOMEHOSTNAMEPATH As String
        Public f_HOSTNAME As String
        Public f_HOSTNAMEPATH As String
        Public f_TESTHOMEHOSTNAME As String
        Public f_TESTHOMEHOSTNAMEPATH As String
        Public f_TESTHOSTNAME As String
        Public f_TESTHOSTNAMEPATH As String
        Public f_IMAGEPATH As String
        Public f_STATICPATH As String
        Public f_CATEGORYPATH As String
        Public f_INVENTORYCONTROL As String
        Public f_CONFIGURATION As String
        Public f_SUBSTORES As String
        Public f_TAGLOCATION As String
        Public f_PACKAGELOCATION As String
        Public f_FTP As String
        Public f_FTPPATH As String
        Public f_FTPUSERNAME As String
        Public f_FTPPASSWORD As String
        Public f_TESTFTP As String
        Public f_TESTFTPPATH As String
        Public f_TESTFTPUSERNAME As String
        Public f_TESTFTPPASSWORD As String
        Public f_SELECTSTORENAME As String
        Public Shared f_instance As StoreFrontData

        Shared Sub New()
            StoreFrontData.f_instance = New StoreFrontData()
        End Sub

        Public Sub New()
            Me.jfields_StoreFrontData()
        End Sub

        Private Sub jfields_StoreFrontData()
            Me.f_CANCEL = "Cancel Store Front"
            Me.f_SELECT = "Select Store Front"
            Me.f_INSTALL = "Install Store Front"
            Me.f_INSTALL_COMPLETE = "Install Store Front Complete"
            Me.f_NAME = "STOREFRONT_NAME"
            Me.f_CURRENTHOSTNAME = "STOREFRONT_CURRENTHOSTNAME"
            Me.f_CURRENTHOSTNAMEPATH = "STOREFRONT_CURRENTHOSTNAMEPATH"
            Me.f_CURRENTHOMEHOSTNAME = "STOREFRONT_CURRENTHOMEHOSTNAME"
            Me.f_CURRENTHOMEHOSTNAMEPATH = "STOREFRONT_CURRENTHOMEHOSTNAMEPATH"
            Me.f_HOMEHOSTNAME = "STOREFRONT_HOMEHOSTNAME"
            Me.f_HOMEHOSTNAMEPATH = "STOREFRONT_HOMEHOSTNAMEPATH"
            Me.f_HOSTNAME = "STOREFRONT_HOSTNAME"
            Me.f_HOSTNAMEPATH = "STOREFRONT_HOSTNAMEPATH"
            Me.f_TESTHOMEHOSTNAME = "STOREFRONT_TESTHOMEHOSTNAME"
            Me.f_TESTHOMEHOSTNAMEPATH = "STOREFRONT_TESTHOMEHOSTNAMEPATH"
            Me.f_TESTHOSTNAME = "STOREFRONT_TESTHOSTNAME"
            Me.f_TESTHOSTNAMEPATH = "STOREFRONT_TESTHOSTNAMEPATH"
            Me.f_IMAGEPATH = "STOREFRONT_IMAGEPATH"
            Me.f_STATICPATH = "STOREFRONT_STATICPATH"
            Me.f_CATEGORYPATH = "STOREFRONT_CATEGORYPATH"
            Me.f_INVENTORYCONTROL = "STOREFRONT_INVENTORYCONTROL"
            Me.f_CONFIGURATION = "STOREFRONT_CONFIGURATION"
            Me.f_SUBSTORES = "STOREFRONT_SUBSTORES"
            Me.f_TAGLOCATION = "STOREFRONT_TAGLOCATION"
            Me.f_PACKAGELOCATION = "STOREFRONT_PACKAGELOCATION"
            Me.f_FTP = "STOREFRONT_FTP"
            Me.f_FTPPATH = "STOREFRONT_FTPPATH"
            Me.f_FTPUSERNAME = "STOREFRONT_FTPUSERNAME"
            Me.f_FTPPASSWORD = "STOREFRONT_FTPPASSWORD"
            Me.f_TESTFTP = "STOREFRONT_TESTFTP"
            Me.f_TESTFTPPATH = "STOREFRONT_TESTFTPPATH"
            Me.f_TESTFTPUSERNAME = "STOREFRONT_TESTFTPUSERNAME"
            Me.f_TESTFTPPASSWORD = "STOREFRONT_TESTFTPPASSWORD"
            Me.f_SELECTSTORENAME = "STOREFRONT_SELECTSTORENAME"
        End Sub
    

        Public Shared Overloads Function getInstance() As StoreFrontData
        Return StoreFrontData.f_instance
        End Function
    End Class

End Namespace

