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

    Public Class ThemeValidation
        Implements ThemeInterface, ValidationInterface, DomNodeInterface, CompositeTransformInfoInterface
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_transformInfoInterface As TransformInfoInterface
        Public f_styleValidationInterface As ValidationInterface
        Public f_themeName As String
        Public f_themePreviewImageName As String
        Public f_webAppAbPath As AbPath
        Public f_categoryAbPath As AbPath
        Public f_fileAbPath As AbPath

        Private Sub jfields_ThemeValidation()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
        End Sub
    

        Public Sub New(ByVal transformInfoInterface_ As TransformInfoInterface, ByVal cssStyleValidation_ As CssStyleValidation, ByVal categoryThemePath As String)
            Me.jfields_ThemeValidation()
        Me.f_transformInfoInterface = transformInfoInterface_
        Dim pathData As AbPathData = AbPathData.getInstance()
        Dim pathUtil_ As PathUtil = PathUtil.getInstance()
        Me.f_categoryAbPath = pathUtil_.removeNameFromPath(categoryThemePath)
        Me.f_themeName = pathData.getNameFromPath(categoryThemePath)
        Me.f_styleValidationInterface = cssStyleValidation_
        Me.init()
        End Sub
    

        Public Sub New(ByVal transformInfoInterface_ As TransformInfoInterface, ByVal hashMap As HashMap)
            Me.jfields_ThemeValidation()
        Me.f_transformInfoInterface = transformInfoInterface_
        Dim categoryThemeAbPath As AbPath = New AbPath(CType(hashMap.[get](ThemeData.getInstance().f_PATH), String), StringUtil.getInstance().f_EMPTY_STRING)
        Dim pathData As AbPathData = AbPathData.getInstance()
        Dim pathUtil_ As PathUtil = PathUtil.getInstance()
        Me.f_categoryAbPath = pathUtil_.removeNameFromPath(JR.toString(categoryThemeAbPath))
        Me.f_themeName = pathData.getNameFromPath(JR.toString(categoryThemeAbPath))
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
            Dim stringBuffer As StringMaker = New StringMaker()
            stringBuffer.append("CategoryThemePath: ")
            stringBuffer.append(JR.toString(categoryThemeAbPath))
            stringBuffer.append(" & CategoryPath: ")
            stringBuffer.append(JR.toString(Me.f_categoryAbPath))
            stringBuffer.append(" & ThemeName: ")
            stringBuffer.append(Me.f_themeName)
            Me.f_logUtil.putF("Http Request Constructor", Me, JR.toString(stringBuffer))
        End If
        Me.init()
        End Sub
    

        Public Sub New(ByVal storeThemeCategoryInterface_ As StoreThemeCategoryInterface, ByVal node_ As Node)
            Me.jfields_ThemeValidation()
        Me.f_transformInfoInterface = storeThemeCategoryInterface_.getTransformInfoInterface()
        Me.f_categoryAbPath = storeThemeCategoryInterface_.getPath()
        Dim themeNameNode As Node = DomSearchHelper.getNode(ThemeData.getInstance().f_NAME, node_.getChildNodes())
        Dim valueNode As Node = DomSearchHelper.getNode(DomData.f_VALUE, themeNameNode.getChildNodes())
        Me.f_themeName = DomNodeHelper.getTextNodeValue(valueNode)
        Dim previewImageNameNode As Node = DomSearchHelper.getNode(ThemeData.getInstance().f_PREVIEW_IMAGE_NAME, node_.getChildNodes())
        Dim previewImageNameValueNode As Node = DomSearchHelper.getNode(DomData.f_VALUE, previewImageNameNode.getChildNodes())
        Me.f_themePreviewImageName = DomNodeHelper.getTextNodeValue(previewImageNameValueNode)
        Me.f_webAppAbPath = storeThemeCategoryInterface_.getWebAppPath()
        Me.init(storeThemeCategoryInterface_)
        End Sub
    

        Public Overloads Sub init()
        Dim categoryFactoryInterface_ As CategoryFactoryInterface = New StoreThemeCategoryFactory(Me.getTransformInfoInterface())
        Dim categoryLoaderInterface_ As CategoryLoaderInterface = CategoryLoaderFactory.getInstance(categoryFactoryInterface_)
        Dim rootStoreThemeCategoryInterface As StoreThemeCategoryInterface = CType(categoryFactoryInterface_.getRootInstance(), StoreThemeCategoryInterface)
        Me.init(rootStoreThemeCategoryInterface)
        End Sub
    

        Public Overloads Sub init(ByVal storeThemeCategoryInterface_ As StoreThemeCategoryInterface)
        Me.f_fileAbPath = New AbPath(JR.str(JR.toString(storeThemeCategoryInterface_.getRootFilePath())) & JR.str(JR.toString(Me.f_categoryAbPath)), StringUtil.getInstance().f_EMPTY_STRING)
        Me.f_webAppAbPath = storeThemeCategoryInterface_.getWebAppPath()
        End Sub
    

        Public Overridable Overloads Function getTransformInfoInterface() As TransformInfoInterface
        Return Me.f_transformInfoInterface
        End Function
    

        Public Overridable Overloads Function getName() As String
        Return Me.f_themeName
        End Function
    

        Public Overridable Overloads Function getPreviewImageName() As String
        Return Me.f_themePreviewImageName
        End Function
    

        Public Overridable Overloads Function getPreviewImagePath() As String
        Return JR.str(JR.toString(Me.f_webAppAbPath)) & JR.str(JR.toString(Me.f_categoryAbPath))
        End Function
    

        Public Overridable Overloads Function getPath() As String
        Return JR.toString(Me.f_categoryAbPath)
        End Function
    

        Public Overridable Overloads Function getCssStyleValidation() As CssStyleValidation
        If Me.f_styleValidationInterface Is Nothing Then
            Dim cssStyleFileAbPath As AbPath = New AbPath(JR.toString(Me.f_fileAbPath), JR.str(Me.f_themeName) & JR.str(AbPathData.getInstance().f_EXTENSION_SEP) & JR.str(CategoryData.getInstance().f_UNCRYPTED_EXTENSION))
            Dim cryptFileReader_ As CryptFileReader = New CryptFileReader(CategoryData.getInstance().f_UNCRYPTED_EXTENSION, CategoryData.getInstance().f_ENCRYPTED_EXTENSION)
            Dim document_ As Document = DomDocumentHelper.create(cryptFileReader_.[get](cssStyleFileAbPath))
            Me.f_styleValidationInterface = New CssStyleValidation(document_)
        End If
        Return CType(Me.f_styleValidationInterface, CssStyleValidation)
        End Function
    

        Public Overridable Overloads Function isValid() As Object
        Try
            Dim isValid_ As Object = True
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
                Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, Me.f_commonStrings.f_IS_VALID)
            End If
            If Not (StringValidationUtil.getInstance().isValidRequired(JR.toString(Me.f_categoryAbPath), AbSqlData.f_MINSTRING, AbSqlData.f_MAXSTRING)) Then
                isValid_ = False
            End If
            If Not (StringValidationUtil.getInstance().isValidRequired(Me.f_themeName, AbSqlData.f_MINSTRING, AbSqlData.f_MAXSTRING)) Then
                isValid_ = False
            End If
            If Not (Me.getCssStyleValidation().isValid().booleanValue()) Then
                isValid_ = False
            End If
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
                Me.f_logUtil.putF("End: " & JR.str(isValid_), Me, Me.f_commonStrings.f_IS_VALID)
            End If
            Return isValid_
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
    

        Public Overridable Overloads Function validationInfo() As String
        Try
            Dim stringBuffer As StringMaker = New StringMaker()
            stringBuffer.append("Theme Validation Error")
            Return JR.toString(stringBuffer)
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEWERROR) Then
                Me.f_logUtil.put("Failed to generate validation error info", Me, "validationInfo()", e)
            End If
            Return "Error Validating Form"
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Function toValidationInfoDoc() As Document
        Return Nothing
        End Function
    

        Public Overridable Overloads Function toValidationInfoNode(ByVal document_ As Document) As Node
        Return Nothing
        End Function
    

        Public Overridable Overloads Function getKey() As Object
        Return CObj(Me.getName())
        End Function
    

        Public Overridable Overloads Function toVector() As BasicArrayList
        Dim vector_ As BasicArrayList = New BasicArrayListD()
        vector_.add(Me.getName())
        vector_.add(Me.getPath())
        vector_.add(Me.getPreviewImageName())
        vector_.add(Me.getPreviewImagePath())
        Return vector_
        End Function
    

        Public Overridable Overloads Function toHashMap() As HashMap
        Dim themeData_ As ThemeData = ThemeData.getInstance()
        Dim hashMap As HashMap = StdUtil.getInstance().createHashMap()
        hashMap.put(themeData_.f_NAME, Me.getName())
        hashMap.put(themeData_.f_PATH, Me.getPath())
        hashMap.put(themeData_.f_PREVIEW_IMAGE_NAME, Me.getPreviewImageName())
        hashMap.put(themeData_.f_PREVIEW_IMAGE_PATH, Me.getPreviewImagePath())
        Return hashMap
        End Function
    

        Public Overridable Overloads Function toXmlNode(ByVal document_ As Document) As Node
        Dim node_ As Node = ModDomHelper.createNameValueNodes(document_, ThemeData.getInstance().f_NAME, Me.toHashMap())
        Dim domNodeInterface_ As DomNodeInterface = CType(Me.getCssStyleValidation(), DomNodeInterface)
        node_.appendChild(domNodeInterface_.toXmlNode(document_))
        Return node_
        End Function

        Private Function jimpl_ThemeInterface_getName_1() As String Implements ThemeInterface.getName
            Return Me.getName()
        End Function

        Private Function jimpl_ThemeInterface_getPath_2() As String Implements ThemeInterface.getPath
            Return Me.getPath()
        End Function

        Private Function jimpl_ThemeInterface_getPreviewImageName_3() As String Implements ThemeInterface.getPreviewImageName
            Return Me.getPreviewImageName()
        End Function

        Private Function jimpl_ThemeInterface_getPreviewImagePath_4() As String Implements ThemeInterface.getPreviewImagePath
            Return Me.getPreviewImagePath()
        End Function

        Private Function jimpl_ValidationInterface_isValid_1() As Object Implements ValidationInterface.isValid
            Return Me.isValid()
        End Function

        Private Function jimpl_ValidationInterface_toValidationInfoNode_2(ByVal jp0 As Document) As Node Implements ValidationInterface.toValidationInfoNode
            Return Me.toValidationInfoNode(jp0)
        End Function

        Private Function jimpl_ValidationInterface_toValidationInfoDoc_3() As Document Implements ValidationInterface.toValidationInfoDoc
            Return Me.toValidationInfoDoc()
        End Function

        Private Function jimpl_ValidationInterface_validationInfo_4() As String Implements ValidationInterface.validationInfo
            Return Me.validationInfo()
        End Function

        Private Function jimpl_DomNodeInterface_toXmlNode_1(ByVal jp0 As Document) As Node Implements DomNodeInterface.toXmlNode
            Return Me.toXmlNode(jp0)
        End Function

        Private Function jimpl_CompositeTransformInfoInterface_getTransformInfoInterface_1() As TransformInfoInterface Implements CompositeTransformInfoInterface.getTransformInfoInterface
            Return Me.getTransformInfoInterface()
        End Function

        Private Function jimpl_TableMappingInterface_getKey_1() As Object Implements TableMappingInterface.getKey
            Return Me.getKey()
        End Function

        Private Function jimpl_TableMappingInterface_toVector_2() As BasicArrayList Implements TableMappingInterface.toVector
            Return Me.toVector()
        End Function

        Private Function jimpl_TableMappingInterface_toHashMap_3() As HashMap Implements TableMappingInterface.toHashMap
            Return Me.toHashMap()
        End Function
    End Class

End Namespace

