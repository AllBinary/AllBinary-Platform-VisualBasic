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

    Public Class BasicStoreFront
        Implements BasicStoreFrontInterface
        Public f_name As String
        Public f_userName As String
        Public f_basketName As String
        Public f_homeHostName As String
        Public f_homeHostNamePath As String
        Public f_hostName As String
        Public f_hostNamePath As String
        Public f_testHomeHostName As String
        Public f_testHomeHostNamePath As String
        Public f_testHostName As String
        Public f_testHostNamePath As String
        Public f_imagePath As String
        Public f_staticPath As String
        Public f_categoryPath As String
        Public f_inventoryControl As String
        Public f_subStores As String
        Public f_tagLocation As String
        Public f_packageLocation As String
        Public f_ftp As String
        Public f_ftpPath As String
        Public f_ftpUserName As String
        Public f_ftpPassword As String
        Public f_testFtp As String
        Public f_testFtpPath As String
        Public f_testFtpUserName As String
        Public f_testFtpPassword As String
        Public f_timeCreated As String
        Public f_lastModified As String
    

        Public Sub New()
        End Sub
    

        Public Sub New(ByVal storeHashMap As HashMap)
        Dim storeFrontData_ As StoreFrontData = StoreFrontData.getInstance()
        Me.f_name = CType(storeHashMap.[get](storeFrontData_.f_NAME), String)
        Me.f_userName = CType(storeHashMap.[get](UserData.f_USERNAME), String)
        Me.f_basketName = CType(storeHashMap.[get](storeFrontData_.f_NAME), String)
        Me.f_homeHostName = CType(storeHashMap.[get](storeFrontData_.f_HOMEHOSTNAME), String)
        Me.f_homeHostNamePath = CType(storeHashMap.[get](storeFrontData_.f_HOMEHOSTNAMEPATH), String)
        Me.f_hostName = CType(storeHashMap.[get](storeFrontData_.f_HOSTNAME), String)
        Me.f_hostNamePath = CType(storeHashMap.[get](storeFrontData_.f_HOSTNAMEPATH), String)
        Me.f_testHomeHostName = CType(storeHashMap.[get](storeFrontData_.f_TESTHOMEHOSTNAME), String)
        Me.f_testHomeHostNamePath = CType(storeHashMap.[get](storeFrontData_.f_TESTHOMEHOSTNAMEPATH), String)
        Me.f_testHostName = CType(storeHashMap.[get](storeFrontData_.f_TESTHOSTNAME), String)
        Me.f_testHostNamePath = CType(storeHashMap.[get](storeFrontData_.f_TESTHOSTNAMEPATH), String)
        Me.f_imagePath = CType(storeHashMap.[get](storeFrontData_.f_IMAGEPATH), String)
        Me.f_staticPath = CType(storeHashMap.[get](storeFrontData_.f_STATICPATH), String)
        Me.f_categoryPath = CType(storeHashMap.[get](storeFrontData_.f_CATEGORYPATH), String)
        Me.f_inventoryControl = CType(storeHashMap.[get](storeFrontData_.f_INVENTORYCONTROL), String)
        Me.f_subStores = CType(storeHashMap.[get](storeFrontData_.f_SUBSTORES), String)
        Me.f_tagLocation = CType(storeHashMap.[get](storeFrontData_.f_TAGLOCATION), String)
        Me.f_packageLocation = CType(storeHashMap.[get](storeFrontData_.f_PACKAGELOCATION), String)
        Me.f_ftp = CType(storeHashMap.[get](storeFrontData_.f_FTP), String)
        Me.f_ftpPath = CType(storeHashMap.[get](storeFrontData_.f_FTPPATH), String)
        Me.f_ftpUserName = CType(storeHashMap.[get](storeFrontData_.f_FTPUSERNAME), String)
        Me.f_ftpPassword = CType(storeHashMap.[get](storeFrontData_.f_FTPPASSWORD), String)
        Me.f_testFtp = CType(storeHashMap.[get](storeFrontData_.f_TESTFTP), String)
        Me.f_testFtpPath = CType(storeHashMap.[get](storeFrontData_.f_TESTFTPPATH), String)
        Me.f_testFtpUserName = CType(storeHashMap.[get](storeFrontData_.f_TESTFTPUSERNAME), String)
        Me.f_testFtpPassword = CType(storeHashMap.[get](storeFrontData_.f_TESTFTPPASSWORD), String)
        Me.f_timeCreated = CType(storeHashMap.[get](EntryData.getInstance().f_TIMECREATED), String)
        Me.f_lastModified = CType(storeHashMap.[get](EntryData.getInstance().f_LASTMODIFIED), String)
        End Sub
    

        Public Overridable Overloads Function getTestHtmlPath() As String
        Return JR.str(URLGLOBALS.getTestHtmlPath()) & JR.str(Me.getCurrentHostNamePath())
        End Function
    

        Public Overridable Overloads Function getCurrentHostName() As String
        Dim location As String = Nothing
        If URLGLOBALS.isTestingMode() Then
            location = Me.getTestHostName()
        Else
            location = Me.getHostName()
        End If
        Return location
        End Function
    

        Public Overridable Overloads Function getCurrentHostNamePath() As String
        Dim location As String = Nothing
        If URLGLOBALS.isTestingMode() Then
            location = Me.getTestHostNamePath()
        Else
            location = Me.getHostNamePath()
        End If
        Return location
        End Function
    

        Public Overridable Overloads Function getCurrentHomeHostName() As String
        Dim location As String = Nothing
        If URLGLOBALS.isTestingMode() Then
            location = Me.getTestHomeHostName()
        Else
            location = Me.getHomeHostName()
        End If
        Return location
        End Function
    

        Public Overridable Overloads Function getCurrentHomeHostNamePath() As String
        Dim location As String = Nothing
        If URLGLOBALS.isTestingMode() Then
            location = Me.getTestHomeHostNamePath()
        Else
            location = Me.getHomeHostNamePath()
        End If
        Return location
        End Function
    

        Public Overridable Overloads Function getName() As String
        Return Me.f_name
        End Function
    

        Public Overridable Overloads Function getUserName() As String
        Return Me.f_userName
        End Function
    

        Public Overridable Overloads Function getBasketName() As String
        Return Me.f_basketName
        End Function
    

        Public Overridable Overloads Function getHomeHostName() As String
        Return Me.f_homeHostName
        End Function
    

        Public Overridable Overloads Function getHomeHostNamePath() As String
        Return Me.f_homeHostNamePath
        End Function
    

        Public Overridable Overloads Function getHostName() As String
        Return Me.f_hostName
        End Function
    

        Public Overridable Overloads Function getHostNamePath() As String
        Return Me.f_hostNamePath
        End Function
    

        Public Overridable Overloads Function getTestHomeHostName() As String
        Return Me.f_testHomeHostName
        End Function
    

        Public Overridable Overloads Function getTestHomeHostNamePath() As String
        Return Me.f_testHomeHostNamePath
        End Function
    

        Public Overridable Overloads Function getTestHostName() As String
        Return Me.f_testHostName
        End Function
    

        Public Overridable Overloads Function getTestHostNamePath() As String
        Return Me.f_testHostNamePath
        End Function
    

        Public Overridable Overloads Function getStaticPath() As String
        Return Me.f_staticPath
        End Function
    

        Public Overridable Overloads Function getCategoryPath() As String
        Return Me.f_categoryPath
        End Function
    

        Public Overridable Overloads Function getInventoryControl() As String
        Return Me.f_inventoryControl
        End Function
    

        Public Overridable Overloads Function getSubStores() As BasicArrayList
        Try
            Dim tokenizer_ As Tokenizer = New Tokenizer(CommonSeps.getInstance().f_SEMICOLON)
            Dim subStoreVector As BasicArrayList = tokenizer_.getTokensFromString(Me.f_subStores, New BasicArrayListD())
            Return subStoreVector
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Throw JR.toThrow(e)
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Function getTagLocation() As String
        Return Me.f_tagLocation
        End Function
    

        Public Overridable Overloads Function getPackageLocation() As String
        Return Me.f_packageLocation
        End Function
    

        Public Overridable Overloads Function getFtp() As String
        Return Me.f_ftp
        End Function
    

        Public Overridable Overloads Function getFtpUserName() As String
        Return Me.f_ftpUserName
        End Function
    

        Public Overridable Overloads Function getFtpPassword() As String
        Return Me.f_ftpPassword
        End Function
    

        Public Overridable Overloads Function getTestFtp() As String
        Return Me.f_testFtp
        End Function
    

        Public Overridable Overloads Function getTestFtpUserName() As String
        Return Me.f_testFtpUserName
        End Function
    

        Public Overridable Overloads Function getTestFtpPassword() As String
        Return Me.f_testFtpPassword
        End Function
    

        Public Overridable Overloads Function getFtpPath() As String
        Return Me.f_ftpPath
        End Function
    

        Public Overridable Overloads Function getTestFtpPath() As String
        Return Me.f_testFtpPath
        End Function
    

        Public Overridable Overloads Function getTimeCreated() As String
        Return Me.f_timeCreated
        End Function
    

        Public Overridable Overloads Function getLastModified() As String
        Return Me.f_lastModified
        End Function

        Private Function jimpl_BasicStoreFrontInterface_getTestHtmlPath_1() As String Implements BasicStoreFrontInterface.getTestHtmlPath
            Return Me.getTestHtmlPath()
        End Function

        Private Function jimpl_BasicStoreFrontInterface_getCurrentHostName_2() As String Implements BasicStoreFrontInterface.getCurrentHostName
            Return Me.getCurrentHostName()
        End Function

        Private Function jimpl_BasicStoreFrontInterface_getCurrentHostNamePath_3() As String Implements BasicStoreFrontInterface.getCurrentHostNamePath
            Return Me.getCurrentHostNamePath()
        End Function

        Private Function jimpl_BasicStoreFrontInterface_getCurrentHomeHostName_4() As String Implements BasicStoreFrontInterface.getCurrentHomeHostName
            Return Me.getCurrentHomeHostName()
        End Function

        Private Function jimpl_BasicStoreFrontInterface_getCurrentHomeHostNamePath_5() As String Implements BasicStoreFrontInterface.getCurrentHomeHostNamePath
            Return Me.getCurrentHomeHostNamePath()
        End Function

        Private Function jimpl_BasicStoreFrontInterface_getName_6() As String Implements BasicStoreFrontInterface.getName
            Return Me.getName()
        End Function

        Private Function jimpl_BasicStoreFrontInterface_getUserName_7() As String Implements BasicStoreFrontInterface.getUserName
            Return Me.getUserName()
        End Function

        Private Function jimpl_BasicStoreFrontInterface_getBasketName_8() As String Implements BasicStoreFrontInterface.getBasketName
            Return Me.getBasketName()
        End Function

        Private Function jimpl_BasicStoreFrontInterface_getHomeHostName_9() As String Implements BasicStoreFrontInterface.getHomeHostName
            Return Me.getHomeHostName()
        End Function

        Private Function jimpl_BasicStoreFrontInterface_getHomeHostNamePath_10() As String Implements BasicStoreFrontInterface.getHomeHostNamePath
            Return Me.getHomeHostNamePath()
        End Function

        Private Function jimpl_BasicStoreFrontInterface_getHostName_11() As String Implements BasicStoreFrontInterface.getHostName
            Return Me.getHostName()
        End Function

        Private Function jimpl_BasicStoreFrontInterface_getHostNamePath_12() As String Implements BasicStoreFrontInterface.getHostNamePath
            Return Me.getHostNamePath()
        End Function

        Private Function jimpl_BasicStoreFrontInterface_getTestHomeHostName_13() As String Implements BasicStoreFrontInterface.getTestHomeHostName
            Return Me.getTestHomeHostName()
        End Function

        Private Function jimpl_BasicStoreFrontInterface_getTestHomeHostNamePath_14() As String Implements BasicStoreFrontInterface.getTestHomeHostNamePath
            Return Me.getTestHomeHostNamePath()
        End Function

        Private Function jimpl_BasicStoreFrontInterface_getTestHostName_15() As String Implements BasicStoreFrontInterface.getTestHostName
            Return Me.getTestHostName()
        End Function

        Private Function jimpl_BasicStoreFrontInterface_getTestHostNamePath_16() As String Implements BasicStoreFrontInterface.getTestHostNamePath
            Return Me.getTestHostNamePath()
        End Function

        Private Function jimpl_BasicStoreFrontInterface_getStaticPath_17() As String Implements BasicStoreFrontInterface.getStaticPath
            Return Me.getStaticPath()
        End Function

        Private Function jimpl_BasicStoreFrontInterface_getCategoryPath_18() As String Implements BasicStoreFrontInterface.getCategoryPath
            Return Me.getCategoryPath()
        End Function

        Private Function jimpl_BasicStoreFrontInterface_getSubStores_19() As BasicArrayList Implements BasicStoreFrontInterface.getSubStores
            Return Me.getSubStores()
        End Function

        Private Function jimpl_BasicStoreFrontInterface_getTagLocation_20() As String Implements BasicStoreFrontInterface.getTagLocation
            Return Me.getTagLocation()
        End Function

        Private Function jimpl_BasicStoreFrontInterface_getPackageLocation_21() As String Implements BasicStoreFrontInterface.getPackageLocation
            Return Me.getPackageLocation()
        End Function

        Private Function jimpl_BasicStoreFrontInterface_getInventoryControl_22() As String Implements BasicStoreFrontInterface.getInventoryControl
            Return Me.getInventoryControl()
        End Function

        Private Function jimpl_BasicStoreFrontInterface_getFtp_23() As String Implements BasicStoreFrontInterface.getFtp
            Return Me.getFtp()
        End Function

        Private Function jimpl_BasicStoreFrontInterface_getFtpPath_24() As String Implements BasicStoreFrontInterface.getFtpPath
            Return Me.getFtpPath()
        End Function

        Private Function jimpl_BasicStoreFrontInterface_getFtpUserName_25() As String Implements BasicStoreFrontInterface.getFtpUserName
            Return Me.getFtpUserName()
        End Function

        Private Function jimpl_BasicStoreFrontInterface_getFtpPassword_26() As String Implements BasicStoreFrontInterface.getFtpPassword
            Return Me.getFtpPassword()
        End Function

        Private Function jimpl_BasicStoreFrontInterface_getTestFtp_27() As String Implements BasicStoreFrontInterface.getTestFtp
            Return Me.getTestFtp()
        End Function

        Private Function jimpl_BasicStoreFrontInterface_getTestFtpPath_28() As String Implements BasicStoreFrontInterface.getTestFtpPath
            Return Me.getTestFtpPath()
        End Function

        Private Function jimpl_BasicStoreFrontInterface_getTestFtpUserName_29() As String Implements BasicStoreFrontInterface.getTestFtpUserName
            Return Me.getTestFtpUserName()
        End Function

        Private Function jimpl_BasicStoreFrontInterface_getTestFtpPassword_30() As String Implements BasicStoreFrontInterface.getTestFtpPassword
            Return Me.getTestFtpPassword()
        End Function

        Private Function jimpl_BasicStoreFrontInterface_getTimeCreated_31() As String Implements BasicStoreFrontInterface.getTimeCreated
            Return Me.getTimeCreated()
        End Function

        Private Function jimpl_BasicStoreFrontInterface_getLastModified_32() As String Implements BasicStoreFrontInterface.getLastModified
            Return Me.getLastModified()
        End Function
    End Class

End Namespace

