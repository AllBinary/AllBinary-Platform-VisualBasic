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

    Public Class PaymentGatewayView
        Implements DomNodeInterface
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_paymentGatewayInterface As PaymentGatewayInterface

        Private Sub jfields_PaymentGatewayView()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
        End Sub
    

        Public Sub New(ByVal paymentGatewayInterface_ As PaymentGatewayInterface)
            Me.jfields_PaymentGatewayView()
        Me.f_paymentGatewayInterface = paymentGatewayInterface_
        End Sub
    

        Public Overridable Overloads Function getPaymentGatewayInterface() As PaymentGatewayInterface
        Return Me.f_paymentGatewayInterface
        End Function
    

        Public Overridable Overloads Function toHashMap() As HashMap
        Dim hashMap As HashMap = StdUtil.getInstance().createHashMap()
        Return hashMap
        End Function
    

        Public Overridable Overloads Function toXmlNode(ByVal document_ As Document) As Node
        Try
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
                Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, "toXmlNode")
            End If
            Dim hashMap As HashMap = New PaymentGatewayMapping(Me.f_paymentGatewayInterface).toHashMap()
            hashMap.putAll(Me.toHashMap())
            Dim paymentGatewayNode As Node = ModDomHelper.createNodeWithValueNodes(document_, JR.toString(PaymentGatewayData.f_NAME), hashMap)
            Return paymentGatewayNode
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_XSLLOGGINGERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "toXmlNode", e)
            End If
            Throw JR.toThrow(e)
            Else
                Throw
            End If
        End Try
        End Function

        Private Function jimpl_DomNodeInterface_toXmlNode_1(ByVal jp0 As Document) As Node Implements DomNodeInterface.toXmlNode
            Return Me.toXmlNode(jp0)
        End Function
    End Class

End Namespace

