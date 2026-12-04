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

    Public Class StoreFront
        Implements StoreFrontInterface
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_directory As Directory
        Public f_stringUtil As StringUtil
        Public f_abPathUtil As AbPathUtil
        Public f_name As String
        Public f_basketName As String
        Public f_homeHostName As String
        Public f_homeHostNamePath As AbPath
        Public f_hostName As String
        Public f_hostNamePath As AbPath
        Public f_testHomeHostName As String
        Public f_testHomeHostNamePath As AbPath
        Public f_testHostName As String
        Public f_testHostNamePath As AbPath
        Public f_imagePath As AbPath
        Public f_staticPath As AbPath
        Public f_categoryPath As AbPath
        Public f_inventoryControl As String
        Public f_contextConfigurationInterface As ContextConfigurationInterface
        Public f_subStores As String
        Public f_tagLocation As String
        Public f_packageLocation As String
        Public f_ftp As String
        Public f_ftpPath As AbPath
        Public f_ftpUserName As String
        Public f_ftpPassword As String
        Public f_testFtp As String
        Public f_testFtpPath As AbPath
        Public f_testFtpUserName As String
        Public f_testFtpPassword As String
        Public f_timeCreated As String
        Public f_lastModified As String
        Public f_MINCHAR As Integer
        Public f_MINSTORENAMELENGTH As Integer
        Public f_MAXCHAR As Integer
        Public f_EMPTY_STRING As String
        Public f_ONE_EMPTY_STRING_ARRAY As String()
        Public Shared f_RESOURCES As String

        Shared Sub New()
            StoreFront.f_RESOURCES = " Resources" & JR.str(AbPathData.getInstance().f_SEPARATOR)
        End Sub

        Private Sub jfields_StoreFront()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
            Me.f_directory = Directory.getInstance()
            Me.f_stringUtil = StringUtil.getInstance()
            Me.f_abPathUtil = AbPathUtil.getInstance()
            Me.f_name = Me.f_stringUtil.f_EMPTY_STRING
            Me.f_basketName = Me.f_stringUtil.f_EMPTY_STRING
            Me.f_homeHostName = Me.f_stringUtil.f_EMPTY_STRING
            Me.f_homeHostNamePath = Me.f_abPathUtil.f_NO_ABPATH
            Me.f_hostName = Me.f_stringUtil.f_EMPTY_STRING
            Me.f_hostNamePath = Me.f_abPathUtil.f_NO_ABPATH
            Me.f_testHomeHostName = Me.f_stringUtil.f_EMPTY_STRING
            Me.f_testHomeHostNamePath = Me.f_abPathUtil.f_NO_ABPATH
            Me.f_testHostName = Me.f_stringUtil.f_EMPTY_STRING
            Me.f_testHostNamePath = Me.f_abPathUtil.f_NO_ABPATH
            Me.f_imagePath = Me.f_abPathUtil.f_NO_ABPATH
            Me.f_staticPath = Me.f_abPathUtil.f_NO_ABPATH
            Me.f_categoryPath = Me.f_abPathUtil.f_NO_ABPATH
            Me.f_inventoryControl = Me.f_stringUtil.f_EMPTY_STRING
            Me.f_subStores = Me.f_stringUtil.f_EMPTY_STRING
            Me.f_tagLocation = Me.f_stringUtil.f_EMPTY_STRING
            Me.f_packageLocation = Me.f_stringUtil.f_EMPTY_STRING
            Me.f_ftp = Me.f_stringUtil.f_EMPTY_STRING
            Me.f_ftpPath = Me.f_abPathUtil.f_NO_ABPATH
            Me.f_ftpUserName = Me.f_stringUtil.f_EMPTY_STRING
            Me.f_ftpPassword = Me.f_stringUtil.f_EMPTY_STRING
            Me.f_testFtp = Me.f_stringUtil.f_EMPTY_STRING
            Me.f_testFtpPath = Me.f_abPathUtil.f_NO_ABPATH
            Me.f_testFtpUserName = Me.f_stringUtil.f_EMPTY_STRING
            Me.f_testFtpPassword = Me.f_stringUtil.f_EMPTY_STRING
            Me.f_timeCreated = Me.f_stringUtil.f_EMPTY_STRING
            Me.f_lastModified = Me.f_stringUtil.f_EMPTY_STRING
            Me.f_MINCHAR = 0
            Me.f_MINSTORENAMELENGTH = 1
            Me.f_MAXCHAR = 255
            Me.f_EMPTY_STRING = StringUtil.getInstance().f_EMPTY_STRING
            Me.f_ONE_EMPTY_STRING_ARRAY = StringUtil.getInstance().f_ONE_EMPTY_STRING_ARRAY
        End Sub
    

        Public Sub New()
            Me.jfields_StoreFront()
        Me.f_contextConfigurationInterface = New ContextConfiguration()
        End Sub
    

        Public Sub New(ByVal request As HttpServletRequest)
            Me.jfields_StoreFront()
        Me.getFormData(New RequestParams(request).toHashMap())
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_EMAILLOGGING) Then
            Me.f_logUtil.putF("TWB- needs update for adding and updating context configuration - currently defaults to admin context config", Me, "StoreFront")
        End If
        Me.setContextConfigurationInterface(ContextConfigurationInterfaceFactory.getInstance().getInstance("Admin"))
        End Sub
    

        Public Sub New(ByVal hashMap As HashMap)
            Me.jfields_StoreFront()
        Me.getFormData(hashMap)
        Dim domDocumentString As String = CType(hashMap.[get](StoreFrontData.getInstance().f_CONFIGURATION), String)
        If domDocumentString Is Nothing Then
            Dim document_ As Document = DomDocumentHelper.create(domDocumentString)
            Me.setContextConfigurationInterface(ContextConfigurationInterfaceFactory.getInstance().getInstance(document_))
        End If
        End Sub
    

        Public Overloads Function isColumn(ByVal columnName As String) As Boolean
        If (JString.compareTo(columnName, StoreFrontData.getInstance().f_NAME) = 0) OrElse (JString.compareTo(columnName, UserData.f_MAINEMAIL) = 0) Then
            Return True
        Else
            Return False
        End If
        End Function
    

        Public Overloads Function createPath(ByVal key As String, ByVal hashMap As HashMap) As AbPath
        Return New AbPath(Me.create(Me.f_EMPTY_STRING, key, hashMap), StringUtil.getInstance().f_EMPTY_STRING)
        End Function
    

        Public Overloads Function createPath(ByVal append As String, ByVal key As String, ByVal hashMap As HashMap) As AbPath
        Return New AbPath(Me.create(append, key, hashMap), StringUtil.getInstance().f_EMPTY_STRING)
        End Function
    

        Public Overloads Function [get](ByVal key As String, ByVal hashMap As HashMap) As String
        Return Me.create(Me.f_EMPTY_STRING, key, hashMap)
        End Function
    

        Public Overloads Function create(ByVal append As String, ByVal key As String, ByVal hashMap As HashMap) As String
        Dim path As String = CType(hashMap.[get](key), String)
        If StringValidationUtil.getInstance().isEmpty(path) Then
            Return Me.f_EMPTY_STRING
        Else
            If Me.isColumn(path) Then
                Return JR.str(CType(hashMap.[get](path), String)) & JR.str(append)
            Else
                Return path
            End If
        End If
        End Function
    

        Public Overloads Sub getFormData(ByVal storeHashMap As HashMap)
        Dim storeFrontData_ As StoreFrontData = StoreFrontData.getInstance()
        Me.f_name = CType(storeHashMap.[get](storeFrontData_.f_NAME), String)
        Me.f_basketName = CType(storeHashMap.[get](storeFrontData_.f_NAME), String)
        Me.f_homeHostName = CType(storeHashMap.[get](storeFrontData_.f_HOMEHOSTNAME), String)
        Me.f_homeHostNamePath = Me.createPath(storeFrontData_.f_HOMEHOSTNAMEPATH, storeHashMap)
        Me.f_hostName = CType(storeHashMap.[get](storeFrontData_.f_HOSTNAME), String)
        Me.f_hostNamePath = Me.createPath(storeFrontData_.f_HOSTNAMEPATH, storeHashMap)
        Me.f_testHomeHostName = CType(storeHashMap.[get](storeFrontData_.f_TESTHOMEHOSTNAME), String)
        Me.f_testHomeHostNamePath = Me.createPath(storeFrontData_.f_TESTHOMEHOSTNAMEPATH, storeHashMap)
        Me.f_testHostName = CType(storeHashMap.[get](storeFrontData_.f_TESTHOSTNAME), String)
        Me.f_testHostNamePath = Me.createPath(storeFrontData_.f_TESTHOSTNAMEPATH, storeHashMap)
        Me.f_imagePath = Me.createPath(StoreFront.f_RESOURCES, storeFrontData_.f_IMAGEPATH, storeHashMap)
        Me.f_staticPath = Me.createPath(" Products" & JR.str(AbPathData.getInstance().f_SEPARATOR), storeFrontData_.f_STATICPATH, storeHashMap)
        Me.f_categoryPath = Me.createPath(StoreFront.f_RESOURCES, storeFrontData_.f_CATEGORYPATH, storeHashMap)
        Me.f_inventoryControl = CType(storeHashMap.[get](storeFrontData_.f_INVENTORYCONTROL), String)
        Me.f_subStores = CType(storeHashMap.[get](storeFrontData_.f_SUBSTORES), String)
        Me.f_tagLocation = CType(storeHashMap.[get](storeFrontData_.f_TAGLOCATION), String)
        Me.f_packageLocation = CType(storeHashMap.[get](storeFrontData_.f_PACKAGELOCATION), String)
        Me.f_ftp = CType(storeHashMap.[get](storeFrontData_.f_FTP), String)
        Me.f_ftpPath = Me.createPath(storeFrontData_.f_FTPPATH, storeHashMap)
        Me.f_ftpUserName = CType(storeHashMap.[get](storeFrontData_.f_FTPUSERNAME), String)
        Me.f_ftpPassword = CType(storeHashMap.[get](storeFrontData_.f_FTPPASSWORD), String)
        Me.f_testFtp = CType(storeHashMap.[get](storeFrontData_.f_TESTFTP), String)
        Me.f_testFtpPath = Me.createPath(storeFrontData_.f_TESTFTPPATH, storeHashMap)
        Me.f_testFtpUserName = CType(storeHashMap.[get](storeFrontData_.f_TESTFTPUSERNAME), String)
        Me.f_testFtpPassword = CType(storeHashMap.[get](storeFrontData_.f_TESTFTPPASSWORD), String)
        Me.f_timeCreated = CType(storeHashMap.[get](EntryData.getInstance().f_TIMECREATED), String)
        Me.f_lastModified = CType(storeHashMap.[get](EntryData.getInstance().f_LASTMODIFIED), String)
        End Sub
    

        Public Overridable Overloads Function isNameValid() As Object
        If Not (StringValidationUtil.getInstance().isValidRequired(Me.f_name, Me.f_MINSTORENAMELENGTH, Me.f_MAXCHAR)) Then
            Return False
        Else
            Dim isEscapedCharactersContained As Boolean = False
            Dim storeNameEscaped As String = StringEscapeUtils.escapeHtml3(Me.f_name)
            If JString.compareTo(Me.f_name, storeNameEscaped) <> 0 Then
                isEscapedCharactersContained = True
            End If
            Dim stringValidationUtil_ As StringValidationUtil = StringValidationUtil.getInstance()
            Dim isSpacesContained As Boolean = False
            If stringValidationUtil_.containsSpaces(Me.f_name) Then
                isSpacesContained = True
            End If
            If isSpacesContained OrElse isEscapedCharactersContained Then
                Dim hashMap As HashMap = SpecialCharacterUtil.getHashMap()
                hashMap.put(New String() {CommonSeps.getInstance().f_SPACE}, Me.f_ONE_EMPTY_STRING_ARRAY)
                Me.f_name = New Replace(hashMap).all(Me.f_name)
            End If
        End If
        Return True
        End Function
    

        Public Overridable Overloads Function isValid() As Object
        Dim valid As Object = True
        valid = Me.isNameValid()
        Dim stringValidationUtil_ As StringValidationUtil = StringValidationUtil.getInstance()
        If Not (stringValidationUtil_.isValidRequired(Me.f_basketName, Me.f_MINCHAR, Me.f_MAXCHAR)) Then
            valid = False
        End If
        If Not (stringValidationUtil_.isValidRequired(Me.f_homeHostName, Me.f_MINCHAR, Me.f_MAXCHAR)) Then
            valid = False
        End If
        If Not (stringValidationUtil_.isValidNotRequired(JR.toString(Me.f_homeHostNamePath), Me.f_MINCHAR, Me.f_MAXCHAR)) Then
            valid = False
        End If
        If Not (stringValidationUtil_.isValidRequired(Me.f_hostName, Me.f_MINCHAR, Me.f_MAXCHAR)) Then
            valid = False
        End If
        If Not (stringValidationUtil_.isValidRequired(JR.toString(Me.f_hostNamePath), Me.f_MINCHAR, Me.f_MAXCHAR)) Then
            valid = False
        End If
        If Not (stringValidationUtil_.isValidNotRequired(Me.f_testHomeHostName, Me.f_MINCHAR, Me.f_MAXCHAR)) Then
            valid = False
        End If
        If Not (stringValidationUtil_.isValidNotRequired(JR.toString(Me.f_testHomeHostNamePath), Me.f_MINCHAR, Me.f_MAXCHAR)) Then
            valid = False
        End If
        If Not (stringValidationUtil_.isValidNotRequired(Me.f_testHostName, Me.f_MINCHAR, Me.f_MAXCHAR)) Then
            valid = False
        End If
        If Not (stringValidationUtil_.isValidNotRequired(JR.toString(Me.f_testHostNamePath), Me.f_MINCHAR, Me.f_MAXCHAR)) Then
            valid = False
        End If
        If Not (stringValidationUtil_.isValidRequired(JR.toString(Me.f_imagePath), Me.f_MINCHAR, Me.f_MAXCHAR)) Then
            valid = False
        End If
        If Not (stringValidationUtil_.isValidRequired(JR.toString(Me.f_staticPath), Me.f_MINCHAR, Me.f_MAXCHAR)) Then
            valid = False
        End If
        If Not (stringValidationUtil_.isValidRequired(JR.toString(Me.f_categoryPath), Me.f_MINCHAR, Me.f_MAXCHAR)) Then
            valid = False
        End If
        If Not (stringValidationUtil_.isValidRequired(Me.f_inventoryControl, Me.f_MINCHAR, Me.f_MAXCHAR)) Then
            valid = False
        End If
        If Not (stringValidationUtil_.isValidNotRequired(Me.f_subStores, Me.f_MINCHAR, Me.f_MAXCHAR)) Then
            valid = False
        End If
        If Not (stringValidationUtil_.isValidNotRequired(Me.f_tagLocation, Me.f_MINCHAR, Me.f_MAXCHAR)) Then
            valid = False
        End If
        If Not (stringValidationUtil_.isValidRequired(Me.f_packageLocation, Me.f_MINCHAR, Me.f_MAXCHAR)) Then
            valid = False
        End If
        If Not (stringValidationUtil_.isValidNotRequired(Me.f_ftp, Me.f_MINCHAR, Me.f_MAXCHAR)) Then
            valid = False
        End If
        If Not (stringValidationUtil_.isValidNotRequired(JR.toString(Me.f_ftpPath), Me.f_MINCHAR, Me.f_MAXCHAR)) Then
            valid = False
        End If
        If Not (stringValidationUtil_.isValidNotRequired(Me.f_ftpUserName, Me.f_MINCHAR, Me.f_MAXCHAR)) Then
            valid = False
        End If
        If Not (stringValidationUtil_.isValidNotRequired(Me.f_ftpPassword, Me.f_MINCHAR, Me.f_MAXCHAR)) Then
            valid = False
        End If
        If Not (stringValidationUtil_.isValidNotRequired(Me.f_testFtp, Me.f_MINCHAR, Me.f_MAXCHAR)) Then
            valid = False
        End If
        If Not (stringValidationUtil_.isValidNotRequired(JR.toString(Me.f_testFtpPath), Me.f_MINCHAR, Me.f_MAXCHAR)) Then
            valid = False
        End If
        If Not (stringValidationUtil_.isValidNotRequired(Me.f_testFtpUserName, Me.f_MINCHAR, Me.f_MAXCHAR)) Then
            valid = False
        End If
        If Not (stringValidationUtil_.isValidNotRequired(Me.f_testFtpPassword, Me.f_MINCHAR, Me.f_MAXCHAR)) Then
            valid = False
        End If
        If JR.booleanValue(valid) = True Then
            Return True
        Else
            Return False
        End If
        End Function
    

        Public Overridable Overloads Function nameValidationInfo() As String
        Dim stringValidationUtil_ As StringValidationUtil = StringValidationUtil.getInstance()
        If Not (stringValidationUtil_.isValidRequired(Me.f_name, Me.f_MINCHAR, Me.f_MAXCHAR)) Then
            Dim stringBuffer As StringMaker = New StringMaker()
            stringBuffer.append("Name is invalid. Must be < ")
            stringBuffer.appendint(Me.f_MAXCHAR)
            stringBuffer.append(" and > 0 characters.<br>")
            Return JR.toString(stringBuffer)
        End If
        Return Me.f_EMPTY_STRING
        End Function
    

        Public Overridable Overloads Function validationInfo() As String
        Try
            Dim stringValidationUtil_ As StringValidationUtil = StringValidationUtil.getInstance()
            Dim stringBuffer As StringMaker = New StringMaker()
            stringBuffer.append(Me.nameValidationInfo())
            If Not (stringValidationUtil_.isValidRequired(Me.f_basketName, Me.f_MINCHAR, Me.f_MAXCHAR)) Then
                stringBuffer.append("Basket name is invalid. Must be < ")
                stringBuffer.appendint(Me.f_MAXCHAR)
                stringBuffer.append(" and > 0 characters.<br>")
            End If
            If Not (stringValidationUtil_.isValidRequired(Me.f_homeHostName, Me.f_MINCHAR, Me.f_MAXCHAR)) Then
                stringBuffer.append("Home host name is invalid. Must be < ")
                stringBuffer.appendint(Me.f_MAXCHAR)
                stringBuffer.append(" and > 0 characters.<br>")
            End If
            If Not (stringValidationUtil_.isValidNotRequired(JR.toString(Me.f_homeHostNamePath), Me.f_MINCHAR, Me.f_MAXCHAR)) Then
                stringBuffer.append("Home host name path is invalid. Must be < ")
                stringBuffer.appendint(Me.f_MAXCHAR)
                stringBuffer.append(" and > 0 characters.<br>")
            End If
            If Not (stringValidationUtil_.isValidRequired(Me.f_hostName, Me.f_MINCHAR, Me.f_MAXCHAR)) Then
                stringBuffer.append("Host name is invalid. Must be < ")
                stringBuffer.appendint(Me.f_MAXCHAR)
                stringBuffer.append(" and > 0 characters.<br>")
            End If
            If Not (stringValidationUtil_.isValidRequired(JR.toString(Me.f_hostNamePath), Me.f_MINCHAR, Me.f_MAXCHAR)) Then
                stringBuffer.append("Host name path is invalid. Must be < ")
                stringBuffer.appendint(Me.f_MAXCHAR)
                stringBuffer.append(" and > 0 characters.<br>")
            End If
            If Not (stringValidationUtil_.isValidNotRequired(Me.f_testHomeHostName, Me.f_MINCHAR, Me.f_MAXCHAR)) Then
                stringBuffer.append("Test home host name is invalid. Must be < " & JR.str(Me.f_MAXCHAR) & " and > 0 characters.<br>")
            End If
            If Not (stringValidationUtil_.isValidNotRequired(JR.toString(Me.f_testHomeHostNamePath), Me.f_MINCHAR, Me.f_MAXCHAR)) Then
                stringBuffer.append("Test home host name path is invalid. Must be < " & JR.str(Me.f_MAXCHAR) & " and > 0 characters.<br>")
            End If
            If Not (stringValidationUtil_.isValidNotRequired(Me.f_testHostName, Me.f_MINCHAR, Me.f_MAXCHAR)) Then
                stringBuffer.append("Test host name is invalid. Must be < " & JR.str(Me.f_MAXCHAR) & " and > 0 characters.<br>")
            End If
            If Not (stringValidationUtil_.isValidNotRequired(JR.toString(Me.f_testHostNamePath), Me.f_MINCHAR, Me.f_MAXCHAR)) Then
                stringBuffer.append("Test host name path is invalid. Must be < " & JR.str(Me.f_MAXCHAR) & " and > 0 characters.<br>")
            End If
            If Not (stringValidationUtil_.isValidRequired(JR.toString(Me.f_imagePath), Me.f_MINCHAR, Me.f_MAXCHAR)) Then
                stringBuffer.append("Image path is invalid. Must be < " & JR.str(Me.f_MAXCHAR) & " and > 0 characters.<br>")
            End If
            If Not (stringValidationUtil_.isValidRequired(JR.toString(Me.f_staticPath), Me.f_MINCHAR, Me.f_MAXCHAR)) Then
                stringBuffer.append("Static path is invalid. Must be < " & JR.str(Me.f_MAXCHAR) & " and > 0 characters.<br>")
            End If
            If Not (stringValidationUtil_.isValidRequired(JR.toString(Me.f_categoryPath), Me.f_MINCHAR, Me.f_MAXCHAR)) Then
                stringBuffer.append("Category path is invalid. Must be < " & JR.str(Me.f_MAXCHAR) & " and > 0 characters.<br>")
            End If
            If Not (stringValidationUtil_.isValidRequired(Me.f_inventoryControl, Me.f_MINCHAR, Me.f_MAXCHAR)) Then
                stringBuffer.append("Inventory control is invalid. Must be < " & JR.str(Me.f_MAXCHAR) & " and > 0 characters.<br>")
            End If
            If Not (stringValidationUtil_.isValidNotRequired(Me.f_subStores, Me.f_MINCHAR, Me.f_MAXCHAR)) Then
                stringBuffer.append("Sub stores is invalid. Must be < " & JR.str(Me.f_MAXCHAR) & " and > 0 characters.<br>")
            End If
            If Not (stringValidationUtil_.isValidNotRequired(Me.f_tagLocation, Me.f_MINCHAR, Me.f_MAXCHAR)) Then
                stringBuffer.append("Tag location is invalid. Must be < " & JR.str(Me.f_MAXCHAR) & " and > 0 characters.<br>")
            End If
            If Not (stringValidationUtil_.isValidRequired(Me.f_packageLocation, Me.f_MINCHAR, Me.f_MAXCHAR)) Then
                stringBuffer.append("Package location is invalid. Must be < " & JR.str(Me.f_MAXCHAR) & " and > 0 characters.<br>")
            End If
            If Not (stringValidationUtil_.isValidNotRequired(Me.f_ftp, Me.f_MINCHAR, Me.f_MAXCHAR)) Then
                stringBuffer.append("Ftp is invalid. Must be < " & JR.str(Me.f_MAXCHAR) & " and > 0 characters.<br>")
            End If
            If Not (stringValidationUtil_.isValidNotRequired(JR.toString(Me.f_ftpPath), Me.f_MINCHAR, Me.f_MAXCHAR)) Then
                stringBuffer.append("Ftp path is invalid. Must be < " & JR.str(Me.f_MAXCHAR) & " and > 0 characters.<br>")
            End If
            If Not (stringValidationUtil_.isValidNotRequired(Me.f_ftpUserName, Me.f_MINCHAR, Me.f_MAXCHAR)) Then
                stringBuffer.append("Ftp username is invalid. Must be < " & JR.str(Me.f_MAXCHAR) & " and > 0 characters.<br>")
            End If
            If Not (stringValidationUtil_.isValidNotRequired(Me.f_ftpPassword, Me.f_MINCHAR, Me.f_MAXCHAR)) Then
                stringBuffer.append("Ftp password is invalid. Must be < " & JR.str(Me.f_MAXCHAR) & " and > 0 characters.<br>")
            End If
            If Not (stringValidationUtil_.isValidNotRequired(Me.f_testFtp, Me.f_MINCHAR, Me.f_MAXCHAR)) Then
                stringBuffer.append("Test ftp is invalid. Must be < " & JR.str(Me.f_MAXCHAR) & " and > 0 characters.<br>")
            End If
            If Not (stringValidationUtil_.isValidNotRequired(JR.toString(Me.f_testFtpPath), Me.f_MINCHAR, Me.f_MAXCHAR)) Then
                stringBuffer.append("Test ftp Path is invalid. Must be < " & JR.str(Me.f_MAXCHAR) & " and > 0 characters.<br>")
            End If
            If Not (stringValidationUtil_.isValidNotRequired(Me.f_testFtpUserName, Me.f_MINCHAR, Me.f_MAXCHAR)) Then
                stringBuffer.append("Test ftp username is invalid. Must be < " & JR.str(Me.f_MAXCHAR) & " and > 0 characters.<br>")
            End If
            If Not (stringValidationUtil_.isValidNotRequired(Me.f_testFtpPassword, Me.f_MINCHAR, Me.f_MAXCHAR)) Then
                stringBuffer.append("Test ftp password is invalid. Must be < " & JR.str(Me.f_MAXCHAR) & " and > 0 characters.<br>")
            End If
            Return JR.toString(stringBuffer)
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGSERROR) Then
                Me.f_logUtil.put("Failed to generate validation error info", Me, "validationInfo()", e)
            End If
            Return "Error Validating Form"
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Function getTestHtmlPath() As String
        Return JR.str(URLGLOBALS.getTestHtmlPath()) & JR.str(Me.getCurrentHostNamePath())
        End Function
    

        Public Overridable Overloads Function getCurrentHostName() As String
        Dim location As String = Me.f_EMPTY_STRING
        If URLGLOBALS.isTestingMode() Then
            location = Me.getTestHostName()
        Else
            location = Me.getHostName()
        End If
        Return location
        End Function
    

        Public Overridable Overloads Function getCurrentHostNamePath() As String
        Dim location As String = Me.f_EMPTY_STRING
        If URLGLOBALS.isTestingMode() Then
            location = Me.getTestHostNamePath()
        Else
            location = Me.getHostNamePath()
        End If
        Return location
        End Function
    

        Public Overridable Overloads Function getCurrentHomeHostName() As String
        Dim location As String = Me.f_EMPTY_STRING
        If URLGLOBALS.isTestingMode() Then
            location = Me.getTestHomeHostName()
        Else
            location = Me.getHomeHostName()
        End If
        Return location
        End Function
    

        Public Overridable Overloads Function getCurrentHomeHostNamePath() As String
        Dim location As String = Me.f_EMPTY_STRING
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
    

        Public Overridable Overloads Function getBasketName() As String
        Return Me.f_basketName
        End Function
    

        Public Overridable Overloads Function getHomeHostName() As String
        Return Me.f_homeHostName
        End Function
    

        Public Overridable Overloads Function getHomeHostNamePath() As String
        Return JR.toString(Me.f_homeHostNamePath)
        End Function
    

        Public Overridable Overloads Function getHostName() As String
        Return Me.f_hostName
        End Function
    

        Public Overridable Overloads Function getHostNamePath() As String
        Return JR.toString(Me.f_hostNamePath)
        End Function
    

        Public Overridable Overloads Function getTestHomeHostName() As String
        Return Me.f_testHomeHostName
        End Function
    

        Public Overridable Overloads Function getTestHomeHostNamePath() As String
        Return JR.toString(Me.f_testHomeHostNamePath)
        End Function
    

        Public Overridable Overloads Function getTestHostName() As String
        Return Me.f_testHostName
        End Function
    

        Public Overridable Overloads Function getTestHostNamePath() As String
        Return JR.toString(Me.f_testHostNamePath)
        End Function
    

        Public Overridable Overloads Function getStaticPath() As String
        Return JR.toString(Me.f_staticPath)
        End Function
    

        Public Overridable Overloads Function getCategoryPath() As String
        Return JR.toString(Me.f_categoryPath)
        End Function
    

        Public Overridable Overloads Function getInventoryControl() As String
        Return Me.f_inventoryControl
        End Function
    

        Public Overridable Overloads Function getSubStores() As BasicArrayList
        Try
            Dim tokenizer_ As Tokenizer = New Tokenizer(CommonSeps.getInstance().f_SEMICOLON)
            Dim subStoreVector As BasicArrayList = tokenizer_.getTokensFromString(Me.f_subStores, New BasicArrayListD())
            Return subStoreVector
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e As JException = jt2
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
        Return JR.toString(Me.f_ftpPath)
        End Function
    

        Public Overridable Overloads Function getTestFtpPath() As String
        Return JR.toString(Me.f_testFtpPath)
        End Function
    

        Public Overridable Overloads Function getTimeCreated() As String
        Return Me.f_timeCreated
        End Function
    

        Public Overridable Overloads Function getLastModified() As String
        Return Me.f_lastModified
        End Function
    

        Public Overridable Overloads Sub setName(ByVal value As String)
        Me.f_name = value
        End Sub
    

        Public Overridable Overloads Sub setBasketName(ByVal value As String)
        Me.f_basketName = value
        End Sub
    

        Public Overridable Overloads Sub setHomeHostName(ByVal value As String)
        Me.f_homeHostName = value
        End Sub
    

        Public Overridable Overloads Sub setHomeHostNamePath(ByVal value As String)
        Me.f_homeHostNamePath = New AbPath(value, StringUtil.getInstance().f_EMPTY_STRING)
        End Sub
    

        Public Overridable Overloads Sub setHostName(ByVal value As String)
        Me.f_hostName = value
        End Sub
    

        Public Overridable Overloads Sub setHostNamePath(ByVal value As String)
        Me.f_hostNamePath = New AbPath(value, StringUtil.getInstance().f_EMPTY_STRING)
        End Sub
    

        Public Overridable Overloads Sub setTestHomeHostName(ByVal value As String)
        Me.f_testHomeHostName = value
        End Sub
    

        Public Overridable Overloads Sub setTestHomeHostNamePath(ByVal value As String)
        Me.f_testHomeHostNamePath = New AbPath(value, StringUtil.getInstance().f_EMPTY_STRING)
        End Sub
    

        Public Overridable Overloads Sub setTestHostName(ByVal value As String)
        Me.f_testHostName = value
        End Sub
    

        Public Overridable Overloads Sub setTestHostNamePath(ByVal value As String)
        Me.f_testHostNamePath = New AbPath(value, StringUtil.getInstance().f_EMPTY_STRING)
        End Sub
    

        Public Overridable Overloads Sub setImagePath(ByVal value As String)
        Me.f_imagePath = New AbPath(value, StringUtil.getInstance().f_EMPTY_STRING)
        End Sub
    

        Public Overridable Overloads Sub setStaticPath(ByVal value As String)
        Me.f_staticPath = New AbPath(value, StringUtil.getInstance().f_EMPTY_STRING)
        End Sub
    

        Public Overridable Overloads Sub setCategoryPath(ByVal value As String)
        Me.f_categoryPath = New AbPath(value, StringUtil.getInstance().f_EMPTY_STRING)
        End Sub
    

        Public Overridable Overloads Sub setSubStores(ByVal value As String)
        Me.f_subStores = value
        End Sub
    

        Public Overridable Overloads Sub setTagLocation(ByVal value As String)
        Me.f_tagLocation = value
        End Sub
    

        Public Overridable Overloads Sub setPackageLocation(ByVal value As String)
        Me.f_packageLocation = value
        End Sub
    

        Public Overridable Overloads Sub setInventoryControl(ByVal value As String)
        Me.f_inventoryControl = value
        End Sub
    

        Public Overridable Overloads Sub getPackageLocation(ByVal value As String)
        Me.f_packageLocation = value
        End Sub
    

        Public Overridable Overloads Sub setFtp(ByVal value As String)
        Me.f_ftp = value
        End Sub
    

        Public Overridable Overloads Sub setFtpUserName(ByVal value As String)
        Me.f_ftpUserName = value
        End Sub
    

        Public Overridable Overloads Sub setFtpPassword(ByVal value As String)
        Me.f_ftpPassword = value
        End Sub
    

        Public Overridable Overloads Sub setTestFtp(ByVal value As String)
        Me.f_testFtp = value
        End Sub
    

        Public Overridable Overloads Sub setTestFtpUserName(ByVal value As String)
        Me.f_testFtpUserName = value
        End Sub
    

        Public Overridable Overloads Sub setTestFtpPassword(ByVal value As String)
        Me.f_testFtpPassword = value
        End Sub
    

        Public Overridable Overloads Sub setTimeCreated(ByVal value As String)
        Me.f_timeCreated = value
        End Sub
    

        Public Overridable Overloads Sub setLastModified(ByVal value As String)
        Me.f_lastModified = value
        End Sub
    

        Public Overridable Overloads Sub setFtpPath(ByVal value As String)
        Me.f_ftpPath = New AbPath(value, StringUtil.getInstance().f_EMPTY_STRING)
        End Sub
    

        Public Overridable Overloads Sub setTestFtpPath(ByVal value As String)
        Me.f_testFtpPath = New AbPath(value, StringUtil.getInstance().f_EMPTY_STRING)
        End Sub
    

        Public Overloads Function createDirectories() As Boolean
        Dim storeAbPath As AbPath = New AbPath(JR.str(URLGLOBALS.getWebappPath()) & JR.str(Me.getCurrentHomeHostNamePath()), StringUtil.getInstance().f_EMPTY_STRING)
        If Not (Me.f_directory.create(storeAbPath)) Then
            Return False
        End If
        If Not (Me.f_directory.create(New AbPath(JR.str(storeAbPath) & JR.str(Me.getCategoryPath()), StringUtil.getInstance().f_EMPTY_STRING))) Then
            Return False
        End If
        If Not (Me.f_directory.create(New AbPath(JR.str(storeAbPath) & JR.str(Me.getStaticPath()), StringUtil.getInstance().f_EMPTY_STRING))) Then
            Return False
        End If
        Return True
        End Function
    

        Public Overridable Overloads Sub install(ByVal current As Integer, ByVal total As Integer)
        Try
            If Not (Me.createDirectories()) Then
                Throw JR.toThrow(New JException("Unable to create store directories"))
            End If
            Dim stringBuffer As StringMaker = New StringMaker()
            stringBuffer.delete(0, stringBuffer.length())
            stringBuffer.append(URLGLOBALS.getMainPath())
            stringBuffer.append(FREEBLISKET_PATH_GLOBALS.getInstance().f_XSLPATH)
            Dim viewPath As String = JR.toString(stringBuffer)
            stringBuffer.delete(0, stringBuffer.length())
            stringBuffer.append(viewPath)
            stringBuffer.append(FREEBLISKET_PATH_GLOBALS.getInstance().f_INSTALLPATH)
            Dim fromDirectoryAbPath As AbPath = New AbPath(JR.toString(stringBuffer), StringUtil.getInstance().f_EMPTY_STRING)
            stringBuffer.delete(0, stringBuffer.length())
            stringBuffer.append(viewPath)
            stringBuffer.append("special")
            stringBuffer.append(AbPathData.getInstance().f_SEPARATOR)
            Dim fromSpecialDirectoryAbPath As AbPath = New AbPath(JR.toString(stringBuffer), StringUtil.getInstance().f_EMPTY_STRING)
            stringBuffer.delete(0, stringBuffer.length())
            stringBuffer.append(viewPath)
            stringBuffer.append(Me.getName())
            stringBuffer.append(AbPathData.getInstance().f_SEPARATOR)
            Dim toDirectoryAbPath As AbPath = New AbPath(JR.toString(stringBuffer), StringUtil.getInstance().f_EMPTY_STRING)
            If current = 0 Then
                If Not (Me.f_directory.create(toDirectoryAbPath)) Then
                    Throw JR.toThrow(New JException("Unable to create store view directory: " & JR.str(JR.toString(toDirectoryAbPath))))
                End If
            End If
            Dim viewTotal As Integer = (total * 85) \ 100
            Dim installTotal As Integer = (total * 93) \ 100
            If current < viewTotal Then
                Dim file_ As AbFile = AbFile.createAbFileFromAbPath(fromSpecialDirectoryAbPath)
                If file_.isDirectory() Then
                    Dim halfViewTotal As Integer = viewTotal \ 2
                    If current < halfViewTotal Then
                        Me.installViews(fromSpecialDirectoryAbPath, toDirectoryAbPath, current, halfViewTotal)
                    ElseIf current < viewTotal Then
                        Me.installViews(fromDirectoryAbPath, toDirectoryAbPath, current - halfViewTotal, viewTotal - halfViewTotal)
                    End If
                Else
                    Me.installViews(fromDirectoryAbPath, toDirectoryAbPath, current, viewTotal)
                End If
            ElseIf current < installTotal Then
                Me.installResources(fromDirectoryAbPath, current - viewTotal, installTotal - viewTotal)
            Else
                Me.installMedia(fromDirectoryAbPath, current - installTotal, total - installTotal)
            End If
        Catch jex3 As System.Exception
            Dim jt3 As Object = JR.throwable(jex3)
            If TypeOf jt3 Is JException Then
                Dim e As JException = jt3
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGSERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "install()", e)
            End If
            Throw JR.toThrow(e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overloads Sub installViews(ByVal fromDirectoryAbPath As AbPath, ByVal toDirectoryAbPath As AbPath, ByVal current As Integer, ByVal total As Integer)
        FileUtil.getInstance().copyDirectoryPortion(fromDirectoryAbPath, toDirectoryAbPath, True, False, current, total)
        End Sub
    

        Public Overloads Sub installResources(ByVal fromDirectoryAbPath As AbPath, ByVal current As Integer, ByVal total As Integer)
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append(JR.toString(fromDirectoryAbPath))
        stringBuffer.append(AbPathData.getInstance().f_SEPARATOR)
        stringBuffer.append("Resources")
        stringBuffer.append(AbPathData.getInstance().f_SEPARATOR)
        Dim installCategoryAbPath As AbPath = New AbPath(JR.toString(stringBuffer), StringUtil.getInstance().f_EMPTY_STRING)
        stringBuffer.delete(0, stringBuffer.length())
        stringBuffer.append(URLGLOBALS.getMainPath())
        stringBuffer.append(Me.getCurrentHomeHostNamePath())
        stringBuffer.append(AbPathData.getInstance().f_SEPARATOR)
        stringBuffer.append(Me.getCategoryPath())
        Dim categoryAbPath As AbPath = New AbPath(JR.toString(stringBuffer), StringUtil.getInstance().f_EMPTY_STRING)
        FileUtil.getInstance().copyDirectoryPortion(installCategoryAbPath, categoryAbPath, True, False, current, total)
        End Sub
    

        Public Overloads Sub installMedia(ByVal fromDirectoryAbPath As AbPath, ByVal current As Integer, ByVal total As Integer)
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append(JR.toString(fromDirectoryAbPath))
        stringBuffer.append(AbPathData.getInstance().f_SEPARATOR)
        stringBuffer.append(FREEBLISKET_PATH_GLOBALS.getInstance().f_TEMPLATEPATH)
        stringBuffer.append("images")
        stringBuffer.append(AbPathData.getInstance().f_SEPARATOR)
        Dim viewStoreImagesDirectoryAbPath As AbPath = New AbPath(JR.toString(stringBuffer), StringUtil.getInstance().f_EMPTY_STRING)
        Dim storeAbPath As AbPath = New AbPath(JR.str(URLGLOBALS.getWebappPath()) & JR.str(Me.getCurrentHomeHostNamePath()), StringUtil.getInstance().f_EMPTY_STRING)
        FileUtil.getInstance().copyDirectoryPortion(viewStoreImagesDirectoryAbPath, storeAbPath, True, False, current, total)
        End Sub
    

        Public Overridable Overloads Function toVector() As BasicArrayList
        Dim dataVector As BasicArrayList = New BasicArrayListD()
        dataVector.add(Me.f_name)
        dataVector.add(Me.f_homeHostName)
        dataVector.add(JR.toString(Me.f_homeHostNamePath))
        dataVector.add(Me.f_hostName)
        dataVector.add(JR.toString(Me.f_hostNamePath))
        dataVector.add(Me.f_testHomeHostName)
        dataVector.add(JR.toString(Me.f_testHomeHostNamePath))
        dataVector.add(Me.f_testHostName)
        dataVector.add(JR.toString(Me.f_testHostNamePath))
        dataVector.add(JR.toString(Me.f_imagePath))
        dataVector.add(JR.toString(Me.f_staticPath))
        dataVector.add(JR.toString(Me.f_categoryPath))
        dataVector.add(Me.f_inventoryControl)
        Dim contextConfigurationDomDocumentMapping_ As ContextConfigurationDomDocumentMapping = New ContextConfigurationDomDocumentMapping(Me.getContextConfigurationInterface())
        dataVector.add(contextConfigurationDomDocumentMapping_.toDomDocumentString())
        dataVector.add(Me.f_subStores)
        dataVector.add(Me.f_tagLocation)
        dataVector.add(Me.f_packageLocation)
        dataVector.add(Me.f_ftp)
        dataVector.add(JR.toString(Me.f_ftpPath))
        dataVector.add(Me.f_ftpUserName)
        dataVector.add(Me.f_ftpPassword)
        dataVector.add(Me.f_testFtp)
        dataVector.add(JR.toString(Me.f_testFtpPath))
        dataVector.add(Me.f_testFtpUserName)
        dataVector.add(Me.f_testFtpPassword)
        Dim calendar_ As Calendar = Calendar.getInstance()
        Dim time As String = JString.newString(JR.toString(JR.boxLong(calendar_.getTimeInMillis())))
        dataVector.add(time)
        dataVector.add(time)
        Return dataVector
        End Function
    

        Public Overridable Overloads Function toHashMap() As HashMap
        Dim storeFrontData_ As StoreFrontData = StoreFrontData.getInstance()
        Dim dataHashMap As HashMap = StdUtil.getInstance().createHashMap()
        dataHashMap.put(storeFrontData_.f_NAME, Me.f_name)
        dataHashMap.put(storeFrontData_.f_HOMEHOSTNAME, Me.f_homeHostName)
        dataHashMap.put(storeFrontData_.f_HOMEHOSTNAMEPATH, JR.toString(Me.f_homeHostNamePath))
        dataHashMap.put(storeFrontData_.f_HOSTNAME, Me.f_hostName)
        dataHashMap.put(storeFrontData_.f_HOSTNAMEPATH, JR.toString(Me.f_hostNamePath))
        dataHashMap.put(storeFrontData_.f_TESTHOMEHOSTNAME, Me.f_testHomeHostName)
        dataHashMap.put(storeFrontData_.f_TESTHOMEHOSTNAMEPATH, JR.toString(Me.f_testHomeHostNamePath))
        dataHashMap.put(storeFrontData_.f_TESTHOSTNAME, Me.f_testHostName)
        dataHashMap.put(storeFrontData_.f_TESTHOSTNAMEPATH, JR.toString(Me.f_testHostNamePath))
        dataHashMap.put(storeFrontData_.f_IMAGEPATH, JR.toString(Me.f_imagePath))
        dataHashMap.put(storeFrontData_.f_STATICPATH, JR.toString(Me.f_staticPath))
        dataHashMap.put(storeFrontData_.f_CATEGORYPATH, JR.toString(Me.f_categoryPath))
        dataHashMap.put(storeFrontData_.f_INVENTORYCONTROL, Me.f_inventoryControl)
        Dim contextConfigurationDomDocumentMapping_ As ContextConfigurationDomDocumentMapping = New ContextConfigurationDomDocumentMapping(Me.getContextConfigurationInterface())
        dataHashMap.put(storeFrontData_.f_CONFIGURATION, contextConfigurationDomDocumentMapping_.toDomDocumentString())
        dataHashMap.put(storeFrontData_.f_SUBSTORES, Me.f_subStores)
        dataHashMap.put(storeFrontData_.f_TAGLOCATION, Me.f_tagLocation)
        dataHashMap.put(storeFrontData_.f_PACKAGELOCATION, Me.f_packageLocation)
        dataHashMap.put(storeFrontData_.f_FTP, Me.f_ftp)
        dataHashMap.put(storeFrontData_.f_FTPPATH, JR.toString(Me.f_ftpPath))
        dataHashMap.put(storeFrontData_.f_FTPUSERNAME, Me.f_ftpUserName)
        dataHashMap.put(storeFrontData_.f_FTPPASSWORD, Me.f_ftpPassword)
        dataHashMap.put(storeFrontData_.f_TESTFTP, Me.f_testFtp)
        dataHashMap.put(storeFrontData_.f_TESTFTPPATH, JR.toString(Me.f_testFtpPath))
        dataHashMap.put(storeFrontData_.f_TESTFTPUSERNAME, Me.f_testFtpUserName)
        dataHashMap.put(storeFrontData_.f_TESTFTPPASSWORD, Me.f_testFtpPassword)
        Dim calendar_ As Calendar = Calendar.getInstance()
        Dim time As String = JString.newString(JR.toString(JR.boxLong(calendar_.getTimeInMillis())))
        dataHashMap.put(EntryData.getInstance().f_LASTMODIFIED, time)
        Return dataHashMap
        End Function
    

        Public Overridable Overloads Function getKey() As Object
        Return CObj(Me.getName())
        End Function
    

        Public Overridable Overloads Function getContextConfigurationInterface() As ContextConfigurationInterface
        Return Me.f_contextConfigurationInterface
        End Function
    

        Public Overridable Overloads Sub setContextConfigurationInterface(ByVal contextConfigurationInterface_ As ContextConfigurationInterface)
        Me.f_contextConfigurationInterface = contextConfigurationInterface_
        End Sub

        Private Function jimpl_StoreFrontInterface_isNameValid_1() As Object Implements StoreFrontInterface.isNameValid
            Return Me.isNameValid()
        End Function

        Private Function jimpl_StoreFrontInterface_isValid_2() As Object Implements StoreFrontInterface.isValid
            Return Me.isValid()
        End Function

        Private Function jimpl_StoreFrontInterface_nameValidationInfo_3() As String Implements StoreFrontInterface.nameValidationInfo
            Return Me.nameValidationInfo()
        End Function

        Private Function jimpl_StoreFrontInterface_validationInfo_4() As String Implements StoreFrontInterface.validationInfo
            Return Me.validationInfo()
        End Function

        Private Function jimpl_StoreFrontInterface_getTestHtmlPath_5() As String Implements StoreFrontInterface.getTestHtmlPath
            Return Me.getTestHtmlPath()
        End Function

        Private Function jimpl_StoreFrontInterface_getCurrentHostName_6() As String Implements StoreFrontInterface.getCurrentHostName
            Return Me.getCurrentHostName()
        End Function

        Private Function jimpl_StoreFrontInterface_getCurrentHostNamePath_7() As String Implements StoreFrontInterface.getCurrentHostNamePath
            Return Me.getCurrentHostNamePath()
        End Function

        Private Function jimpl_StoreFrontInterface_getCurrentHomeHostName_8() As String Implements StoreFrontInterface.getCurrentHomeHostName
            Return Me.getCurrentHomeHostName()
        End Function

        Private Function jimpl_StoreFrontInterface_getCurrentHomeHostNamePath_9() As String Implements StoreFrontInterface.getCurrentHomeHostNamePath
            Return Me.getCurrentHomeHostNamePath()
        End Function

        Private Function jimpl_StoreFrontInterface_getName_10() As String Implements StoreFrontInterface.getName
            Return Me.getName()
        End Function

        Private Function jimpl_StoreFrontInterface_getBasketName_11() As String Implements StoreFrontInterface.getBasketName
            Return Me.getBasketName()
        End Function

        Private Function jimpl_StoreFrontInterface_getHomeHostName_12() As String Implements StoreFrontInterface.getHomeHostName
            Return Me.getHomeHostName()
        End Function

        Private Function jimpl_StoreFrontInterface_getHomeHostNamePath_13() As String Implements StoreFrontInterface.getHomeHostNamePath
            Return Me.getHomeHostNamePath()
        End Function

        Private Function jimpl_StoreFrontInterface_getHostName_14() As String Implements StoreFrontInterface.getHostName
            Return Me.getHostName()
        End Function

        Private Function jimpl_StoreFrontInterface_getHostNamePath_15() As String Implements StoreFrontInterface.getHostNamePath
            Return Me.getHostNamePath()
        End Function

        Private Function jimpl_StoreFrontInterface_getTestHomeHostName_16() As String Implements StoreFrontInterface.getTestHomeHostName
            Return Me.getTestHomeHostName()
        End Function

        Private Function jimpl_StoreFrontInterface_getTestHomeHostNamePath_17() As String Implements StoreFrontInterface.getTestHomeHostNamePath
            Return Me.getTestHomeHostNamePath()
        End Function

        Private Function jimpl_StoreFrontInterface_getTestHostName_18() As String Implements StoreFrontInterface.getTestHostName
            Return Me.getTestHostName()
        End Function

        Private Function jimpl_StoreFrontInterface_getTestHostNamePath_19() As String Implements StoreFrontInterface.getTestHostNamePath
            Return Me.getTestHostNamePath()
        End Function

        Private Function jimpl_StoreFrontInterface_getStaticPath_20() As String Implements StoreFrontInterface.getStaticPath
            Return Me.getStaticPath()
        End Function

        Private Function jimpl_StoreFrontInterface_getCategoryPath_21() As String Implements StoreFrontInterface.getCategoryPath
            Return Me.getCategoryPath()
        End Function

        Private Function jimpl_StoreFrontInterface_getSubStores_22() As BasicArrayList Implements StoreFrontInterface.getSubStores
            Return Me.getSubStores()
        End Function

        Private Function jimpl_StoreFrontInterface_getTagLocation_23() As String Implements StoreFrontInterface.getTagLocation
            Return Me.getTagLocation()
        End Function

        Private Function jimpl_StoreFrontInterface_getPackageLocation_24() As String Implements StoreFrontInterface.getPackageLocation
            Return Me.getPackageLocation()
        End Function

        Private Function jimpl_StoreFrontInterface_getInventoryControl_25() As String Implements StoreFrontInterface.getInventoryControl
            Return Me.getInventoryControl()
        End Function

        Private Function jimpl_StoreFrontInterface_getContextConfigurationInterface_26() As ContextConfigurationInterface Implements StoreFrontInterface.getContextConfigurationInterface
            Return Me.getContextConfigurationInterface()
        End Function

        Private Sub jimpl_StoreFrontInterface_setContextConfigurationInterface_27(ByVal jp0 As ContextConfigurationInterface) Implements StoreFrontInterface.setContextConfigurationInterface
            Me.setContextConfigurationInterface(jp0)
        End Sub

        Private Function jimpl_StoreFrontInterface_getFtp_28() As String Implements StoreFrontInterface.getFtp
            Return Me.getFtp()
        End Function

        Private Function jimpl_StoreFrontInterface_getFtpPath_29() As String Implements StoreFrontInterface.getFtpPath
            Return Me.getFtpPath()
        End Function

        Private Function jimpl_StoreFrontInterface_getFtpUserName_30() As String Implements StoreFrontInterface.getFtpUserName
            Return Me.getFtpUserName()
        End Function

        Private Function jimpl_StoreFrontInterface_getFtpPassword_31() As String Implements StoreFrontInterface.getFtpPassword
            Return Me.getFtpPassword()
        End Function

        Private Function jimpl_StoreFrontInterface_getTestFtp_32() As String Implements StoreFrontInterface.getTestFtp
            Return Me.getTestFtp()
        End Function

        Private Function jimpl_StoreFrontInterface_getTestFtpPath_33() As String Implements StoreFrontInterface.getTestFtpPath
            Return Me.getTestFtpPath()
        End Function

        Private Function jimpl_StoreFrontInterface_getTestFtpUserName_34() As String Implements StoreFrontInterface.getTestFtpUserName
            Return Me.getTestFtpUserName()
        End Function

        Private Function jimpl_StoreFrontInterface_getTestFtpPassword_35() As String Implements StoreFrontInterface.getTestFtpPassword
            Return Me.getTestFtpPassword()
        End Function

        Private Function jimpl_StoreFrontInterface_getTimeCreated_36() As String Implements StoreFrontInterface.getTimeCreated
            Return Me.getTimeCreated()
        End Function

        Private Function jimpl_StoreFrontInterface_getLastModified_37() As String Implements StoreFrontInterface.getLastModified
            Return Me.getLastModified()
        End Function

        Private Sub jimpl_StoreFrontInterface_setName_38(ByVal jp0 As String) Implements StoreFrontInterface.setName
            Me.setName(jp0)
        End Sub

        Private Sub jimpl_StoreFrontInterface_setBasketName_39(ByVal jp0 As String) Implements StoreFrontInterface.setBasketName
            Me.setBasketName(jp0)
        End Sub

        Private Sub jimpl_StoreFrontInterface_setHomeHostName_40(ByVal jp0 As String) Implements StoreFrontInterface.setHomeHostName
            Me.setHomeHostName(jp0)
        End Sub

        Private Sub jimpl_StoreFrontInterface_setHomeHostNamePath_41(ByVal jp0 As String) Implements StoreFrontInterface.setHomeHostNamePath
            Me.setHomeHostNamePath(jp0)
        End Sub

        Private Sub jimpl_StoreFrontInterface_setHostName_42(ByVal jp0 As String) Implements StoreFrontInterface.setHostName
            Me.setHostName(jp0)
        End Sub

        Private Sub jimpl_StoreFrontInterface_setHostNamePath_43(ByVal jp0 As String) Implements StoreFrontInterface.setHostNamePath
            Me.setHostNamePath(jp0)
        End Sub

        Private Sub jimpl_StoreFrontInterface_setTestHomeHostName_44(ByVal jp0 As String) Implements StoreFrontInterface.setTestHomeHostName
            Me.setTestHomeHostName(jp0)
        End Sub

        Private Sub jimpl_StoreFrontInterface_setTestHomeHostNamePath_45(ByVal jp0 As String) Implements StoreFrontInterface.setTestHomeHostNamePath
            Me.setTestHomeHostNamePath(jp0)
        End Sub

        Private Sub jimpl_StoreFrontInterface_setTestHostName_46(ByVal jp0 As String) Implements StoreFrontInterface.setTestHostName
            Me.setTestHostName(jp0)
        End Sub

        Private Sub jimpl_StoreFrontInterface_setTestHostNamePath_47(ByVal jp0 As String) Implements StoreFrontInterface.setTestHostNamePath
            Me.setTestHostNamePath(jp0)
        End Sub

        Private Sub jimpl_StoreFrontInterface_setImagePath_48(ByVal jp0 As String) Implements StoreFrontInterface.setImagePath
            Me.setImagePath(jp0)
        End Sub

        Private Sub jimpl_StoreFrontInterface_setStaticPath_49(ByVal jp0 As String) Implements StoreFrontInterface.setStaticPath
            Me.setStaticPath(jp0)
        End Sub

        Private Sub jimpl_StoreFrontInterface_setCategoryPath_50(ByVal jp0 As String) Implements StoreFrontInterface.setCategoryPath
            Me.setCategoryPath(jp0)
        End Sub

        Private Sub jimpl_StoreFrontInterface_setPackageLocation_51(ByVal jp0 As String) Implements StoreFrontInterface.setPackageLocation
            Me.setPackageLocation(jp0)
        End Sub

        Private Sub jimpl_StoreFrontInterface_setInventoryControl_52(ByVal jp0 As String) Implements StoreFrontInterface.setInventoryControl
            Me.setInventoryControl(jp0)
        End Sub

        Private Sub jimpl_StoreFrontInterface_setFtp_53(ByVal jp0 As String) Implements StoreFrontInterface.setFtp
            Me.setFtp(jp0)
        End Sub

        Private Sub jimpl_StoreFrontInterface_setFtpPath_54(ByVal jp0 As String) Implements StoreFrontInterface.setFtpPath
            Me.setFtpPath(jp0)
        End Sub

        Private Sub jimpl_StoreFrontInterface_setFtpUserName_55(ByVal jp0 As String) Implements StoreFrontInterface.setFtpUserName
            Me.setFtpUserName(jp0)
        End Sub

        Private Sub jimpl_StoreFrontInterface_setFtpPassword_56(ByVal jp0 As String) Implements StoreFrontInterface.setFtpPassword
            Me.setFtpPassword(jp0)
        End Sub

        Private Sub jimpl_StoreFrontInterface_setTestFtp_57(ByVal jp0 As String) Implements StoreFrontInterface.setTestFtp
            Me.setTestFtp(jp0)
        End Sub

        Private Sub jimpl_StoreFrontInterface_setTestFtpPath_58(ByVal jp0 As String) Implements StoreFrontInterface.setTestFtpPath
            Me.setTestFtpPath(jp0)
        End Sub

        Private Sub jimpl_StoreFrontInterface_setTestFtpUserName_59(ByVal jp0 As String) Implements StoreFrontInterface.setTestFtpUserName
            Me.setTestFtpUserName(jp0)
        End Sub

        Private Sub jimpl_StoreFrontInterface_setTestFtpPassword_60(ByVal jp0 As String) Implements StoreFrontInterface.setTestFtpPassword
            Me.setTestFtpPassword(jp0)
        End Sub

        Private Sub jimpl_StoreFrontInterface_setTimeCreated_61(ByVal jp0 As String) Implements StoreFrontInterface.setTimeCreated
            Me.setTimeCreated(jp0)
        End Sub

        Private Sub jimpl_StoreFrontInterface_setLastModified_62(ByVal jp0 As String) Implements StoreFrontInterface.setLastModified
            Me.setLastModified(jp0)
        End Sub

        Private Sub jimpl_StoreFrontInterface_install_63(ByVal jp0 As Integer, ByVal jp1 As Integer) Implements StoreFrontInterface.install
            Me.install(jp0, jp1)
        End Sub

        Private Function jimpl_TableMappingInterface_getKey_1() As Object Implements TableMappingInterface.getKey
            Return Me.getKey()
        End Function

        Private Function jimpl_TableMappingInterface_toVector_2() As BasicArrayList Implements TableMappingInterface.toVector
            Return Me.toVector()
        End Function

        Private Function jimpl_TableMappingInterface_toHashMap_3() As HashMap Implements TableMappingInterface.toHashMap
            Return Me.toHashMap()
        End Function
    End Class

End Namespace

