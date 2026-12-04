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

    Public Class BasicTransformer
        Inherits AbTransformer
        Public f_logUtil As LogUtil
        Public f_streamUtil As StreamUtil
        Public f_abeClientInformation As AbeClientInformationInterface

        Private Sub jfields_BasicTransformer()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_streamUtil = StreamUtil.getInstance()
        End Sub
    

        Public Sub New(ByVal abeClientInformation As AbeClientInformationInterface, ByVal transformInfoInterface_ As TransformInfoInterface)
            MyBase.New(transformInfoInterface_)
            Me.jfields_BasicTransformer()
        
        Me.f_abeClientInformation = abeClientInformation
        Me.setTemplateAsInputStream()
        End Sub
    

        Public Overloads Sub setEncryptedTemplateFileAsInputStream(ByVal file_ As AbFile)
        Dim outputStream_ As ByteArrayOutputStream = Nothing
        Dim inputStream_ As AbFileInputStream = Nothing
        Try
            outputStream_ = New ByteArrayOutputStream()
            inputStream_ = AbFileInputStream.createFromAbFile(file_)
            outputStream_ = CType(Me.f_streamUtil.[get](inputStream_, outputStream_, New SByte((16384) - 1) {}), ByteArrayOutputStream)
            Dim abCrypt_ As AbCrypt = New AbCrypt(KeySpecFactory.f_DESEDE, AbKeys.getInstance().getKey(Me.f_abeClientInformation, file_.getAbsolutePath()))
            Dim decrypted As SByte() = abCrypt_.decrypt(outputStream_.toByteArray())
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_TAGHELPERFACTORY) Then
                Me.f_logUtil.putF(JR.str(("Decrypted Template: " & ChrW(10) & "")) & JR.str(JString.newString(decrypted)), Me, "setEncryptedTemplateFileAsInputStream(file)")
            End If
            Me.setInputStream(CType(New ByteArrayInputStream(decrypted), InputStream))
            Me.setURIResolver(CType(New BasicUriResolver(TransformInfoTemplateData.getInstance().f_ENCRYPTED_EXTENSION), URIResolver))
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_TAGHELPERFACTORYERROR) Then
                Dim stringBuffer As StringMaker = New StringMaker()
                stringBuffer.append("Failed to get Encrypted File: ")
                stringBuffer.append(file_.getPath())
                stringBuffer.append((" " & ChrW(10) & "Name:"))
                stringBuffer.append(file_.getName())
                Me.f_logUtil.put(JR.toString(stringBuffer), Me, "setEncryptedTemplateFileAsInputStream()", e)
            End If
            Throw JR.toThrow(e)
            Else
                Throw
            End If
        Finally
            Me.f_streamUtil.close(outputStream_)
            Me.f_streamUtil.close(inputStream_)
        End Try
        End Sub
    

        Public Overloads Sub setEncryptedTemplateAsInputStream()
        Dim outputStream_ As ByteArrayOutputStream = Nothing
        Dim inputStream_ As ByteArrayInputStream = Nothing
        Try
            outputStream_ = New ByteArrayOutputStream()
            inputStream_ = New ByteArrayInputStream(JString.getBytes(Me.getTransformInfoInterface().getTemplate()))
            outputStream_ = CType(Me.f_streamUtil.[get](inputStream_, outputStream_, New SByte((16384) - 1) {}), ByteArrayOutputStream)
            Dim abCrypt_ As AbCrypt = New AbCrypt(KeySpecFactory.f_DESEDE, AbKeys.getInstance().getKey(Me.f_abeClientInformation, Me.getTransformInfoInterface().getName()))
            Dim decrypted As SByte() = abCrypt_.decrypt(outputStream_.toByteArray())
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_TAGHELPERFACTORY) Then
                Me.f_logUtil.putF(JR.str(("Decrypted Template: " & ChrW(10) & "")) & JR.str(JR.toString(decrypted)), Me, "setEncryptedTemplateAsInputStream()")
            End If
            Me.setInputStream(CType(New ByteArrayInputStream(decrypted), InputStream))
            Me.setURIResolver(CType(New BasicUriResolver(TransformInfoTemplateData.getInstance().f_ENCRYPTED_EXTENSION), URIResolver))
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_TAGHELPERFACTORYERROR) Then
                Me.f_logUtil.put("Failed to set with template: " & JR.str(Me.getTransformInfoInterface().getTemplateFilePath()), Me, "setEncryptedTemplateFileAsInputStream()", e)
            End If
            Throw JR.toThrow(e)
            Else
                Throw
            End If
        Finally
            Me.f_streamUtil.close(outputStream_)
            Me.f_streamUtil.close(inputStream_)
        End Try
        End Sub
    

        Public Overloads Sub setTemplateAsInputStream()
        Dim inputStream_ As AbFileInputStream = Nothing
        Dim outputStream_ As ByteArrayOutputStream = Nothing
        Try
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_TAGHELPERFACTORY) Then
                Me.f_logUtil.putF(Me.getTransformInfoInterface().log(), Me, "setTemplateAsInputStream()")
            End If
            Dim transformInfoTemplateData_ As TransformInfoTemplateData = TransformInfoTemplateData.getInstance()
            Dim pathUtil_ As PathUtil = PathUtil.getInstance()
            If Me.getTransformInfoInterface().getTemplateFilePath() IsNot Nothing Then
                Dim extension As String = pathUtil_.getExtensionWithAbPath(Me.getTransformInfoInterface().getTemplateFilePath())
                Dim filePath As String = pathUtil_.getWithoutExtensionWithAbPath(Me.getTransformInfoInterface().getTemplateFilePath())
                If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_TAGHELPERFACTORY) Then
                    Me.f_logUtil.putF(Me.getTransformInfoInterface().log(), Me, "setTemplateAsInputStream()")
                End If
                If JString.compareTo(extension, transformInfoTemplateData_.f_UNCRYPTED_EXTENSION) = 0 Then
                    Dim stringBuffer As StringMaker = New StringMaker()
                    stringBuffer.append(filePath)
                    stringBuffer.append(AbPathData.getInstance().f_EXTENSION_SEP)
                    stringBuffer.append(transformInfoTemplateData_.f_ENCRYPTED_EXTENSION)
                    Dim encFile As AbFile = AbFile.createAbFile(JR.toString(stringBuffer))
                    If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_TAGHELPERFACTORY) Then
                        Me.f_logUtil.putF(Me.getTransformInfoInterface().log(), Me, "setTemplateAsInputStream()")
                    End If
                    If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_TAGHELPERFACTORY) Then
                        stringBuffer = New StringMaker()
                        stringBuffer.append("Encrypted Template File isFile=")
                        stringBuffer.appendboolean(encFile.isFile())
                        stringBuffer.append(("" & ChrW(10) & "EncTemplateFilePath: "))
                        stringBuffer.append(encFile.getPath())
                        Me.f_logUtil.putF(JR.toString(stringBuffer), Me, "setTemplateAsInputStream()")
                    End If
                    If encFile.isFile() Then
                        Me.setEncryptedTemplateFileAsInputStream(encFile)
                        Return
                    Else
                        Dim file_ As AbFile = AbFile.createAbFileFromAbPath(Me.getTransformInfoInterface().getTemplateFilePath())
                        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_TAGHELPERFACTORY) Then
                            Me.f_logUtil.putF(Me.getTransformInfoInterface().log(), Me, "setTemplateAsInputStream()")
                        End If
                        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_TAGHELPERFACTORY) Then
                            Me.f_logUtil.putF("Template File isFile=" & JR.str(file_.isFile()), Me, "setTemplateAsInputStream()")
                        End If
                        If file_.isFile() Then
                            inputStream_ = AbFileInputStream.createFromAbFile(file_)
                            outputStream_ = New ByteArrayOutputStream()
                            outputStream_ = CType(Me.f_streamUtil.[get](inputStream_, outputStream_, New SByte((16384) - 1) {}), ByteArrayOutputStream)
                            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_TAGHELPERFACTORY) Then
                                Me.f_logUtil.putF("Template: " & JR.str(JR.toString(outputStream_)), Me, "getTemplateAsInputStream()")
                            End If
                            Me.setInputStream(CType(New ByteArrayInputStream(outputStream_.toByteArray()), InputStream))
                            Me.setURIResolver(CType(New BasicUriResolver(transformInfoTemplateData_.f_UNCRYPTED_EXTENSION), URIResolver))
                            Return
                        End If
                    End If
                ElseIf JString.compareTo(extension, transformInfoTemplateData_.f_ENCRYPTED_EXTENSION) = 0 Then
                    Dim stringBuffer As StringMaker = New StringMaker()
                    stringBuffer.append(filePath)
                    stringBuffer.append(AbPathData.getInstance().f_EXTENSION_SEP)
                    stringBuffer.append(transformInfoTemplateData_.f_ENCRYPTED_EXTENSION)
                    Dim file_ As AbFile = AbFile.createAbFile(JR.toString(stringBuffer))
                    If file_.isFile() Then
                        Me.setEncryptedTemplateFileAsInputStream(file_)
                    End If
                Else
                    Throw JR.toThrow(New JException("View Template File Type Is Not Recognized: " & JR.str(Me.getTransformInfoInterface().getTemplateFilePath())))
                End If
            Else
                Me.setEncryptedTemplateAsInputStream()
            End If
        Catch jex3 As System.Exception
            Dim jt3 As Object = JR.throwable(jex3)
            If TypeOf jt3 Is JException Then
                Dim e As JException = jt3
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_TAGHELPERFACTORYERROR) Then
                Me.f_logUtil.put("Failed to get Template Data", Me, "setTemplateAsInputStream()", e)
            End If
            Throw JR.toThrow(e)
            Else
                Throw
            End If
        Finally
            Me.f_streamUtil.close(outputStream_)
            Me.f_streamUtil.close(inputStream_)
        End Try
        Throw JR.toThrow(New JException("Error setTemplateAsInputStream()"))
        End Sub
    End Class

End Namespace

