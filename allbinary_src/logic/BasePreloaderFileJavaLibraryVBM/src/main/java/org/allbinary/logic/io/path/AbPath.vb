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

    Public Class AbPath
        Public f_commonSeps As CommonSeps
        Public f_abPathData As AbPathData
        Public f_abPathUtil As PathUtil
        Public f_EMPTY_STRING As String
        Public f_schema As String
        Public f_path As String
        Public f_nameP As String
        Public f_hasSchemaP As Boolean
        Public f_numberOfSeps As Integer
        Public Const f_NETWORK_SEP As String = ":/"

        Private Sub jfields_AbPath()
            Me.f_commonSeps = CommonSeps.getInstance()
            Me.f_abPathData = AbPathData.getInstance()
            Me.f_abPathUtil = PathUtil.getInstance()
            Me.f_EMPTY_STRING = StringUtil.getInstance().f_EMPTY_STRING
            Me.f_schema = Me.f_EMPTY_STRING
            Me.f_path = Me.f_EMPTY_STRING
            Me.f_nameP = Me.f_EMPTY_STRING
            Me.f_hasSchemaP = False
            Me.f_numberOfSeps = 0
        End Sub
    

        Public Shared Overloads Function createAbPath() As AbPath
        Try
            Dim EMPTY_STRING As String = StringUtil.getInstance().f_EMPTY_STRING
            Return New AbPath(EMPTY_STRING, EMPTY_STRING)
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim ex As JException = jt1
            Throw JR.toThrow(New JRuntimeException())
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Sub New(ByVal aPath As String, ByVal name As String)
            Me.jfields_AbPath()
        Dim stringValidationUtil_ As StringValidationUtil = StringValidationUtil.getInstance()
        If Not (stringValidationUtil_.isEmpty(aPath)) Then
            Me.f_schema = Me.getSchema(aPath)
            Me.f_nameP = name
            Me.f_path = Me.f_abPathUtil.adjustEnd(Me.f_abPathUtil.adjust(Me.getPathFromPath(aPath)))
        Else
            Me.init()
            If Not (stringValidationUtil_.isEmpty(name)) Then
                Me.f_nameP = name
            End If
        End If
        End Sub
    

        Public Overloads Sub init()
        Me.f_schema = Me.f_EMPTY_STRING
        Me.setPath(Me.f_abPathData.f_SEPARATOR)
        Me.f_nameP = Me.f_EMPTY_STRING
        End Sub
    

        Public Overridable Overloads Function getSchema(ByVal aPath As String) As String
        Dim beginIndex As Integer = JString.indexOf(aPath, Me.f_commonSeps.f_COLON)
        If beginIndex >= 0 Then
            Me.f_hasSchemaP = True
            Return JString.substring(aPath, 0, beginIndex)
        End If
        Me.f_hasSchemaP = False
        Return Me.f_EMPTY_STRING
        End Function
    

        Public Overridable Overloads Function hasSchema() As Boolean
        Return Me.f_hasSchemaP
        End Function
    

        Public Overridable Overloads Function getPathFromPath(ByVal aPath As String) As String
        Dim filePathData_ As FilePathData = FilePathData.getInstance()
        Dim tempPath As String = aPath
        If Not (Me.hasSchema()) Then
            tempPath = Me.f_abPathUtil.adjustStart(tempPath)
        Else
            Dim beginIndex As Integer = JString.indexOf(tempPath, Me.f_commonSeps.f_COLON)
            If beginIndex >= 0 Then
                beginIndex += 1
                Do While (JString.charAt(tempPath, beginIndex) = Me.f_abPathData.f_SEPARATORCHAR) OrElse (JString.charAt(tempPath, beginIndex) = filePathData_.f_SEPARATORCHAR)
                    beginIndex += 1
                    Me.f_numberOfSeps += 1
                    If Me.f_numberOfSeps > 2 Then
                        Throw JR.toThrow(New JException("Should Not Have More Than Two Seps"))
                    End If
                jcontinue1:
                Loop
                jbreak1:
                tempPath = JString.substring(tempPath, beginIndex, JString.length(tempPath))
            End If
        End If
        Return tempPath
        End Function
    

        Public Overridable Overloads Sub setName(ByVal name As String)
        Me.f_nameP = name
        End Sub
    

        Public Overridable Overloads Function getName() As String
        Return Me.f_nameP
        End Function
    

        Public Overrides Function ToString() As String
        Dim stringBuffer As StringMaker = New StringMaker()
        If Me.hasSchema() Then
            stringBuffer.append(Me.f_schema)
            stringBuffer.append(AbPath.f_NETWORK_SEP)
        End If
        stringBuffer.append(Me.getPath())
        stringBuffer.append(Me.f_nameP)
        Return JR.toString(stringBuffer)
        End Function
    

        Public Overridable Overloads Function toFileSystemString() As String
        If Me.hasSchema() Then
            Dim filePathData_ As FilePathData = FilePathData.getInstance()
            Dim stringBuffer As StringMaker = New StringMaker()
            stringBuffer.append(Me.f_schema)
            stringBuffer.append(Me.f_commonSeps.f_COLON)
            stringBuffer.append(filePathData_.f_PATH_START)
            stringBuffer.append(FilePathUtil.adjust(Me.getPath()))
            stringBuffer.append(Me.f_nameP)
            Return JR.toString(stringBuffer)
        Else
            Return JR.str(FilePathUtil.adjust(Me.getPath())) & JR.str(Me.f_nameP)
        End If
        End Function
    

        Public Overridable Overloads Function getPath() As String
        Return Me.f_path
        End Function
    

        Public Overridable Overloads Sub setPath(ByVal path As String)
        Me.f_path = path
        End Sub
    End Class

End Namespace

