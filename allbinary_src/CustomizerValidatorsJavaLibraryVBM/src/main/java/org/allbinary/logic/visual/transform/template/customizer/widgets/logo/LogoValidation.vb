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

    Public Class LogoValidation
        Inherits Validation
        Implements DomNodeInterface
        Public f_logUtil As LogUtil
        Public f_logoFileItem As FileItem
        Public f_logoAbPath As AbPath
        Public f_logoFile As String
        Public f_isFile As Boolean

        Private Sub jfields_LogoValidation()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New()
            Me.jfields_LogoValidation()
        Me.f_isFile = False
        Me.f_logoAbPath = Nothing
        Me.f_logoFile = Nothing
        End Sub
    

        Public Sub New(ByVal node_ As Node)
            Me.jfields_LogoValidation()
        Me.f_isFile = False
        Me.f_logoAbPath = New AbPath(DomSearchHelper.getNode(LogoData.getInstance().f_IMAGEPATH, node_.getChildNodes()).getNodeValue(), StringUtil.getInstance().f_EMPTY_STRING)
        Me.f_logoFile = DomSearchHelper.getNode(LogoData.getInstance().f_IMAGEFILENAME, node_.getChildNodes()).getNodeValue()
        End Sub
    

        Public Sub New(ByVal hashMap As HashMap)
            Me.jfields_LogoValidation()
        Me.f_isFile = True
        Me.getFormData(hashMap)
        End Sub
    

        Public Overridable Overloads Sub getFormData(ByVal hashMap As HashMap)
        Me.f_logoFileItem = CType(hashMap.[get](LogoData.getInstance().f_IMAGE), FileItem)
        Me.f_logoAbPath = New AbPath(CType(hashMap.[get](LogoData.getInstance().f_IMAGEPATH), String), StringUtil.getInstance().f_EMPTY_STRING)
        If Me.f_logoFileItem IsNot Nothing Then
            Me.f_logoFile = HttpRequestUtil.getInstance().generateFileName(Me.f_logoFileItem.getName())
        End If
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
            Dim stringBuffer As StringMaker = New StringMaker()
            stringBuffer.append("HashMap: ")
            stringBuffer.append(JR.toString(hashMap))
            stringBuffer.append(("" & ChrW(10) & "LogoFileName: "))
            stringBuffer.append(Me.f_logoFile)
            Me.f_logUtil.putF(JR.toString(stringBuffer), Me, "getFormData()")
        End If
        End Sub
    

        Public Overloads Overrides Function isValid() As Object
        Try
            Dim valid As Object = True
            Dim fileData_ As FileData = FileData.getInstance()
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
                Me.f_logUtil.putF("LogoValidation", Me, Me.f_commonStrings.f_IS_VALID)
            End If
            If Not (StringValidationUtil.getInstance().isValidRequired(JR.toString(Me.f_logoAbPath), 0, 512)) Then
                If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
                    Me.f_logUtil.putF("logoPath is invalid: " & JR.str(JR.toString(Me.f_logoAbPath)), Me, Me.f_commonStrings.f_IS_VALID)
                End If
                Return False
            End If
            If Not (StringValidationUtil.getInstance().isValidRequired(Me.f_logoFile, fileData_.f_MINLEN, fileData_.f_MAXLEN)) Then
                If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
                    Me.f_logUtil.putF("logoFile is invalid: " & JR.str(Me.f_logoFile), Me, Me.f_commonStrings.f_IS_VALID)
                End If
                Return False
            End If
            If Me.f_isFile Then
                If Me.f_logoFileItem Is Nothing Then
                    Return False
                End If
                If (Me.f_logoFileItem.getSize() > fileData_.f_MAXIMAGEFILESIZE) OrElse (Me.f_logoFileItem.getSize() < fileData_.f_MINIMAGEFILESIZE) Then
                    If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
                        Me.f_logUtil.putF("Image File Is Not The Right Size. " & JR.str(fileData_.f_MINIMAGEFILESIZE) & "< > " & JR.str(fileData_.f_MAXIMAGEFILESIZE), Me, Me.f_commonStrings.f_IS_VALID)
                    End If
                    Return False
                End If
            End If
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
                Me.f_logUtil.putF("Logo Validation: " & JR.str(valid), Me, Me.f_commonStrings.f_IS_VALID)
            End If
            Return valid
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGSERROR) Then
                Me.f_logUtil.put("Failed to validate form", Me, Me.f_commonStrings.f_IS_VALID, e)
            End If
            Return False
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overloads Overrides Function validationInfo() As String
        Try
            Dim stringBuffer As StringMaker = New StringMaker()
            stringBuffer.append("Logo is not valid.")
            Return JR.toString(stringBuffer)
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGSERROR) Then
                Me.f_logUtil.put("Failed to generate validation error info", Me, "validationInfo()", e)
            End If
            Return "Error Validating Form"
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overloads Overrides Function toValidationInfoDoc() As Document
        Return Nothing
        End Function
    

        Public Overloads Overrides Function toValidationInfoNode(ByVal document_ As Document) As Node
        Return Nothing
        End Function
    

        Public Overridable Overloads Function toHashMap() As HashMap
        Dim stringUtil_ As StringUtil = StringUtil.getInstance()
        Dim hashMap As HashMap = StdUtil.getInstance().createHashMap()
        hashMap.put(LogoData.getInstance().f_IMAGE, stringUtil_.f_EMPTY_STRING)
        If Me.f_logoFile IsNot Nothing Then
            hashMap.put(LogoData.getInstance().f_IMAGEPATH, JR.toString(Me.f_logoAbPath))
            hashMap.put(LogoData.getInstance().f_IMAGEFILENAME, Me.f_logoFile)
        Else
            hashMap.put(LogoData.getInstance().f_IMAGEPATH, Nothing)
            hashMap.put(LogoData.getInstance().f_IMAGEFILENAME, Me.f_logoFile)
        End If
        Return hashMap
        End Function
    

        Public Overridable Overloads Function toXmlNode(ByVal document_ As Document) As Node
        Dim hashMap As HashMap = Me.toHashMap()
        Return ModDomHelper.createNameValueNodes(document_, LogoData.getInstance().f_NAME, hashMap)
        End Function
    

        Public Overridable Overloads Sub processLogoFile()
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
            Dim stringBuffer As StringMaker = New StringMaker()
            stringBuffer.append("Processing logoFile: ")
            stringBuffer.append(JR.toString(Me.f_logoAbPath))
            stringBuffer.append(Me.f_logoFile)
            Me.f_logUtil.putF(JR.toString(stringBuffer), Me, "processLogoFile()")
        End If
        Call New LogoImageFileUtil(Me.f_logoAbPath, Me.f_logoFile).saveFiles(Me.f_logoFileItem)
        End Sub

        Private Function jimpl_DomNodeInterface_toXmlNode_1(ByVal jp0 As Document) As Node Implements DomNodeInterface.toXmlNode
            Return Me.toXmlNode(jp0)
        End Function
    End Class

End Namespace

