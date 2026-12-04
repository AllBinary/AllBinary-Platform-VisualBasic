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

    Public Class StreetAddress
        Public f_logUtil As LogUtil
        Public f_id As String
        Public f_name As String
        Public f_street As String
        Public f_city As String
        Public f_state As String
        Public f_code As String
        Public f_country As String
        Public f_isDefault As Boolean

        Private Sub jfields_StreetAddress()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_isDefault = False
        End Sub
    

        Public Sub New()
            Me.jfields_StreetAddress()
        End Sub
    

        Public Sub New(ByVal node_ As Node)
            Me.jfields_StreetAddress()
        Dim nameNode As Node = DomSearchHelper.getNode(StreetAddressData.f_NAME, node_.getChildNodes())
        Me.f_name = DomNodeHelper.getTextNodeValue(nameNode)
        Dim streetNode As Node = DomSearchHelper.getNode(StreetAddressData.f_STREET, node_.getChildNodes())
        Me.f_street = DomNodeHelper.getTextNodeValue(streetNode)
        Dim cityNode As Node = DomSearchHelper.getNode(StreetAddressData.f_CITY, node_.getChildNodes())
        Me.f_city = DomNodeHelper.getTextNodeValue(cityNode)
        Dim stateNode As Node = DomSearchHelper.getNode(StreetAddressData.f_STATE, node_.getChildNodes())
        Me.f_state = DomNodeHelper.getTextNodeValue(stateNode)
        Dim codeNode As Node = DomSearchHelper.getNode(StreetAddressData.f_CODE, node_.getChildNodes())
        Me.f_code = DomNodeHelper.getTextNodeValue(codeNode)
        Dim countryNode As Node = DomSearchHelper.getNode(StreetAddressData.f_COUNTRY, node_.getChildNodes())
        Me.f_country = DomNodeHelper.getTextNodeValue(countryNode)
        Me.log()
        End Sub
    

        Public Sub New(ByVal streetAddress_ As StreetAddress)
            Me.jfields_StreetAddress()
        Me.f_id = streetAddress_.getId()
        Me.f_name = streetAddress_.getName()
        Me.f_street = streetAddress_.getStreet()
        Me.f_city = streetAddress_.getCity()
        Me.f_state = streetAddress_.getState()
        Me.f_code = streetAddress_.getCode()
        Me.f_country = streetAddress_.getCountry()
        Me.f_isDefault = streetAddress_.isDefault()
        Me.log()
        End Sub
    

        Public Sub New(ByVal request As HttpServletRequest)
            Me.jfields_StreetAddress()
        Me.setId(request.getParameter(StreetAddressData.f_ID))
        Me.setName(request.getParameter(StreetAddressData.f_NAME))
        Me.setStreet(request.getParameter(StreetAddressData.f_STREET))
        Me.setCity(request.getParameter(StreetAddressData.f_CITY))
        Me.setState(request.getParameter(StreetAddressData.f_STATE))
        Me.setCode(request.getParameter(StreetAddressData.f_CODE))
        Me.setCountry(request.getParameter(StreetAddressData.f_COUNTRY))
        Me.log()
        End Sub
    

        Public Sub New(ByVal name As String, ByVal street As String, ByVal city As String, ByVal state As String, ByVal code As String, ByVal country As String)
            Me.jfields_StreetAddress()
        Me.f_name = name
        Me.f_street = street
        Me.f_city = city
        Me.f_state = state
        Me.f_code = code
        Me.f_country = country
        Me.log()
        End Sub
    

        Public Sub New(ByVal address As HashMap)
            Me.jfields_StreetAddress()
        Me.f_id = CType(address.[get](StreetAddressData.f_ID), String)
        Me.f_name = CType(address.[get](StreetAddressData.f_NAME), String)
        Me.f_street = CType(address.[get](StreetAddressData.f_STREET), String)
        Me.f_city = CType(address.[get](StreetAddressData.f_CITY), String)
        Me.f_state = CType(address.[get](StreetAddressData.f_STATE), String)
        Me.f_code = CType(address.[get](StreetAddressData.f_CODE), String)
        Me.f_country = CType(address.[get](StreetAddressData.f_COUNTRY), String)
        Dim def As String = CType(address.[get](StreetAddressData.f_DEFAULT), String)
        If (def IsNot Nothing) AndAlso (JString.compareTo(def, StreetAddressData.f_DEFAULT) = 0) Then
            Me.f_isDefault = True
        Else
            Me.f_isDefault = False
        End If
        Me.log()
        End Sub
    

        Public Overloads Sub log()
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGING) Then
            Me.f_logUtil.putF(JR.str(("Created Address: " & ChrW(10) & "")) & JR.str(Me.toHashMap()), Me, "log")
        End If
        End Sub
    

        Public Overridable Overloads Sub setId(ByVal id_ As String)
        Me.f_id = id_
        End Sub
    

        Public Overridable Overloads Sub setName(ByVal name As String)
        Me.f_name = name
        End Sub
    

        Public Overridable Overloads Sub setStreet(ByVal value As String)
        Me.f_street = value
        End Sub
    

        Public Overridable Overloads Sub setCity(ByVal value As String)
        Me.f_city = value
        End Sub
    

        Public Overridable Overloads Sub setState(ByVal value As String)
        Me.f_state = value
        End Sub
    

        Public Overridable Overloads Sub setCode(ByVal value As String)
        Me.f_code = value
        End Sub
    

        Public Overridable Overloads Sub setCountry(ByVal value As String)
        Me.f_country = value
        End Sub
    

        Public Overridable Overloads Function getName() As String
        Return Me.f_name
        End Function
    

        Public Overridable Overloads Function getStreet() As String
        Return Me.f_street
        End Function
    

        Public Overridable Overloads Function getCity() As String
        Return Me.f_city
        End Function
    

        Public Overridable Overloads Function getState() As String
        Return Me.f_state
        End Function
    

        Public Overridable Overloads Function getCode() As String
        Return Me.f_code
        End Function
    

        Public Overridable Overloads Function getCountry() As String
        Return Me.f_country
        End Function
    

        Public Overridable Overloads Function getId() As String
        Return Me.f_id
        End Function
    

        Public Overridable Overloads Function isDefault() As Boolean
        Return Me.f_isDefault
        End Function
    

        Public Overridable Overloads Function isEmpty() As Object
        Dim EMPTY_STRING As String = StringUtil.getInstance().f_EMPTY_STRING
        If (((((((((((Me.getName() Is Nothing) AndAlso (JString.compareTo(Me.getName(), EMPTY_STRING) = 0)) AndAlso (Me.getStreet() Is Nothing)) AndAlso (JString.compareTo(Me.getStreet(), EMPTY_STRING) = 0)) AndAlso (Me.getCity() Is Nothing)) AndAlso (JString.compareTo(Me.getCity(), EMPTY_STRING) = 0)) AndAlso (Me.getState() Is Nothing)) AndAlso (JString.compareTo(Me.getState(), EMPTY_STRING) = 0)) AndAlso (Me.getCode() Is Nothing)) AndAlso (JString.compareTo(Me.getCode(), EMPTY_STRING) = 0)) AndAlso (Me.getCountry() Is Nothing)) AndAlso (JString.compareTo(Me.getCountry(), EMPTY_STRING) = 0) Then
            Return True
        End If
        Return False
        End Function
    

        Public Overridable Overloads Function isValid() As Object
        Dim EMPTY_STRING As String = StringUtil.getInstance().f_EMPTY_STRING
        If (((((((((((Me.getName() Is Nothing) OrElse (JString.compareTo(Me.getName(), EMPTY_STRING) = 0)) OrElse (Me.getStreet() Is Nothing)) OrElse (JString.compareTo(Me.getStreet(), EMPTY_STRING) = 0)) OrElse (Me.getCity() Is Nothing)) OrElse (JString.compareTo(Me.getCity(), EMPTY_STRING) = 0)) OrElse (Me.getState() Is Nothing)) OrElse (JString.compareTo(Me.getState(), EMPTY_STRING) = 0)) OrElse (Me.getCode() Is Nothing)) OrElse (JString.compareTo(Me.getCode(), EMPTY_STRING) = 0)) OrElse (Me.getCountry() Is Nothing)) OrElse (JString.compareTo(Me.getCountry(), EMPTY_STRING) = 0) Then
            Return False
        End If
        Return True
        End Function
    

        Public Overridable Overloads Function validationInfo() As String
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append("Address Failed To Validate - All fields must contain data.<br></br>")
        Dim stringValidationUtil_ As StringValidationUtil = StringValidationUtil.getInstance()
        If Not (stringValidationUtil_.isValidRequired(Me.getName(), StreetAddressData.f_MIN, StreetAddressData.f_MAX)) Then
            stringBuffer.append("Please enter a valid name")
            stringBuffer.append("<br></br>")
        End If
        If Not (stringValidationUtil_.isValidRequired(Me.getStreet(), StreetAddressData.f_MIN, StreetAddressData.f_MAX)) Then
            stringBuffer.append("Please enter a valid street")
            stringBuffer.append("<br></br>")
        End If
        If Not (stringValidationUtil_.isValidRequired(Me.getCity(), StreetAddressData.f_MIN, StreetAddressData.f_MAX)) Then
            stringBuffer.append("Please enter a valid city")
            stringBuffer.append("<br></br>")
        End If
        If Not (stringValidationUtil_.isValidRequired(Me.getState(), StreetAddressData.f_MIN, StreetAddressData.f_MAX)) Then
            stringBuffer.append("Please enter a valid state")
            stringBuffer.append("<br></br>")
        End If
        If Not (stringValidationUtil_.isValidRequired(Me.getCode(), StreetAddressData.f_MIN, StreetAddressData.f_MAX)) Then
            stringBuffer.append("Please enter a valid zipcode")
            stringBuffer.append("<br></br>")
        End If
        If Not (stringValidationUtil_.isValidRequired(Me.getCountry(), StreetAddressData.f_MIN, StreetAddressData.f_MAX)) Then
            stringBuffer.append("Please enter a valid country")
            stringBuffer.append("<br></br>")
        End If
        Return JR.toString(stringBuffer)
        End Function
    

        Public Overloads Function toValidationInfoDoc() As Document
        Return Nothing
        End Function
    

        Public Overloads Function toValidationInfoNode(ByVal document_ As Document) As Node
        Try
            Dim node_ As Node = document_.createElement(StreetAddressData.f_FORM)
            node_.appendChild(Me.toXmlNode(document_))
            Return node_
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGINGERROR) Then
                Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
                Me.f_logUtil.put(commonStrings_.f_EXCEPTION, Me, "toValidationInfoNode", e)
            End If
            Return Nothing
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Function toHashMap() As HashMap
        Dim hashMap As HashMap = StdUtil.getInstance().createHashMap()
        hashMap.put(StreetAddressData.f_ID, Me.f_id)
        hashMap.put(StreetAddressData.f_NAME, Me.f_name)
        hashMap.put(StreetAddressData.f_STREET, Me.f_street)
        hashMap.put(StreetAddressData.f_CITY, Me.f_city)
        hashMap.put(StreetAddressData.f_STATE, Me.f_state)
        hashMap.put(StreetAddressData.f_CODE, Me.f_code)
        hashMap.put(StreetAddressData.f_COUNTRY, Me.f_country)
        Return hashMap
        End Function
    

        Public Overridable Overloads Function toXmlNode(ByVal document_ As Document) As Node
        Dim stringUtil_ As StringUtil = StringUtil.getInstance()
        Dim hashMap As HashMap = Me.toHashMap()
        Dim keySet As [Set] = hashMap.keySet()
        Dim keyArray As Object() = keySet.toArray()
        Dim size As Integer = keyArray.Length
        Dim node_ As Node = document_.createElement(StreetAddressData.f_ADDRESS)
        If True Then
        Dim i As Integer = 0
        Do While i < size
            Dim name As String = CType(keyArray(i), String)
            Dim value As String = stringUtil_.getNonNull(CType(hashMap.[get](name), String))
            node_.appendChild(ModDomHelper.createNameValueNodes(document_, name, value))
        jcontinue1:
            i += 1
        Loop
        End If
        jbreak1:
        Return node_
        End Function
    End Class

End Namespace

