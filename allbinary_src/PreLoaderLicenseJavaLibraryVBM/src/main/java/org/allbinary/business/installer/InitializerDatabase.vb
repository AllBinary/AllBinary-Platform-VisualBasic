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

    Public Class InitializerDatabase
        Public f_logUtil As LogUtil
        Public f_adminDbUserName As String
        Public f_adminDbPassword As String
        Public f_adminJdbcDriver As String
        Public f_adminSchema As String
        Public f_adminServer As String
        Public f_adminPort As String
        Public f_initDb As DynamicInitDb
        Public Const f_MAXDB As Integer = 30
        Public Const f_MAX As Integer = 16
        Public Const f_MIN As Integer = 4
        Public Const f_MINPASSWORD As Integer = 0

        Private Sub jfields_InitializerDatabase()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New(ByVal abeClientInformation As AbeClientInformationInterface, ByVal map_ As Map)
            Me.jfields_InitializerDatabase()
        Dim stringBuffer As StringMaker = New StringMaker()
        Dim hashMap As HashMap = StdUtil.getInstance().createHashMap()
        Dim keys As [Set] = map_.keySet()
        Dim keyArray As Object() = keys.toArray()
        Dim size As Integer = keyArray.Length
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Dim key As String = CType(keyArray(index), String)
            Dim values As String() = CType(map_.[get](key), String())
            hashMap.put(JString.newString(key), JString.newString(values(0)))
            stringBuffer.delete(0, stringBuffer.length())
            stringBuffer.append("key: ")
            stringBuffer.append(key)
            stringBuffer.append(" Value: ")
            stringBuffer.append(values(0))
            Me.f_logUtil.putF(JR.toString(stringBuffer), Me, "getFormData()")
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        Me.getFormData(abeClientInformation, hashMap)
        End Sub
    

        Public Sub New(ByVal abeClientInformation As AbeClientInformationInterface, ByVal initHashMap As HashMap)
            Me.jfields_InitializerDatabase()
        Me.getFormData(abeClientInformation, initHashMap)
        End Sub
    

        Public Overridable Overloads Sub getFormData(ByVal abeClientInformation As AbeClientInformationInterface, ByVal hashMap As HashMap)
        Try
            Dim initializerData_ As InitializerData = InitializerData.getInstance()
            Me.setAdminDbUserName(CType(hashMap.[get](initializerData_.f_DBUSER), String))
            Me.setAdminDbPassword(CType(hashMap.[get](initializerData_.f_DBPASSWORD), String))
            Me.setAdminJdbcDriver(CType(hashMap.[get](initializerData_.f_ADMINJDBCDRIVER), String))
            Me.setAdminSchema(CType(hashMap.[get](initializerData_.f_ADMINSCHEMA), String))
            Me.setAdminServer(CType(hashMap.[get](initializerData_.f_ADMINSERVER), String))
            Me.setAdminPort(CType(hashMap.[get](initializerData_.f_ADMINPORT), String))
            Dim dbConnectionInfo_ As DbConnectionInfo = New DbConnectionInfo()
            Dim adminDbName As String = StringUtil.getInstance().f_EMPTY_STRING
            dbConnectionInfo_.setJdbcDriver(Me.getAdminJdbcDriver())
            dbConnectionInfo_.setName(adminDbName)
            dbConnectionInfo_.setUserName(Me.getAdminDbUserName())
            dbConnectionInfo_.setPassword(Me.getAdminDbPassword())
            dbConnectionInfo_.setSchema(Me.getAdminSchema())
            dbConnectionInfo_.setServer(Me.getAdminServer())
            dbConnectionInfo_.setPort(Me.getAdminPort())
            Me.f_initDb = New DynamicInitDb(abeClientInformation, CType(dbConnectionInfo_, DatabaseConnectionInfoInterface))
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Me.f_logUtil.put("Unable to get form data", Me, "getFormData()", e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overloads Function isJdbcDriverValid(ByVal jdbcDriverClassPathString As String) As Boolean
        Try
            String.forName(jdbcDriverClassPathString).newInstance()
            Return True
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_PRELOADERERROR) Then
                Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
                Me.f_logUtil.put(commonStrings_.f_EXCEPTION, Me, commonStrings_.f_IS_VALID, e)
            End If
            Return False
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Function isValid() As Boolean
        Dim isValid_ As Boolean = True
        If Not (Me.isJdbcDriverValid(Me.f_adminJdbcDriver)) Then
            isValid_ = False
        End If
        Dim stringValidationUtil_ As StringValidationUtil = StringValidationUtil.getInstance()
        If Not (stringValidationUtil_.isValidRequired(Me.f_adminDbUserName, InitializerDatabase.f_MIN, InitializerDatabase.f_MAX)) Then
            isValid_ = False
        End If
        If Not (stringValidationUtil_.isValidNotRequired(Me.f_adminDbPassword, InitializerDatabase.f_MINPASSWORD, InitializerDatabase.f_MAX)) Then
            isValid_ = False
        End If
        Return isValid_
        End Function
    

        Public Overloads Function getJdbcDriverValidationInfo(ByVal jdbcDriver As String) As String
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append("The JDBC driver (")
        stringBuffer.append(jdbcDriver)
        stringBuffer.append(") you have provided is not valid.<br/>")
        Return JR.toString(stringBuffer)
        End Function
    

        Public Overridable Overloads Function getInvalidInfo() As String
        Dim isValid As Boolean = True
        Dim isJdbcDriversValid As Boolean = True
        Dim stringBuffer As StringMaker = New StringMaker()
        If Not (Me.isJdbcDriverValid(Me.f_adminJdbcDriver)) Then
            isJdbcDriversValid = False
            stringBuffer.append(Me.getJdbcDriverValidationInfo(Me.getAdminJdbcDriver()))
        End If
        Dim stringValidationUtil_ As StringValidationUtil = StringValidationUtil.getInstance()
        If Not (stringValidationUtil_.isValidRequired(Me.f_adminDbUserName, InitializerDatabase.f_MIN, InitializerDatabase.f_MAX)) Then
            stringBuffer.append("Admin username should be < " & JR.str(InitializerDatabase.f_MAX) & " and > " & JR.str(InitializerDatabase.f_MIN) & " characters in length.<br />")
        End If
        If Not (stringValidationUtil_.isValidNotRequired(Me.f_adminDbPassword, InitializerDatabase.f_MINPASSWORD, InitializerDatabase.f_MAX)) Then
            stringBuffer.append("Admin password should be < " & JR.str(InitializerDatabase.f_MAX) & " and > " & JR.str(InitializerDatabase.f_MINPASSWORD) & " characters in length.<br />")
        End If
        If Not (isJdbcDriversValid) Then
            stringBuffer.append(InitializerData.getInstance().getJdbcDriverSolutionInfo())
        End If
        Return JR.toString(stringBuffer)
        End Function
    

        Public Overridable Overloads Function createUsers() As Boolean
        Try
            Me.f_initDb.addUsers()
            Return True
        Catch jex3 As System.Exception
            Dim jt3 As Object = JR.throwable(jex3)
            If TypeOf jt3 Is JException Then
                Dim e As JException = jt3
            Me.f_logUtil.put("Unable to Create Users", Me, "createUsers()", e)
            Return False
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Function createDatabases() As Boolean
        Try
            Me.f_initDb.addDatabases()
            Return True
        Catch jex4 As System.Exception
            Dim jt4 As Object = JR.throwable(jex4)
            If TypeOf jt4 Is JException Then
                Dim e As JException = jt4
            Me.f_logUtil.put("Unable to Create Databases", Me, "createDatabases()", e)
            Return False
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Function createTables() As Boolean
        Try
            Me.f_initDb.addTables()
            Return True
        Catch jex5 As System.Exception
            Dim jt5 As Object = JR.throwable(jex5)
            If TypeOf jt5 Is JException Then
                Dim e As JException = jt5
            Me.f_logUtil.put("Unable to Create Tables", Me, "createTables()", e)
            Return False
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Function getAdminDbUserName() As String
        Return Me.f_adminDbUserName
        End Function
    

        Public Overridable Overloads Sub setAdminDbUserName(ByVal adminDbUserName As String)
        Me.f_adminDbUserName = adminDbUserName
        End Sub
    

        Public Overridable Overloads Function getAdminDbPassword() As String
        Return Me.f_adminDbPassword
        End Function
    

        Public Overridable Overloads Sub setAdminDbPassword(ByVal adminDbPassword As String)
        Me.f_adminDbPassword = adminDbPassword
        End Sub
    

        Public Overridable Overloads Function getAdminJdbcDriver() As String
        Return Me.f_adminJdbcDriver
        End Function
    

        Public Overridable Overloads Sub setAdminJdbcDriver(ByVal adminJdbcDriver As String)
        Me.f_adminJdbcDriver = adminJdbcDriver
        End Sub
    

        Public Overridable Overloads Function getAdminSchema() As String
        Return Me.f_adminSchema
        End Function
    

        Public Overridable Overloads Sub setAdminSchema(ByVal adminSchema As String)
        Me.f_adminSchema = adminSchema
        End Sub
    

        Public Overridable Overloads Function getAdminServer() As String
        Return Me.f_adminServer
        End Function
    

        Public Overridable Overloads Sub setAdminServer(ByVal adminServer As String)
        Me.f_adminServer = adminServer
        End Sub
    

        Public Overridable Overloads Function getAdminPort() As String
        Return Me.f_adminPort
        End Function
    

        Public Overridable Overloads Sub setAdminPort(ByVal adminPort As String)
        Me.f_adminPort = adminPort
        End Sub
    End Class

End Namespace

