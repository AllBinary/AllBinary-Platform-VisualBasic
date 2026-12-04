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

    Public Class ShippingMethodsFactory
        Public f_defaultShippingMethodInterface As ShippingInterface
        Public f_document As Document
        Public f_shippingVector As BasicArrayList
        Public Shared f_SHIPPINGMETHODSFILEPATHSTRING As String
        Public Const f_SHIPPINGMETHODSFILENAME As String = "shippingMethods.xml"

        Shared Sub New()
        Dim stringBuffer As StringMaker = New StringMaker()
        Dim sep As String = AbPathData.getInstance().f_SEPARATOR
        stringBuffer.append(sep)
        stringBuffer.append("generic")
        stringBuffer.append(sep)
        stringBuffer.append("shipping")
        stringBuffer.append(sep)
        ShippingMethodsFactory.f_SHIPPINGMETHODSFILEPATHSTRING = JR.toString(stringBuffer)
        End Sub
    
    

        Public Sub New(ByVal abeClientInformation As AbeClientInformationInterface, ByVal storeFrontInterface_ As StoreFrontInterface)
        Dim stringBuffer As StringMaker = New StringMaker()
        Dim sep As String = AbPathData.getInstance().f_SEPARATOR
        stringBuffer.append(URLGLOBALS.getMainPath())
        stringBuffer.append(FREEBLISKET_PATH_GLOBALS.getInstance().f_XSLPATH)
        stringBuffer.append(storeFrontInterface_.getName())
        stringBuffer.append(sep)
        stringBuffer.append(ShippingMethodsFactory.f_SHIPPINGMETHODSFILEPATHSTRING)
        Dim abPath_ As AbPath = CType(New AbPath(JR.toString(stringBuffer), ShippingMethodsFactory.f_SHIPPINGMETHODSFILENAME), AbPath)
        Dim data As String = New CryptFileReader(TransformInfoObjectConfigData.getInstance().f_UNCRYPTED_EXTENSION, TransformInfoObjectConfigData.getInstance().f_ENCRYPTED_EXTENSION).[get](abPath_)
        Me.f_document = DomDocumentHelper.create(data)
        Me.f_shippingVector = New BasicArrayListD()
        Dim nodeList As NodeList = Me.f_document.getElementsByTagName(ShippingMethodsData.f_NAME)
        If True Then
        Dim index As Integer = 0
        Do While index < nodeList.getLength()
            Dim node_ As Node = nodeList.item(index)
            Dim shippingMethodNodeChildren As NodeList = node_.getChildNodes()
            Dim shippingMethodNameNode As Node = DomSearchHelper.getNode(ShippingMethodData.f_NAME, shippingMethodNodeChildren)
            Dim classNameNode As Node = DomSearchHelper.getNode(DynamicObjectData.f_NAME, shippingMethodNameNode.getChildNodes())
            Dim shippingMethodClassName As String = DomNodeHelper.getTextNodeValue(classNameNode)
            Dim shippingMethodInterface As ShippingInterface = CType(AbeFactory.getInstance().getInstance(abeClientInformation, shippingMethodClassName), ShippingInterface)
            Me.f_shippingVector.add(shippingMethodInterface)
            Dim defaultShippingMethodNameNode As Node = DomSearchHelper.getNode(ShippingMethodData.f_DEFAULT, shippingMethodNameNode.getChildNodes())
            Dim defaultShippingMethodNameNodeValue As String = DomNodeHelper.getTextNodeValue(defaultShippingMethodNameNode)
            If (defaultShippingMethodNameNodeValue IsNot Nothing) AndAlso (JString.compareTo(defaultShippingMethodNameNodeValue, ShippingMethodData.f_DEFAULT) = 0) Then
            Me.f_defaultShippingMethodInterface = shippingMethodInterface
            End If
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        If Me.f_shippingVector.size() < 1 Then
            Me.f_defaultShippingMethodInterface = New BasicWeightShippingModuleView()
            Me.f_shippingVector.add(Me.f_defaultShippingMethodInterface)
            Me.f_shippingVector.add(New NoShippingModuleView())
        End If
        End Sub
    

        Public Overridable Overloads Function getInstance() As BasicArrayList
        Return Me.f_shippingVector
        End Function
    

        Public Overridable Overloads Function getDefaultInstance() As ShippingInterface
        Return Me.f_defaultShippingMethodInterface
        End Function
    End Class

End Namespace

