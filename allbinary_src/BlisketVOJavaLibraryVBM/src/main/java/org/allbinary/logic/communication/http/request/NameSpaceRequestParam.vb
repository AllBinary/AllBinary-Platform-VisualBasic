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

    Public Class NameSpaceRequestParam
        Public f_logUtil As LogUtil
        Public f_nameSpaceVector As BasicArrayList
        Public f_nameSpacePropertiesHashMap As HashMap
        Public f_value As String

        Private Sub jfields_NameSpaceRequestParam()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New(ByVal [nameSpace] As String, ByVal value As String)
            Me.jfields_NameSpaceRequestParam()
        Me.f_nameSpaceVector = New BasicArrayListD()
        Me.f_nameSpacePropertiesHashMap = StdUtil.getInstance().createHashMap()
        Me.f_value = value
        Dim beginIndex As Integer = JString.indexOf([nameSpace], NameSpaceRequestParamData.f_NAME)
        If beginIndex < 0 Then
            Throw JR.toThrow(New JException("Not a NameSpaceRequest"))
        End If
        Dim packages As String = JString.substring([nameSpace], (beginIndex + JString.length(NameSpaceRequestParamData.f_NAME)) + JString.length(NameSpaceRequestParamData.f_SEP))
        Dim sepTokenizer As Tokenizer = New Tokenizer(NameSpaceRequestParamData.f_SEP)
        Dim nameSpaceWithPropertiesVector As BasicArrayList = sepTokenizer.getTokensFromString(packages, New BasicArrayListD())
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_HTTPREQUEST) Then
            Me.f_logUtil.putF(JR.str(("" & ChrW(10) & "Sep Tokens: ")) & JR.str(JR.toString(nameSpaceWithPropertiesVector)), Me, "NameSpaceRequestParam()")
        End If
        Dim nameSpaceAndPropertiesTokenizer As Tokenizer = New Tokenizer(NameSpaceRequestParamData.f_PROPERTIES)
        Dim packageIndex As Integer = 0
        Dim list As BasicArrayList = New BasicArrayListD()
        Dim index As Integer = 0
        Dim size As Integer = nameSpaceWithPropertiesVector.size()
        Do While index < size
            Dim nameSpaceWithProperties As String = CType(nameSpaceWithPropertiesVector.[get](JR.postInc(index)), String)
            list.clear()
            Dim nameSpaceAndPropertiesVector As BasicArrayList = nameSpaceAndPropertiesTokenizer.getTokensFromString(nameSpaceWithProperties, list)
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_HTTPREQUEST) Then
                Me.f_logUtil.putF(JR.str(("" & ChrW(10) & "PackageName and PackageName Properties Tokens: ")) & JR.str(JR.toString(nameSpaceAndPropertiesVector)), Me, "NameSpaceRequestParam()")
            End If
            If nameSpaceAndPropertiesVector.size() > 0 Then
                Dim packageName As String = CType(nameSpaceAndPropertiesVector.[get](0), String)
                If packageName Is Nothing Then
                    Throw JR.toThrow(New JException("Package Name Is Null"))
                End If
                Me.f_nameSpaceVector.add(packageName)
                If nameSpaceAndPropertiesVector.size() > 1 Then
                    Dim properties As String = CType(nameSpaceAndPropertiesVector.[get](1), String)
                    Dim packagePropertiesHashMap As HashMap = Me.generatePackagePropertiesHashMap(properties)
                    Me.f_nameSpacePropertiesHashMap.put(JInteger.toString(packageIndex), packagePropertiesHashMap)
                End If
                packageIndex += 1
            End If
        jcontinue1:
        Loop
        jbreak1:
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_HTTPREQUEST) Then
            Me.f_logUtil.putF("NameSpace: " & JR.str(JR.toString(Me.f_nameSpaceVector)), Me, "NameSpaceRequestParam()")
        End If
        End Sub
    

        Public Overridable Overloads Function getPackages() As BasicArrayList
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_HTTPREQUEST) Then
            Me.f_logUtil.putF("NameSpace: " & JR.str(JR.toString(Me.f_nameSpaceVector)), Me, "getPackages()")
        End If
        Return Me.f_nameSpaceVector
        End Function
    

        Public Overridable Overloads Function getPackageProperties(ByVal packageIndex As Integer) As HashMap
        Dim packagePropertiesHashMap As HashMap = CType(Me.f_nameSpacePropertiesHashMap.[get](JInteger.toString(packageIndex)), HashMap)
        If packagePropertiesHashMap Is Nothing Then
            packagePropertiesHashMap = StdUtil.getInstance().createHashMap()
        End If
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_HTTPREQUEST) Then
            Me.f_logUtil.putF("Package Properties: " & JR.str(JR.toString(packagePropertiesHashMap)), Me, "getPackagesProperties()")
        End If
        Return packagePropertiesHashMap
        End Function
    

        Public Overridable Overloads Function getValue() As String
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_HTTPREQUEST) Then
            Me.f_logUtil.putF(JR.str(("" & ChrW(10) & "Value: ")) & JR.str(Me.f_value), Me, "getValue()")
        End If
        Return Me.f_value
        End Function
    

        Public Overloads Function generatePackagePropertiesHashMap(ByVal properties As String) As HashMap
        Dim propertiesTokenizer As Tokenizer = New Tokenizer(NameSpaceRequestParamData.f_PROPERTIESSEPARATOR)
        Dim packagePropertiesHashMap As HashMap = StdUtil.getInstance().createHashMap()
        Dim propertyVector As BasicArrayList = propertiesTokenizer.getTokensFromString(properties, New BasicArrayListD())
        Dim list As BasicArrayList = New BasicArrayListD()
        Dim propertyTokenizer As Tokenizer = New Tokenizer(HtmlNameMathData.getInstance().f_EQUALS)
        Dim index As Integer = 0
        Dim size As Integer = propertyVector.size()
        Do While index < size
            Dim [property] As String = CType(propertyVector.[get](index), String)
            list.clear()
            Dim propertyNameValueVector As BasicArrayList = propertyTokenizer.getTokensFromString([property], list)
            Dim index2 As Integer = 0
            Do While index2 < propertyNameValueVector.size()
                Dim propertyName As String = CType(propertyNameValueVector.[get](JR.postInc(index2)), String)
                If propertyNameValueVector.size() > 1 Then
                    Dim propertyValue As String = CType(propertyNameValueVector.[get](JR.postInc(index2)), String)
                    If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_HTTPREQUEST) Then
                        Me.f_logUtil.putF(JR.str(("" & ChrW(10) & "Property Name: ")) & JR.str(propertyName) & JR.str(("" & ChrW(10) & "Property Value: ")) & JR.str(propertyValue), Me, "generatePackagePropertiesHashMap()")
                    End If
                    packagePropertiesHashMap.put(propertyName, propertyValue)
                Else
                    packagePropertiesHashMap.put(propertyName, StringUtil.getInstance().f_EMPTY_STRING)
                End If
            jcontinue3:
            Loop
            jbreak3:
        jcontinue2:
        Loop
        jbreak2:
        Return packagePropertiesHashMap
        End Function
    End Class

End Namespace

