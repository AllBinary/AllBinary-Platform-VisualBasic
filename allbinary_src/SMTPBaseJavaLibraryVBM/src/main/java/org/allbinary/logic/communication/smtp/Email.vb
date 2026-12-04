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

    Public Class Email
        Implements EmailInterface
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_msg As MimeMessage
        Public f_properties As Properties
        Public f_bs As ByteArrayOutputStream
        Public f_isDebug As Boolean
        Public Const f_DEBUG As String = "mail.debug"
        Public Const f_SMTP_HOST As String = "mail.smtp.host"
        Public Const f_SMTP_PORT As String = "mail.smtp.port"
        Public Const f_SMTP_USER As String = "mail.smtp.user"
        Public Const f_SMTP_RETURN_ADDRESS As String = "mail.from"
        Public Const f_SMTP_LOCAL_HOST As String = "mail.smtp.localhost"

        Private Sub jfields_Email()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
        End Sub
    

        Public Sub New(ByVal from As String, ByVal [to] As String, ByVal subject As String, ByVal server As String, ByVal textBody As String, ByVal htmlAttachment As String, ByVal contentBase As String)
            Me.jfields_Email()
        Me.f_isDebug = False
        Me.init(from, [to], subject, server, textBody, htmlAttachment, contentBase)
        End Sub
    

        Public Sub New(ByVal from As String, ByVal [to] As String, ByVal subject As String, ByVal server As String, ByVal textBody As String, ByVal htmlAttachment As String, ByVal contentBase As String, ByVal isDebug As Boolean)
            Me.jfields_Email()
        Me.f_isDebug = isDebug
        Me.init(from, [to], subject, server, textBody, htmlAttachment, contentBase)
        End Sub
    

        Public Overridable Overloads Sub init(ByVal from As String, ByVal [to] As String, ByVal subject As String, ByVal server As String, ByVal textBody As String, ByVal htmlAttachment As String, ByVal contentBase As String)
        Try
            Dim stringValidationUtil_ As StringValidationUtil = StringValidationUtil.getInstance()
            Dim mimeBodyParts As MimeBodyPart() = New MimeBodyPart((If(Not (stringValidationUtil_.isEmpty(htmlAttachment)), 2, 1)) - 1) {}
            mimeBodyParts(0) = New MimeBodyPart()
            mimeBodyParts(0).setText(textBody)
            If Not (stringValidationUtil_.isEmpty(htmlAttachment)) Then
                Dim internetHeaders As InternetHeaders = New InternetHeaders()
                internetHeaders.addHeader("Content-Type", "text/html")
                If Not (stringValidationUtil_.isEmpty(contentBase)) Then
                    internetHeaders.addHeader("Content-Base", contentBase)
                End If
                mimeBodyParts(1) = New MimeBodyPart(internetHeaders, JString.getBytes(htmlAttachment))
            End If
            Me.init(server, CType(Nothing, Authenticator), New InternetAddress() {New InternetAddress(from)}, New InternetAddress() {New InternetAddress([to])}, CType(Nothing, InternetAddress()), CType(Nothing, InternetAddress()), subject, mimeBodyParts)
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_EMAILLOGGINGERROR) Then
                Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
                Me.f_logUtil.put(commonStrings_.f_EXCEPTION, Me, "emailConstructor", e)
            End If
            Throw JR.toThrow(e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Sub init(ByVal server As String, ByVal authenticator_ As Authenticator, ByVal addresses_from As InternetAddress(), ByVal addresses_to As InternetAddress(), ByVal addresses_cc As InternetAddress(), ByVal addresses_bcc As InternetAddress(), ByVal subject As String, ByVal mimeBodyParts As MimeBodyPart())
        Me.f_properties = New Properties()
        Me.f_properties.put(Email.f_SMTP_HOST, server)
        Try
            Dim hostName As String = StringUtil.getInstance().f_EMPTY_STRING
            If StringValidationUtil.getInstance().isEmpty(hostName) Then
                If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_EMAILLOGGINGERROR) Then
                    Me.f_logUtil.putF("Unable to get HostName so using fake", Me, "init()")
                End If
                Me.f_properties.put(Email.f_SMTP_LOCAL_HOST, "FakeHostName")
            End If
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_EMAILLOGGINGERROR) Then
                Me.f_logUtil.put("Continuing on Exception: Unable to get HostName", Me, "init()", e)
            End If
            Me.f_properties.put(Email.f_SMTP_LOCAL_HOST, "FakeHostName")
            Else
                Throw
            End If
        End Try
        If Me.f_isDebug Then
            Me.f_properties.put(Email.f_DEBUG, "true")
        End If
        Dim session As Session = Session.getInstance(Me.f_properties, authenticator_)
        If Me.f_isDebug Then
            session.setDebug(True)
            Me.f_bs = New ByteArrayOutputStream()
            Dim printStream_ As PrintStream = New PrintStream(Me.f_bs)
            session.setDebugOut(printStream_)
        End If
        Me.f_msg = New MimeMessage(session)
        Me.f_msg.addFrom(addresses_from)
        Me.f_msg.setRecipients(Message.JStatic.f_RecipientType.f_TO, addresses_to)
        Me.f_msg.setRecipients(Message.JStatic.f_RecipientType.f_CC, addresses_cc)
        Me.f_msg.setRecipients(Message.JStatic.f_RecipientType.f_BCC, addresses_bcc)
        Me.f_msg.setSubject(subject)
        Dim mimeMultipart As MimeMultipart = New MimeMultipart()
        If True Then
        Dim i As Integer = 0
        Do While i < mimeBodyParts.Length
            mimeMultipart.addBodyPart(mimeBodyParts(i))
        jcontinue1:
            i += 1
        Loop
        End If
        jbreak1:
        Me.f_msg.setContent(mimeMultipart)
        End Sub
    

        Public Overridable Overloads Function getMimeMessage() As MimeMessage
        Return Me.f_msg
        End Function
    

        Public Overridable Overloads Function getDebugInfo() As String
        If Me.f_isDebug Then
            Return "More Logging Before This To Standard Out: " & JR.str(JString.newString(JR.toString(Me.f_bs)))
        Else
            Return "Debugging Is Off"
        End If
        End Function
    

        Public Overridable Overloads Function log() As String
        Return JR.str(("" & ChrW(10) & "HashMap: ")) & JR.str(JR.toString(Me.toHashMap()))
        End Function
    

        Public Overridable Overloads Function toHashMap() As HashMap
        Try
            Dim hashMap As HashMap = StdUtil.getInstance().createHashMap()
            hashMap.put(EmailData.f_SERVER, CType(Me.f_properties.[get](Email.f_SMTP_HOST), String))
            Dim addresses As Address() = Me.f_msg.getFrom()
            If addresses IsNot Nothing Then
                If True Then
                Dim index As Integer = 0
                Do While index < addresses.Length
                    hashMap.put(EmailData.f_FROM, JR.toString(addresses(index)))
                jcontinue2:
                    index += 1
                Loop
                End If
                jbreak2:
            End If
            addresses = Me.f_msg.getRecipients(Message.JStatic.f_RecipientType.f_TO)
            If addresses IsNot Nothing Then
                If True Then
                Dim index As Integer = 0
                Do While index < addresses.Length
                    hashMap.put(EmailData.f_TO, JR.toString(addresses(index)))
                jcontinue3:
                    index += 1
                Loop
                End If
                jbreak3:
            End If
            addresses = Me.f_msg.getRecipients(Message.JStatic.f_RecipientType.f_CC)
            If addresses IsNot Nothing Then
                If True Then
                Dim index As Integer = 0
                Do While index < addresses.Length
                    hashMap.put(EmailData.f_CC, JR.toString(addresses(index)))
                jcontinue4:
                    index += 1
                Loop
                End If
                jbreak4:
            End If
            addresses = Me.f_msg.getRecipients(Message.JStatic.f_RecipientType.f_BCC)
            If addresses IsNot Nothing Then
                If True Then
                Dim index As Integer = 0
                Do While index < addresses.Length
                    hashMap.put(EmailData.f_BCC, JR.toString(addresses(index)))
                jcontinue5:
                    index += 1
                Loop
                End If
                jbreak5:
            End If
            hashMap.put(EmailData.f_SUBJECT, Me.f_msg.getSubject())
            Dim mimeMultipart As MimeMultipart = CType(Me.f_msg.getContent(), MimeMultipart)
            If mimeMultipart IsNot Nothing Then
                If True Then
                Dim index As Integer = 0
                Do While index < mimeMultipart.getCount()
                    Dim content As String = CType(mimeMultipart.getBodyPart(index).getContent(), String)
                    hashMap.put(EmailData.f_CONTENT, content)
                jcontinue6:
                    index += 1
                Loop
                End If
                jbreak6:
            End If
            Return hashMap
        Catch jex3 As System.Exception
            Dim jt3 As Object = JR.throwable(jex3)
            If TypeOf jt3 Is JException Then
                Dim e As JException = jt3
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_EMAILLOGGINGERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "toHashMap()", e)
            End If
            Throw JR.toThrow(e)
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Function toXmlNode(ByVal document_ As Document) As Node
        Dim node_ As Node = ModDomHelper.createNameValueNodes(document_, EmailData.f_NAME, Me.toHashMap())
        Return node_
        End Function
    

        Public Overridable Overloads Function toXmlDoc() As Document
        Throw JR.toThrow(New JException(CommonStrings.getInstance().f_NOT_IMPLEMENTED))
        End Function

        Private Function jimpl_EmailInterface_getDebugInfo_1() As String Implements EmailInterface.getDebugInfo
            Return Me.getDebugInfo()
        End Function

        Private Function jimpl_EmailInterface_getMimeMessage_2() As MimeMessage Implements EmailInterface.getMimeMessage
            Return Me.getMimeMessage()
        End Function

        Private Function jimpl_EmailInterface_log_3() As String Implements EmailInterface.log
            Return Me.log()
        End Function

        Private Function jimpl_DomNodeInterface_toXmlNode_1(ByVal jp0 As Document) As Node Implements DomNodeInterface.toXmlNode
            Return Me.toXmlNode(jp0)
        End Function

        Private Function jimpl_DomDocumentMappingInterface_toXmlDoc_1() As Document Implements DomDocumentMappingInterface.toXmlDoc
            Return Me.toXmlDoc()
        End Function
    End Class

End Namespace

