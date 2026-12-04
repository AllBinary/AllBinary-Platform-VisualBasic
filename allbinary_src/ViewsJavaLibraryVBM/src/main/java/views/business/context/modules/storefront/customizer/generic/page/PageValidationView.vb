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

    Public Class PageValidationView
        Inherits PageView
        Implements ValidationComponentInterface
        Public f_logUtil As LogUtil

        Private Sub jfields_PageValidationView()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New(ByVal transformInfoInterface_ As TransformInfoInterface)
            MyBase.New(transformInfoInterface_)
            Me.jfields_PageValidationView()
        
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
            Me.f_logUtil.putF("View Name: " & JR.str(transformInfoInterface_.getName()), Me, "PageViewValidation()")
        End If
        End Sub
    

        Public Overridable Overloads Function isValid() As Object
        Try
            Dim isValid_ As Object = True
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
                Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, Me.f_commonStrings.f_IS_VALID)
            End If
            Dim transformInfoEntityInterface_ As TransformInfoEntity = TransformInfoEntityBuilder.getInstance()
            Dim pageObjectConfigInterface As TransformInfoObjectConfigInterface = Me.getTransformInfoInterface().getObjectConfigInterface()
            Dim allViewsToBeModifiedVector As BasicArrayList = pageObjectConfigInterface.getGroupTransforms()
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
                Me.f_logUtil.putF("Views To Be Modified: " & JR.str(allViewsToBeModifiedVector.size()), Me, "get(transformInfoInterface)")
            End If
            Dim size As Integer = allViewsToBeModifiedVector.size()
            If True Then
            Dim index As Integer = 0
            Do While index < size
                Dim transformInfoInterface_ As TransformInfo = CType(allViewsToBeModifiedVector.[get](index), TransformInfo)
                Dim viewNameOfViewToBeModified As String = transformInfoInterface_.getName()
                If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
                    Dim stringBuffer As StringMaker = New StringMaker()
                    stringBuffer.append(Me.getTransformInfoInterface().getName())
                    stringBuffer.append(" is modifying view: ")
                    stringBuffer.append(viewNameOfViewToBeModified)
                    Me.f_logUtil.putF(JR.toString(stringBuffer), Me, "insert()")
                End If
                Dim httpTransformInfoInterface As TransformInfoHttpInterface = CType(Me.getTransformInfoInterface(), TransformInfoHttpInterface)
                Dim specifiedTransformInfoInterface As TransformInfoInterface = transformInfoEntityInterface_.[get](viewNameOfViewToBeModified, httpTransformInfoInterface.getPropertiesHashMap(), httpTransformInfoInterface.getPageContext())
                If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
                    Dim stringBuffer As StringMaker = New StringMaker()
                    stringBuffer.append(Me.getTransformInfoInterface().getName())
                    stringBuffer.append(" is adding data to view: ")
                    stringBuffer.append(viewNameOfViewToBeModified)
                    Me.f_logUtil.putF(JR.toString(stringBuffer), Me, "insert()")
                End If
                Dim hashMap As HashMap = StdUtil.getInstance().createHashMap()
                Dim title As String = JString.substring(specifiedTransformInfoInterface.getName(), JString.length(Me.getTransformInfoInterface().getStoreName()))
                If JString.compareTo(title, "index") = 0 Then
                    hashMap.put(TitleData.getInstance().f_TEXT, JR.str(Me.getTransformInfoInterface().getStoreName()) & " - Home Page")
                Else
                    hashMap.put(TitleData.getInstance().f_TEXT, JR.str(Me.getTransformInfoInterface().getStoreName()) & " -" & JR.str(title))
                End If
                Dim pageValidation_ As PageValidation = New PageValidation(hashMap)
                If JR.same(pageValidation_.isValid(), False) Then
                    isValid_ = False
                End If
                If JR.same(isValid_, True) Then
                    Dim document_ As Document = DomDocumentHelper.create()
                    document_.appendChild(pageValidation_.toXmlNode(document_))
                    Dim documentString As String = XmlDocumentHelper.toString(document_)
                    If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
                        Dim stringBuffer As StringMaker = New StringMaker()
                        stringBuffer.append(viewNameOfViewToBeModified)
                        stringBuffer.append(" is changing data in ")
                        stringBuffer.append(JR.toString(specifiedTransformInfoInterface.getDataFilePath()))
                        stringBuffer.append((" to the following data:" & ChrW(10) & ""))
                        stringBuffer.append(documentString)
                        Me.f_logUtil.putF(JR.toString(stringBuffer), Me, Me.f_commonStrings.f_IS_VALID)
                    End If
                    CustomizerUtil.getInstance().write(specifiedTransformInfoInterface, documentString)
                End If
            jcontinue1:
                index += 1
            Loop
            End If
            jbreak1:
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
            Dim transformInfoEntityInterface_ As TransformInfoEntity = TransformInfoEntityBuilder.getInstance()
            Dim objectConfig As TransformInfoObjectConfigInterface = Me.getTransformInfoInterface().getObjectConfigInterface()
            Dim httpTransformInfoInterface As TransformInfoHttpInterface = CType(Me.getTransformInfoInterface(), TransformInfoHttpInterface)
            Dim allViewsToBeModifiedVector As BasicArrayList = objectConfig.getGroupTransforms()
            Dim size As Integer = allViewsToBeModifiedVector.size()
            If True Then
            Dim index As Integer = 0
            Do While index < size
                Dim transformInfoInterface_ As TransformInfo = CType(allViewsToBeModifiedVector.[get](index), TransformInfo)
                Dim viewNameOfViewToBeModified As String = transformInfoInterface_.getName()
                Dim specifiedTransformInfoInterface As TransformInfoInterface = transformInfoEntityInterface_.[get](viewNameOfViewToBeModified, httpTransformInfoInterface.getPropertiesHashMap(), httpTransformInfoInterface.getPageContext())
                Dim hashMap As HashMap = StdUtil.getInstance().createHashMap()
                Dim title As String = JString.substring(specifiedTransformInfoInterface.getName(), JString.length(Me.getTransformInfoInterface().getStoreName()))
                If JString.compareTo(title, "index") = 0 Then
                    hashMap.put(TitleData.getInstance().f_TEXT, JR.str(Me.getTransformInfoInterface().getStoreName()) & " - Home Page")
                Else
                    hashMap.put(TitleData.getInstance().f_TEXT, JR.str(Me.getTransformInfoInterface().getStoreName()) & " -" & JR.str(title))
                End If
                Dim pageValidation_ As PageValidation = New PageValidation(hashMap)
                If JR.same(pageValidation_.isValid(), False) Then
                    stringBuffer.append("TransformInfo Name for PageValidation:" & JR.str(specifiedTransformInfoInterface.getName()))
                    stringBuffer.append("PageValidation:" & JR.str(hashMap))
                    stringBuffer.append("PageValidation Info:" & JR.str(pageValidation_.validationInfo()))
                End If
            jcontinue2:
                index += 1
            Loop
            End If
            jbreak2:
            Return JR.toString(stringBuffer)
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEWERROR) Then
                Me.f_logUtil.put("Failed to generate validation error info", Me, "validationInfo()", e)
            End If
            Return "An auto generated page name was invalid."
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

