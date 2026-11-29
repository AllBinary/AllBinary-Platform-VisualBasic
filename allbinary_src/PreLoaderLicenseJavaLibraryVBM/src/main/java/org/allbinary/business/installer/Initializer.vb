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

    Public Class Initializer
        Public f_logUtil As LogUtil
        Public f_userJdbcDriver As String
        Public f_userName As String
        Public f_userUserName As String
        Public f_userPassword As String
        Public f_userSchema As String
        Public f_userServer As String
        Public f_userPort As String
        Public f_historyJdbcDriver As String
        Public f_historyName As String
        Public f_historyUserName As String
        Public f_historyPassword As String
        Public f_historySchema As String
        Public f_historyServer As String
        Public f_historyPort As String
        Public f_logJdbcDriver As String
        Public f_logName As String
        Public f_logUserName As String
        Public f_logPassword As String
        Public f_logSchema As String
        Public f_logServer As String
        Public f_logPort As String
        Public f_inventoryJdbcDriver As String
        Public f_inventoryName As String
        Public f_inventoryUserName As String
        Public f_inventoryPassword As String
        Public f_inventorySchema As String
        Public f_inventoryServer As String
        Public f_inventoryPort As String
        Public f_staticPagesJdbcDriver As String
        Public f_staticPagesName As String
        Public f_staticPagesUserName As String
        Public f_staticPagesPassword As String
        Public f_staticPagesSchema As String
        Public f_staticPagesServer As String
        Public f_staticPagesPort As String
        Public Const f_MAXDB As Integer = 30
        Public Const f_MAX As Integer = 16
        Public Const f_MIN As Integer = 4
        Public Const f_MINPASSWORD As Integer = 0

        Private Sub jfields_Initializer()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New(ByVal map As Map)
            Me.jfields_Initializer()
        Dim stringBuffer As StringMaker = New StringMaker()
        Dim hashMap As HashMap = StdUtil.getInstance().createHashMap()
        Dim keys As [Set] = map.keySet()
        Dim keyArray As Object() = keys.toArray()
        Dim size As Integer = keyArray.Length
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Dim key As String = CType(keyArray(index), String)
            Dim values As String() = CType(map.[get](key), String())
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
        Me.getFormData(hashMap)
        End Sub
    

        Public Sub New(ByVal initHashMap As HashMap)
            Me.jfields_Initializer()
        Me.getFormData(initHashMap)
        End Sub
    

        Public Overridable Overloads Sub getFormData(ByVal hashMap As HashMap)
        Try
            Dim initializerData As InitializerData = InitializerData.getInstance()
            Me.f_userJdbcDriver = CType(hashMap.[get](initializerData.f_CUSTOMERJDBCDRIVER), String)
            Me.f_userName = CType(hashMap.[get](initializerData.f_CUSTOMERNAME), String)
            Me.f_userUserName = CType(hashMap.[get](initializerData.f_CUSTOMERUSERNAME), String)
            Me.f_userPassword = CType(hashMap.[get](initializerData.f_CUSTOMERPASSWORD), String)
            Me.f_userSchema = CType(hashMap.[get](initializerData.f_CUSTOMERSCHEMA), String)
            Me.f_userServer = CType(hashMap.[get](initializerData.f_CUSTOMERSERVER), String)
            Me.f_userPort = CType(hashMap.[get](initializerData.f_CUSTOMERPORT), String)
            Me.f_historyJdbcDriver = CType(hashMap.[get](initializerData.f_HISTORYJDBCDRIVER), String)
            Me.f_historyName = CType(hashMap.[get](initializerData.f_HISTORYNAME), String)
            Me.f_historyUserName = CType(hashMap.[get](initializerData.f_HISTORYUSERNAME), String)
            Me.f_historyPassword = CType(hashMap.[get](initializerData.f_HISTORYPASSWORD), String)
            Me.f_historySchema = CType(hashMap.[get](initializerData.f_HISTORYSCHEMA), String)
            Me.f_historyServer = CType(hashMap.[get](initializerData.f_HISTORYSERVER), String)
            Me.f_historyPort = CType(hashMap.[get](initializerData.f_HISTORYPORT), String)
            Me.f_logJdbcDriver = CType(hashMap.[get](initializerData.f_LOGJDBCDRIVER), String)
            Me.f_logName = CType(hashMap.[get](initializerData.f_LOGNAME), String)
            Me.f_logUserName = CType(hashMap.[get](initializerData.f_LOGUSERNAME), String)
            Me.f_logPassword = CType(hashMap.[get](initializerData.f_LOGPASSWORD), String)
            Me.f_logSchema = CType(hashMap.[get](initializerData.f_LOGSCHEMA), String)
            Me.f_logServer = CType(hashMap.[get](initializerData.f_LOGSERVER), String)
            Me.f_logPort = CType(hashMap.[get](initializerData.f_LOGPORT), String)
            Me.f_inventoryJdbcDriver = CType(hashMap.[get](initializerData.f_INVENTORYJDBCDRIVER), String)
            Me.f_inventoryName = CType(hashMap.[get](initializerData.f_INVENTORYNAME), String)
            Me.f_inventoryUserName = CType(hashMap.[get](initializerData.f_INVENTORYUSERNAME), String)
            Me.f_inventoryPassword = CType(hashMap.[get](initializerData.f_INVENTORYPASSWORD), String)
            Me.f_inventorySchema = CType(hashMap.[get](initializerData.f_INVENTORYSCHEMA), String)
            Me.f_inventoryServer = CType(hashMap.[get](initializerData.f_INVENTORYSERVER), String)
            Me.f_inventoryPort = CType(hashMap.[get](initializerData.f_INVENTORYPORT), String)
            Me.f_staticPagesJdbcDriver = CType(hashMap.[get](initializerData.f_STATICPAGESJDBCDRIVER), String)
            Me.f_staticPagesName = CType(hashMap.[get](initializerData.f_STATICPAGESNAME), String)
            Me.f_staticPagesUserName = CType(hashMap.[get](initializerData.f_STATICPAGESUSERNAME), String)
            Me.f_staticPagesPassword = CType(hashMap.[get](initializerData.f_STATICPAGESPASSWORD), String)
            Me.f_staticPagesSchema = CType(hashMap.[get](initializerData.f_STATICPAGESSCHEMA), String)
            Me.f_staticPagesServer = CType(hashMap.[get](initializerData.f_STATICPAGESSERVER), String)
            Me.f_staticPagesPort = CType(hashMap.[get](initializerData.f_STATICPAGESPORT), String)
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
                Dim commonStrings As CommonStrings = CommonStrings.getInstance()
                Me.f_logUtil.put(commonStrings.f_EXCEPTION, Me, commonStrings.f_IS_VALID, e)
            End If
            Return False
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Function isValid() As Boolean
        Dim isValid_ As Boolean = True
        If Not (Me.isJdbcDriverValid(Me.f_userJdbcDriver)) Then
            isValid_ = False
        End If
        Dim stringValidationUtil As StringValidationUtil = StringValidationUtil.getInstance()
        If Not (stringValidationUtil.isValidRequired(Me.f_userName, Initializer.f_MIN, Initializer.f_MAXDB)) Then
            isValid_ = False
        End If
        If Not (stringValidationUtil.isValidRequired(Me.f_userUserName, Initializer.f_MIN, Initializer.f_MAX)) Then
            isValid_ = False
        End If
        If Not (stringValidationUtil.isValidNotRequired(Me.f_userPassword, Initializer.f_MINPASSWORD, Initializer.f_MAX)) Then
            isValid_ = False
        End If
        If Not (Me.isJdbcDriverValid(Me.f_historyJdbcDriver)) Then
            isValid_ = False
        End If
        If Not (stringValidationUtil.isValidRequired(Me.f_historyName, Initializer.f_MIN, Initializer.f_MAXDB)) Then
            isValid_ = False
        End If
        If Not (stringValidationUtil.isValidRequired(Me.f_historyUserName, Initializer.f_MIN, Initializer.f_MAX)) Then
            isValid_ = False
        End If
        If Not (stringValidationUtil.isValidNotRequired(Me.f_historyPassword, Initializer.f_MINPASSWORD, Initializer.f_MAX)) Then
            isValid_ = False
        End If
        If Not (Me.isJdbcDriverValid(Me.f_logJdbcDriver)) Then
            isValid_ = False
        End If
        If Not (stringValidationUtil.isValidRequired(Me.f_logName, Initializer.f_MIN, Initializer.f_MAXDB)) Then
            isValid_ = False
        End If
        If Not (stringValidationUtil.isValidRequired(Me.f_logUserName, Initializer.f_MIN, Initializer.f_MAX)) Then
            isValid_ = False
        End If
        If Not (stringValidationUtil.isValidNotRequired(Me.f_logPassword, Initializer.f_MINPASSWORD, Initializer.f_MAX)) Then
            isValid_ = False
        End If
        If Not (Me.isJdbcDriverValid(Me.f_inventoryJdbcDriver)) Then
            isValid_ = False
        End If
        If Not (stringValidationUtil.isValidRequired(Me.f_inventoryName, Initializer.f_MIN, Initializer.f_MAXDB)) Then
            isValid_ = False
        End If
        If Not (stringValidationUtil.isValidRequired(Me.f_inventoryUserName, Initializer.f_MIN, Initializer.f_MAX)) Then
            isValid_ = False
        End If
        If Not (stringValidationUtil.isValidNotRequired(Me.f_inventoryPassword, Initializer.f_MINPASSWORD, Initializer.f_MAX)) Then
            isValid_ = False
        End If
        If Not (Me.isJdbcDriverValid(Me.f_staticPagesJdbcDriver)) Then
            isValid_ = False
        End If
        If Not (stringValidationUtil.isValidRequired(Me.f_staticPagesName, Initializer.f_MIN, Initializer.f_MAXDB)) Then
            isValid_ = False
        End If
        If Not (stringValidationUtil.isValidRequired(Me.f_staticPagesUserName, Initializer.f_MIN, Initializer.f_MAX)) Then
            isValid_ = False
        End If
        If Not (stringValidationUtil.isValidNotRequired(Me.f_staticPagesPassword, Initializer.f_MINPASSWORD, Initializer.f_MAX)) Then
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
    

        Public Overloads Function getJdbcDriverSolutionInfo() As String
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append("The following describes the possible problems and solutions regarding the Jdbc Driver error(s):<p/>")
        stringBuffer.append("1. A JDBC driver you specified is not in your classpath.<br/>")
        stringBuffer.append("Solution 1: Move the JDBC driver into any directory specified in the existing classpath. <br/>")
        stringBuffer.append("Solution 2: Add the directory that contains the JDBC driver to the classpath.<br/>")
        stringBuffer.append("Solution 3: Add the JDBC driver to the WEB-INF/lib directory where you installed this webapp.<br/>")
        stringBuffer.append("2. The JDBC driver you specified does not exit.<br/>")
        stringBuffer.append("Solution: Get a JDBC driver. <br/>")
        stringBuffer.append("3. The JDBC driver you specified is not valid.<br/>")
        stringBuffer.append("Solution: Use a valid JDBC driver.<p/>")
        Return JR.toString(stringBuffer)
        End Function
    

        Public Overridable Overloads Function getInvalidInfo() As String
        Dim isJdbcDriversValid As Boolean = True
        Dim stringBuffer As StringMaker = New StringMaker()
        If Not (Me.isJdbcDriverValid(Me.f_userJdbcDriver)) Then
            isJdbcDriversValid = False
            stringBuffer.append(Me.getJdbcDriverValidationInfo(Me.f_userJdbcDriver))
        End If
        Dim stringValidationUtil As StringValidationUtil = StringValidationUtil.getInstance()
        If Not (stringValidationUtil.isValidRequired(Me.f_userName, Initializer.f_MIN, Initializer.f_MAXDB)) Then
            stringBuffer.append("User db name should be < " & JR.str(Initializer.f_MAXDB) & " and > " & JR.str(Initializer.f_MIN) & " characters in length.<br />")
        End If
        If Not (stringValidationUtil.isValidRequired(Me.f_userUserName, Initializer.f_MIN, Initializer.f_MAX)) Then
            stringBuffer.append("User db username should be < " & JR.str(Initializer.f_MAX) & " and > " & JR.str(Initializer.f_MIN) & " characters in length.<br />")
        End If
        If Not (stringValidationUtil.isValidNotRequired(Me.f_userPassword, Initializer.f_MINPASSWORD, Initializer.f_MAX)) Then
            stringBuffer.append("User DB password should be < " & JR.str(Initializer.f_MAX) & " and > " & JR.str(Initializer.f_MINPASSWORD) & " characters in length.<br />")
        End If
        If Not (Me.isJdbcDriverValid(Me.f_historyJdbcDriver)) Then
            isJdbcDriversValid = False
            stringBuffer.append(Me.getJdbcDriverValidationInfo(Me.f_historyJdbcDriver))
        End If
        If Not (stringValidationUtil.isValidRequired(Me.f_historyName, Initializer.f_MIN, Initializer.f_MAXDB)) Then
            stringBuffer.append("History db should be < " & JR.str(Initializer.f_MAXDB) & " and > " & JR.str(Initializer.f_MIN) & " characters in length.<br />")
        End If
        If Not (stringValidationUtil.isValidRequired(Me.f_historyUserName, Initializer.f_MIN, Initializer.f_MAX)) Then
            stringBuffer.append("History db username should be < " & JR.str(Initializer.f_MAX) & " and > " & JR.str(Initializer.f_MIN) & " characters in length.<br />")
        End If
        If Not (stringValidationUtil.isValidNotRequired(Me.f_historyPassword, Initializer.f_MINPASSWORD, Initializer.f_MAX)) Then
            stringBuffer.append("History db password should be < " & JR.str(Initializer.f_MAX) & " and > " & JR.str(Initializer.f_MINPASSWORD) & " characters in length.<br />")
        End If
        If Not (Me.isJdbcDriverValid(Me.f_logJdbcDriver)) Then
            isJdbcDriversValid = False
            stringBuffer.append(Me.getJdbcDriverValidationInfo(Me.f_logJdbcDriver))
        End If
        If Not (stringValidationUtil.isValidRequired(Me.f_logName, Initializer.f_MIN, Initializer.f_MAXDB)) Then
            stringBuffer.append("Log db should be < " & JR.str(Initializer.f_MAXDB) & " and > " & JR.str(Initializer.f_MIN) & " characters in length.<br />")
        End If
        If Not (stringValidationUtil.isValidRequired(Me.f_logUserName, Initializer.f_MIN, Initializer.f_MAX)) Then
            stringBuffer.append("Log db username should be < " & JR.str(Initializer.f_MAX) & " and > " & JR.str(Initializer.f_MIN) & " characters in length.<br />")
        End If
        If Not (stringValidationUtil.isValidNotRequired(Me.f_logPassword, Initializer.f_MINPASSWORD, Initializer.f_MAX)) Then
            stringBuffer.append("Log db password should be < " & JR.str(Initializer.f_MAX) & " and > " & JR.str(Initializer.f_MINPASSWORD) & " characters in length.<br />")
        End If
        If Not (Me.isJdbcDriverValid(Me.f_inventoryJdbcDriver)) Then
            isJdbcDriversValid = False
            stringBuffer.append(Me.getJdbcDriverValidationInfo(Me.f_inventoryJdbcDriver))
        End If
        If Not (stringValidationUtil.isValidRequired(Me.f_inventoryName, Initializer.f_MIN, Initializer.f_MAXDB)) Then
            stringBuffer.append("Inventory db should be < " & JR.str(Initializer.f_MAXDB) & " and > " & JR.str(Initializer.f_MIN) & " characters in length.<br />")
        End If
        If Not (stringValidationUtil.isValidRequired(Me.f_inventoryUserName, Initializer.f_MIN, Initializer.f_MAX)) Then
            stringBuffer.append("Inventory db username should be < " & JR.str(Initializer.f_MAX) & " and > " & JR.str(Initializer.f_MIN) & " characters in length.<br />")
        End If
        If Not (stringValidationUtil.isValidNotRequired(Me.f_inventoryPassword, Initializer.f_MINPASSWORD, Initializer.f_MAX)) Then
            stringBuffer.append("Inventory DB password should be < " & JR.str(Initializer.f_MAX) & " and > " & JR.str(Initializer.f_MINPASSWORD) & " characters in length.<br />")
        End If
        If Not (Me.isJdbcDriverValid(Me.f_staticPagesJdbcDriver)) Then
            isJdbcDriversValid = False
            stringBuffer.append(Me.getJdbcDriverValidationInfo(Me.f_staticPagesJdbcDriver))
        End If
        If Not (stringValidationUtil.isValidRequired(Me.f_staticPagesName, Initializer.f_MIN, Initializer.f_MAXDB)) Then
            stringBuffer.append("Static Pages db should be < " & JR.str(Initializer.f_MAXDB) & " and > " & JR.str(Initializer.f_MIN) & " characters in length.<br />")
        End If
        If Not (stringValidationUtil.isValidRequired(Me.f_staticPagesUserName, Initializer.f_MIN, Initializer.f_MAX)) Then
            stringBuffer.append("Static Pages db username should be < " & JR.str(Initializer.f_MAX) & " and > " & JR.str(Initializer.f_MIN) & " characters in length.<br />")
        End If
        If Not (stringValidationUtil.isValidNotRequired(Me.f_staticPagesPassword, Initializer.f_MINPASSWORD, Initializer.f_MAX)) Then
            stringBuffer.append("Static Pages DB password should be < " & JR.str(Initializer.f_MAX) & " and > " & JR.str(Initializer.f_MINPASSWORD) & " characters in length.<br />")
        End If
        If Not (isJdbcDriversValid) Then
            stringBuffer.append(Me.getJdbcDriverSolutionInfo())
        End If
        Return JR.toString(stringBuffer)
        End Function
    

        Public Overridable Overloads Sub [set]()
        Me.f_logUtil.putF("Creating DB connection files", Me, "set()")
        Dim userDbInitInfo As UserDbInitInfo = New UserDbInitInfo(False)
        userDbInitInfo.setJdbcDriver(Me.f_userJdbcDriver)
        userDbInitInfo.setName(Me.f_userName)
        userDbInitInfo.setUserName(Me.f_userUserName)
        userDbInitInfo.setPassword(Me.f_userPassword)
        userDbInitInfo.setSchema(Me.f_userSchema)
        userDbInitInfo.setServer(Me.f_userServer)
        userDbInitInfo.setPort(Me.f_userPort)
        userDbInitInfo.setHasRead(True)
        userDbInitInfo.write()
        Dim historyDbInitInfo As HistoryDbInitInfo = New HistoryDbInitInfo(False)
        historyDbInitInfo.setJdbcDriver(Me.f_historyJdbcDriver)
        historyDbInitInfo.setName(Me.f_historyName)
        historyDbInitInfo.setUserName(Me.f_historyUserName)
        historyDbInitInfo.setPassword(Me.f_historyPassword)
        historyDbInitInfo.setSchema(Me.f_historySchema)
        historyDbInitInfo.setServer(Me.f_historyServer)
        historyDbInitInfo.setPort(Me.f_historyPort)
        historyDbInitInfo.setHasRead(True)
        historyDbInitInfo.write()
        Dim logDbInitInfo As LogDbInitInfo = New LogDbInitInfo(False)
        logDbInitInfo.setJdbcDriver(Me.f_logJdbcDriver)
        logDbInitInfo.setName(Me.f_logName)
        logDbInitInfo.setUserName(Me.f_logUserName)
        logDbInitInfo.setPassword(Me.f_logPassword)
        logDbInitInfo.setSchema(Me.f_logSchema)
        logDbInitInfo.setServer(Me.f_logServer)
        logDbInitInfo.setPort(Me.f_logPort)
        logDbInitInfo.setHasRead(True)
        logDbInitInfo.write()
        Dim staticPagesDbInitInfo As StaticPagesDbInitInfo = New StaticPagesDbInitInfo(False)
        staticPagesDbInitInfo.setJdbcDriver(Me.f_staticPagesJdbcDriver)
        staticPagesDbInitInfo.setName(Me.f_staticPagesName)
        staticPagesDbInitInfo.setUserName(Me.f_staticPagesUserName)
        staticPagesDbInitInfo.setPassword(Me.f_staticPagesPassword)
        staticPagesDbInitInfo.setSchema(Me.f_staticPagesSchema)
        staticPagesDbInitInfo.setServer(Me.f_staticPagesServer)
        staticPagesDbInitInfo.setPort(Me.f_staticPagesPort)
        staticPagesDbInitInfo.setHasRead(True)
        staticPagesDbInitInfo.write()
        Dim inventoryDbInitInfo As InventoryDbInitInfo = New InventoryDbInitInfo(False)
        inventoryDbInitInfo.setJdbcDriver(Me.f_inventoryJdbcDriver)
        inventoryDbInitInfo.setName(Me.f_inventoryName)
        inventoryDbInitInfo.setUserName(Me.f_inventoryUserName)
        inventoryDbInitInfo.setPassword(Me.f_inventoryPassword)
        inventoryDbInitInfo.setSchema(Me.f_inventorySchema)
        inventoryDbInitInfo.setServer(Me.f_inventoryServer)
        inventoryDbInitInfo.setPort(Me.f_inventoryPort)
        inventoryDbInitInfo.setHasRead(True)
        inventoryDbInitInfo.write()
        Me.f_logUtil.putF("Created DB connection files", Me, "set()")
        End Sub
    End Class

End Namespace

