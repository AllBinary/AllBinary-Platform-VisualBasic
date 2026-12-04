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

    Public Class StoreUriResolver
        Implements URIResolver
        Public f_logUtil As LogUtil
        Public f_uriResolverStrings As URIResolverStrings
        Public f_basicURIResolver As BasicUriResolver
        Public f_parentTransformInfoInterface As TransformInfoInterface

        Private Sub jfields_StoreUriResolver()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_uriResolverStrings = URIResolverStrings.getInstance()
        End Sub
    

        Public Sub New(ByVal parentTransformInfoInterface As TransformInfoInterface, ByVal basicURIResolver_ As BasicUriResolver)
            Me.jfields_StoreUriResolver()
        Me.f_parentTransformInfoInterface = parentTransformInfoInterface
        Me.f_basicURIResolver = basicURIResolver_
        End Sub
    

        Public Overridable Overloads Function resolve(ByVal href As String, ByVal base As String) As Source
        Try
            Dim stringBuffer As StringMaker = New StringMaker()
            Dim transformInfoHttpStoreInterface_ As TransformInfoHttpStoreInterface = CType(Me.f_parentTransformInfoInterface, TransformInfoHttpStoreInterface)
            stringBuffer.append(URLGLOBALS.getMainPath()).append(FREEBLISKET_PATH_GLOBALS.getInstance().f_XSLPATH).append(transformInfoHttpStoreInterface_.getStoreName()).append(AbPathData.getInstance().f_SEPARATOR).append(href)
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
                Me.f_logUtil.putF(JR.toString(stringBuffer), Me, Me.f_uriResolverStrings.f_RESOLVE)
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
        Try
            Return JR.str(URLGLOBALS.getMainPath()) & JR.str(FREEBLISKET_PATH_GLOBALS.getInstance().f_XSLPATH) & "{Store Name if Any}/{import url}"
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            Return "StoreUriResolver - Does not work without webapp path should be changed"
            Else
                Throw
            End If
        End Try
        End Function
    End Class

End Namespace

