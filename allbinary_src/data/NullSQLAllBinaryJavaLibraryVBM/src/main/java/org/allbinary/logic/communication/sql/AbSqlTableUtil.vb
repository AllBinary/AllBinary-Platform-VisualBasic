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

    Public Class AbSqlTableUtil
        Public f_TABLE_LABEL As String
        Public f_stringUtil As StringUtil
        Public f_commonStrings As CommonStrings
        Public f_commonSeps As CommonSeps
        Public f_sqlStrings As SqlStrings
        Public Shared f_instance As AbSqlTableUtil

        Shared Sub New()
            AbSqlTableUtil.f_instance = New AbSqlTableUtil()
        End Sub

        Public Sub New()
            Me.jfields_AbSqlTableUtil()
        End Sub

        Private Sub jfields_AbSqlTableUtil()
            Me.f_TABLE_LABEL = "Table: "
            Me.f_stringUtil = StringUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
            Me.f_commonSeps = CommonSeps.getInstance()
            Me.f_sqlStrings = SqlStrings.getInstance()
        End Sub
    

        Public Shared Overloads Function getInstance() As AbSqlTableUtil
        Return AbSqlTableUtil.f_instance
        End Function
    

        Public Overridable Overloads Function backupTable(ByVal abSqlTable_ As AbSqlTable) As String
        Dim tableName As String = abSqlTable_.getTableName()
        Return JR.str(Me.f_TABLE_LABEL) & JR.str(tableName) & " Backup Failed"
        End Function
    

        Public Overridable Overloads Function restoreTable(ByVal abSqlTable_ As AbSqlTable, ByVal portion_ As Portion) As String
        Dim tableName As String = abSqlTable_.getTableName()
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append(Me.f_TABLE_LABEL)
        stringBuffer.append(tableName)
        stringBuffer.append(" Restoration Failed")
        Return JR.toString(stringBuffer)
        End Function
    End Class

End Namespace

