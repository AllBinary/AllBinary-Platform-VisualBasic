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

    Public Class CustomUriResolver
        Implements URIResolver
        Public f_logUtil As LogUtil
        Public f_uriResolverStrings As URIResolverStrings
        Public f_path As String
        Public f_basicURIResolver As BasicUriResolver

        Private Sub jfields_CustomUriResolver()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_uriResolverStrings = URIResolverStrings.getInstance()
        End Sub
    

        Public Sub New(ByVal path As String, ByVal basicURIResolver_ As BasicUriResolver)
            Me.jfields_CustomUriResolver()
        Me.f_path = path
        Me.f_basicURIResolver = basicURIResolver_
        End Sub
    

        Public Overridable Overloads Function resolve(ByVal href As String, ByVal base As String) As Source
        Try
            Dim stringBuffer As StringMaker = New StringMaker()
            stringBuffer.append(Me.f_path)
            stringBuffer.append(AbPathData.getInstance().f_SEPARATOR)
            stringBuffer.append(href)
            Dim fileAbPath As AbPath = CType(New AbFilePath(JR.toString(stringBuffer)), AbPath)
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_XMLLOGGING) Then
                stringBuffer.delete(0, stringBuffer.length())
                stringBuffer.append(Me.f_uriResolverStrings.f_ATTEMPT)
                stringBuffer.append(href)
                stringBuffer.append(Me.f_uriResolverStrings.f_BASE)
                stringBuffer.append(base)
                stringBuffer.append(Me.f_uriResolverStrings.f_NEW_PATH)
                stringBuffer.append(JR.toString(fileAbPath))
                stringBuffer.append(Me.f_uriResolverStrings.f_NOTE)
                stringBuffer.append(FREEBLISKET_PATH_GLOBALS.getInstance().f_XSLPATH)
                stringBuffer.append(Me.f_uriResolverStrings.f_URL_GLOBAL)
                stringBuffer.append(Me.f_uriResolverStrings.f_REQUIRED_EXTENSION)
                stringBuffer.append(Me.f_basicURIResolver.getExtension())
            End If
            Return New StreamSource(New CryptFileReader(TransformInfoTemplateData.getInstance().f_UNCRYPTED_EXTENSION, TransformInfoTemplateData.getInstance().f_ENCRYPTED_EXTENSION).getInputStream(fileAbPath))
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is TransformerException Then
                Dim e As TransformerException = jt1
            Throw JR.toThrow(e)
            ElseIf TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Throw JR.toThrow(New TransformerException(e))
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overrides Function ToString() As String
        Return Me.f_path
        End Function
    End Class

End Namespace

