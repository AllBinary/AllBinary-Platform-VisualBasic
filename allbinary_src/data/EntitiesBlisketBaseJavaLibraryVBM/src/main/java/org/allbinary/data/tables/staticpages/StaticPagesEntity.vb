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

    Public Class StaticPagesEntity
        Inherits AbSqlBean
        Implements StaticPagesEntityInterface
        Public f_logUtil As LogUtil
        Public f_basicItemData As BasicItemData
        Public f_TABLENAME As String

        Private Sub jfields_StaticPagesEntity()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_basicItemData = BasicItemData.getInstance()
            Me.f_TABLENAME = "staticpages"
        End Sub
    

        Public Sub New()
            MyBase.New(New StaticPagesDbInitInfo())
            Me.jfields_StaticPagesEntity()
        
        Me.setTableName(Me.f_TABLENAME)
        End Sub
    

        Public Overloads Overrides Sub insert(ByVal values As BasicArrayList)
        Try
            MyBase.insert(values)
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGING) Then
                Me.f_logUtil.putF(Me.f_commonStrings.f_SUCCESS, Me, Me.f_INSERT)
            End If
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGING) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_FAILURE, Me, Me.f_INSERT, e)
            End If
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Function getFile(ByVal store As String, ByVal keywords As String) As String
        Dim whereHashMap As HashMap = StdUtil.getInstance().createHashMap()
        whereHashMap.put(StoreFrontData.getInstance().f_NAME, store)
        whereHashMap.put(Me.f_basicItemData.f_KEYWORDS, keywords)
        Dim file As String = MyBase.getField(whereHashMap, SearchData.f_PAGE)
        Return file
        End Function
    

        Public Overridable Overloads Sub delete(ByVal keywords As String)
        MyBase.deleteWhere(Me.f_basicItemData.f_KEYWORDS, keywords)
        End Sub
    

        Public Overloads Overrides Function dropTable() As String
        Dim returnStr As String = MyBase.dropTable()
        Return returnStr
        End Function
    

        Public Overridable Overloads Sub update(ByVal updatedValues As HashMap)
        MyBase.updateWhere(Me.f_basicItemData.f_KEYWORDS, CType(updatedValues.[get](Me.f_basicItemData.f_KEYWORDS), String), updatedValues)
        End Sub
    

        Public Overloads Function createTableStatement() As String
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append(Me.f_sqlStrings.f_CREATE_TABLE).append(Me.f_TABLENAME).append(Me.f_sqlStrings.f_START).append(StoreFrontData.getInstance().f_NAME).append(Me.f_sqlTypeStrings.f_SIXTY_CHAR_COLUMN_NOT_NULL).append(Me.f_basicItemData.f_KEYWORDS).append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL).append(SearchData.f_PAGE).append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL).append(Me.f_sqlStrings.f_PRIMARY_KEY).append(StoreFrontData.getInstance().f_NAME).append(CommonSeps.getInstance().f_COMMA_SEP).append(Me.f_basicItemData.f_KEYWORDS).append(Me.f_sqlStrings.f_END)
        Return JR.toString(stringBuffer)
        End Function
    

        Public Overridable Overloads Function createTable() As String
        Return MyBase.createTable(Me.createTableStatement())
        End Function

        Private Function jimpl_StaticPagesEntityInterface_getFile_1(ByVal jp0 As String, ByVal jp1 As String) As String Implements StaticPagesEntityInterface.getFile
            Return Me.getFile(jp0, jp1)
        End Function

        Private Sub jimpl_StaticPagesEntityInterface_delete_2(ByVal jp0 As String) Implements StaticPagesEntityInterface.delete
            Me.delete(jp0)
        End Sub

        Private Sub jimpl_StaticPagesEntityInterface_insert_3(ByVal jp0 As BasicArrayList) Implements StaticPagesEntityInterface.insert
            Me.insert(jp0)
        End Sub

        Private Sub jimpl_StaticPagesEntityInterface_update_4(ByVal jp0 As HashMap) Implements StaticPagesEntityInterface.update
            Me.update(jp0)
        End Sub

        Private Function jimpl_BasicDataTableInterface_createTable_1() As String Implements BasicDataTableInterface.createTable
            Return Me.createTable()
        End Function

        Private Function jimpl_BasicDataTableInterface_dropTable_2() As String Implements BasicDataTableInterface.dropTable
            Return Me.dropTable()
        End Function
    End Class

End Namespace

