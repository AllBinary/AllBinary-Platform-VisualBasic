' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

Namespace AllBinary

    Public Class SqlStrings
        Public f_CREATE_DATABASE As String
        Public f_DROP_TABLE As String
        Public f_CREATE_TABLE As String
        Public f_START As String
        Public f_SELECT As String
        Public f_FROM As String
        Public f_SELECT_ALL As String
        Public f_WHERE As String
        Public f_AND As String
        Public f_UPDATE As String
        Public f_SET As String
        Public f_SELECT_ALL_FROM As String
        Public f_DELETE As String
        Public f_LIKE_QUOTE As String
        Public f_INSERT_INTO As String
        Public f_VALUES As String
        Public f_ORDER_BY As String
        Public f_COUNT As String
        Public f_ASC As String
        Public f_DESC As String
        Public f_PRIMARY_KEY As String
        Public f_END As String
        Public f_EQUAL_QUOTE As String
        Public f_CLOSE_QUOTE As String
        Public f_EQUAL_QUOTE_NO_SPACE As String
        Public f_ESCAPE As String
        Public f_DOUBLE_ESCAPE As String
        Public f_MORE_THAN_QUOTE As String
        Public f_LESS_THAN_QUOTE As String
        Public f_SINGLE_QUOTE_COMMA_SEP As String
        Public f_ID As String
        Public f_SQL_STATEMENT_LABEL As String
        Public f_COLUMN_VALUE As String
        Public f_CREATE_RETURN As String
        Public f_FIELD_VALUE As String
        Public Shared f_instance As SqlStrings

        Shared Sub New()
            SqlStrings.f_instance = New SqlStrings()
        End Sub

        Public Sub New()
            Me.jfields_SqlStrings()
        End Sub

        Private Sub jfields_SqlStrings()
            Me.f_CREATE_DATABASE = "CREATE DATABASE "
            Me.f_DROP_TABLE = "DROP TABLE "
            Me.f_CREATE_TABLE = "CREATE TABLE "
            Me.f_START = " ("
            Me.f_SELECT = "SELECT "
            Me.f_FROM = " FROM "
            Me.f_SELECT_ALL = "SELECT *"
            Me.f_WHERE = " WHERE "
            Me.f_AND = " AND "
            Me.f_UPDATE = "UPDATE "
            Me.f_SET = " SET "
            Me.f_SELECT_ALL_FROM = JR.str(Me.f_SELECT_ALL) & JR.str(Me.f_FROM)
            Me.f_DELETE = "DELETE"
            Me.f_LIKE_QUOTE = (" LIKE " & """" & "")
            Me.f_INSERT_INTO = "INSERT INTO "
            Me.f_VALUES = " VALUES ('"
            Me.f_ORDER_BY = "ORDER BY"
            Me.f_COUNT = "COUNT("
            Me.f_ASC = "ASC"
            Me.f_DESC = "DESC"
            Me.f_PRIMARY_KEY = "PRIMARY KEY("
            Me.f_END = ") )"
            Me.f_EQUAL_QUOTE = (" = " & """" & "")
            Me.f_CLOSE_QUOTE = CommonSeps.getInstance().f_QUOTE
            Me.f_EQUAL_QUOTE_NO_SPACE = ("=" & """" & "")
            Me.f_ESCAPE = ("" & "\" & "")
            Me.f_DOUBLE_ESCAPE = ("" & "\" & "" & "\" & "")
            Me.f_MORE_THAN_QUOTE = (" > " & """" & "")
            Me.f_LESS_THAN_QUOTE = (" < " & """" & "")
            Me.f_SINGLE_QUOTE_COMMA_SEP = "','"
            Me.f_ID = "ID"
            Me.f_SQL_STATEMENT_LABEL = "SQL Statement: "
            Me.f_COLUMN_VALUE = ("" & ChrW(10) & "Column Value: ")
            Me.f_CREATE_RETURN = " Created Successfully"
            Me.f_FIELD_VALUE = ("" & ChrW(10) & "Field Value: ")
        End Sub
    

        Public Shared Overloads Function getInstance() As SqlStrings
        Return SqlStrings.f_instance
        End Function
    End Class

End Namespace

