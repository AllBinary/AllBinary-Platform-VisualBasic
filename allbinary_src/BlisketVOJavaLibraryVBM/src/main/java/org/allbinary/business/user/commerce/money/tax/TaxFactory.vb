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

    Public Class TaxFactory
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_TAXATIONFILENAME As String
        Public Shared f_instance As TaxFactory

        Shared Sub New()
            TaxFactory.f_instance = New TaxFactory()
        End Sub

        Private Sub jfields_TaxFactory()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
            Me.f_TAXATIONFILENAME = "taxationMethod.xml"
        End Sub
    

        Public Shared Overloads Function getInstance() As TaxFactory
        Return TaxFactory.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_TaxFactory()
        End Sub
    

        Public Overridable Overloads Function getInstance(ByVal abeClientInformation As AbeClientInformationInterface, ByVal storeFrontInterface_ As StoreFrontInterface) As TaxModuleInterface
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append(URLGLOBALS.getMainPath())
        stringBuffer.append(FREEBLISKET_PATH_GLOBALS.getInstance().f_XSLPATH)
        stringBuffer.append(storeFrontInterface_.getName())
        stringBuffer.append(AbPathData.getInstance().f_SEPARATOR)
        stringBuffer.append("generic")
        stringBuffer.append(AbPathData.getInstance().f_SEPARATOR)
        stringBuffer.append("taxes")
        stringBuffer.append(AbPathData.getInstance().f_SEPARATOR)
        Dim abPath_ As AbPath = New AbPath(JR.toString(stringBuffer), Me.f_TAXATIONFILENAME)
        Dim transformInfoObjectConfigData_ As TransformInfoObjectConfigData = TransformInfoObjectConfigData.getInstance()
        Dim data As String = New CryptFileReader(transformInfoObjectConfigData_.f_UNCRYPTED_EXTENSION, transformInfoObjectConfigData_.f_ENCRYPTED_EXTENSION).[get](abPath_)
        Dim document_ As Document = DomDocumentHelper.create(data)
        Dim taxNameNodeList As NodeList = document_.getElementsByTagName(TaxData.f_NAME)
        If True Then
        Dim index As Integer = 0
        Do While index < taxNameNodeList.getLength()
            Dim node_ As Node = taxNameNodeList.item(index)
            Dim nodeList As NodeList = node_.getChildNodes()
            If nodeList IsNot Nothing Then
                Dim classNameNode As Node = DomSearchHelper.getNode(DynamicObjectData.f_NAME, nodeList)
                If classNameNode IsNot Nothing Then
                    Dim className As String = DomNodeHelper.getTextNodeValue(classNameNode)
                    Return CType(AbeFactory.getInstance().getInstance(abeClientInformation, className), TaxModuleInterface)
                Else
                    If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_TAX) Then
                        Me.f_logUtil.putF("Class Node Null", Me, Me.f_commonStrings.f_GET_INSTANCE)
                    End If
                End If
            Else
                If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_TAX) Then
                    Me.f_logUtil.putF("Tax Name Node Node Children", Me, Me.f_commonStrings.f_GET_INSTANCE)
                End If
            End If
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        Return CType(New SimpleStateTaxModule(), TaxModuleInterface)
        End Function
    End Class

End Namespace

