' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

Namespace AllBinary

    Public Class SqlTypeStrings
        Public f_CHAR_COLUMN As String
        Public f_INT_COLUMN As String
        Public f_MAX_SIZE As String
        Public f_SIXTY_SIZE As String
        Public f_NOT_NULL As String
        Public f_ONE_SIZE As String
        Public f_TWO_SIZE As String
        Public f_THREE_SIZE As String
        Public f_SIX_SIZE As String
        Public f_ELEVEN_SIZE As String
        Public f_TWELVE_SIZE As String
        Public f_ONE_KB_CHAR_COLUMN As String
        Public f_MAX_CHAR_COLUMN As String
        Public f_MAX_CHAR_COLUMN_NOT_NULL As String
        Public f_SIXTY_CHAR_COLUMN_NOT_NULL As String
        Public f_ONE_CHAR_COLUMN_NOT_NULL As String
        Public f_SIX_CHAR_COLUMN_NOT_NULL As String
        Public f_TWELVE_CHAR_COLUMN_NOT_NULL As String
        Public f_TWO_INT_NOT_NULL As String
        Public f_THREE_INT_NOT_NULL As String
        Public f_FOUR_INT_NOT_NULL As String
        Public f_MAX_INT_NOT_NULL As String
        Public f_MAX_INT_UNSIGNED As String
        Public f_MAX_INT_UNSIGNED_NOT_NULL As String
        Public f_MAX_BIG_INT_NOT_NULL As String
        Public f_MAX_BIG_INT_UNSIGNED As String
        Public f_MAX_BIG_INT_UNSIGNED_NOT_NULL As String
        Public f_MAX_BIG_INT_UNSIGNED_AUTO_INCREMENT_NOT_NULL As String
        Public f_LONG_BLOB As String
        Public f_BLOB As String
        Public f_BLOB_NOT_NULL As String
        Public Shared f_instance As SqlTypeStrings

        Shared Sub New()
            SqlTypeStrings.f_instance = New SqlTypeStrings()
        End Sub

        Public Sub New()
            Me.jfields_SqlTypeStrings()
        End Sub

        Private Sub jfields_SqlTypeStrings()
            Me.f_CHAR_COLUMN = "VARCHAR"
            Me.f_INT_COLUMN = "VARCHAR"
            Me.f_MAX_SIZE = "(255)"
            Me.f_SIXTY_SIZE = "(60)"
            Me.f_NOT_NULL = "NOT NULL"
            Me.f_ONE_SIZE = "(1)"
            Me.f_TWO_SIZE = "(2)"
            Me.f_THREE_SIZE = "(3)"
            Me.f_SIX_SIZE = "(6)"
            Me.f_ELEVEN_SIZE = "(11)"
            Me.f_TWELVE_SIZE = "(12)"
            Me.f_ONE_KB_CHAR_COLUMN = JR.toString(New StringMaker().append(CommonSeps.getInstance().f_SPACE).append(Me.f_CHAR_COLUMN).append("(1024)").append(CommonSeps.getInstance().f_COMMA_SEP))
            Me.f_MAX_CHAR_COLUMN = JR.toString(New StringMaker().append(CommonSeps.getInstance().f_SPACE).append(Me.f_CHAR_COLUMN).append(Me.f_MAX_SIZE).append(CommonSeps.getInstance().f_COMMA_SEP))
            Me.f_MAX_CHAR_COLUMN_NOT_NULL = JR.toString(New StringMaker().append(CommonSeps.getInstance().f_SPACE).append(Me.f_CHAR_COLUMN).append(Me.f_MAX_SIZE).append(CommonSeps.getInstance().f_SPACE).append(Me.f_NOT_NULL).append(CommonSeps.getInstance().f_COMMA_SEP))
            Me.f_SIXTY_CHAR_COLUMN_NOT_NULL = JR.toString(New StringMaker().append(CommonSeps.getInstance().f_SPACE).append(Me.f_CHAR_COLUMN).append(Me.f_SIXTY_SIZE).append(Me.f_NOT_NULL).append(CommonSeps.getInstance().f_COMMA_SEP))
            Me.f_ONE_CHAR_COLUMN_NOT_NULL = JR.toString(New StringMaker().append(CommonSeps.getInstance().f_SPACE).append(Me.f_CHAR_COLUMN).append(Me.f_ONE_SIZE).append(Me.f_NOT_NULL).append(CommonSeps.getInstance().f_COMMA_SEP))
            Me.f_SIX_CHAR_COLUMN_NOT_NULL = JR.toString(New StringMaker().append(CommonSeps.getInstance().f_SPACE).append(Me.f_CHAR_COLUMN).append(Me.f_SIX_SIZE).append(Me.f_NOT_NULL).append(CommonSeps.getInstance().f_COMMA_SEP))
            Me.f_TWELVE_CHAR_COLUMN_NOT_NULL = JR.toString(New StringMaker().append(CommonSeps.getInstance().f_SPACE).append(Me.f_CHAR_COLUMN).append(Me.f_TWELVE_SIZE).append(Me.f_NOT_NULL).append(CommonSeps.getInstance().f_COMMA_SEP))
            Me.f_TWO_INT_NOT_NULL = " INT(2) NOT NULL, "
            Me.f_THREE_INT_NOT_NULL = " INT(3) NOT NULL, "
            Me.f_FOUR_INT_NOT_NULL = " INT(4) NOT NULL, "
            Me.f_MAX_INT_NOT_NULL = " INT(11) NOT NULL, "
            Me.f_MAX_INT_UNSIGNED = " INT(11) UNSIGNED, "
            Me.f_MAX_INT_UNSIGNED_NOT_NULL = " INT(11) UNSIGNED NOT NULL, "
            Me.f_MAX_BIG_INT_NOT_NULL = " BIGINT(19) NOT NULL, "
            Me.f_MAX_BIG_INT_UNSIGNED = " BIGINT(19) UNSIGNED, "
            Me.f_MAX_BIG_INT_UNSIGNED_NOT_NULL = " BIGINT(19) UNSIGNED NOT NULL, "
            Me.f_MAX_BIG_INT_UNSIGNED_AUTO_INCREMENT_NOT_NULL = " BIGINT(19) UNSIGNED AUTO_INCREMENT NOT NULL,"
            Me.f_LONG_BLOB = " LONGBLOB, "
            Me.f_BLOB = " BLOB, "
            Me.f_BLOB_NOT_NULL = " BLOB NOT NULL, "
        End Sub
    

        Public Shared Overloads Function getInstance() As SqlTypeStrings
        Return SqlTypeStrings.f_instance
        End Function
    End Class

End Namespace

