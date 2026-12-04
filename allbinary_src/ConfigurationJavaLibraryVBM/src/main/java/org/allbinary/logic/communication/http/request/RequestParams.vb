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

    Public Class RequestParams
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_map As Map
        Public f_KEY As String
        Public f_VALUE As String

        Private Sub jfields_RequestParams()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
            Me.f_KEY = "Key: "
            Me.f_VALUE = " Value: "
        End Sub
    

        Public Sub New()
            Me.jfields_RequestParams()
        Me.f_logUtil.putF("New RequestParams Size: 0", Me, Me.f_commonStrings.f_CONSTRUCTOR)
        End Sub
    

        Public Sub New(ByVal request As HttpServletRequest)
            Me.jfields_RequestParams()
        Me.f_map = request.getParameterMap()
        Me.f_logUtil.putF("RequestParams Size: " & JR.str(Me.getMap().keySet().size()), Me, Me.f_commonStrings.f_CONSTRUCTOR)
        End Sub
    

        Public Sub New(ByVal pageContext As PageContext)
            Me.jfields_RequestParams()
        Me.f_map = pageContext.getRequest().getParameterMap()
        Me.f_logUtil.putF("Request Params Size: " & JR.str(Me.getMap().keySet().size()), Me, Me.f_commonStrings.f_CONSTRUCTOR)
        End Sub
    

        Public Overridable Overloads Sub setMap(ByVal map_ As Map)
        Me.f_map = map_
        End Sub
    

        Public Overridable Overloads Function getMap() As Map
        Return Me.f_map
        End Function
    

        Public Overridable Overloads Function toXmlNode(ByVal document_ As Document) As Node
        Try
            Dim node_ As Node = document_.createElement(RequestData.f_REQUEST)
            Dim stringBuffer As StringMaker = New StringMaker()
            Dim keys As [Set] = Me.f_map.keySet()
            Dim keyArray As Object() = keys.toArray()
            Dim size As Integer = keyArray.Length
            If True Then
            Dim i As Integer = 0
            Do While i < size
                Dim key As String = CType(keyArray(i), String)
                Dim values As String() = CType(Me.f_map.[get](key), String())
                stringBuffer.delete(0, stringBuffer.length())
                stringBuffer.append(Me.f_KEY)
                stringBuffer.append(key)
                stringBuffer.append(Me.f_VALUE)
                stringBuffer.append(values(0))
                Me.f_logUtil.putF(JR.toString(stringBuffer), Me, "toXmlNode(document)")
                node_.appendChild(ModDomHelper.createNameValueNodes(document_, RequestData.f_PARAMETER, JString.newString(key), JString.newString(values(0))))
            jcontinue1:
                i += 1
            Loop
            End If
            jbreak1:
            Return node_
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "toXmlNode(document)", e)
            Return Nothing
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Function toHashMap() As HashMap
        Dim hashMap As HashMap = StdUtil.getInstance().createHashMap()
        Dim keys As [Set] = Me.f_map.keySet()
        Dim keyArray As Object() = keys.toArray()
        Dim size As Integer = keyArray.Length
        Dim stringBuffer As StringMaker = New StringMaker()
        If True Then
        Dim i As Integer = 0
        Do While i < size
            Dim key As String = CType(keyArray(i), String)
            Dim values As String() = CType(Me.f_map.[get](key), String())
            hashMap.put(JString.newString(key), JString.newString(values(0)))
        jcontinue2:
            i += 1
        Loop
        End If
        jbreak2:
        stringBuffer.delete(0, stringBuffer.length())
        stringBuffer.append("RequestParams: ")
        stringBuffer.append(JR.toString(Me.f_map))
        stringBuffer.append(("" & ChrW(10) & "toHashMap: "))
        stringBuffer.append(JR.toString(hashMap))
        Me.f_logUtil.putF(JR.toString(stringBuffer), Me, "toHashMap()")
        Return hashMap
        End Function
    End Class

End Namespace

