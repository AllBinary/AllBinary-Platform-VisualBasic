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

    Public Class CellPositionFactory
        Public f_logUtil As LogUtil
        Public f_NONE As CellPosition
        Public f_cellPositionArray As CellPosition()()
        Public f_columns As Integer
        Public f_rows As Integer
        Public Shared f_SINGLETON As CellPositionFactory

        Shared Sub New()
            CellPositionFactory.f_SINGLETON = New CellPositionFactory()
        End Sub

        Private Sub jfields_CellPositionFactory()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_NONE = New CellPosition(-1, -1, -1, -1)
            Me.f_cellPositionArray = JR.newArray2(Of CellPosition)(0, 0)
        End Sub
    

        Public Shared Overloads Function getInstance() As CellPositionFactory
        Return CellPositionFactory.f_SINGLETON
        End Function
    

        Public Sub New()
            Me.jfields_CellPositionFactory()
        End Sub
    

        Public Overridable Overloads Sub init(ByVal columns As Integer, ByVal rows As Integer)
        Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append("Init: columns: ")
        stringBuffer.appendint(columns)
        stringBuffer.append(" rows: ")
        stringBuffer.appendint(rows)
        Me.f_logUtil.putF(JR.toString(stringBuffer), Me, commonStrings_.f_INIT)
        Me.f_cellPositionArray = JR.newArray2(Of CellPosition)(columns, rows)
        Me.f_columns = columns
        Me.f_rows = rows
        If True Then
        Dim column As Integer = 0
        Do While column < columns
            If True Then
            Dim row As Integer = 0
            Do While row < rows
                Me.createInstance(column, row)
            jcontinue2:
                row += 1
            Loop
            End If
            jbreak2:
        jcontinue1:
            column += 1
        Loop
        End If
        jbreak1:
        End Sub
    

        Public Overridable Overloads Function getInstanceColRow(ByVal i_column As Integer, ByVal i_row As Integer) As CellPosition
        Try
            Return Me.f_cellPositionArray(i_column)(i_row)
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
            Me.f_logUtil.put(JR.toString(New StringMaker().append("columns: ").appendint(Me.getColumns()).append(" rows: ").appendint(Me.getRows()).append(" col: ").appendint(i_column).append(" row: ").appendint(i_row)), Me, commonStrings_.f_GET_INSTANCE, e)
            Return Me.f_NONE
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Function createInstance(ByVal i_column As Integer, ByVal i_row As Integer) As CellPosition
        Dim cellPositionCanBeNull As CellPosition = Me.f_cellPositionArray(i_column)(i_row)
        If cellPositionCanBeNull Is Nothing Then
            cellPositionCanBeNull = New CellPosition(i_column, i_row, Me.f_columns, Me.f_rows)
            Me.f_cellPositionArray(i_column)(i_row) = cellPositionCanBeNull
        End If
        Return cellPositionCanBeNull
        End Function
    

        Public Overridable Overloads Function getColumns() As Integer
        Return Me.f_columns
        End Function
    

        Public Overridable Overloads Function getRows() As Integer
        Return Me.f_rows
        End Function
    End Class

End Namespace

