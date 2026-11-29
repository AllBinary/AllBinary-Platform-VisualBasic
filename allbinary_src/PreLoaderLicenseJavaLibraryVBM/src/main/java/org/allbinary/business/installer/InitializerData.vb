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

    Public Class InitializerData
        Public f_DBUSER As String
        Public f_DBPASSWORD As String
        Public f_ADMINJDBCDRIVER As String
        Public f_ADMINSCHEMA As String
        Public f_ADMINSERVER As String
        Public f_ADMINPORT As String
        Public f_CUSTOMERJDBCDRIVER As String
        Public f_CUSTOMERNAME As String
        Public f_CUSTOMERUSERNAME As String
        Public f_CUSTOMERPASSWORD As String
        Public f_CUSTOMERSCHEMA As String
        Public f_CUSTOMERSERVER As String
        Public f_CUSTOMERPORT As String
        Public f_HISTORYJDBCDRIVER As String
        Public f_HISTORYNAME As String
        Public f_HISTORYUSERNAME As String
        Public f_HISTORYPASSWORD As String
        Public f_HISTORYSCHEMA As String
        Public f_HISTORYSERVER As String
        Public f_HISTORYPORT As String
        Public f_LOGJDBCDRIVER As String
        Public f_LOGNAME As String
        Public f_LOGUSERNAME As String
        Public f_LOGPASSWORD As String
        Public f_LOGSCHEMA As String
        Public f_LOGSERVER As String
        Public f_LOGPORT As String
        Public f_INVENTORYJDBCDRIVER As String
        Public f_INVENTORYNAME As String
        Public f_INVENTORYUSERNAME As String
        Public f_INVENTORYPASSWORD As String
        Public f_INVENTORYSCHEMA As String
        Public f_INVENTORYSERVER As String
        Public f_INVENTORYPORT As String
        Public f_STATICPAGESJDBCDRIVER As String
        Public f_STATICPAGESNAME As String
        Public f_STATICPAGESUSERNAME As String
        Public f_STATICPAGESPASSWORD As String
        Public f_STATICPAGESSCHEMA As String
        Public f_STATICPAGESSERVER As String
        Public f_STATICPAGESPORT As String
        Public Shared f_instance As InitializerData

        Shared Sub New()
            InitializerData.f_instance = New InitializerData()
        End Sub

        Public Sub New()
            Me.jfields_InitializerData()
        End Sub

        Private Sub jfields_InitializerData()
            Me.f_DBUSER = "DBUSER"
            Me.f_DBPASSWORD = "DBPASSWORD"
            Me.f_ADMINJDBCDRIVER = "ADMIN_JDBCDRIVER"
            Me.f_ADMINSCHEMA = "ADMINSCHEMA"
            Me.f_ADMINSERVER = "ADMINSERVER"
            Me.f_ADMINPORT = "ADMINPORT"
            Me.f_CUSTOMERJDBCDRIVER = "CUSTOMER_JDBCDRIVER"
            Me.f_CUSTOMERNAME = "CUSTOMERNAME"
            Me.f_CUSTOMERUSERNAME = "CUSTOMERUSERNAME"
            Me.f_CUSTOMERPASSWORD = "CUSTOMERPASSWORD"
            Me.f_CUSTOMERSCHEMA = "CUSTOMERSCHEMA"
            Me.f_CUSTOMERSERVER = "CUSTOMERSERVER"
            Me.f_CUSTOMERPORT = "CUSTOMERPORT"
            Me.f_HISTORYJDBCDRIVER = "HISTORY_JDBCDRIVER"
            Me.f_HISTORYNAME = "HISTORYNAME"
            Me.f_HISTORYUSERNAME = "HISTORYUSERNAME"
            Me.f_HISTORYPASSWORD = "HISTORYPASSWORD"
            Me.f_HISTORYSCHEMA = "HISTORYSCHEMA"
            Me.f_HISTORYSERVER = "HISTORYSERVER"
            Me.f_HISTORYPORT = "HISTORYPORT"
            Me.f_LOGJDBCDRIVER = "LOG_JDBCDRIVER"
            Me.f_LOGNAME = "LOGNAME"
            Me.f_LOGUSERNAME = "LOGUSERNAME"
            Me.f_LOGPASSWORD = "LOGPASSWORD"
            Me.f_LOGSCHEMA = "LOGSCHEMA"
            Me.f_LOGSERVER = "LOGSERVER"
            Me.f_LOGPORT = "LOGPORT"
            Me.f_INVENTORYJDBCDRIVER = "INVENTORY_JDBCDRIVER"
            Me.f_INVENTORYNAME = "INVENTORYNAME"
            Me.f_INVENTORYUSERNAME = "INVENTORYUSERNAME"
            Me.f_INVENTORYPASSWORD = "INVENTORYPASSWORD"
            Me.f_INVENTORYSCHEMA = "INVENTORYSCHEMA"
            Me.f_INVENTORYSERVER = "INVENTORYSERVER"
            Me.f_INVENTORYPORT = "INVENTORYPORT"
            Me.f_STATICPAGESJDBCDRIVER = "STATICPAGES_JDBCDRIVER"
            Me.f_STATICPAGESNAME = "STATICPAGESNAME"
            Me.f_STATICPAGESUSERNAME = "STATICPAGESUSERNAME"
            Me.f_STATICPAGESPASSWORD = "STATICPAGESPASSWORD"
            Me.f_STATICPAGESSCHEMA = "STATICPAGESSCHEMA"
            Me.f_STATICPAGESSERVER = "STATICPAGESSERVER"
            Me.f_STATICPAGESPORT = "STATICPAGESPORT"
        End Sub
    

        Public Shared Overloads Function getInstance() As InitializerData
        Return InitializerData.f_instance
        End Function
    

        Public Overridable Overloads Function getJdbcDriverSolutionInfo() As String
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
    End Class

End Namespace

