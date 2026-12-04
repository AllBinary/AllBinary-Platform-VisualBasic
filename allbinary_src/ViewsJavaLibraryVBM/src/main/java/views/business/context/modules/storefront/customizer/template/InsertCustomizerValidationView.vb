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

    Public Class InsertCustomizerValidationView
        Inherits HttpStoreComponentView
        Implements ValidationComponentInterface
        Public f_logUtil As LogUtil
        Public f_viewName As String

        Private Sub jfields_InsertCustomizerValidationView()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New(ByVal transformInfoInterface_ As TransformInfoInterface)
            MyBase.New(transformInfoInterface_)
            Me.jfields_InsertCustomizerValidationView()
        
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
            Me.f_logUtil.putF("View Name: " & JR.str(transformInfoInterface_.getName()), Me, Me.f_commonStrings.f_CONSTRUCTOR)
        End If
        Dim requestHashMap As HashMap = New RequestParams(Me.getPageContext()).toHashMap()
        Me.f_viewName = CType(requestHashMap.[get](TransformInfoData.getInstance().f_NAME), String)
        End Sub
    

        Public Overridable Overloads Function isValid() As Object
        Try
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
                Me.f_logUtil.putF("Started Validation", Me, Me.f_commonStrings.f_IS_VALID)
            End If
            Dim isValid_ As Object = True
            If StringValidationUtil.getInstance().isEmpty(Me.f_viewName) Then
                isValid_ = False
            Else
                Dim objectConfig As NoTemplateTransformInfoObjectConfig = New NoTemplateTransformInfoObjectConfig(Me.getTransformInfoInterface(), Me.getTransformInfoInterface().getObjectConfigInterface().toXmlDoc())
                Dim componentVector As BasicArrayList = objectConfig.getGroupTransforms()
                Dim size As Integer = componentVector.size()
                If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
                    Dim stringBuffer As StringMaker = New StringMaker()
                    stringBuffer.append("Pointing ")
                    stringBuffer.appendint(componentVector.size())
                    stringBuffer.append(" Components")
                    Me.f_logUtil.putF(JR.toString(stringBuffer), Me, Me.f_commonStrings.f_IS_VALID)
                End If
                If True Then
                Dim index As Integer = 0
                Do While index < size
                    Dim transformInfo_ As TransformInfo = CType(componentVector.[get](index), TransformInfo)
                    Dim transformInfoName As String = transformInfo_.getName()
                    If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
                        Me.f_logUtil.putF("Setting Template Component with ViewName: " & JR.str(transformInfoName), Me, Me.f_commonStrings.f_IS_VALID)
                    End If
                    Dim componentInterface As TransformInterface = TransformFactory.getInstance().getInstance(Me.f_abeClientInformation, transformInfoName, Me.getTransformInfoInterface())
                    Dim templateViewObjectConfig As InsertTemplateCustomizerTransformInfoObjectConfig = New InsertTemplateCustomizerTransformInfoObjectConfig(componentInterface.getTransformInfoInterface(), componentInterface.getTransformInfoInterface().getObjectConfigInterface().toXmlDoc())
                    Dim storeName As String = Me.getTransformInfoInterface().getStoreName()
                    Dim endIndex As Integer = JString.indexOf(Me.f_viewName, storeName) + JString.length(storeName)
                    Dim storePrepend As String = JString.substring(Me.f_viewName, 0, endIndex)
                    Dim viewNamePostfix As String = JString.substring(Me.f_viewName, endIndex, JString.length(Me.f_viewName))
                    Dim newViewNameStringBuffer As StringMaker = New StringMaker()
                    newViewNameStringBuffer.append(storePrepend)
                    Dim commonSeps_ As CommonSeps = CommonSeps.getInstance()
                    Dim transformInfosData_ As TransformInfosData = TransformInfosData.getInstance()
                    If JString.indexOf(transformInfoName, transformInfosData_.f_SMALL_PREVIEW) >= 0 Then
                        newViewNameStringBuffer.append(commonSeps_.f_SPACE)
                        newViewNameStringBuffer.append(transformInfosData_.f_SMALL_PREVIEW)
                    ElseIf JString.indexOf(transformInfoName, transformInfosData_.f_PREVIEW) >= 0 Then
                        newViewNameStringBuffer.append(commonSeps_.f_SPACE)
                        newViewNameStringBuffer.append(transformInfosData_.f_PREVIEW)
                    End If
                    newViewNameStringBuffer.append(commonSeps_.f_SPACE)
                    newViewNameStringBuffer.append(viewNamePostfix)
                    If JString.indexOf(transformInfoName, GeneratorTransformInfoData.f_NAME) >= 0 Then
                        newViewNameStringBuffer.append(commonSeps_.f_SPACE)
                        newViewNameStringBuffer.append(GeneratorTransformInfoData.f_NAME)
                    End If
                    Dim newViewName As String = JR.toString(newViewNameStringBuffer)
                    If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
                        Dim stringBuffer As StringMaker = New StringMaker()
                        stringBuffer.append("Template Component: ")
                        stringBuffer.append(transformInfoName)
                        stringBuffer.append(("" & ChrW(10) & " Now Pointing To View Name: "))
                        stringBuffer.append(newViewName)
                        Me.f_logUtil.putF(JR.toString(stringBuffer), Me, Me.f_commonStrings.f_IS_VALID)
                    End If
                    templateViewObjectConfig.[set](newViewName)
                    If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
                        Dim stringBuffer As StringMaker = New StringMaker()
                        stringBuffer.append("Template Component: ")
                        stringBuffer.append(transformInfoName)
                        stringBuffer.append(("" & ChrW(10) & " with ObjectConfig: "))
                        stringBuffer.append(JR.toString(templateViewObjectConfig))
                        Me.f_logUtil.putF(JR.toString(stringBuffer), Me, Me.f_commonStrings.f_IS_VALID)
                    End If
                    componentInterface.getTransformInfoInterface().setObjectConfigInterface(templateViewObjectConfig)
                    Dim updatedTransformInfoHashMap As HashMap = componentInterface.getTransformInfoInterface().toHashMap()
                    TransformInfoEntityBuilder.getInstance().update(updatedTransformInfoHashMap)
                jcontinue1:
                    index += 1
                Loop
                End If
                jbreak1:
            End If
            Return isValid_
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEWERROR) Then
                Me.f_logUtil.put("Failed to validate", Me, Me.f_commonStrings.f_IS_VALID, e)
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
            stringBuffer.append("Error: Template Name Is Empty.")
            Return JR.toString(stringBuffer)
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEWERROR) Then
                Me.f_logUtil.put("Failed to generate validation error info", Me, "validationInfo()", e)
            End If
            Return "Error Getting Validation Info"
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
    

        Public Overloads Overrides Function view() As String
        Return ValidationOnlyTempUtil.getInstance().view(Me)
        End Function
    

        Public Overloads Overrides Function getTransformInfoInterface() As TransformInfoInterface
        Return MyBase.getTransformInfoInterface()
        End Function

        Private Function jimpl_TransformInterface_getTypeId_1() As Integer Implements TransformInterface.getTypeId
            Return Me.getTypeId()
        End Function

        Private Sub jimpl_TransformInterface_setTransformDocumentInterface_2(ByVal jp0 As TransformDocumentInterface) Implements TransformInterface.setTransformDocumentInterface
            Me.setTransformDocumentInterface(jp0)
        End Sub

        Private Function jimpl_TransformInterface_getTransformDocumentInterface_3() As TransformDocumentInterface Implements TransformInterface.getTransformDocumentInterface
            Return Me.getTransformDocumentInterface()
        End Function

        Private Function jimpl_TransformInterface_view_4() As String Implements TransformInterface.view
            Return Me.view()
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

        Private Function jimpl_DomDocumentMappingInterface_toXmlDoc_1() As Document Implements DomDocumentMappingInterface.toXmlDoc
            Return Me.toXmlDoc()
        End Function

        Private Function jimpl_CompositeTransformInfoInterface_getTransformInfoInterface_1() As TransformInfoInterface Implements CompositeTransformInfoInterface.getTransformInfoInterface
            Return Me.getTransformInfoInterface()
        End Function
    End Class

End Namespace

