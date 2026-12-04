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

    Public Class SimpleStateTaxModule
        Implements TaxModuleInterface
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_streetAddress As StreetAddress
        Public f_storeFrontInterface As StoreFrontInterface
        Public f_ALL As String
        Public f_STATETAXPATH As String
        Public f_STATETAXFILE As String
        Public f_document As Document

        Private Sub jfields_SimpleStateTaxModule()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
            Me.f_ALL = CommonPhoneStrings.getInstance().f_STAR
            Me.f_STATETAXPATH = "/generic/taxes/"
            Me.f_STATETAXFILE = "stateTaxation.xml"
        End Sub
    

        Public Sub New()
            Me.jfields_SimpleStateTaxModule()
        End Sub
    

        Public Overridable Overloads Function getTaxRate(ByVal streetAddress_ As StreetAddress, ByVal storeFrontInterface_ As StoreFrontInterface) As Object
        Me.f_streetAddress = streetAddress_
        Me.f_storeFrontInterface = storeFrontInterface_
        Dim fileAbPath As AbPath = New AbPath(JR.str(URLGLOBALS.getMainPath()) & JR.str(FREEBLISKET_PATH_GLOBALS.getInstance().f_XSLPATH) & JR.str(Me.f_storeFrontInterface.getName()) & JR.str(Me.f_STATETAXPATH), Me.f_STATETAXFILE)
        Dim data As String = New CryptFileReader(TransformInfoObjectConfigData.getInstance().f_UNCRYPTED_EXTENSION, TransformInfoObjectConfigData.getInstance().f_ENCRYPTED_EXTENSION).[get](fileAbPath)
        Me.f_document = DomDocumentHelper.create(data)
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_TAX) Then
            Me.f_logUtil.putF("Tax Doc: " & JR.str(XmlDocumentHelper.toString(Me.f_document)), Me, "getTaxRate")
        End If
        Dim state As String = Me.f_streetAddress.getState()
        Dim country As String = Me.f_streetAddress.getCountry()
        state = JString.toUpperCase(state)
        Dim nodeList As NodeList = Me.f_document.getElementsByTagName(TaxData.f_NAME)
        If True Then
        Dim index As Integer = 0
        Do While index < nodeList.getLength()
            Dim node_ As Node = nodeList.item(index)
            Dim taxNodeChildren As NodeList = node_.getChildNodes()
            Dim streetAddressNode As Node = DomSearchHelper.getNode(StreetAddressData.f_NAME, taxNodeChildren)
            Dim taxableStreetAddress As StreetAddress = New StreetAddress(streetAddressNode)
            Dim stringValidationUtil_ As StringValidationUtil = StringValidationUtil.getInstance()
            If ((Not (stringValidationUtil_.isEmpty(country))) AndAlso (Not (stringValidationUtil_.isEmpty(taxableStreetAddress.getCountry())))) AndAlso (JString.compareTo(country, taxableStreetAddress.getCountry()) = 0) Then
                If ((state IsNot Nothing) AndAlso (taxableStreetAddress.getState() IsNot Nothing)) AndAlso (JString.compareTo(state, taxableStreetAddress.getState()) = 0) Then
                    Dim rateNode As Node = DomSearchHelper.getNode(TaxData.f_RATE, taxNodeChildren)
                    Dim taxRate As String = DomNodeHelper.getTextNodeValue(rateNode)
                    Dim taxRateFloat As Object = JR.boxFloat(JR.floatValue(JR.boxFloat(taxRate)) * 0.01R)
                    Return taxRateFloat
                End If
            End If
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        Return JR.boxFloat(0)
        End Function
    

        Public Overridable Overloads Function isValid(ByVal streetAddress_ As StreetAddress, ByVal storeFrontInterface_ As StoreFrontInterface) As Object
        Try
            Me.f_streetAddress = streetAddress_
            Me.f_storeFrontInterface = storeFrontInterface_
            Dim fileAbPath As AbPath = New AbPath(JR.str(URLGLOBALS.getMainPath()) & JR.str(FREEBLISKET_PATH_GLOBALS.getInstance().f_XSLPATH) & JR.str(Me.f_storeFrontInterface.getName()) & JR.str(Me.f_STATETAXPATH), Me.f_STATETAXFILE)
            Dim data As String = New CryptFileReader(TransformInfoObjectConfigData.getInstance().f_UNCRYPTED_EXTENSION, TransformInfoObjectConfigData.getInstance().f_ENCRYPTED_EXTENSION).[get](fileAbPath)
            Me.f_document = DomDocumentHelper.create(data)
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_TAX) Then
                Me.f_logUtil.putF("Tax Doc: " & JR.str(XmlDocumentHelper.toString(Me.f_document)), Me, Me.f_commonStrings.f_IS_VALID)
            End If
            Dim country As String = Me.f_streetAddress.getCountry()
            Dim rootNode As Node = Me.f_document.getElementsByTagName(TransformInfoObjectConfigData.getInstance().f_NAME).item(0)
            Dim nodeList As NodeList = Me.f_document.getElementsByTagName(TaxData.f_NAME)
            If True Then
            Dim index As Integer = 0
            Do While index < nodeList.getLength()
                Dim node_ As Node = nodeList.item(index)
                Dim taxNodeChildren As NodeList = node_.getChildNodes()
                Dim streetAddressNode As Node = DomSearchHelper.getNode(StreetAddressData.f_NAME, taxNodeChildren)
                If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_TAX) Then
                    Dim stringBuffer As StringMaker = New StringMaker()
                    stringBuffer.append("StreetAddress Node: ")
                    stringBuffer.append(streetAddressNode.getNodeName())
                    stringBuffer.append(" Value: ")
                    stringBuffer.append(streetAddressNode.getNodeValue())
                    stringBuffer.append(" Number Of Children: ")
                    stringBuffer.appendint(CInt(streetAddressNode.getChildNodes().getLength()))
                    Me.f_logUtil.putF(JR.toString(stringBuffer), Me, Me.f_commonStrings.f_IS_VALID)
                End If
                Dim taxableStreetAddress As StreetAddress = New StreetAddress(streetAddressNode)
                Dim stringValidationUtil_ As StringValidationUtil = StringValidationUtil.getInstance()
                If ((Not (stringValidationUtil_.isEmpty(country))) AndAlso (Not (stringValidationUtil_.isEmpty(taxableStreetAddress.getCountry())))) AndAlso (JString.compareTo(taxableStreetAddress.getCountry(), Me.f_ALL) = 0) Then
                    Return True
                End If
                If ((Not (stringValidationUtil_.isEmpty(country))) AndAlso (Not (stringValidationUtil_.isEmpty(taxableStreetAddress.getCountry())))) AndAlso (JString.compareTo(country, taxableStreetAddress.getCountry()) = 0) Then
                    Dim state As String = Me.f_streetAddress.getState()
                    If state IsNot Nothing Then
                        Return True
                    End If
                End If
            jcontinue2:
                index += 1
            Loop
            End If
            jbreak2:
            Return False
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

        Private Function jimpl_TaxModuleInterface_getTaxRate_1(ByVal jp0 As StreetAddress, ByVal jp1 As StoreFrontInterface) As Object Implements TaxModuleInterface.getTaxRate
            Return Me.getTaxRate(jp0, jp1)
        End Function

        Private Function jimpl_TaxModuleInterface_isValid_2(ByVal jp0 As StreetAddress, ByVal jp1 As StoreFrontInterface) As Object Implements TaxModuleInterface.isValid
            Return Me.isValid(jp0, jp1)
        End Function
    End Class

End Namespace

