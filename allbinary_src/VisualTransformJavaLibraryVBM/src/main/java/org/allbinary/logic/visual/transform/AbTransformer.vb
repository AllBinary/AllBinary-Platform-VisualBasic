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

    Public Class AbTransformer
        Implements BasicTransformerInterface
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_transformInfoInterface As TransformInfoInterface
        Public f_inputStream As InputStream
        Public f_uriResolver As URIResolver

        Private Sub jfields_AbTransformer()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
        End Sub
    

        Public Sub New(ByVal transformInfoInterface_ As TransformInfoInterface)
            Me.jfields_AbTransformer()
        Me.f_transformInfoInterface = transformInfoInterface_
        End Sub
    

        Public Overridable Overloads Function getTransformInfoInterface() As TransformInfoInterface
        Return Me.f_transformInfoInterface
        End Function
    

        Public Overridable Overloads Sub setInputStream(ByVal inputStream_ As InputStream)
        Me.f_inputStream = inputStream_
        End Sub
    

        Public Overridable Overloads Sub setURIResolver(ByVal uriResolver As URIResolver)
        Me.f_uriResolver = uriResolver
        End Sub
    

        Public Overridable Overloads Function getInputStream() As InputStream
        Return Me.f_inputStream
        End Function
    

        Public Overridable Overloads Function getURIResolver() As URIResolver
        Return Me.f_uriResolver
        End Function
    

        Public Overridable Overloads Function getStreamSource() As StreamSource
        Return New StreamSource(Me.getInputStream())
        End Function
    

        Public Overridable Overloads Function translate(ByVal xmlDocumentStr As String) As String
        Try
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_XMLLOGGING) Then
                Me.f_logUtil.putF(JR.str(("xml: " & ChrW(10) & "")) & JR.str(xmlDocumentStr), Me, "translate(String xmlDocumentStr)")
            End If
            If Me.getURIResolver() Is Nothing Then
                Throw JR.toThrow(New JException("No URIResolver"))
            End If
            Dim result As String = XslHelper.getInstance().translate(Me.getURIResolver(), New StreamSource(Me.getInputStream()), New StreamSource(New StringBufferInputStream(xmlDocumentStr)))
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_XSLLOGGING) Then
                Me.f_logUtil.putF("translated xml: " & JR.str(result), Me, "translate(String xmlDocumentStr)")
            End If
            Dim transformInfoObjectConfigGeneratorInterface_ As TransformInfoObjectConfigGenerator = TransformInfoObjectConfigGeneratorFactory.getInstance().getInstance(Me.getTransformInfoInterface())
            Return transformInfoObjectConfigGeneratorInterface_.process(result)
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEWERROR) Then
                Me.f_logUtil.put(Me.f_transformInfoInterface.log(), Me, "translate(document)", e)
            End If
            Throw JR.toThrow(e)
            Else
                Throw
            End If
        End Try
        End Function

        Private Sub jimpl_BasicTransformerInterface_setInputStream_1(ByVal jp0 As InputStream) Implements BasicTransformerInterface.setInputStream
            Me.setInputStream(jp0)
        End Sub

        Private Sub jimpl_BasicTransformerInterface_setURIResolver_2(ByVal jp0 As URIResolver) Implements BasicTransformerInterface.setURIResolver
            Me.setURIResolver(jp0)
        End Sub

        Private Function jimpl_BasicTransformerInterface_getStreamSource_3() As StreamSource Implements BasicTransformerInterface.getStreamSource
            Return Me.getStreamSource()
        End Function

        Private Function jimpl_BasicTransformerInterface_getInputStream_4() As InputStream Implements BasicTransformerInterface.getInputStream
            Return Me.getInputStream()
        End Function

        Private Function jimpl_BasicTransformerInterface_getURIResolver_5() As URIResolver Implements BasicTransformerInterface.getURIResolver
            Return Me.getURIResolver()
        End Function

        Private Function jimpl_BasicTransformerInterface_translate_6(ByVal jp0 As String) As String Implements BasicTransformerInterface.translate
            Return Me.translate(jp0)
        End Function

        Private Function jimpl_CompositeTransformInfoInterface_getTransformInfoInterface_1() As TransformInfoInterface Implements CompositeTransformInfoInterface.getTransformInfoInterface
            Return Me.getTransformInfoInterface()
        End Function
    End Class

End Namespace

